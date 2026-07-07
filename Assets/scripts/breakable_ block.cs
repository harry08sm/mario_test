using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class breakable_block : MonoBehaviour
{
    [SerializeField] private GameObject piecePrefab1;
    [SerializeField] private GameObject piecePrefab2;
    [SerializeField] private GameObject piecePrefab3;
    [SerializeField] private GameObject piecePrefab4;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    private bool ishit;
    private Vector3 originalPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (ishit)
        {
            return;
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            mario_script m = collision.gameObject.GetComponent<mario_script>();

                foreach (ContactPoint2D contact in collision.contacts)
                {
                    if (m.returnstate() >= 1)
                    {
                        if (contact.normal.y > 0.5f)
                        {
                            GameObject obj1 = Instantiate(piecePrefab1, transform.position + new Vector3(-0.1f, 0.1f), Quaternion.identity);
                            GameObject obj2 = Instantiate(piecePrefab2, transform.position + new Vector3(0.1f, 0.1f), Quaternion.identity);
                            GameObject obj3 = Instantiate(piecePrefab3, transform.position + new Vector3(-0.1f, -0.1f), Quaternion.identity);
                            GameObject obj4 = Instantiate(piecePrefab4, transform.position + new Vector3(0.1f, -0.1f), Quaternion.identity);
                            obj1.GetComponent<brickpiece>().Init(new Vector2(-4f, 12f));
                            obj2.GetComponent<brickpiece>().Init(new Vector2(4f, 12f));
                            obj3.GetComponent<brickpiece>().Init(new Vector2(-3f, 8f));
                            obj4.GetComponent<brickpiece>().Init(new Vector2(3f, 8f));
                            soundmanager.Instance.PlayBreakBlock();
                            score_manager.Instance.AddScore(50);
                            Destroy(gameObject);
                        }
                    }
                    else
                    {
                        if (contact.normal.y > 0.5f)
                        {
                            StartCoroutine(BounceSequence());
                            ishit = true;
                            break;
                        }
                    }
                }
            
        }
    }
    IEnumerator BounceSequence()
    {
        // 팅기는 속도와 높이 조절 (바꾸고 싶으면 이 수치들을 만지면 됩니다)
        float bounceSpeed = 3f;
        float maxBounceHeight = 0.5f;

        // 3. 위로 뿅 튀어오르기
        while (transform.position.y < originalPosition.y + maxBounceHeight)
        {
            transform.Translate(Vector3.up * Time.deltaTime * bounceSpeed);
            yield return null;
        }

        // 4. 다시 아래로 내려오기
        while (transform.position.y > originalPosition.y)
        {
            transform.Translate(Vector3.down * Time.deltaTime * bounceSpeed);
            yield return null;
        }

        // 5. [중요] 오차 때문에 소수점이 틀어질 수 있으니 원래 좌표로 칼같이 고정!
        transform.position = originalPosition;
        ishit = false;
        // 6. 여기서 동전이나 버섯을 뿜어내면 끝!
    }
}
