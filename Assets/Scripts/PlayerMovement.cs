using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    private Rigidbody2D rb;
    private GravityProvider gravity;
    private GroundChecker groundChecker;

    private float moveInput;
    private bool jumpInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        gravity = GetComponent<GravityProvider>();
        groundChecker = GetComponent<GroundChecker>();
    }

    public void SetMove(float move)
    {
        moveInput = move;
    }

    public void SetJump(bool jump)
    {
        jumpInput = jump;
    }

    private void FixedUpdate()
    {
        Vector2 approxDir = (gravity.platformCenter.position - transform.position).normalized;

        bool hasGround = groundChecker.GetGround(out RaycastHit2D hit, approxDir);

        Vector2 gravityDir;
        Vector2 rightDir;

        if (hasGround)
        {
            gravityDir = -hit.normal; 
            rightDir = new Vector2(-gravityDir.y, gravityDir.x);
        }
        else
        {
            gravityDir = approxDir;
            rightDir = new Vector2(-gravityDir.y, gravityDir.x);
        }

        ApplyGravity(hasGround, gravityDir);
        Move(rightDir, gravityDir);
        Jump(hasGround, gravityDir, rightDir);
        Align(gravityDir);
    }

    private void ApplyGravity(bool grounded, Vector2 gravityDir)
    {
        if (!grounded)
            rb.AddForce(gravityDir * 20f);
    }

    private void Move(Vector2 rightDir, Vector2 gravityDir)
    {
        Vector2 velocity = rb.linearVelocity;

        velocity = rightDir * (moveInput * moveSpeed)
                   + gravityDir * Vector2.Dot(velocity, gravityDir);

        rb.linearVelocity = velocity;
    }

    private void Jump(bool grounded, Vector2 gravityDir, Vector2 rightDir)
    {
        if (jumpInput && grounded)
        {
            Vector2 jumpVector = (-gravityDir * jumpForce) 
                                 + (rightDir * (moveInput * jumpForce * 0.7f));

            rb.linearVelocity = Vector2.zero;
            rb.AddForce(jumpVector, ForceMode2D.Impulse);
        }

        jumpInput = false;
    }

    private void Align(Vector2 gravityDir)
    {
        float angle = Mathf.Atan2(gravityDir.y, gravityDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + 90f);
    }
}