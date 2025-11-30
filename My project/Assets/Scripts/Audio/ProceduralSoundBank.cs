using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Procedural Sound Bank", fileName = "NewSoundBank")]
public class ProceduralSoundBank : ScriptableObject
{
    [Serializable]
    public class SoundEntry
    {
        public EBankTypes name;
        public bool useRandom = true;
        public List<AudioClip> clips;

        [Header("Pitch (используется, если useRandom == true)")]
        public float minPitch = 0.9f;
        public float maxPitch = 1.1f;
    }

    public List<SoundEntry> sounds = new List<SoundEntry>();

    private Dictionary<EBankTypes, SoundEntry> _soundMap;

    private void OnEnable()
    {
        BuildMap();
    }

    private void BuildMap()
    {
        _soundMap = new Dictionary<EBankTypes, SoundEntry>();

        foreach (var s in sounds)
        {
            if (_soundMap.ContainsKey(s.name))
                continue;

            _soundMap.Add(s.name, s);
        }
    }

    public bool TryGetSound(EBankTypes soundType, out SoundEntry entry)
    {
        if (_soundMap == null || _soundMap.Count == 0)
            BuildMap();

        return _soundMap.TryGetValue(soundType, out entry);
    }
}

public enum EBankTypes
{
    PistolShot,
    HeartSounds,
    PlayerTakeDamage,
    PlayerFootstep,
    JirDeath,
    JirDash,
    KidDeath,
    LooserDeath,
}