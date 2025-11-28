using System.Collections.Generic;
using UnityEngine;

public class CustomObjectPool<T> where T : MonoBehaviour
{
    private readonly Transform _parent;
    private readonly T _prefab;
    private readonly List<T> _active = new();
    private readonly List<T> _inactive = new();
    public IReadOnlyList<T> Active => _active;

    public CustomObjectPool(T prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }

    public void EnsureCount(int count)
    {
        // Прячем лишнее
        while (_active.Count > count)
        {
            var item = _active[^1];
            _active.RemoveAt(_active.Count - 1);
            item.gameObject.SetActive(false);
            _inactive.Add(item);
        }

        // Добавляем недостающие
        while (_active.Count < count)
        {
            T item;

            if (_inactive.Count > 0)
            {
                item = _inactive[^1];
                _inactive.RemoveAt(_inactive.Count - 1);
                item.gameObject.SetActive(true);
            }
            else
            {
                item = Object.Instantiate(_prefab, _parent);
            }

            _active.Add(item);
        }
    }

    public void DeactivateAll()
    {
        foreach (var item in _active)
        {
            item.gameObject.SetActive(false);
            _inactive.Add(item);
        }

        _active.Clear();
    }
}