using UnityEngine;

/// <summary>
/// Простая глобальная служба для проигрывания фоновой музыки (singleton).
/// </summary>
[DefaultExecutionOrder(-1000)]
public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer _instance;
    public static MusicPlayer Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("_MusicPlayer");
                _instance = go.AddComponent<MusicPlayer>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private AudioSource _audioSource;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
        {
            _audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        _audioSource.loop = true;
        _audioSource.playOnAwake = false;
    }

    /// <summary>
    /// Проиграть музыкальный клип (loop = true). Остановит предыдущую музыку.
    /// </summary>
    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            StopMusic();
            return;
        }

        if (_audioSource == null)
            return;

        if (_audioSource.clip == clip && _audioSource.isPlaying)
            return;

        _audioSource.clip = clip;
        _audioSource.volume = Mathf.Clamp01(volume);
        _audioSource.Play();
    }

    public void StopMusic()
    {
        if (_audioSource == null) return;
        _audioSource.Stop();
        _audioSource.clip = null;
    }

    public bool IsPlaying() => _audioSource != null && _audioSource.isPlaying;
}

