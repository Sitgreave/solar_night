using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DefaultNamespace.Enemy;
using DefaultNamespace.Enemy.Attacks;
using Player;
using UnityEngine;

public class ChargeAttack : IAttackModule, IDisposable
{
    private readonly Rigidbody2D _rb;
    private CancellationTokenSource _cts;

    public ChargeAttack(Rigidbody2D rb)
    {
        _rb = rb;
        _cts = new CancellationTokenSource();
    }

    public async UniTask Attack(
            EnemyStatsData stats,
            PlayerEntity target,
            WeaponBehaviour weaponBehaviour = null)
    {
        if (_cts.IsCancellationRequested) return;

        var token = _cts.Token;

        if (stats == null)
        {
            Debug.LogWarning("[ChargeAttack] stats is null, aborting attack.");
            return;
        }

        // Play JirDash sound from enemy's audio bank (try AudioBankPlayer on same GameObject, fallback to PlayClipAtPoint)
        try
        {
            if (stats.EnemyAudioBank != null)
            {
                // try find AudioBankPlayer on the same object as Rigidbody2D
                var audioPlayer = _rb.GetComponent<AudioBankPlayer>();
                if (audioPlayer != null)
                {
                    audioPlayer.SetBank(stats.EnemyAudioBank);
                    audioPlayer.Play(EBankTypes.JirDash);
                }
                else
                {
                    // fallback: extract clip from bank and play at position
                    if (stats.EnemyAudioBank.TryGetSound(EBankTypes.JirDash, out var entry)
                        && entry.clips != null && entry.clips.Count > 0)
                    {
                        AudioClip clipToPlay = entry.useRandom && entry.clips.Count > 1
                            ? entry.clips[UnityEngine.Random.Range(0, entry.clips.Count)]
                            : entry.clips[0];

                        if (clipToPlay != null)
                        {
                            AudioSource.PlayClipAtPoint(clipToPlay, _rb.position);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[ChargeAttack] Failed to play JirDash sound: {ex.Message}");
        }

        // задержка
        if (stats.AttackDelay > 0)
            await UniTask.Delay((int)(stats.AttackDelay * 1000), cancellationToken: token);

        if (_cts.IsCancellationRequested || _rb == null) return;

        // направление к цели
        var dir = ((Vector2)target.transform.position - _rb.position).normalized;

        // толчок
        _rb.linearVelocity = dir * stats.ChargeSpeed;

        await UniTask.Delay((int)(stats.ChargeTime * 1000), cancellationToken: token);

        if (_cts.IsCancellationRequested || _rb == null) return;

        _rb.linearVelocity = Vector2.zero;

        // пост-анимация
        await UniTask.Delay(1000, cancellationToken: token);
    }

    public void Dispose()
    {
        if (_cts == null) return;

        _cts.Cancel();
        _cts.Dispose();
        _cts = null;

        if (_rb != null)
            _rb.linearVelocity = Vector2.zero;
    }
}