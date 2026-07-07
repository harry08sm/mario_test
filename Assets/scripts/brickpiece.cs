using UnityEngine;

public class brickpiece : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void Init(Vector2 force)
    {
        rb.linearVelocity = force;
        Destroy(gameObject, 1f);
    }

} 