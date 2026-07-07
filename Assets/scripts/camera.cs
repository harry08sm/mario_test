using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class camera : MonoBehaviour
{
    public Transform player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void LateUpdate()
    {
        if (this.transform.position.x < player.position.x && this.transform.position.y < 10f)
        {
            this.transform.position = new Vector3(player.position.x, this.transform.position.y, this.transform.position.z);
        }
        if(this.transform.position.y > 10f &&  player.transform.position.y < 8f)
        {
            this.transform.position = new Vector3(player.transform.position.x, this.transform.position.y - 16f, this.transform.position.z);
        }
        if(this.transform.position.y < 10f && player.transform.position.y > 8f)
        {
            this.transform.position = new Vector3(0, this.transform.position.y + 16f, this.transform.position.z);
        }
    }
}
