using UnityEngine;

public class AIInputProvider : MonoBehaviour, IInputProvider
{
    public Vector2 TargetPoint;

    public Vector2 GetMoveDirection()
    {
        var dir = TargetPoint - (Vector2)transform.position;
        return dir.normalized;
    }
}