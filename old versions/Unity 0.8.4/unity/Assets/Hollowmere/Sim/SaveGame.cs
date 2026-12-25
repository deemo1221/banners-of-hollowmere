using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;

namespace Hollowmere.Sim
{
  /// <summary>What the load screen shows about a save without loading it.</summary>
  public sealed class SaveSummary
  {
    public string Region;
    public int Day, Heroes, LairsLeft;
    public float Time;
    public DateTime SavedAt;
  }

  /// <summary>Writes a whole World to a stream and reads it back.
  /// It saves every field of every object the World can reach, by name, so new rules need no extra code here. Fields a newer version of the game added keep their
  /// starting value in an old save, and fields it dropped are skipped. Things from GameData are saved as a path to them, such as "Monsters/rat", so an old save picks up new numbers.
  /// Fields marked [NonSerialized] are left out.</summary>
  public static class SaveGame
  {
    const string Magic = "HOLLOWMERE SAVE";
    const int Format = 1;

    public static void Write(World world, Stream to)
    {
      var head = new BinaryWriter(to, Encoding.UTF8, true);
      head.Write(Magic);
      head.Write(Format);
      head.Write(world.Region.Name);
      head.Write(world.Day);
      head.Write(world.Heroes.Count);
      head.Write(world.LairsLeft);
      head.Write(world.Time);
      head.Write(DateTime.UtcNow.Ticks);
      head.Flush();
      using (var packed = new GZipStream(to, CompressionLevel.Fastest, true))
      using (var body = new BinaryWriter(new BufferedStream(packed, 1 << 16)))
        new Writer().Write(world, body);
    }

    /// <summary>Throws InvalidDataException if this is not a save this version of the game can read.</summary>
    public static World Read(Stream from)
    {
      ReadSummary(from);
      try
      {
        using (var body = new BinaryReader(new BufferedStream(new GZipStream(from, CompressionMode.Decompress, true), 1 << 16))) return new Reader().Read(body);
      }
      catch (Exception e) when (!(e is InvalidDataException)) { throw new InvalidDataException("The save is damaged.", e); }
    }

    public static SaveSummary ReadSummary(Stream from)
    {
      try
      {
        var head = new BinaryReader(from, Encoding.UTF8, true);
        if (head.ReadString() != Magic) throw new InvalidDataException("This is not a save of this game.");
        if (head.ReadInt32() != Format) throw new InvalidDataException("The save is from another version of the game.");
        return new SaveSummary { Region = head.ReadString(), Day = head.ReadInt32(), Heroes = head.ReadInt32(), LairsLeft = head.ReadInt32(), Time = head.ReadSingle(), SavedAt = new DateTime(head.ReadInt64(), DateTimeKind.Utc) };
      }
      catch (Exception e) when (!(e is InvalidDataException)) { throw new InvalidDataException("The save is damaged.", e); }
    }

    // ---------- the shape of types ----------

    enum Shape { Number, Text, Object, Struct, List, Map, Set, Line, Array, Maybe }

    /// <summary>How one type is stored. When reading, Type is null for something this version of the game does not have.</summary>
    sealed class Form
    {
      public Type Type;
      public string Name;
      public Shape Shape;
      /// <summary>What lists, sets, queues, arrays, maps and nullables hold.</summary>
      public Form Item, Value;
      public Slot[] Slots;
      public MethodInfo Add;
    }

    sealed class Slot { public string Name; public FieldInfo Field; public Form Form; }

    static readonly Dictionary<string, Type> Numbers = new Dictionary<string, Type>
    {
      ["int"] = typeof(int), ["uint"] = typeof(uint), ["float"] = typeof(float), ["bool"] = typeof(bool), ["byte"] = typeof(byte)
    };

    /// <summary>Every field of an object, its parents' too.</summary>
    static List<FieldInfo> FieldsOf(Type type)
    {
      var all = new List<FieldInfo>();
      for (var t = type; t != null && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
        foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)) if (!f.IsNotSerialized) all.Add(f);
      return all;
    }

    static Shape ShapeOf(Type t)
    {
      if (t == typeof(string)) return Shape.Text;
      if (t.IsEnum || t.IsPrimitive) return Shape.Number;
      if (t.IsArray) return Shape.Array;
      if (t.IsGenericType)
      {
        var g = t.GetGenericTypeDefinition();
        if (g == typeof(List<>)) return Shape.List;
        if (g == typeof(Dictionary<,>)) return Shape.Map;
        if (g == typeof(HashSet<>)) return Shape.Set;
        if (g == typeof(Queue<>)) return Shape.Line;
        if (g == typeof(Nullable<>)) return Shape.Maybe;
      }
      return t.IsValueType ? Shape.Struct : Shape.Object;
    }

