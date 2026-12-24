using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum ImpactSound { Pop, BlimpHit, DartStick, Punch, EnergyWave, Parry, Hurt }

[RequireComponent(typeof(AudioSource))]
public class ImpactAudio : Singleton<ImpactAudio>
{
    [Serializable]
    private struct Entry
    {
        public ImpactSound Sound;
        public AudioClip[] Clips; // One at random each time
        [Range(0f, 1f)] public float Volume;
    }

    private const float MIN_INTERVAL = 0.05f; // A strong hit pops many layers in the same frame
    private const float PITCH_VARIATION = 0.08f;

    [SerializeField] private Entry[] m_Entries;

    private readonly Dictionary<ImpactSound, float> m_NextTimes = new Dictionary<ImpactSound, float>();
    private AudioSource m_AudioSource;

    protected override void Awake()
    {
        base.Awake();
        m_AudioSource = GetComponent<AudioSource>();
    }

    public static void Play(ImpactSound sound)
    {
        if (Instance != null) Instance.PlaySound(sound);
    }

    private void PlaySound(ImpactSound sound)
    {
        Entry entry = Array.Find(m_Entries, candidate => candidate.Sound == sound);
        if (entry.Clips == null || entry.Clips.Length == 0) return;
        if (m_NextTimes.TryGetValue(sound, out float nextTime) && Time.unscaledTime < nextTime) return;

        m_NextTimes[sound] = Time.unscaledTime + MIN_INTERVAL;
        m_AudioSource.pitch = Random.Range(1f - PITCH_VARIATION, 1f + PITCH_VARIATION);
        m_AudioSource.PlayOneShot(entry.Clips[Random.Range(0, entry.Clips.Length)], entry.Volume);
    }
}
