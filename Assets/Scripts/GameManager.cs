
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public bool isGameOver = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Oyun bittiyse R ile yeniden başlat
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void AddScore()
    {
        if (!isGameOver)
        {
            score++;
        }
    }

    public void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // Oyunu durdur
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = Mathf.RoundToInt(
            Screen.height * 0.035f
        );

        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.black;

        // Skoru göster
        GUI.Label(
            new Rect(0, 20, Screen.width, 100),
            "Score: " + score,
            style
        );

        // Game Over yazısı
        if (isGameOver)
        {
            GUI.Label(
                new Rect(
                    0,
                    Screen.height / 2f - 100,
                    Screen.width,
                    200
                ),
                "GAME OVER\nPress R to Restart",
                style
            );
        }
    }
}
