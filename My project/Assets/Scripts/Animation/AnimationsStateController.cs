using System;
using UnityEditor.Animations;
using UnityEngine;

public class AnimationsStateController : MonoBehaviour
{
    private static readonly int _speed = Animator.StringToHash(SpeedKey);
    private static readonly int _angle = Animator.StringToHash(AngleKey);
    private const string SpeedKey = "Speed";
    private const string AngleKey = "Angle";
    [SerializeField] private Animator _animatorController;
    [SerializeField] private MovementController _movementController;

    private void Actualize()
    {
        var angle = _movementController.Angle;
        _animatorController.SetFloat(_angle, angle);
        var speed = _movementController.SpeedPercent;
        _animatorController.SetFloat(_speed, speed);
    }

    private void Update()
    {
        Actualize();
    }
}