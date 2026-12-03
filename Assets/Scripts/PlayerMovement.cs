
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed => stats.moveSpeed;
    public float jumpForce => stats.jumpForce;
    [SerializeField] PlayerStats stats;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool isGrounded;
    private bool previousMobileJump;

    // Shorter than this is a seam between two ground tiles, not a landing.
    private const float MinAirTime = 0.2f;
    private Collider2D body;
    private float airTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        // Landing dust
        if (!isGrounded)
            airTime += Time.deltaTime;
        else
        {
            if (airTime > MinAirTime)
                Juice.Dust(Feet());

            airTime = 0f;
        }

        // Keyboard and mobile movement
        float move = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(MysticGame.MobileMove) > 0.1f)
        {
            move = MysticGame.MobileMove;
        }

        rb.linearVelocity = new Vector2(
            move * moveSpeed,
            rb.linearVelocity.y
        );

        // Running animation
        if (animator != null)
        {
            animator.SetBool("IsRunning", move != 0);
        }

        // Character direction
        if (spriteRenderer != null)
        {
            if (move > 0)
                spriteRenderer.flipX = false;
            else if (move < 0)
                spriteRenderer.flipX = true;
        }

        // Jump from keyboard or mobile button
        bool keyboardJump = Input.GetKeyDown(KeyCode.Space);
        bool mobileJumpPressed =
            MysticGame.MobileJump && !previousMobileJump;

        if ((keyboardJump || mobileJumpPressed) && isGrounded)
        {
            isGrounded = false;

            rb.AddForce(
                Vector2.up * jumpForce,
                ForceMode2D.Impulse
            );

            // Jump sound
            MysticAudio.Play(Sfx.Jump);
            Juice.Dust(Feet());
        }

        previousMobileJump = MysticGame.MobileJump;

        // Jump and falling animations
        if (animator != null)
        {
            animator.SetBool("IsJumping", !isGrounded);

            animator.SetBool(
                "IsFalling",
                !isGrounded && rb.linearVelocity.y < -0.1f
            );
        }
    }

    Vector3 Feet()
    {
        Bounds bounds = body.bounds;
        return new Vector3(bounds.center.x, bounds.min.y, 0f);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