    static Type[] ItemsOf(Type t) => t.IsArray ? new[] { t.GetElementType() } : t.GetGenericArguments();

    // ---------- GameData ----------

    /// <summary>Everything in GameData by its path, and the other way round.</summary>
    static readonly Dictionary<object, string> paths = new Dictionary<object, string>(new SameObject());
    static readonly Dictionary<string, object> atPath = new Dictionary<string, object>();

    sealed class SameObject : IEqualityComparer<object>
    {
      bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
      int IEqualityComparer<object>.GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
    }

    static SaveGame()
    {
      foreach (var f in typeof(GameData).GetFields(BindingFlags.Static | BindingFlags.Public)) if (!f.IsLiteral) NameAll(f.GetValue(null), f.Name);
    }

    static void NameAll(object o, string path)
    {
      if (o == null || o is string || o.GetType().IsValueType || paths.ContainsKey(o)) return;
      paths[o] = path;
      atPath[path] = o;
      if (o is IDictionary map) { foreach (DictionaryEntry e in map) NameAll(e.Value, path + "/" + e.Key); return; }
      if (o is IList list)
      {
        for (int i = 0; i < list.Count; i++)
        {
          // by name where there is one, so an entry added in the middle does not shift the rest
          string label = NameOf(list[i]) ?? i.ToString();
          NameAll(list[i], path + "/" + (atPath.ContainsKey(path + "/" + label) ? label + "#" + i : label));
        }
        return;
      }
      foreach (var f in FieldsOf(o.GetType())) NameAll(f.GetValue(o), path + "/" + f.Name);
    }

    static string NameOf(object o) => (o?.GetType().GetField("Key") ?? o?.GetType().GetField("Name"))?.GetValue(o) as string;

    // ---------- writing ----------

    /// <summary>The file holds the forms, then for each object its form or its path in GameData, then what is inside each object.</summary>
    sealed class Writer
    {
      readonly Dictionary<Type, Form> forms = new Dictionary<Type, Form>();
      readonly List<Form> formList = new List<Form>();
      readonly Dictionary<Form, int> formIds = new Dictionary<Form, int>();
      readonly Dictionary<object, int> ids = new Dictionary<object, int>(new SameObject());
      readonly List<object> objects = new List<object>();
      BinaryWriter w;

      public void Write(World world, BinaryWriter to)
      {
        var insides = new MemoryStream();
        w = new BinaryWriter(insides);
        IdOf(world);
        for (int i = 0; i < objects.Count; i++) if (!paths.ContainsKey(objects[i])) Inside(objects[i], FormOf(objects[i].GetType())); // finds more objects on the way
        w.Flush();

        to.Write(formList.Count);
        foreach (var f in formList) { to.Write((byte)f.Shape); to.Write(f.Name); }
        foreach (var f in formList)
        {
          if (f.Item != null) to.Write(formIds[f.Item]);
          if (f.Value != null) to.Write(formIds[f.Value]);
          if (f.Slots == null) continue;
          to.Write(f.Slots.Length);
          foreach (var s in f.Slots) { to.Write(s.Name); to.Write(formIds[s.Form]); }
        }
        to.Write(objects.Count);
        foreach (var o in objects)
        {
          bool shared = paths.TryGetValue(o, out string path);
          to.Write(shared ? -1 : formIds[FormOf(o.GetType())]);
          if (shared) to.Write(path);
          else if (o is Array a) to.Write(a.Length);
        }
        insides.Position = 0;
        insides.CopyTo(Flushed(to));
      }

      static Stream Flushed(BinaryWriter w) { w.Flush(); return w.BaseStream; }

      int IdOf(object o)
      {
        if (o == null) return -1;
        if (ids.TryGetValue(o, out int id)) return id;
        if (o is Delegate) throw new InvalidOperationException("A game with a delegate in it cannot be saved.");
        ids[o] = id = objects.Count;
        objects.Add(o);
        return id;
      }

