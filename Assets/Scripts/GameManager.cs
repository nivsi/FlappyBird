using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private int score = 0;
    public static GameManager Instance;
    public TextMeshProUGUI scoreText;
    public GameObject playButton;
    public GameObject gameOverText;
    public Player player;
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
        Pause();
        
    }

    public void Play()
    {
      score = 0;
        scoreText.text = score.ToString();
        gameOverText.SetActive(false);
        playButton.SetActive(false);
        Time.timeScale = 1f;
        player.enabled = true;
        Pipes [] pipes = FindObjectsOfType<Pipes>();
        foreach (var pipe in pipes)
        {
            Destroy(pipe.gameObject);
        }
        
    }

    public void Pause()
    {
            Time.timeScale = 0f;
            player.enabled = false;
    }
    
    
    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
        Debug.Log($"Score: {score}");
    }

    public void GameOver()
    {
        Debug.Log($"Game Over! Final Score: {score}");
        gameOverText.SetActive(true);
        playButton.SetActive(true);
        Pause();
    }
}
