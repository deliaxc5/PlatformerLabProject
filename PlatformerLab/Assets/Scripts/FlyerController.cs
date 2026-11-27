using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FlyerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float range = 3f;       
    [SerializeField] private float speed = 2f;
    [SerializeField] private float bobHeight = 0.5f;
    [SerializeField] private float bobSpeed = 3f;
    [SerializeField] private bool spriteFacesLeft = true;

    [Header("Stomp")]
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private int stompPoints = 150;
    [SerializeField] private AudioClip stompClip;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 start;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        start = rb.position;
    }

    void FixedUpdate()
    {
        float x = Mathf.PingPong(Time.time * speed, range * 2f) - range;
        float y = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        Vector2 next = start + new Vector2(x, y);

        bool movingRight = next.x > rb.position.x;
        sr.flipX = spriteFacesLeft ? movingRight : !movingRight;

        rb.MovePosition(next);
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
}