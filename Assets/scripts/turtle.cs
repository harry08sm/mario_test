using System.Collections;
using System.Data;
using System.Resources;
using UnityEditor.Tilemaps;
using UnityEngine;

public class turtle : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] private BoxCollider2D boxCol;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D myCollider;
    [SerializeField] private Animator anim;
    [SerializeField] float myspeed;
    private int state;
    private bool isDead;
    private bool turnedThisCollision;
    private bool activated;
    [SerializeField] private Vector2 smallSize;
    [SerializeField] private Vector2 smallOffset;
    private Vector2 bigSize;
    private Vector2 bigOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        bigSize = boxCol.size;
        bigOffset = boxCol.offset;
    }
    void Start()
    {
        state = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!activated && spriteRenderer.isVisible)
        {
            activated = true;
        }

        if (!activated)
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
            if (mario.returnstar())
            {
                die();
                score_manager.Instance.AddScore(100);
                return;
            }
            if (state != 1)
            {
                foreach (ContactPoint2D contact in collision.contacts)
                {
                    if (contact.normal.y < -0.2f)
                    {
                        statechange(collision.gameObject.transform.position.x < this.gameObject.transform.position.x);

                        if (mario != null)
                        {
                            mario.kill();
                        }
                        return;
                    }
                }
                mario.damage();
            }
            else
            {
                statechange(collision.gameObject.transform.position.x < this.gameObject.transform.position.x);
            }
            
        }
        if(state == 2)
        {
            if (collision.gameObject.CompareTag("enemy"))
            {
                    goomba_script g = collision.gameObject.GetComponent<goomba_script>();
                    g.die();
                    score_manager.Instance.AddScore(100);
            }
        }
        if (collision.gameObject.CompareTag("fire_ball"))
        {
            die();
            score_manager.Instance.AddScore(100);
        }
    }
    private void TurnAround()
    {
        myspeed *= -1;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    private void statechange(bool ifmarioleft)
    {
        soundmanager.Instance.PlayKick();
        score_manager.Instance.AddScore(100);
        if (state == 0)
        {
            state++;
            anim.SetBool("ifstate", true);
            myspeed = 0;
            boxCol.size = smallSize;
            boxCol.offset = smallOffset;
            StartCoroutine(revive());
        }
        else if (state == 1)
        {
            StopAllCoroutines();
            state++;
            if(ifmarioleft)
            {
                myspeed = 10f;
            }
            else
            {
                myspeed = -10f;
            }
        }
        else if(state == 2)
        {
            state = 1;
            myspeed = 0f;
        }
    }


    private void die()
    {
        soundmanager.Instance.PlayKick();
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 2f;
        rb.AddForceY(5f);
        myCollider.enabled = false;
        transform.position = new Vector3(transform.position.x, transform.position.y, -1f);
        Destroy(gameObject, 1f);
    }

    IEnumerator revive()
    {
        yield return new WaitForSeconds(5f);
        state = 1;
        anim.SetBool("ifstate", false);
        myspeed = -3f;
        spriteRenderer.flipX = false;
        boxCol.size = bigSize;
        boxCol.offset = bigOffset;
    }
}