      Form FormOf(Type t)
      {
        if (forms.TryGetValue(t, out var f)) return f;
        forms[t] = f = new Form { Type = t, Shape = ShapeOf(t) };
        formIds[f] = formList.Count;
        formList.Add(f);
        f.Name = "";
        if (f.Shape == Shape.Number)
        {
          var number = t.IsEnum ? typeof(int) : t;
          foreach (var pair in Numbers) if (pair.Value == number) f.Name = pair.Key;
          if (f.Name == "") throw new InvalidOperationException("SaveGame does not know how to save " + t + ".");
        }
        else if (f.Shape == Shape.Struct || f.Shape == Shape.Object)
        {
          f.Name = t.IsGenericType ? "" : t.Name; // pairs of values have no name, and are known by the field they are in
          var slots = new List<Slot>();
          foreach (var field in FieldsOf(t)) slots.Add(new Slot { Name = field.Name, Field = field, Form = FormOf(field.FieldType) });
          f.Slots = slots.ToArray();
        }
        else if (f.Shape != Shape.Text)
        {
          var items = ItemsOf(t);
          f.Item = FormOf(items[0]);
          if (items.Length > 1) f.Value = FormOf(items[1]);
        }
        return f;
      }

      void Inside(object o, Form f)
      {
        switch (f.Shape)
        {
          case Shape.Object: foreach (var s in f.Slots) Value(s.Field.GetValue(o), s.Form); return;
          case Shape.Map:
            var map = (IDictionary)o;
            w.Write(map.Count);
            foreach (DictionaryEntry e in map) { Value(e.Key, f.Item); Value(e.Value, f.Value); }
            return;
          case Shape.Array: foreach (var item in (Array)o) Value(item, f.Item); return;
          default:
            int count = 0;
            foreach (var _ in (IEnumerable)o) count++;
            w.Write(count);
            foreach (var item in (IEnumerable)o) Value(item, f.Item);
            return;
        }
      }

      void Value(object v, Form f)
      {
        switch (f.Shape)
        {
          case Shape.Number:
            if (v is float x) w.Write(x);
            else if (v is bool b) w.Write(b);
            else if (v is byte y) w.Write(y);
            else if (v is uint u) w.Write(u);
            else w.Write(Convert.ToInt32(v));
            return;
          case Shape.Text: w.Write(v != null); if (v != null) w.Write((string)v); return;
          case Shape.Struct: foreach (var s in f.Slots) Value(s.Field.GetValue(v), s.Form); return;
          case Shape.Maybe: w.Write(v != null); if (v != null) Value(v, f.Item); return;
          default: w.Write(IdOf(v)); return;
        }
      }
    }

    // ---------- reading ----------

    sealed class Reader
    {
      Form[] forms;
      object[] objects;
      BinaryReader r;

      public World Read(BinaryReader from)
      {
        r = from;
        forms = new Form[r.ReadInt32()];
        for (int i = 0; i < forms.Length; i++) forms[i] = new Form { Shape = (Shape)r.ReadByte(), Name = r.ReadString() };
        foreach (var f in forms)
        {
          if (f.Shape == Shape.Number || f.Shape == Shape.Text) continue;
          if (f.Shape != Shape.Struct && f.Shape != Shape.Object)
          {
            f.Item = forms[r.ReadInt32()];
            if (f.Shape == Shape.Map) f.Value = forms[r.ReadInt32()];
            continue;
          }
          f.Slots = new Slot[r.ReadInt32()];
          for (int i = 0; i < f.Slots.Length; i++) f.Slots[i] = new Slot { Name = r.ReadString(), Form = forms[r.ReadInt32()] };
        }
        Recognize(typeof(World), forms[0]);
        foreach (var f in forms) if (f.Shape == Shape.Object && f.Type == null && Find(f.Name) is Type t) Recognize(t, f);

        objects = new object[r.ReadInt32()];
        var kinds = new Form[objects.Length];
        var lengths = new int[objects.Length];
        for (int i = 0; i < objects.Length; i++)
        {
          int form = r.ReadInt32();
          if (form < 0)
          {
            string path = r.ReadString();
            if (!atPath.TryGetValue(NewPath(path, out bool gone), out objects[i]) && !gone) throw new InvalidDataException("The save is from another version of the game, which had " + path + ".");
            continue;
          }
          kinds[i] = forms[form];
          if (kinds[i].Shape == Shape.Array) lengths[i] = r.ReadInt32();
          var type = kinds[i].Type;
          if (type != null) objects[i] = kinds[i].Shape == Shape.Array ? Array.CreateInstance(type.GetElementType(), lengths[i]) : Activator.CreateInstance(type, true);
        }
        for (int i = 0; i < objects.Length; i++) if (kinds[i] != null) Fill(objects[i], kinds[i], lengths[i]);
        var world = (World)objects[0];
        world.AfterLoading();
        return world;
      }

