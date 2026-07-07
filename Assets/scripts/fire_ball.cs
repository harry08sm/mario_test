using System;
using Unity.VisualScripting;
using UnityEngine;

public class fire_ball : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] float moveSpeed;
    [SerializeField] float bounceForce;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator anim;
    [SerializeField] private float direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Debug.Log(rb.linearVelocity);
        rb.linearVelocity = new Vector2(direction * moveSpeed,
                                rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            Explosion();
        }
        else
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // 아래에서 받쳐준 경우(바닥)
                if (contact.normal.y > 0.7f)
                {
                    rb.linearVelocity =
                        new Vector2(rb.linearVelocity.x, bounceForce);

                    break;
                }
                if (Mathf.Abs(contact.normal.x) > 0.5f)
                {
                    Explosion();
                }
            }
        }

    }

    public void setdirection()
    {
        Debug.Log("asdf");
        direction = -1;
        spriteRenderer.flipX = true;
    }

    private void Explosion()
    {  
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("boom");
        Destroy(this.gameObject, 0.25f);    
      
    }
}
