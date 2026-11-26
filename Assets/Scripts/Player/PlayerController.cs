using UnityEngine;

/// <summary>
/// Moves the ball with physics using the classic Horizontal/Vertical axes
/// (WASD / arrow keys). Velocity is applied in FixedUpdate and the vertical
/// component is preserved so gravity still works. X/Z rotation is frozen
/// so the ball does not roll.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 8f;

    private Rigidbody rb;
    private Vector3 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        moveInput = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0f,
            Input.GetAxisRaw("Vertical"));
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(
            moveInput.x * speed,
            rb.linearVelocity.y,
            moveInput.z * speed);
    }
}
