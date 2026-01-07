using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class AssasinController2D : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 6f;

    [Header("Jump")]
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Attack")]
    public float attackLockTime = 0.35f; // 攻擊期間鎖定移動，避免走路動畫蓋掉攻擊

    // Animation state names (must match your Animator state names exactly)
    private const string ANIM_IDLE = "Assasin_Idle";
    private const string ANIM_WALK = "Assasin_Walk";
    private const string ANIM_JUMP = "Assasin_Jump";
    private const string ANIM_ATTACK = "Assasin_Attack";

    private Rigidbody2D rb;
    private Animator anim;

    private float moveX;
    private bool isGrounded;
    private bool isAttacking;
    private float attackTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (groundCheck == null)
            Debug.LogWarning("[AssasinController2D] groundCheck is not assigned. Please assign it in Inspector.");
    }

    private void Update()
    {
        // Ground check
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Attack timer
        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
                isAttacking = false;
        }

        // Input (A/D or Left/Right)
        moveX = Input.GetAxisRaw("Horizontal");

        // Flip by direction
        if (!Mathf.Approximately(moveX, 0f))
            Flip(moveX);

        // Jump (Space)
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isAttacking)
        {
            Jump();
        }

        // Attack (J)
        if (Input.GetKeyDown(KeyCode.J) && !isAttacking)
        {
            Attack();
        }

        // Decide animation (priority: Attack > Jump > Walk > Idle)
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (isAttacking)
        {
            // Optional: stop horizontal movement during attack
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        // reset vertical velocity to make jump consistent
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void Attack()
    {
        isAttacking = true;
        attackTimer = attackLockTime;

        // Force play attack immediately
        anim.Play(ANIM_ATTACK, 0, 0f);
    }

    private void UpdateAnimation()
    {
        if (isAttacking)
        {
            // already played Attack; keep it
            return;
        }

        if (!isGrounded)
        {
            anim.Play(ANIM_JUMP);
            return;
        }

        if (Mathf.Abs(moveX) > 0.01f)
        {
            anim.Play(ANIM_WALK);
            return;
        }

        anim.Play(ANIM_IDLE);
    }

    private void Flip(float dirX)
    {
        // If your sprite faces right by default, this works:
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (dirX > 0 ? 1f : -1f);
        transform.localScale = s;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
