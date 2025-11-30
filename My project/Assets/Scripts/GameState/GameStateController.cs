using System;
using Player;
using Player.WeaponCreation;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateController : MonoBehaviour
{
    [SerializeField] private WaveController _waveController;
    [SerializeField] private string _marketSceneName;
    [SerializeField] private DialogueController _dialogueController;
    [SerializeField] private PlayerSpawner _playerSpawner;
    [Header("Music")]
    [SerializeField] private AudioClip _dialogueMusic;
    [SerializeField] private AudioClip _wavesMusic;
    private PlayerEntity _playerEntity;

    private async void Start()
    {
        if (PlayerStats.LastDialogueId > _dialogueController.SequenceCount())
        {
            return;
        }

<<<<<<< HEAD
        // play dialogue music
        MusicPlayer.Instance.PlayMusic(_dialogueMusic, volume: 0.7f);

=======
>>>>>>> be150b50829eb2bc5952a1100917a92cddebf32b
        await _dialogueController.ShowSequence(PlayerStats.LastDialogueId);

        _playerSpawner.SpawnImmediate();
        // switch to waves music
        MusicPlayer.Instance.PlayMusic(_wavesMusic, volume: 0.5f);
        _waveController.StartWave();
        _waveController.WaveEnded += WinRestart;
        _playerEntity = await _playerSpawner.GetPlayerAsync();
        _playerEntity.TakeDamageBehaviour.OnDeath += LoseRestart;
    }

    private static void LoseRestart()
    {
        PlayerStats.LastDialogueId--;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnWaveEnded(int waveIndex)
    {
       WinRestart(waveIndex);
    }

    private void WinRestart(int waveIndex)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        _waveController.WaveEnded -= WinRestart;
        _playerEntity.TakeDamageBehaviour.OnDeath -= LoseRestart;
    }
}