using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  public enum Flow { Rise, Out, In, Fall }

  /// <summary>How the picture of a god power moves.</summary>
  public sealed class PowerMotion
  {
    /// <summary>Degrees a second it turns, lying flat on the ground.</summary>
    public float Spin;
    /// <summary>Degrees it swings from side to side: lying flat if Lies, otherwise as it stands.</summary>
    public float Sway;
    public bool Lies;
    /// <summary>It grows up out of the ground instead of opening out in all directions.</summary>
    public bool Grows;
    /// <summary>How much of its size it swells and shrinks by.</summary>
    public float Pulse = .02f;
    /// <summary>Map pixels it shakes by when it lands.</summary>
    public float Shake;
    public Flow Flow;
    public Color[] Colors;

    static PowerMotion Of(Flow flow, params string[] colors) => new PowerMotion { Flow = flow, Colors = System.Array.ConvertAll(colors, Look.Hex) };
    PowerMotion With(System.Action<PowerMotion> change) { change(this); return this; }

    static readonly PowerMotion Plain = Of(Flow.Rise, "#ffffff");
    static readonly Dictionary<string, PowerMotion> motions = new Dictionary<string, PowerMotion>
    {
      ["dawnsmercy"] = Of(Flow.Fall, "#ffe9a0", "#fff6d8").With(m => m.Pulse = .04f),
      ["blindingnoon"] = Of(Flow.Out, "#fff2b0", "#ffd860").With(m => m.Pulse = .08f),
      ["solarlance"] = Of(Flow.Rise, "#ffb040", "#ffe080").With(m => m.Shake = 5),
      ["moonlitpath"] = Of(Flow.Fall, "#cfe0ff", "#a8c0ff").With(m => m.Pulse = .03f),
      ["undertow"] = Of(Flow.In, "#a0e4ff", "#ffffff").With(m => m.Spin = -170),
      ["hightide"] = Of(Flow.Rise, "#c0f0ff", "#ffffff").With(m => { m.Sway = 5; m.Lies = true; m.Pulse = .05f; }),
      ["starsight"] = Of(Flow.Rise, "#a8c8ff", "#ffffff").With(m => m.Pulse = .04f),
      ["fallingstar"] = Of(Flow.Out, "#9cc8ff", "#ffe0a0").With(m => m.Shake = 9),
      ["constellation"] = Of(Flow.Rise, "#a8c8ff", "#ffffff").With(m => m.Pulse = .03f),
      ["stoneskin"] = Of(Flow.Rise, "#d8c090", "#a89070").With(m => { m.Grows = true; m.Shake = 2; m.Pulse = 0; }),
      ["tremor"] = Of(Flow.Out, "#c8b090", "#907858").With(m => { m.Grows = true; m.Shake = 10; m.Pulse = 0; }),
      ["mountainsmend"] = Of(Flow.Rise, "#ffd070", "#ffb050").With(m => m.Grows = true),
      ["bloom"] = Of(Flow.Rise, "#ff9ac0", "#ffe070", "#a0a8ff", "#ffffff").With(m => m.Grows = true),
      ["graspingroots"] = Of(Flow.Rise, "#8cc860", "#a08050").With(m => { m.Grows = true; m.Sway = 3; }),
      ["thornstorm"] = Of(Flow.Out, "#90b850", "#607830").With(m => { m.Spin = 110; m.Pulse = .04f; }),
      ["gravewhisper"] = Of(Flow.Rise, "#d0ece4", "#ffffff").With(m => { m.Sway = 16; m.Lies = true; m.Pulse = .04f; }),
      ["soulharvest"] = Of(Flow.Rise, "#90ffc0", "#d0ffe4").With(m => m.Sway = 5),
      ["deathless"] = Of(Flow.Rise, "#80ffb0", "#c8ffdc").With(m => m.Pulse = .03f),
      ["brinesurge"] = Of(Flow.Out, "#90d8c8", "#e8fff8").With(m => m.Pulse = .06f),
      ["deephunger"] = Of(Flow.In, "#70d0c0", "#b0fff0").With(m => { m.Grows = true; m.Sway = 5; }),
      ["drowningdream"] = Of(Flow.Rise, "#b0f0e0", "#ffffff").With(m => m.Pulse = .05f),
      ["whispers"] = Of(Flow.Out, "#c080ff", "#e0b8ff").With(m => { m.Spin = 45; m.Pulse = .04f; }),
      ["unmaking"] = Of(Flow.In, "#ff60a0", "#ffb0d0").With(m => { m.Shake = 5; m.Pulse = .05f; }),
      ["stareater"] = Of(Flow.In, "#c090ff", "#ffffff").With(m => { m.Spin = -150; m.Pulse = .05f; }),
      ["royaldecree"] = Of(Flow.Rise, "#ffe080", "#fff4c8").With(m => { m.Grows = true; m.Sway = 2; }),
      ["kingsbargain"] = Of(Flow.Rise, "#ffd850", "#fff0b0").With(m => m.Grows = true),
      ["masqueofblood"] = Of(Flow.Rise, "#ff6060", "#ffb0a0").With(m => { m.Sway = 3; m.Pulse = .04f; }),
    };
    public static PowerMotion For(string power) => motions.TryGetValue(power, out var m) ? m : Plain;
  }

  /// <summary>The picture a god power leaves on the ground, while it can be seen.</summary>
  public sealed class PowerPicture
  {
    /// <summary>Circles on the ground are painted this much flatter than they are wide.</summary>
    const float Flat = .55f;
    const float OpensIn = .4f, FadesIn = .5f, MotesPerSecond = 34;

    public readonly string Power;
    public readonly float X, Y;
    readonly float radius, width;
    readonly PowerMotion motion;
    /// <summary>One inside the other: turning the middle one between a squeeze and a stretch turns the picture as if it lay on the ground.</summary>
    readonly Transform body, turning;
    readonly SpriteRenderer picture;
    float shown;

    public PowerPicture(string power, float x, float y, float radius, float width, SpriteRenderer picture)
    {
      Power = power; X = x; Y = y;
      this.radius = radius; this.width = width; this.picture = picture;
      motion = PowerMotion.For(power);
      body = new GameObject(power).transform;
      turning = new GameObject("Turning").transform;
      body.SetParent(picture.transform.parent, false);
      turning.SetParent(body, false);
      picture.transform.SetParent(turning, false);
    }

    public void Remove() => Object.Destroy(body.gameObject);

    public void Draw(float age, float left, float dt, Motes motes)
    {
      shown = Mathf.Clamp01(Mathf.Min(age * 8, left / FadesIn));
      float open = Overshoot(Mathf.Clamp01(age / OpensIn)), size = width / Art.PixelsPerUnit * (1 + motion.Pulse * Mathf.Sin(age * 5));
      float shake = motion.Shake * Mathf.Max(0, 1 - age / .7f);
      body.localPosition = new Vector3((X + shake * Mathf.Sin(age * 70)) / Art.PixelsPerUnit, -(Y + shake * .5f * Mathf.Sin(age * 53)) / Art.PixelsPerUnit, 0);
      float swing = motion.Sway * Mathf.Sin(age * 3);
      bool lies = motion.Lies || motion.Spin != 0;
      float flat = lies ? Flat : 1;
      body.localScale = new Vector3(size * (motion.Grows ? 1 : open), size * open * flat, 1);
      turning.localRotation = Quaternion.Euler(0, 0, motion.Spin * age + swing);
      picture.transform.localScale = new Vector3(1, 1 / flat, 1);
      picture.color = new Color(1, 1, 1, shown);
      if (left > FadesIn) for (int i = Motes.Due(MotesPerSecond, dt); i > 0; i--) AddMote(motes);
    }

    void AddMote(Motes motes)
    {
      const float life = .9f;
      float angle = Random.value * Mathf.PI * 2, reach = width / 2 * .9f, away = Mathf.Sqrt(Random.value) * reach, dx = Mathf.Cos(angle), dy = Mathf.Sin(angle) * Flat;
      var color = Look.Alpha(motion.Colors[Random.Range(0, motion.Colors.Length)], .9f);
      float dot = Mathf.Clamp(radius / 20, 4, 8);
      switch (motion.Flow)
      {
        case Flow.Rise: motes.Add(X + dx * away, Y + dy * away, Random.Range(-6f, 6f), Random.Range(-45f, -22f), life, dot, dot * .5f, color); break;
        case Flow.Fall: motes.Add(X + dx * away, Y + dy * away - 55, 0, 55 / life, life, dot, dot * .5f, color); break;
        case Flow.Out: motes.Add(X + dx * reach * .2f, Y + dy * reach * .2f, dx * reach * .9f / life, dy * reach * .9f / life, life, dot, dot * .5f, color); break;
        case Flow.In: motes.Add(X + dx * reach, Y + dy * reach, -dx * reach * .8f / life, -dy * reach * .8f / life, life, dot, dot * .4f, color); break;
      }
    }

    /// <summary>From 0 to 1, shooting a little past it on the way.</summary>
    static float Overshoot(float t) { t--; return 1 + 2.7f * t * t * t + 1.7f * t * t; }
  }
}
