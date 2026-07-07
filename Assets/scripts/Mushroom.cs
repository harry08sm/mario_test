using System.Collections;
using UnityEngine;

public class Mushroom : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D mycol;
    [Header("Movement")]
    [SerializeField] private float mySpeed = 2f;
    private bool isDead;
    private bool turnedThisCollision;
    private bool start;

    private void Start()
    {
        mycol.enabled = false;
        rb.gravityScale = 0f;
        StartCoroutine(st());
    }
    private void FixedUpdate()
    {
        if (start == true)
        {
            rb.linearVelocity = new Vector2(mySpeed, rb.linearVelocity.y);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            return;

        bool sideHit = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                sideHit = true;
                break;
            }
        }

        if (sideHit)
        {
            if (!turnedThisCollision)
            {
                TurnAround();
                turnedThisCollision = true;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        turnedThisCollision = false;
    }

    private void TurnAround()
    {
        mySpeed *= -1;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
            if (collision.gameObject.CompareTag("Player"))
            {
                mario_script mario = collision.gameObject.GetComponent<mario_script>();

                if (mario != null)
                {
                    mario.setbig();
                }

                Destroy(gameObject);
            }
    }

    IEnumerator st()
    {
        float t = 0;
        while (t < 0.5f)
        {
            transform.position += Vector3.up * 2f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        mycol.enabled = true;
        rb.gravityScale = 1f;
        yield return new WaitForSeconds(0.5f);
        start = true;
    }
}