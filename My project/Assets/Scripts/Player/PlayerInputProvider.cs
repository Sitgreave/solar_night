using UnityEngine;

public class PlayerInputProvider : MonoBehaviour, IInputProvider
{
    public Vector2 GetMoveDirection()
    {
        var x = Input.GetAxisRaw("Horizontal");
        var y = Input.GetAxisRaw("Vertical");
        return new Vector2(x, y).normalized;
    }
}