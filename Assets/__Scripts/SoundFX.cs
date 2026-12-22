using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Procedural retro arcade sound effects for shooting, hits, explosions, and PowerUps.
/// </summary>
public class SoundFX : MonoBehaviour
{
    private static SoundFX S;
    private AudioSource audioSource;
    private AudioClip shootClip;
    private AudioClip hitClip;
    private AudioClip explosionClip;
    private AudioClip powerUpClip;

    void Awake()
    {
        S = this;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        shootClip = CreateSweepClip("Shoot", 0.08f, 920f, 320f, 0.18f, false);
        hitClip = CreateSweepClip("Hit", 0.06f, 260f, 120f, 0.20f, true);
        explosionClip = CreateSweepClip("Explosion", 0.25f, 180f, 35f, 0.30f, true);
        powerUpClip = CreateArpeggioClip("PowerUp", 0.24f, new float[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.22f);
    }

    static AudioClip CreateSweepClip(string name, float duration, float startFreq, float endFreq, float volume, bool addNoise)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            phase += 2f * Mathf.PI * freq / sampleRate;
            float env = (1f - t);
            float sample = Mathf.Sin(phase) * 0.6f + (Mathf.Sin(phase) >= 0f ? 0.4f : -0.4f);
            if (addNoise)
            {
                float noise = (Mathf.PerlinNoise(i * 0.37f, 0.5f) * 2f - 1f);
                sample = Mathf.Lerp(sample, noise, 0.65f);
            }
            data[i] = sample * env * volume;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip CreateArpeggioClip(string name, float duration, float[] freqs, float volume)
    {
        int sampleRate = 22050;
        int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        float[] data = new float[samples];
        float phase = 0f;

        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            int idx = Mathf.Clamp(Mathf.FloorToInt(t * freqs.Length), 0, freqs.Length - 1);
            float freq = freqs[idx];
            phase += 2f * Mathf.PI * freq / sampleRate;
            float env = 1f - (t * 0.6f);
            data[i] = Mathf.Sin(phase) * env * volume;
        }

        AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    public static void PlayShoot(float pitch = 1f)
    {
        if (S == null || S.audioSource == null || S.shootClip == null) return;
        S.audioSource.pitch = pitch;
        S.audioSource.PlayOneShot(S.shootClip, 0.7f);
    }

    public static void PlayHit()
    {
        if (S == null || S.audioSource == null || S.hitClip == null) return;
        S.audioSource.pitch = Random.Range(0.9f, 1.15f);
        S.audioSource.PlayOneShot(S.hitClip, 0.75f);
    }

    public static void PlayExplosion()
    {
        if (S == null || S.audioSource == null || S.explosionClip == null) return;
        S.audioSource.pitch = Random.Range(0.85f, 1.1f);
        S.audioSource.PlayOneShot(S.explosionClip, 0.9f);
    }

    public static void PlayPowerUp()
    {
        if (S == null || S.audioSource == null || S.powerUpClip == null) return;
        S.audioSource.pitch = 1f;
        S.audioSource.PlayOneShot(S.powerUpClip, 0.85f);
    }
}
