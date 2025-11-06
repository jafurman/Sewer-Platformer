using System.Runtime.CompilerServices;
using UnityEngine;

public class Simple2DMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 14f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;

    [Header("Ability Toggles")]
    public bool enableDash = true;
    public bool enableDoubleJump = true;

    [Header("Dash Settings")]
    public float dashSpeed = 4f;
    public float dashDuration = 0.1f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool canDoubleJump;
    private bool isDashing;
    private float dashTime;

    public CapsuleCollider2D slider;

    private bool isWallGrabbing = false;
    public float wallJumpForce = 12f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    void Update()
    {
        // Ground check
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset double jump when grounded
        if (isGrounded) canDoubleJump = true;

        // Horizontal movement
        float moveInput = 0f;
        if (Input.GetKey(KeyCode.A)) moveInput = -1f;
        if (Input.GetKey(KeyCode.D)) moveInput = 1f;

        if (!isDashing)
        {
            rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            }
            else if (enableDoubleJump && canDoubleJump)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                canDoubleJump = false;
            }
        }

        // Dash
        if (enableDash && Input.GetKeyDown(KeyCode.LeftShift) && !isDashing)
        {
            StartDash(moveInput);
        }

        if (isDashing)
        {
            dashTime -= Time.deltaTime;
            if (dashTime <= 0f)
            {
                isDashing = false;
            }
        }
    }

    void StartDash(float direction)
    {
        if (direction == 0f) direction = transform.localScale.x > 0 ? 1f : -1f;
        rb.velocity = new Vector2(direction * dashSpeed, 0f);
        isDashing = true;
        dashTime = dashDuration;
    }

    void OnTriggerStay2D(Collider2D other)
{
    if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
    {
        isWallGrabbing = true;
        rb.velocity = new Vector2(rb.velocity.x * 0.5f, Mathf.Min(rb.velocity.y, 0f)); // slow descent
        rb.gravityScale = 0.5f; // optional: reduce gravity
    }
}

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground") && isWallGrabbing)
        {
            isWallGrabbing = false;
            rb.gravityScale = 1f;

            // Apply wall jump
            rb.velocity = new Vector2(rb.velocity.x, wallJumpForce);
            Debug.Log("Wall jump triggered!");
        }
    }
}