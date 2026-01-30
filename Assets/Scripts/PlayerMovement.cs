using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed = 10f;
    public float jumpVelocity = 5f;
    public bool isGameOver = false;

    public LayerMask ground;
    public Transform[] gc;
    public Transform[] oc;

    bool isGrounded = true;
    bool jumpReq = false;
    bool isCollided = false;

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
        ColCheck();

        if (isGameOver)
        {
            GameOver();
        }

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
            isGrounded = Physics2D.CircleCast(t.position, 0.01f, Vector2.down, 0.1f, ground);
            if (isGrounded)
            {
                break;
            }
        }
    }

    void GameOver()
    {
        Speed = 0;
        jumpVelocity = 0;
    }

    IEnumerator ColCheckRoutine()
    {
        WaitForSeconds wait = new(0.1f);
        Vector2 pos = transform.position;

        yield return wait;

        if (Vector2.Distance(pos, transform.position) < 0.1f && !isGrounded && !isCollided)
        {
            isGameOver = true;
        }
    }

    void ColCheck()
    {
        StartCoroutine(ColCheckRoutine());
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if(col.transform.gameObject.layer == 6)
        {
            isCollided = true;
            isGameOver = true;
        }
    }

    /*private void OnDrawGizmosSelected()
    {
        foreach(Transform t in gc)
        {
            Gizmos.DrawSphere(t.position, 0.1f);
        }
    }*/
}
