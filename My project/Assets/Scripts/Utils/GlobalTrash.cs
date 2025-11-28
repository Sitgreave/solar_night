using System;
using UnityEngine;

public class GlobalTrash : MonoBehaviour
{
    public static GlobalTrash Instance { get; private set; }
    public Transform Transform;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
        Transform = transform;
    }
}