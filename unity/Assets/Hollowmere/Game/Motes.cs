using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Small soft specks that drift and fade: smoke, embers, sparks, petals and dust. Places are in map pixels.</summary>
  public sealed class Motes
  {
    public delegate void Drawer(float x, float y, float size, Color color);

    const int Most = 700;

    struct Mote { public float X, Y, SpeedX, SpeedY, Age, Life, From, To; public Color Color; }
    readonly List<Mote> motes = new List<Mote>();

    public void Clear() => motes.Clear();

    /// <summary>How many to make this frame for so many a second on average.</summary>
    public static int Due(float perSecond, float dt)
    {
      float n = perSecond * dt;
      return (int)n + (Random.value < n - (int)n ? 1 : 0);
    }

    public void Add(float x, float y, float speedX, float speedY, float life, float from, float to, Color color)
    {
      if (motes.Count < Most) motes.Add(new Mote { X = x, Y = y, SpeedX = speedX, SpeedY = speedY, Life = life * Random.Range(.75f, 1.25f), From = from, To = to, Color = color });
    }

    public void Smoke(float x, float y) => Add(x + Random.Range(-1.5f, 1.5f), y, Random.Range(2f, 7f), Random.Range(-16f, -10f), 2.4f, 5, 18, new Color(.82f, .82f, .8f, .34f));

    public void Ember(float x, float y) => Add(x + Random.Range(-4f, 4f), y, Random.Range(-5f, 5f), Random.Range(-26f, -14f), .9f, 3.5f, 1, new Color(1, Random.Range(.5f, .8f), .25f, .95f));

    public void Twinkle(float x, float y, float spread, Color color) => Add(x + Random.Range(-spread, spread), y + Random.Range(-spread, spread), 0, Random.Range(-9f, -3f), 1.1f, 4.5f, 2, color);

    /// <summary>Slow, low and wide.</summary>
    public void Mist(float x, float y, float spread, Color color) => Add(x + Random.Range(-spread, spread), y + Random.Range(-spread, spread) * .3f, Random.Range(-5f, 5f), Random.Range(-2.5f, 0), 3.2f, 22, 38, Look.Alpha(color, .15f));

    public void Dust(float x, float y, float spread) => Add(x + Random.Range(-spread, spread), y, Random.Range(-10f, 10f), Random.Range(-10f, -3f), .8f, 5, 13, new Color(.8f, .72f, .58f, .4f));

    /// <summary>Sparks flying apart from one spot.</summary>
    public void Splash(float x, float y, int count, Color color)
    {
      for (int i = 0; i < count; i++)
      {
        float angle = Random.value * Mathf.PI * 2, speed = Random.Range(25f, 70f);
        Add(x, y, Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed, .3f, 6, 2, color);
      }
    }

    public void Draw(float dt, Drawer draw)
    {
      for (int i = motes.Count - 1; i >= 0; i--)
      {
        var m = motes[i];
        m.Age += dt;
        if (m.Age >= m.Life) { motes[i] = motes[motes.Count - 1]; motes.RemoveAt(motes.Count - 1); continue; }
        m.X += m.SpeedX * dt; m.Y += m.SpeedY * dt;
        motes[i] = m;
        float t = m.Age / m.Life;
        draw(m.X, m.Y, Mathf.Lerp(m.From, m.To, t), Look.Alpha(m.Color, m.Color.a * Mathf.Min(1, t * 8, (1 - t) * 2)));
      }
    }
  }
}
