using UnityEngine;

public class AudioBankPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;      // сюда в инспекторе
    [SerializeField] private ProceduralSoundBank soundBank;

    public AudioSource AudioSource => audioSource;

    // Позволяет назначить банк в рантайме
    public void SetBank(ProceduralSoundBank bank)
    {
        soundBank = bank;
    }

    public void Play(EBankTypes soundType)
    {
        if (soundBank == null)
        {
            Debug.LogWarning("[AudioBankPlayer] SoundBank не назначен");
            return;
        }

        if (!soundBank.TryGetSound(soundType, out var entry))
        {
            Debug.LogWarning($"[AudioBankPlayer] Sound '{soundType}' not found");
            return;
        }

        if (entry.clips == null || entry.clips.Count == 0)
        {
            Debug.LogWarning($"[AudioBankPlayer] Sound '{soundType}' has no clips");
            return;
        }

        // берём клип и питч
        AudioClip clipToPlay;
        float pitch = 1f;

        if (entry.useRandom && entry.clips.Count > 1)
        {
            int index = Random.Range(0, entry.clips.Count);
            clipToPlay = entry.clips[index];

            float min = Mathf.Min(entry.minPitch, entry.maxPitch);
            float max = Mathf.Max(entry.minPitch, entry.maxPitch);
            pitch = Random.Range(min, max);
        }
        else
        {
            clipToPlay = entry.clips[0];
        }

        if (audioSource == null)
        {
            Debug.LogWarning("[AudioBankPlayer] AudioSource не назначен");
            return;
        }

        audioSource.pitch = pitch;
        audioSource.PlayOneShot(clipToPlay);
    }
}