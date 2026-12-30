using UnityEngine;
public class PlayerController2D : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float jumpForce = 12f;

    public AudioClip jumpSound;
    private AudioSource audioSource;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private float moveInput;
    private bool isGrounded = false;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isDead) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0)
            sr.flipX = false;
        else if (moveInput < 0)
            sr.flipX = true;

        if (anim !=null)
            anim.SetBool("isRunning", moveInput != 0);

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        if (transform.position.y < -8f)
        {
            Die();
        }
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Die();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            Die();
        }
        else if (other.CompareTag("Goal"))
        {
            if (GameManager2D.instance != null)
                GameManager2D.instance.CompleteLevel();
        }
    }
     void Die()
    {
        if (isDead) return;
        isDead = true;
        if (anim != null)
            anim.SetBool("isRunning", false);
        if (GameManager2D.instance != null)
            GameManager2D.instance.LevelFailed();
    } 

}