using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set;}
    
    private Rigidbody2D rb;
    [SerializeField] private float speed = 5f;

    public bool gameStarted = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            if (!gameStarted)
            {
                gameStarted = true;
                rb.simulated = true;
            }
            rb.linearVelocity = Vector2.up * speed;
        }
    }

    void Update()
    {
        if (rb.linearVelocity.y < -speed)
        {
            rb.linearVelocity = Vector2.down * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameOver.Instance.MetodoGameOver("GAME OVER");
            Destroy(gameObject);
            Debug.Log("aq");
        }
    }
}
