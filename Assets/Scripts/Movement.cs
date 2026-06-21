using UnityEngine;
using UnityEngine.SceneManagement;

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
    public GameObject pCanvas;

    bool isGrounded = false;
    bool isBigJump = false;
    bool isCheckPoint = false;
    bool isDoor = false;

    Vector3 checkPoint = Vector3.zero;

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
            animator.SetBool("isJumping", isJumping);
            // animator.SetBool("Jump", jump);
            Move();

            if (isCheckPoint)
            {
                checkPoint = rb.transform.position;
                Debug.Log($"Сохранен чекпоинт");
            }

            if (isDoor)
            {
                // Переход на следующий уровень
                Debug.Log($"Тут надо перейти на следующий уровень");
                Invoke(nameof(LoadMenu), 1.5f);
            }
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
                pCanvas.transform.localScale = new Vector3(1f, 1f, 1f);
                rb.transform.position += Vector3.right * speed * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.A))
            {
                rb.transform.localScale = new Vector3(-1f, 1f, 1f);
                pCanvas.transform.localScale = new Vector3(1f, 1f, 1f);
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

        if (isGrounded)
        {
            if (Input.GetKeyUp(KeyCode.Space))
            {
                jump = true;
                float force = isBigJump ? 15f : 8f;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, force);
            }
            else
            {
                jump = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("JumpPlate"))
        {
            isBigJump = true;
            isGrounded = true;
        }

        if (collision.gameObject.CompareTag("CheckPoint"))
        {
            isCheckPoint = true;
        }

        if (collision.gameObject.CompareTag("Door"))
        {
            isDoor = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !collision.gameObject.CompareTag("JumpPlate"))
        {
            isGrounded = false;
        }

        if (collision.gameObject.CompareTag("JumpPlate"))
        {
            isBigJump = false;
            isGrounded = false;
        }

        if (collision.gameObject.CompareTag("CheckPoint"))
        {
            isCheckPoint = false;
        }

        if (collision.gameObject.CompareTag("Door"))
        {
            isDoor = false;
        }
    }

    void LoadMenu()
    {
        SceneManager.LoadScene(0);
    }
}
