using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.3f;
    [SerializeField] private float dashCooldown = 0.5f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDragRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    
    [Header("Wall Mechanics")]
    [SerializeField] private float wallSlideSpeed = 2f;
    [SerializeField] private float wallJumpForce = 10f;
    
    private Rigidbody2D rb;
    private bool isGrounded;
    private bool isWallSliding;
    private float dashTimer;
    private Vector2 moveInput;
    private int wallDirection = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleInput();
        UpdateGroundCheck();
        HandleWallSlide();
        UpdateDash();
    }

    void FixedUpdate()
    {
        ApplyMovement();
    }

    void HandleInput()
    {
        moveInput.x = Input.GetAxis("Horizontal");
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
                Jump();
            else if (isWallSliding)
                WallJump();
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && dashTimer <= 0)
            StartDash();
    }

    void UpdateGroundCheck()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(groundCheck.position, groundDragRadius, groundLayer);
        isGrounded = colliders.Length > 0;
    }

    void ApplyMovement()
    {
        if (!isWallSliding)
        {
            rb.velocity = new Vector2(moveInput.x * moveSpeed, rb.velocity.y);
            if (moveInput.x != 0)
                transform.localScale = new Vector3(Mathf.Sign(moveInput.x), 1, 1);
        }
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void HandleWallSlide()
    {
        bool touchingWall = Physics2D.Raycast(transform.position, Vector2.right * wallDirection, 0.5f, groundLayer);
        
        if (touchingWall && !isGrounded && moveInput.x != 0)
        {
            isWallSliding = true;
            rb.velocity = new Vector2(rb.velocity.x, -wallSlideSpeed);
        }
        else
        {
            isWallSliding = false;
        }
    }

    void WallJump()
    {
        rb.velocity = new Vector2(0, 0);
        rb.AddForce(new Vector2(-wallDirection * wallJumpForce, wallJumpForce), ForceMode2D.Impulse);
    }

    void StartDash()
    {
        dashTimer = dashCooldown;
        rb.velocity = new Vector2(moveInput.x * dashSpeed, rb.velocity.y);
    }

    void UpdateDash()
    {
        dashTimer -= Time.deltaTime;
    }
}