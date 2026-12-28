using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour

{
    public static GameManager Instance { get; private set; }
    [SerializeField] private TMP_Text gameOverText;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject obstaclespawner;
    [SerializeField] private GameObject ScoreLabel;
    [SerializeField] private TMP_Text CurrentScore;
    [SerializeField] private TMP_Text BestScore;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip scoreClip;
    private const string HighScoreKey = "HighScore";
    public int score { get; private set; }
    public int highscore { get; private set; }
    [SerializeField] private TMP_Text scoreCounter;
     private void Awake()
    {
      if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    
            Instance = this;
            highscore = PlayerPrefs.GetInt(HighScoreKey, 0);
    
    }

    // Update is called once per frame
     private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    public void GameOver()
    {
        Time.timeScale = 0f;

        gameOverText.gameObject.SetActive(true);
        playButton.SetActive(true);
        UpdateHighScore();

        ScoreLabel.SetActive(true);
        CurrentScore.text = $"Score: {score}";
        BestScore.text = $"Best Score:{highscore}";

        audioSource.PlayOneShot(gameOverClip);
    } 
    private void ResetScore()
    {
        score = 0;
        scoreCounter.text ="0";
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        gameOverText.gameObject.SetActive(false);
        playButton.SetActive(false);

        player.transform.position = new Vector3(-5f, 0f, 0f);

        ClearObstacles();
        ScoreLabel.SetActive(false);
        ResetScore();
    }
    private void ClearObstacles()
    {

        foreach (var o in obstaclespawner.GetComponentsInChildren<obstaclemoment>())
        {
            Destroy(o.gameObject);
        }
    }
   public void AddScore()
    {
      score++;
      scoreCounter.text = score.ToString();

      audioSource.PlayOneShot(scoreClip);
    }
     private void UpdateHighScore()
    {
        if (score <= highscore) return;
    
            highscore = score;
            PlayerPrefs.SetInt(HighScoreKey, highscore);
            PlayerPrefs.Save();
    
    } 
}
