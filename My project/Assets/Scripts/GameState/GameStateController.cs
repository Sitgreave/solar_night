using System;
using Player.WeaponCreation;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateController : MonoBehaviour
{
    [SerializeField] private WaveController _waveController;
    [SerializeField] private string _marketSceneName;
    [SerializeField] private DialogueController _dialogueController;
    [SerializeField] private PlayerSpawner _playerSpawner;

    private async void Start()
    {
        await _dialogueController.ShowSequence(PlayerStats.LastDialogueId);
        _playerSpawner.SpawnImmediate();
        _waveController.StartWave();
        _waveController.WaveEnded += OnWaveEnded;
    }

    private void OnWaveEnded(int waveIndex)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        _waveController.WaveEnded -= OnWaveEnded;
    }
}