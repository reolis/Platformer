using UnityEngine;

public class Movement : MonoBehaviour
{
    public GameObject player;
    Rigidbody2D rb;
    float speed = 5f;
    public Animator animator;
    public static bool isRun = false;
    public static bool isJumping = false;
    public static bool jump = false;
    public GameObject pCamera;

    bool isGrounded = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pCamera.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
        rb = player.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rb != null)
        {
            animator.SetBool("isRun", isRun);
            Move();
        }
    }

    void Move()
    {
        if (Input.GetKey(KeyCode.D) ||  Input.GetKey(KeyCode.A))
        {
            isRun = true;
            if (Input.GetKey(KeyCode.D))
            {
                rb.transform.localScale = new Vector3(1f, 1f, 1f);
                rb.transform.position += Vector3.right * speed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.A))
            {
                rb.transform.localScale = new Vector3(-1f, 1f, 1f);
                rb.transform.position += Vector3.left * speed * Time.deltaTime;
            }
        }
        else
        {
            isRun = false;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            isJumping = true;
        }
        else
        {
            isJumping = false;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            jump = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10f);
        }
        else
        {
            jump = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
