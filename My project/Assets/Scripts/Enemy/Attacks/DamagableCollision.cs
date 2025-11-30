using System;
using DefaultNamespace.Enemy;
using UnityEngine;

public class DamagableCollision : MonoBehaviour
{
    private int _dmg;
    [SerializeField] private LayerMask _targetLayerMask;

    public void Initialize(EnemyStatsData statsData)
    {
        _dmg = statsData.ContactDamage;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if ((_targetLayerMask.value & (1 << other.gameObject.layer)) == 0)
            return;

        if (!other.TryGetComponent(out TakeDamageBehaviour damageTaker))
            return;

        var direction = other.transform.position - transform.position;
        damageTaker.GetDamage(_dmg, direction);
    }
}