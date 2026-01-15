using UnityEngine;
using TMPro;


public class GameManager : MonoBehaviour
{
    public Player player;
    public TMP_Text ScoreText;
    public GameObject playButton;
    public GameObject gameOver;
    private int score;
    public void IncreaseScore()
    {
        score++;
        ScoreText.text = score.ToString();
    }
    public void GameOver()
    {
        gameOver.SetActive(true);
        playButton.SetActive(true);

        Pause();
    }

    public void Awake()
    {
        Application.targetFrameRate = 60;
        Pause();
    }
    public void Pause()
    {
        Time.timeScale = 0;
        player.enabled = false;
    }
    public void Play()
    {
        score = 0;
        ScoreText.text = score.ToString();

        playButton.SetActive(false);
        gameOver.SetActive(false);

        Time.timeScale = 1;
        player.enabled = true;

        Pipes[] pipes = FindObjectsOfType<Pipes>();

        for (int i = 0; i < pipes.Length; i++)
        {
            Destroy(pipes[i].gameObject);

        }
    }
}  

