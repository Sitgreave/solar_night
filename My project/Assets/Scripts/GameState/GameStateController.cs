using System;
using DefaultNamespace.Upgrade;
using Player;
using Player.WeaponCreation;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateController : MonoBehaviour
{
    [SerializeField] private WaveController _waveController;
    [SerializeField] private string _marketSceneName = "Market";
    [SerializeField] private DialogueController _dialogueController;
    [SerializeField] private PlayerSpawner _playerSpawner;
    [Header("Music")]
    [SerializeField] private AudioClip _dialogueMusic;
    [SerializeField] private AudioClip _wavesMusic;
    private PlayerEntity _playerEntity;

    private async void Start()
    {
        UpgradeData.Load();
        if (PlayerStats.LastDialogueId > _dialogueController.SequenceCount())
        {
            return;
        }

        // play dialogue music
        MusicPlayer.Instance.PlayMusic(_dialogueMusic, volume: 0.6f);
        await _dialogueController.ShowSequence(PlayerStats.LastDialogueId);

        _playerSpawner.SpawnImmediate();
        MusicPlayer.Instance.PlayMusic(_wavesMusic, volume: 0.4f);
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
    
    private void WinRestart(int waveIndex)
    {
        MusicPlayer.Instance.StopMusic();
        SceneManager.LoadScene(_marketSceneName);
    }

    private void OnDisable()
    {
        _waveController.WaveEnded -= WinRestart;
        _playerEntity.TakeDamageBehaviour.OnDeath -= LoseRestart;
    }
}