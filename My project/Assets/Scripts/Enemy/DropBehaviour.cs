using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropBehaviour : MonoBehaviour
{
    [SerializeField] private Vector2 _valueRange = new Vector2(1, 5); // например (1..5) — сколько монет спавнить
    [SerializeField] private Drop _dropPrefab;
    [SerializeField] private float _chance = 40f; // шанс дропа
    [SerializeField] private float _spawnRadius = 0.5f;
    [SerializeField] private TakeDamageBehaviour _takeDamageBehaviour;

    private void Start()
    {
        _takeDamageBehaviour.OnDeath += CreateDrop;
    }

    private void CreateDrop()
    {
        if (Random.Range(0f, 100f) > _chance) return;

        var count = (int)Random.Range(_valueRange.x, _valueRange.y + 1);

        for (int i = 0; i < count; i++)
        {
            SpawnOne();
        }
    }

    private void SpawnOne()
    {
        var pos = transform.position;

        // лёгкий разброс по кругу
        var offset = Random.insideUnitCircle * _spawnRadius;

        var drop = Instantiate(_dropPrefab, pos, Quaternion.identity);

        // анимация "выпрыгивания"
        var targetPos = new Vector3(pos.x + offset.x, pos.y + offset.y, pos.z);
        drop.transform.localScale = Vector3.zero;

        drop.transform.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
        drop.transform.DOMove(targetPos, 0.25f).SetEase(Ease.OutQuad);
    }
}