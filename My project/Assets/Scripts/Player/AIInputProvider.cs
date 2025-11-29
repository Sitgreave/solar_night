using UnityEngine;

public class AIInputProvider : MonoBehaviour, IInputProvider
{
    public Vector2 TargetPoint;

    public Vector2 GetMoveDirection()
    {
        if (TargetPoint == Vector2.negativeInfinity)
        {
            return TargetPoint;
        }

        var dir = TargetPoint - (Vector2)transform.position;
        return dir.normalized;
    }
}