      /// <summary>Where a skill or subclass is now that an older version had there. Gone when a part of it, such as its ability, has nothing to match it any more.</summary>
      static string NewPath(string path, out bool gone)
      {
        gone = false;
        if (atPath.ContainsKey(path)) return path;
        foreach (var pair in GameData.Moved)
          if (path == pair.Key || path.StartsWith(pair.Key + "/", StringComparison.Ordinal)) { gone = path != pair.Key; return pair.Value + path.Substring(pair.Key.Length); }
        // a skill that kept its name but lost its ability or passive
        gone = path.StartsWith("SubclassSkills/", StringComparison.Ordinal) && (path.EndsWith("/Ability", StringComparison.Ordinal) || path.EndsWith("/Passive", StringComparison.Ordinal));
        return path;
      }

      static Type Find(string name) => name == "" ? null : typeof(World).Assembly.GetType(typeof(World).Namespace + "." + name);

      /// <summary>Links a form from the file to this version's type, and its fields to the fields of the same name and shape.</summary>
      static void Recognize(Type t, Form f)
      {
        if (f.Type != null || t == null || ShapeOf(t) != f.Shape) return;
        if (f.Shape == Shape.Number && Numbers[f.Name] != (t.IsEnum ? typeof(int) : t)) return;
        f.Type = t;
        if (f.Slots != null)
        {
          var fields = FieldsOf(t);
          foreach (var s in f.Slots)
          {
            var field = fields.Find(o => o.Name == s.Name);
            if (field == null) continue;
            Recognize(field.FieldType, s.Form);
            if (s.Form.Type == field.FieldType) s.Field = field;
          }
        }
        if (f.Item == null) return;
        var items = ItemsOf(t);
        Recognize(items[0], f.Item);
        if (f.Value != null) Recognize(items[1], f.Value);
        if (f.Item.Type != items[0] || f.Value != null && f.Value.Type != items[1]) { f.Type = null; return; }
        if (f.Shape == Shape.Set) f.Add = t.GetMethod("Add");
        if (f.Shape == Shape.Line) f.Add = t.GetMethod("Enqueue");
      }

      void Fill(object o, Form f, int length)
      {
        if (f.Shape == Shape.Object) { foreach (var s in f.Slots) { var v = Value(s.Form); if (o != null && s.Field != null) s.Field.SetValue(o, v); } return; }
        if (f.Shape == Shape.Array) { var array = (Array)o; for (int i = 0; i < length; i++) { var v = Value(f.Item); array?.SetValue(v, i); } return; }
        // some collections start with things in them
        if (o is IDictionary full) full.Clear(); else if (o is IList list) list.Clear();
        int count = r.ReadInt32();
        for (int i = 0; i < count; i++)
        {
          var v = Value(f.Item);
          if (f.Shape == Shape.Map) { var held = Value(f.Value); if (v != null) ((IDictionary)o)?.Add(v, held); }
          else if (o is IList l) l.Add(v);
          else if (o != null) f.Add.Invoke(o, new[] { v });
        }
      }

      object Value(Form f)
      {
        switch (f.Shape)
        {
          case Shape.Number:
            object n = f.Name == "float" ? r.ReadSingle() : f.Name == "bool" ? r.ReadBoolean() : f.Name == "byte" ? r.ReadByte() : f.Name == "uint" ? r.ReadUInt32() : (object)r.ReadInt32();
            return f.Type != null && f.Type.IsEnum ? Enum.ToObject(f.Type, n) : n;
          case Shape.Text: return r.ReadBoolean() ? r.ReadString() : null;
          case Shape.Maybe: return r.ReadBoolean() ? Value(f.Item) : null;
          case Shape.Struct:
            var made = f.Type == null ? null : Activator.CreateInstance(f.Type);
            foreach (var s in f.Slots) { var v = Value(s.Form); if (made != null && s.Field != null) s.Field.SetValue(made, v); }
            return made;
          default:
            int id = r.ReadInt32();
            return id < 0 ? null : objects[id];
        }
      }
    }
  }
}
