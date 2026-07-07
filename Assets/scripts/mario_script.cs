using NUnit.Framework.Constraints;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization.Metadata;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class mario_script : MonoBehaviour
{
    [Header("gameobject")]
    [SerializeField] private GameObject fireball;
    [SerializeField] private Transform flag_t;
    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private BoxCollider2D boxCol;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator anim;
    [SerializeField] private Collider2D myCollider;
    [Header("text")]
    [SerializeField] private TMP_Text coin_text;
    [SerializeField] private TMP_Text time_text;
    [Header("Animation")]
    [SerializeField] private RuntimeAnimatorController mario_s;
    [SerializeField] private AnimatorOverrideController mario_b;
    [SerializeField] private AnimatorOverrideController mario_f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool isGrounded;
    [SerializeField] private Vector2 smallGroundCheckPos;
    [SerializeField] private Vector2 bigGroundCheckPos;
    [Header("Movement")]
    [SerializeField] private float maxspeed;
    [SerializeField] private float accel;
    [SerializeField] private float decel;
    [SerializeField] private float skidAccel;

    [Header("Jump")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpCut = 0.5f;

    [Header("Collider Settings")]
    [SerializeField] private Vector2 bigSize;
    [SerializeField] private Vector2 bigOffset;
    [SerializeField] private Vector2 crawlSize;
    [SerializeField] private Vector2 crawlOffset;
    private Vector2 smallSize;
    private Vector2 smallOffset;

    [Header("State")]
    [SerializeField] private int life = 3;
    private float timer;
    private int coin;
    private int killstreak;
    private bool ifa;
    private bool ifd;
    private bool ifjump;
    private bool ifcrawl;
    private bool noinput;
    private bool isstar;
    private int state;
    private bool isdie;
    private int Invinciblecnt;
    private float firePointX;
    private Vector2 previous_vector;
    private bool onpipe;
    private bool clear;
    [SerializeField] private int[] way;
    private Transform pipeExit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        smallSize = boxCol.size;
        smallOffset = boxCol.offset;
    }
    void Start()
    {
        timer = 400f;
        coin = 0;
        coin_text.text = "COIN\n" + coin.ToString("D2");
        life = PlayerPrefs.GetInt("life", 3);
        firePointX = firePoint.localPosition.x;
        Invinciblecnt = 0;
        state = 0;
        soundmanager.Instance.PlayStageBGM();
    }

    // Update is called once per frame
    void Update()
    {
        if (isdie == false)
        {
            if (noinput == false)
            {
                Getinput();
            }
            if (transform.position.y < -6 && isdie == false)
            {
                StartCoroutine(die());
            }
            timer -= Time.deltaTime;

            if (timer < 0)
                timer = 0;

            time_text.text = "TIME\n" + Mathf.CeilToInt(timer).ToString();
            if (timer <= 0 && clear == false)
            {
                StartCoroutine(die());
            }
        }
    }

    private void FixedUpdate()
    {
        if (isdie == false && noinput == false)
        {
            GroundCheck();
            move();
            jump();
            Updatecollider();
            ifjump = false;
        }
    }

    private void Updatecollider()
    {
        if (state >= 1)
        {
            if (ifcrawl == true)
            {
                boxCol.size = crawlSize;
                boxCol.offset = crawlOffset;
                groundCheck.localPosition = smallGroundCheckPos;
            }
            else
            {
                boxCol.size = bigSize;
                boxCol.offset = bigOffset;
                groundCheck.localPosition = bigGroundCheckPos;
            }
        }
        else
        {
            boxCol.size = smallSize;
            boxCol.offset = smallOffset;
            groundCheck.localPosition = smallGroundCheckPos;
        }
    }

    private void GroundCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        if(isGrounded == true)
        {
            killstreak = 0;
        }
    }

    void Getinput()
    {
        ifa = Input.GetKey(KeyCode.A);
        ifd = Input.GetKey(KeyCode.D);
        if (Input.GetKeyDown("w") && ifjump == false)
        {
            ifjump = true;
        }
        if (Input.GetKeyUp(KeyCode.W) && rb.linearVelocityY > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * jumpCut);
        }
        ifcrawl = Input.GetKey(KeyCode.S) && state >= 1;
        if (Input.GetKeyDown(KeyCode.S) && state >= 1)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
        }
        anim.SetBool("iscrawl", ifcrawl);
        //파이어볼 발사
        if (state == 2)
        {
            if (!ifa && !ifd)
            {
                if (ifcrawl == false)
                {
                    if (Input.GetKeyDown(KeyCode.LeftShift))
                    {
                        soundmanager.Instance.PlayFireball();
                        GameObject fire = Instantiate(fireball, firePoint.position, Quaternion.identity);
                        fire_ball fb = fire.GetComponent<fire_ball>();
                        if (spriteRenderer.flipX)
                        {
                            fb.setdirection();
                        }
                        anim.SetTrigger("fire");
                    }

                }
            }
        }
        if (onpipe == true)
        {
            if (way[0] == 0 && Input.GetKeyDown(KeyCode.W))
            {
                StartCoroutine(inpipe());
            }
            if (way[0] == 1 && Input.GetKeyDown(KeyCode.S))
            {
                StartCoroutine(inpipe());
            }
            if (way[0] == 2 && Input.GetKeyDown(KeyCode.A))
            {
                StartCoroutine(inpipe());
            }
            if (way[0] == 3 && Input.GetKeyDown(KeyCode.D))
            {
                StartCoroutine(inpipe());
            }
        }
    }
    private void jump()
    {
        if (ifjump && isGrounded)
        {
            rb.linearVelocity = new Vector2(
           rb.linearVelocityX,
           jumpForce);
            ifjump = false;
            if(state == 0)
            {
                soundmanager.Instance.PlayJumpSmall();
            }
            else
            {
                soundmanager.Instance.PlayJumpSuper();
            }
        }
        if (noinput == false)
        {
            if (!isGrounded)
            {
                anim.SetBool("isjumping", true);
            }
            else
            {
                anim.SetBool("isjumping", false);
            }
        }
    }

    private void move()
    {
        float vx = rb.linearVelocityX;

        // --------------------------
        // 왼쪽 입력
        // --------------------------
        if (ifcrawl == false)
        {
            if (ifa && !ifd)
            {
                // 아직 오른쪽으로 가는 중이면 브레이크만
                if (vx > 0)
                {
                    vx -= skidAccel * Time.fixedDeltaTime;
                    anim.SetBool("isswifting", true);
                    if (vx <= 0)
                    {
                        vx = 0;
                        anim.SetBool("isswifting", false);
                    }
                }
                // 이미 왼쪽이면 가속
                else
                {
                    vx -= accel * Time.fixedDeltaTime;
                    anim.SetBool("isswifting", false);
                    if (vx < -maxspeed)
                        vx = -maxspeed;
                }
            }

            // --------------------------
            // 오른쪽 입력
            // --------------------------
            else if (ifd && !ifa)
            {
                // 아직 왼쪽으로 가는 중이면 브레이크만
                if (vx < 0)
                {
                    vx += skidAccel * Time.fixedDeltaTime;
                    anim.SetBool("isswifting", true);
                    if (vx >= 0)
                    {
                        vx = 0;
                        anim.SetBool("isswifting", false);
                    }
                }
                // 이미 오른쪽이면 가속
                else
                {
                    vx += accel * Time.fixedDeltaTime;
                    anim.SetBool("isswifting", false);
                    if (vx > maxspeed)
                        vx = maxspeed;
                }
            }
        }
        // --------------------------
        // 입력 없음 → 관성 감속
        // --------------------------
        if (!ifd && !ifa)
        {
            anim.SetBool("isswifting", false);
            if (vx > 0)
            {
                vx -= decel * Time.fixedDeltaTime;

                if (vx < 0)
                    vx = 0;
            }
            else if (vx < 0)
            {
                vx += decel * Time.fixedDeltaTime;

                if (vx > 0)
                    vx = 0;
            }
        }
        if (vx != 0)
        {
            anim.SetBool("iswalking", true);
        }
        else
        {
            anim.SetBool("iswalking", false);
        }
        if (vx > 0 && !anim.GetCurrentAnimatorStateInfo(0).IsName("small mario swift"))
        {
            spriteRenderer.flipX = false;
            firePoint.localPosition = new Vector3(
                firePointX,
                firePoint.localPosition.y,
                firePoint.localPosition.z);
        }
        else if (vx < 0 && !anim.GetCurrentAnimatorStateInfo(0).IsName("small mario swift"))
        {
            spriteRenderer.flipX = true;
            firePoint.localPosition = new Vector3(
                -firePointX,
                firePoint.localPosition.y,
                firePoint.localPosition.z);
        }
        rb.linearVelocity = new Vector2(vx, rb.linearVelocityY);
    }

    public void setbig()
    {
        if (state == 0)
        {
            state = 1;
            anim.runtimeAnimatorController = mario_b;
            StartCoroutine(input_controll(0.5f));
            anim.SetTrigger("mushroom_eat");
        }
        else
        {
            //점수올리기
        }
        soundmanager.Instance.PlayPowerup();
        score_manager.Instance.AddScore(1000);
    }

    public void setfire()
    {
        if (state == 0)
        {
            state = 1;
            anim.runtimeAnimatorController = mario_b;
            StartCoroutine(input_controll(0.5f));
            anim.SetTrigger("mushroom_eat");
        }
        else if (state == 1)
        {
            state = 2;
            anim.runtimeAnimatorController = mario_f;
        }
        else
        {
            //점수올리기
        }
        soundmanager.Instance.PlayPowerup();
        score_manager.Instance.AddScore(1000);
    }

    public void setstar()
    {
        isstar = true;
        score_manager.Instance.AddScore(1000);
        StartCoroutine(starcor());
        StartCoroutine(StarEffect());
        soundmanager.Instance.PlayStarBGM();
    }

    public int returnstate()
    {
        return state;
    }

    public bool returnstar()
    {
        return isstar;
    }
    public void damage()
    {
        if (Invinciblecnt == 0)
        {
            if (state == 1)
            {
                soundmanager.Instance.PlayPipe();
                state = 0;
                anim.runtimeAnimatorController = mario_s;
                Invinciblecnt = 10;
                gameObject.layer = LayerMask.NameToLayer("imuneplayer");
                StartCoroutine(imune());
                anim.SetTrigger("damage");
                StartCoroutine(input_controll(0.5f));
            }
            else if (state == 2)
            {
                soundmanager.Instance.PlayPipe();
                state = 1;
                anim.runtimeAnimatorController = mario_b;
                Invinciblecnt = 10;
                gameObject.layer = LayerMask.NameToLayer("imuneplayer");
                StartCoroutine(imune());
                anim.SetTrigger("damage");//불->일반으로 애니메이션 만들어서 바꾸기
                StartCoroutine(input_controll(0.5f));
            }
            else
            {
                StartCoroutine(die());
            }
        }
    }

    IEnumerator die()
    {
        soundmanager.Instance.PlayMarioDie();
        StartCoroutine(die_cor());
        isdie = true;
        anim.SetBool("isjumping", false);
        anim.SetBool("die", true);
        rb.linearVelocity = Vector2.zero;
        if (myCollider != null) myCollider.enabled = false;
        rb.gravityScale = 0f;
        yield return new WaitForSeconds(0.2f);
        rb.gravityScale = 3f;
        rb.linearVelocity = new Vector2(0, 8f);
        StartCoroutine(restart());
    }

    IEnumerator restart()
    {
        life--;
        PlayerPrefs.SetInt("life", life);
        yield return new WaitForSeconds(3f);
        if (life == 0)
        {
            //gameover 창으로 이동
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

    }
    public void getcoin()
    {
        coin++;
        score_manager.Instance.AddScore(200);
        soundmanager.Instance.PlayCoin();
        coin_text.text = "COIN\n" + coin.ToString("D2");
    }

    public void kill()
    {
        rb.linearVelocityY = 0;
        rb.linearVelocity = new Vector2(0, 8f);
        killstreak++;
        int killsc = 50;
        for(int i = 0; i < killstreak; i++)
        {
            killsc *= 2;
        }
        score_manager.Instance.AddScore(killsc);
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("pole"))
        {
            StartCoroutine(flag());
            anim.SetBool("isflag", true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("pipe"))
        {
            onpipe = true;
            pipe_script p = collision.gameObject.GetComponent<pipe_script>();
            way[0] = p.returninputway();
            way[1] = p.returnoutputway();
            pipeExit = p.returnexitpos();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("pipe"))
        {
            onpipe = false;
        }
    }
    IEnumerator input_controll(float asdf)
    {
        anim.SetBool("isjumping", false);
        rb.gravityScale = 0f;
        previous_vector = rb.linearVelocity;
        rb.linearVelocity = Vector2.zero;
        noinput = true;
        ifa = false;
        ifd = false;
        yield return new WaitForSeconds(asdf);
        noinput = false;
        rb.gravityScale = 4f;
        rb.linearVelocity = previous_vector;
    }

    IEnumerator die_cor()
    {
        noinput = true;
        ifa = false;
        ifd = false;
        yield return new WaitForSeconds(5f);
        noinput = false;
        anim.SetBool("die", false);
    }

    IEnumerator imune()
    {
        yield return new WaitForSeconds(0.2f);
        if (Invinciblecnt == 0)
        {
            spriteRenderer.enabled = true;
            gameObject.layer = LayerMask.NameToLayer("Player");
            yield break;
        }
        else if (Invinciblecnt % 2 == 0)
        {
            spriteRenderer.enabled = true;
            Invinciblecnt--;
            StartCoroutine(imune());
        }
        else
        {
            spriteRenderer.enabled = false;
            Invinciblecnt--;
            StartCoroutine(imune());
        }
    }

    IEnumerator starcor()
    {
        yield return new WaitForSeconds(10f);
        isstar = false;
        soundmanager.Instance.ResumeStageBGM();
    }
    IEnumerator StarEffect()
    {
        while (isstar)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);

            spriteRenderer.color = Color.yellow;
            yield return new WaitForSeconds(0.08f);

            spriteRenderer.color = Color.green;
            yield return new WaitForSeconds(0.08f);

            spriteRenderer.color = Color.cyan;
            yield return new WaitForSeconds(0.08f);
        }

        spriteRenderer.color = Color.white;
    }

    IEnumerator inpipe()
    {
        soundmanager.Instance.PlayPipe();
        rb.gravityScale = 0f;
        anim.SetBool("isjumping", false);
        noinput = true;
        ifa = false;
        ifd = false;
        rb.linearVelocity = Vector2.zero;
        boxCol.enabled = false;
        float t = 0;
        Vector3 enterMove = Vector3.zero;
        switch (way[0])
        {
            case 0:
                enterMove = Vector3.up;
                break;
            case 1:
                enterMove = Vector3.down;
                break;
            case 2:
                enterMove = Vector3.left;
                break;
            case 3:
                enterMove = Vector3.right;
                break;
        }
        while (t < 0.6f)
        {
            transform.position += enterMove * 2f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        soundmanager.Instance.PlayPipe();
        transform.position = pipeExit.position;
        t = 0;
        switch (way[1])
        {
            case 0:
                enterMove = Vector3.up;
                break;
            case 1:
                enterMove = Vector3.down;
                break;
            case 2:
                enterMove = Vector3.left;
                break;
            case 3:
                enterMove = Vector3.right;
                break;
        }
        while (t < 0.6f)
        {
            transform.position += enterMove * 2f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        rb.gravityScale = 4f;
        boxCol.enabled = true;
        noinput = false;
    }

    IEnumerator flag()
    {
        score_manager.Instance.AddScore((int)timer * 50);
        timer = 0f;
        clear = true;
        soundmanager.Instance.PlayFlagdown();
        spriteRenderer.flipX = false;
        rb.gravityScale = 0f;
        anim.SetBool("isjumping", false);
        noinput = true;
        ifa = false;
        ifd = false;
        rb.linearVelocity = Vector2.zero;
        boxCol.enabled = false;
        float t = 0;
        while (t < 1f)
        {
            if (this.gameObject.transform.position.y > -4.5)
            {
                transform.position += Vector3.down * 8f * Time.deltaTime;
            }
            flag_t.position += Vector3.down * 8f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = new Vector3(transform.position.x+1f, transform.position.y, transform.position.z);
        spriteRenderer.flipX = true;
        yield return new WaitForSeconds(0.5f);
        rb.gravityScale = 4f;
        boxCol.enabled = true;
        anim.SetBool("isflag", false);
        t = 0;
        while(t < 0.2f)
        {
            transform.position += Vector3.right * 5f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        soundmanager.Instance.PlayStageClear();
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.flipX = false;
        anim.SetBool("iswalking", true);
        t = 0;
        while (t < 1f)
        {
            transform.position += Vector3.right * 5f * Time.deltaTime;
            t += Time.deltaTime;
            yield return null;
        }
        spriteRenderer.enabled = false;
    }

}
