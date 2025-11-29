using System.Collections.Generic;
using UnityEngine;

public class CustomObjectPool<T> where T : Component
{
    private readonly Transform _parent;
    private readonly T _prefab;
    private readonly List<T> _active = new();
    private readonly List<T> _inactive = new();
    public IReadOnlyList<T> Active => _active;

    public CustomObjectPool(T prefab, Transform parent, int precreateCount = 0)
    {
        _prefab = prefab;
        _parent = parent;

        EnsureCount(precreateCount);
        DeactivateAll();
    }

    // ------------------------------
    //          PUBLIC API
    // ------------------------------

    private void EnsureCount(int count)
    {
        // Уменьшаем, если активных больше
        while (_active.Count > count)
        {
            var item = _active[^1];
            DeactivateItem(item);
        }

        // Увеличиваем до нужного количества
        while (_active.Count < count)
        {
            ActivateItem(GetOrCreate());
        }
    }

    public T Rent()
    {
        var item = GetOrCreate();
        ActivateItem(item);
        return item;
    }

    public void Return(T item)
    {
        if (_active.Contains(item))
            DeactivateItem(item);
    }

    public void DeactivateAll()
    {
        // деактивация всех через один общий метод
        for (int i = _active.Count - 1; i >= 0; i--)
        {
            DeactivateItem(_active[i]);
        }
    }

    // ------------------------------
    //        INTERNAL HELPERS
    // ------------------------------

    private T GetOrCreate()
    {
        if (_inactive.Count > 0)
        {
            var item = _inactive[^1];
            _inactive.RemoveAt(_inactive.Count - 1);
            return item;
        }

        return Object.Instantiate(_prefab, _parent);
    }

    private void ActivateItem(T item)
    {
        item.gameObject.SetActive(true);
        _active.Add(item);
    }

    private void DeactivateItem(T item)
    {
        item.gameObject.SetActive(false);
        _active.Remove(item);
        _inactive.Add(item);
    }
}