using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public static Transform Player { get; private set; }
    private Rigidbody2D _rb;
    private Vector2 _input;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        Player = transform;
    }

    private void Update()
    {
        var x = Input.GetAxisRaw("Horizontal");
        var y = Input.GetAxisRaw("Vertical");
        _input = new Vector2(x, y).normalized;
    }

    private void FixedUpdate()
    {
        var targetPos = _rb.position + _input * (PlayerStats.MoveSpeed * Time.fixedDeltaTime);
        _rb.MovePosition(targetPos);
    }
}