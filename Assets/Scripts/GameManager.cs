using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    private Player subscribedPlayer;
    private int lives = 3;

    [SerializeField] GameObject gameOverUi;
    [SerializeField] TextMeshProUGUI livesTxt;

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

        SubscribeToPlayer();
    }

    private void LoseLife()
    {
        lives--;

        livesTxt.text = "LIVES: " + lives.ToString();
        ChangeMode();
    }

    private void ChangeMode()
    {
        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            ReloadScene();
        }
    }

    private void ReloadScene()
    {
        Scene scene = SceneManager.GetActiveScene(); 
        SceneManager.LoadScene(scene.name);
    }

    private void GameOver()
    {
        gameOverUi.SetActive(true);
        Time.timeScale = 0;
    }

    private void SubscribeToPlayer()
    {
        if (Player.Instance == null || subscribedPlayer == Player.Instance)
        {
            return;
        }

        subscribedPlayer = Player.Instance;
        subscribedPlayer.PlayerDeath += LoseLife;
    }
}
