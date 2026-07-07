using UnityEngine;

public class wall : MonoBehaviour
{
    public Transform camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = new Vector3(camera.position.x - 8.5f, this.transform.position.y, this.transform.position.z);
    }
}

