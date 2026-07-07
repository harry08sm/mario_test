using System.Collections;
using UnityEngine;

public class coin : MonoBehaviour
{
    [SerializeField] private float myspeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(setdown());
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y + myspeed, transform.position.z);
    }

    IEnumerator setdown()
    {
        yield return new WaitForSeconds(0.3f);
        myspeed *= -1;
        Destroy(this.gameObject, 0.3f);
    }
}
