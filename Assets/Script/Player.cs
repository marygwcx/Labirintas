using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 120f;
    public float jumpForce = 7f;

    public float groundCheckDistance = 1.1f;
    public float wallCheckDistance = 0.7f;

    public Animator animator;

    private Rigidbody rb;

    private Vector3 startPos;
    private Quaternion startRotation;

    private float turn;
    private float forward;

    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        startPos = transform.position;
        startRotation = transform.rotation;

        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        turn = Input.GetAxisRaw("Horizontal");
        forward = Input.GetAxisRaw("Vertical");

        // Walking animation
        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(forward), 0.1f, Time.deltaTime);
        }

        // Ground detection
        isGrounded = Physics.Raycast(
            transform.position + Vector3.up * 0.1f,
            Vector3.down,
            groundCheckDistance
        );

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Rotate player
        Quaternion rotation = rb.rotation * Quaternion.Euler(
            0,
            turn * turnSpeed * Time.fixedDeltaTime,
            0
        );

        rb.MoveRotation(rotation);

        // Calculate movement direction
        Vector3 movement = rotation * Vector3.forward * forward;

        // Check for obstacles in front
        if (forward > 0)
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 0.5f;

            if (Physics.Raycast(
                rayOrigin,
                movement.normalized,
                out RaycastHit hit,
                wallCheckDistance))
            {
                movement = Vector3.zero;
            }
        }

        // Apply movement
        Vector3 velocity = movement * speed;

        // Preserve gravity and jumping
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;

        // Prevent unwanted spinning
        rb.angularVelocity = Vector3.zero;
    }

    // Respawn when touching an object tagged Respawn
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Respawn"))
        {
            RespawnPlayer();
        }
    }

    private void RespawnPlayer()
    {
        Debug.Log("Game over! Respawning player.");

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = startPos;
        rb.rotation = startRotation;
    }
}

