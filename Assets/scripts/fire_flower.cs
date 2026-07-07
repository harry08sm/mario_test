using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class fire_flower : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D mycol;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mycol.enabled = false;
        rb.gravityScale = 0f;
        StartCoroutine(st());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            mario_script mario = collision.gameObject.GetComponent<mario_script>();

            if (mario != null)
            {
                mario.setfire();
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
    }
}
