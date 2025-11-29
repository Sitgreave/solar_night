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

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer != _targetLayerMask.value) return;

        var damageTaker = other.GetComponent<TakeDamageBehaviour>();

        if (damageTaker == null) return;

        var direction = other.transform.position - transform.position;
        damageTaker.GetDamage(_dmg, direction);
    }
}