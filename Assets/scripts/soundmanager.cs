using UnityEngine;

public class soundmanager : MonoBehaviour
{
    public static soundmanager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("BGM")]
    [SerializeField] private AudioClip stageBGM;
    [SerializeField] private AudioClip starBGM;

    [Header("SFX")]
    [SerializeField] private AudioClip powerupAppears;
    [SerializeField] private AudioClip powerup;
    [SerializeField] private AudioClip pipe;
    [SerializeField] private AudioClip kick;
    [SerializeField] private AudioClip jumpSuper;
    [SerializeField] private AudioClip jumpSmall;
    [SerializeField] private AudioClip fireball;
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip breakBlock;
    [SerializeField] private AudioClip stageClear;
    [SerializeField] private AudioClip warning;
    [SerializeField] private AudioClip marioDie;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip downthepole;
    private float bgmTime;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #region BGM

    public void PlayStageBGM()
    {
        bgmSource.clip = stageBGM;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayStarBGM()
    {
        bgmTime = bgmSource.time;

        bgmSource.clip = starBGM;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void ResumeStageBGM()
    {
        Debug.Log("resume");
        bgmSource.clip = stageBGM;
        bgmSource.loop = true;
        bgmSource.time = bgmTime;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    #endregion

    #region SFX

    public void PlayPowerupAppears()
    {
        sfxSource.PlayOneShot(powerupAppears);
    }

    public void PlayPowerup()
    {
        sfxSource.PlayOneShot(powerup);
    }

    public void PlayPipe()
    {
        sfxSource.PlayOneShot(pipe);
    }

    public void PlayKick()
    {
        sfxSource.PlayOneShot(kick);
    }

    public void PlayJumpSuper()
    {
        sfxSource.PlayOneShot(jumpSuper);
    }

    public void PlayJumpSmall()
    {
        sfxSource.PlayOneShot(jumpSmall);
    }

    public void PlayFireball()
    {
        sfxSource.PlayOneShot(fireball);
    }

    public void PlayCoin()
    {
        sfxSource.PlayOneShot(coin);
    }

    public void PlayBreakBlock()
    {
        sfxSource.PlayOneShot(breakBlock);
    }

    public void PlayStageClear()
    {
        sfxSource.PlayOneShot(stageClear);
    }

    public void PlayWarning()
    {
        sfxSource.PlayOneShot(warning);
    }

    public void PlayMarioDie()
    {
        sfxSource.PlayOneShot(marioDie);
        StopBGM();
    }

    public void PlayGameOver()
    {
        sfxSource.PlayOneShot(gameOver);
    }

    public void PlayFlagdown()
    {
        sfxSource.PlayOneShot(downthepole);
        StopBGM();
    }
    #endregion
}
