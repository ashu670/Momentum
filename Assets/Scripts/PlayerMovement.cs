using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed = 10f;
    public float jumpVelocity = 5f;

    public LayerMask ground;
    public Transform[] gc;

    bool isGrounded = true;
    bool jumpReq = false;

    Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            jumpReq = true;
        }
    }

    private void FixedUpdate()
    {
        GroundCheck();

        if (jumpReq)
        {
            rb.AddForce(Vector2.up * jumpVelocity, ForceMode2D.Impulse);
            jumpReq = false;
        }

        rb.linearVelocity = new Vector2(Speed, rb.linearVelocityY);
    }

    void GroundCheck()
    {
        foreach (Transform t in gc)
        {
            isGrounded = Physics2D.CircleCast(t.position, 0.1f, Vector2.down, 0.1f, ground);
            if (isGrounded)
            {
                break;
            }
        }
    }
}
