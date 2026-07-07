using UnityEngine;

public class star : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] float myspeed;
    [SerializeField] float bounceForce = 8f;
    [SerializeField] Rigidbody2D rb;
    private bool turnedThisCollision;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(this.transform.position.x, this.transform.position.y + 1f, this.transform.position.z);
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(myspeed, rb.linearVelocity.y);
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            mario_script m = collision.gameObject.GetComponent<mario_script>();
            m.setstar();
            Destroy(gameObject);
            return;
        }

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                rb.linearVelocity = new Vector2(myspeed, bounceForce);
            }
        }
    }

    private void TurnAround()
    {
        myspeed *= -1;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }
}
