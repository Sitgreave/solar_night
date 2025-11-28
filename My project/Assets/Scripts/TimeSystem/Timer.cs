using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public event Action TimerStarted;
    public event Action TimeExpired;
    [SerializeField] private float _duration = 3f;
    private CancellationTokenSource _cts;
    private bool _isRunning;
    private float _progress;
    public bool IsRunning => _isRunning;
    public float Progress => _progress;

    public float Duration
    {
        get => _duration;
        set => _duration = Mathf.Max(0.01f, value);
    }

    public void Run()
    {
        Reset();
        _cts = new CancellationTokenSource();
        _isRunning = true;
        _progress = 0f;

        TimerStarted?.Invoke();

        RunInternal(_cts.Token).Forget();
    }

    public void Stop()
    {
        Reset();
    }

    public void Reset()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }

        _isRunning = false;
        _progress = 0f;
    }

    // -------------------
    // INTERNAL LOOP
    // -------------------

    private async UniTaskVoid RunInternal(CancellationToken token)
    {
        float time = 0f;

        try
        {
            while (time < _duration)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);

                time += Time.deltaTime;
                _progress = Mathf.Clamp01(time / _duration);

                if (token.IsCancellationRequested)
                    return;
            }

            _isRunning = false;
            _progress = 1f;
            TimeExpired?.Invoke();
        }
        catch (OperationCanceledException)
        {
            // тишина
        }
    }
}