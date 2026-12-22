using System.Collections.Generic;
using UnityEngine;

public enum Cue { Step, Record, Save, Replay, Press, Release, Open, Close, Alert, Chase, Clear, Failure }

[RequireComponent(typeof(AudioSource))]
public class StageAudio : MonoBehaviour
{
    static StageAudio instance;
    AudioSource source;
    readonly Dictionary<Cue, AudioClip> clips = new();

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
        source.spatialBlend = 0;
        Tone(Cue.Step, .09f, 105, 42, .16f);
        Tone(Cue.Record, .18f, 510, 850);
        Tone(Cue.Save, .15f, 850, 510);
        Tone(Cue.Replay, .31f, 350, 1150);
        Tone(Cue.Press, .12f, 700, 950);
        Tone(Cue.Release, .12f, 470, 300);
        Tone(Cue.Open, .42f, 80, 230, .08f);
        Tone(Cue.Close, .42f, 230, 65, .08f);
        Tone(Cue.Alert, .25f, 810, 1100);
        Tone(Cue.Chase, .54f, 360, 920, 0, 3);
        Tone(Cue.Clear, 1.12f, 330, 660, 0, 4);
        Tone(Cue.Failure, .87f, 245, 58, .04f);
    }

    void Tone(Cue cue, float duration, float start, float stop, float noise = 0, int pulses = 1)
    {
        const int rate = 24000;
        float[] samples = new float[Mathf.RoundToInt(rate * duration)];
        var random = new System.Random(13);
        float phase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / samples.Length;
            float beat = t * pulses % 1f;
            float pitch = Mathf.Lerp(start, stop, cue == Cue.Chase ? beat : t);
            if (cue == Cue.Clear) pitch = start * Mathf.Pow(2, Mathf.Floor(t * pulses) / 3);
            phase += Mathf.PI * 2 * pitch / rate;
            float envelope = Mathf.Min(1, beat * 24) * (1 - beat);
            float hiss = ((float)random.NextDouble() * 2 - 1) * noise;
            samples[i] = envelope * (.29f * Mathf.Sin(phase) + .05f * Mathf.Sin(phase * 2) + hiss);
        }
        var clip = AudioClip.Create(cue.ToString(), samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        clips.Add(cue, clip);
    }

    public static void Play(Cue cue)
    {
        if (instance) instance.source.PlayOneShot(instance.clips[cue], cue == Cue.Step ? .35f : .76f);
    }

    void OnDestroy()
    {
        foreach (var clip in clips.Values) Destroy(clip);
        if (instance == this) instance = null;
    }
}
