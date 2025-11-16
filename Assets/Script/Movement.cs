using UnityEngine;

public class Movement : MonoBehaviour
{
    float speedX, speedY;
    public float moveSpeed = 1f;
    Rigidbody2D rb;
    [SerializeField] private Animator animator;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movePlayer();
        flipSprite();
    }

    void movePlayer()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        speedX = inputX * moveSpeed;
        speedY = inputY * moveSpeed;
        rb.linearVelocity = new Vector2(speedX, speedY);

        if(inputX != 0 || inputY != 0)
        {
            animator.SetBool("IsRunning", true);
        }
        else
        {
            animator.SetBool("IsRunning", false);
        }
    }
    void flipSprite()
    {
        if (rb.linearVelocity.x >= 0.01f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
        else if (rb.linearVelocity.x <= 0.01f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
    }
}
