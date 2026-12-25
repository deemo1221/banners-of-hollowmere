using System;

namespace Hollowmere.Sim
{
  public enum DayPhase { Day, Dusk, Night, Dawn }

  // Day and night. The dead, wraiths, spiders and hounds are bolder in the dark, gnarlings are drowsy, and heroes see less far.
  public sealed partial class World
  {
    public const float DayLength = 180;
    const float DuskAt = .58f, NightAt = .67f, DawnAt = .92f, NightBlindness = .35f;

    /// <summary>0 in daylight, 1 in deep night.</summary>
    public float Dark { get; private set; }
    public DayPhase Phase { get; private set; }

    void UpdateNight()
    {
      float at = Time % DayLength / DayLength;
      var phase = at < DuskAt ? DayPhase.Day : at < NightAt ? DayPhase.Dusk : at < DawnAt ? DayPhase.Night : DayPhase.Dawn;
      Dark = phase == DayPhase.Day ? 0 : phase == DayPhase.Dusk ? Ease((at - DuskAt) / (NightAt - DuskAt)) : phase == DayPhase.Night ? 1 : Ease(1 - (at - DawnAt) / (1 - DawnAt));
      if (phase == Phase) return;
      Phase = phase;
      if (phase == DayPhase.Dusk)
      {
        Log(null, "Dusk falls. The undead, wraiths, spiders and hounds grow bolder at night, and the goblins grow drowsy.");
        Toast(null, "Night is coming");
      }
      else if (phase == DayPhase.Dawn) Log(null, "Dawn breaks on day " + (Day + 1) + ".");
    }

    static float Ease(float t) => t * t * (3 - 2 * t);

    static readonly NightHabits NoChange = new NightHabits();
    static NightHabits NightOf(string family) => GameData.Night.TryGetValue(family, out var n) ? n : NoChange;
    /// <summary>Trolls share a family with the wisps but not their habits. A Dawnkeeper can take the night from any of them.</summary>
    NightHabits NightOf(Monster m) => m.Type.Behaviour == "troll" || m.DaylitUntil > Time ? NoChange : NightOf(m.Type.Family);
    float InTheDark(float factor) => 1 + (factor - 1) * Dark;
  }
}
