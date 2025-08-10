
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class villain : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float Speed = 5f;
    private bool grounded;
    public float JumpForce = 15f;
    private BoxCollider2D boxCollider;
    private Rigidbody2D rb;
    public GameObject gameOverUI;
    public AudioClip gameOverSound;
    private AudioSource audioSource;
    Vector2 Move;



    void Start()
    {
        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(Move.x, Move.y, 0) * Time.deltaTime * Speed;
        if (Move.x > 0)
        {
            transform.localScale = new Vector3(4f, 4f, 1);
        }
        else if (Move.x < 0)
        {
            transform.localScale = new Vector3(-4f, 4f, 1);
        }
        grounded = isgrounded();
    }

    private bool isgrounded()
    {
        RaycastHit2D Hit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f);
        return Hit.collider != null;
    }




    public void OnMove(InputValue value)
    {
        Move = value.Get<Vector2>();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            grounded = true;
        }
        if (collision.gameObject.CompareTag("player"))
        {
            Debug.Log("Villain collided with enemy!");
            if (gameOverUI != null)
                gameOverUI.SetActive(true);
            if (gameOverSound != null && audioSource != null)
                audioSource.PlayOneShot(gameOverSound);

            Time.timeScale = 0;
        }
    }
    public void OnJump(InputValue value)
    {
        if (grounded)
        {
            Jump();
        }
    }
    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpForce);
        grounded = false;
    }
    public void PlayAgain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
