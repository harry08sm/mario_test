using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class item_box : MonoBehaviour
{
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [SerializeField] private GameObject summon;
    [SerializeField] private Sprite img;
    [SerializeField] private int cnt;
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
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    if (cnt > 0)
                    {
                        ishit = true;
                        if (summon.CompareTag("coin"))
                        {
                            StartCoroutine(BounceSequence());
                            soundmanager.Instance.PlayCoin();
                            mario_script m = collision.gameObject.GetComponent<mario_script>();
                            m.getcoin();
                            sum();
                        }
                        else
                        {
                            StartCoroutine(Bounceandsum());
                            soundmanager.Instance.PlayPowerupAppears();
                        }
                    }
                    break;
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

    IEnumerator Bounceandsum()
    {
        soundmanager.Instance.PlayPowerupAppears();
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
        sum();
    }

    private void sum()
    {
        GameObject item = Instantiate(
            summon,
            new Vector3(transform.position.x, transform.position.y, transform.position.z),
            Quaternion.identity);

        cnt--;

        if (cnt == 0)
        {
            SpriteRenderer.sprite = img;
        }
    }
}
    