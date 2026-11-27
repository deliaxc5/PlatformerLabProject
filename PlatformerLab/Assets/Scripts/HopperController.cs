using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class HopperController : MonoBehaviour
{
    [Header("Hopping")]
    [SerializeField] private float hopInterval = 1.5f;
    [SerializeField] private Vector2 hopVelocity = new Vector2(3f, 8f);
    [SerializeField] private bool spriteFacesLeft = true;

    [Header("Sensors")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 200;
    [SerializeField] private AudioClip stompClip;

    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;
    private int direction = -1;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        timer = hopInterval;
        Face();
    }

    void FixedUpdate()
    {
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        animator.SetBool(GroundedHash, grounded);

        if (!grounded || rb.linearVelocity.y > 0.1f) return;   

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        timer -= Time.fixedDeltaTime;
        if (timer > 0f) return;

        bool wallAhead = Physics2D.Raycast(rb.position, Vector2.right * direction, 1f, groundLayer);
        bool groundAhead = Physics2D.Raycast(rb.position + Vector2.right * direction * 1.5f,
                                             Vector2.down, 2f, groundLayer);
        if (wallAhead || !groundAhead)
        {
            direction *= -1;
            Face();
        }

        rb.linearVelocity = new Vector2(hopVelocity.x * direction, hopVelocity.y);
        timer = hopInterval;
    }

    private void Face()
    {
        bool movingRight = direction > 0;
        sr.flipX = spriteFacesLeft ? movingRight : !movingRight;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        if (collision.transform.position.y > transform.position.y + 0.5f)
        {
            Rigidbody2D player = collision.rigidbody;
            player.linearVelocity = new Vector2(player.linearVelocity.x, stompBounce);
            GameManager.Instance.AddScore(stompPoints);
            AudioManager.Instance.PlaySfx(stompClip);
            Destroy(gameObject);
        }
        else
        {
            GameManager.Instance.PlayerDied();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
