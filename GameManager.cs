using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI 設定")]
    public GameObject gameOverPanel; // 失敗畫面
    public GameObject victoryPanel;  // 勝利畫面 (新功能)
    public Text timerText;           // 倒數計時文字 (新功能)

    [Header("遊戲設定")]
    public float gameTime = 60f;     // 遊戲時間 60 秒
    private bool isGameActive = true; // 遊戲是否進行中

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f; // 確保遊戲開始時時間是流動的
    }

    void Update()
    {
        // 如果遊戲正在進行，就開始倒數
        if (isGameActive)
        {
            gameTime -= Time.deltaTime; // 每一秒扣掉時間

            // 更新 UI (顯示整數，例如 59)
            // Mathf.CeilToInt 是無條件進位，讓時間不會顯示小數點
            if (timerText != null)
            {
                timerText.text = "時間: " + Mathf.CeilToInt(gameTime);
            }

            // 檢查時間到了沒？
            if (gameTime <= 0)
            {
                WinGame();
            }
        }
    }

    // --- 失敗邏輯 ---
    public void GameOver()
    {
        if (!isGameActive) return; // 如果已經贏了或輸了，就不要再執行

        isGameActive = false;
        Debug.Log("遊戲結束！");

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // 暫停遊戲
    }

    // --- 勝利邏輯 (新功能) ---
    public void WinGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log("勝利！");

        if (victoryPanel != null) victoryPanel.SetActive(true);
        Time.timeScale = 0f; // 暫停遊戲
    }

    // --- 重玩邏輯 ---
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}