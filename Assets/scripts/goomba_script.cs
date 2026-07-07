using Unity.VisualScripting;
using UnityEngine;

public class goomba_script : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator anim;
    [SerializeField] private Collider2D myCollider;
    [SerializeField] float myspeed;
    private bool isDead;
    private bool turnedThisCollision;
    private bool activated;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!activated && spriteRenderer.isVisible)
        {
            activated = true;
        }

        if(!activated)
        {
            return;
        }
        if (!isDead)
        {
            rb.linearVelocity = new Vector2(myspeed, rb.linearVelocity.y);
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
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            mario_script mario = collision.gameObject.GetComponent<mario_script>();
            if(mario.returnstar())
            {
                die();
                score_manager.Instance.AddScore(100);
                return;
            }
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.2f)
                {
                    Squished();

                    if (mario != null)
                    {
                        mario.kill();
                    }
                    return; 
                }
            }
            mario.damage();
        }
        if (collision.gameObject.CompareTag("fire_ball"))
        {
            score_manager.Instance.AddScore(100);
            die();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        turnedThisCollision = false;
    }
    private void Squished()
    {
        isDead = true;
        soundmanager.Instance.PlayKick();
        // 1. 굼바 속도 멈추기
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
        myCollider.enabled = false;
        anim.SetBool("die", true);
        transform.position = new Vector3(transform.position.x, transform.position.y - 0.25f, transform.position.z);
        Destroy(gameObject, 0.5f);
    }

    public void die()
    {
        soundmanager.Instance.PlayKick();
        spriteRenderer.flipY = true;
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 2f;
        rb.AddForceY(10f);
        myCollider.enabled = false;
        transform.position = new Vector3(transform.position.x, transform.position.y, -1f);
        Destroy(gameObject, 1f);
    }

    private void TurnAround()
    {
        myspeed *= -1;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }
}
