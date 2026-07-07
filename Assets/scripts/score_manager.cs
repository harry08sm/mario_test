using TMPro;
using UnityEngine;

public class score_manager : MonoBehaviour
{
    public static score_manager Instance;
    [SerializeField] private TMP_Text scoreText;

    private int score = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public int GetScore()
    {
        return score;
    }

    private void UpdateUI()
    {
        scoreText.text = "MARIO\n" + score.ToString("D6");
    }
}
