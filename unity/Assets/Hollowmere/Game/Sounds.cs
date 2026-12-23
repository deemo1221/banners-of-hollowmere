using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hollowmere.Game
{
  /// <summary>Makes every sound in code, so the project ships no audio files. Volume and mute are remembered between games.</summary>
  public sealed class Sounds : MonoBehaviour
  {
    const int Rate = 22050;
    const string VolumeKey = "sound.volume", MutedKey = "sound.muted";
    public float Volume;
    public bool Muted;

    AudioSource speaker;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly Dictionary<string, float> lastPlayed = new Dictionary<string, float>();

    void Awake()
    {
      Volume = PlayerPrefs.GetFloat(VolumeKey, .5f);
      Muted = PlayerPrefs.GetInt(MutedKey, 0) == 1;
      speaker = gameObject.AddComponent<AudioSource>();
      speaker.playOnAwake = false;
      speaker.spatialBlend = 0;
    }

    public void Save()
    {
      PlayerPrefs.SetFloat(VolumeKey, Volume);
      PlayerPrefs.SetInt(MutedKey, Muted ? 1 : 0);
      PlayerPrefs.Save();
    }

    public void Play(string name, float loudness)
    {
      if (Muted || Volume <= 0 || loudness < .03f) return;
      float now = Time.unscaledTime, gap = name == "alarm" ? 4 : name == "hit" || name == "hammer" ? .09f : .05f;
      if (lastPlayed.TryGetValue(name, out float last) && now - last < gap) return;
      lastPlayed[name] = now;
      if (!clips.TryGetValue(name, out var clip)) clips[name] = clip = Make(name);
      if (clip != null) speaker.PlayOneShot(clip, Volume * loudness);
    }

    static AudioClip Make(string name)
    {
      var samples = Synth(name);
      if (samples == null) return null;
      var clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
      clip.SetData(samples, 0);
      return clip;
    }

    /// <summary>The wave for one sound, or null when there is no such sound.</summary>
    public static float[] Synth(string name)
    {
      switch (name)
      {
        case "hit": return Mix(.09f, Noise(.09f, .35f), Tone(170, 90, .09f, .3f));
        case "zap": return Mix(.16f, Tone(900, 260, .16f, .22f));
        case "cast": return Mix(.2f, Tone(320, 720, .2f, .16f));
        case "bow": return Mix(.08f, Tone(620, 300, .06f, .18f), Noise(.05f, .12f));
        case "hammer": return Mix(.08f, Tone(420, 380, .06f, .2f), Noise(.02f, .2f));
        case "coins": return Notes(.07f, .2f, 1180, 1570, 1390);
        case "build": return Mix(.25f, Noise(.12f, .3f), Tone(130, 90, .25f, .35f));
        case "done": return Notes(.11f, .25f, 523, 659, 784);
        case "bounty": return Notes(.09f, .22f, 784, 988);
        case "level": return Notes(.1f, .24f, 523, 659, 784, 1047);
        case "horn": return Mix(.9f, Tone(196, 196, .9f, .25f), Tone(294, 294, .9f, .15f), Tone(392, 392, .9f, .07f));
        case "alarm": return Notes(.16f, .22f, 440, 370, 440);
        case "die": return Mix(.2f, Tone(260, 80, .2f, .22f), Noise(.1f, .12f));
        case "herodie": return Notes(.2f, .26f, 392, 330, 262);
        case "collapse": return Mix(.7f, Noise(.7f, .4f), Tone(90, 40, .7f, .4f));
        case "power": return Mix(.6f, Tone(300, 900, .6f, .16f), Tone(450, 1350, .5f, .1f));
        case "boom": return Mix(.5f, Noise(.4f, .45f), Tone(110, 45, .5f, .4f));
        case "win": return Notes(.18f, .28f, 523, 659, 784, 1047, 784, 1047);
        case "lose": return Notes(.3f, .28f, 330, 294, 262, 196);
        default: return null;
      }
    }

    static float[] Tone(float from, float to, float seconds, float gain)
    {
      var s = new float[(int)(seconds * Rate)];
      double phase = 0;
      for (int i = 0; i < s.Length; i++)
      {
        float t = i / (float)s.Length;
        phase += 2 * Math.PI * (from + (to - from) * t) / Rate;
        s[i] = (float)(Math.Sin(phase) + .3 * Math.Sin(phase * 2)) * gain * Envelope(i, s.Length);
      }
      return s;
    }

    static float[] Noise(float seconds, float gain)
    {
      var random = new System.Random(7);
      var s = new float[(int)(seconds * Rate)];
      float last = 0;
      for (int i = 0; i < s.Length; i++) s[i] = (last += ((float)random.NextDouble() * 2 - 1 - last) * .35f) * gain * Envelope(i, s.Length);
      return s;
    }

    static float Envelope(int i, int length) => Mathf.Min(1, i / 110f) * Mathf.Pow(1 - i / (float)length, 1.6f);

    static float[] Notes(float each, float gain, params float[] pitches)
    {
      var s = new float[(int)((pitches.Length + 1) * each * Rate) + 1];
      for (int n = 0; n < pitches.Length; n++) Add(s, Tone(pitches[n], pitches[n], each * 2, gain), (int)(n * each * Rate));
      return s;
    }

    static float[] Mix(float seconds, params float[][] parts)
    {
      var s = new float[(int)(seconds * Rate)];
      foreach (var part in parts) Add(s, part, 0);
      return s;
    }

    static void Add(float[] into, float[] part, int at) { for (int i = 0; i < part.Length && at + i < into.Length; i++) into[at + i] += part[i]; }
  }
}
