using UnityEngine;
using UnityEngine.UI;


public class MathGame : MonoBehaviour
{
    [Header("UI 元件")]
    public Text questionText;      // 題目
    public InputField answerInput; // 輸入框
    public Text resultText;        // 結果文字
    public GameObject taskWindow;  // 任務視窗

    [Header("金幣系統")]
    public Text coinUI;            // 這是我們剛剛做的左上角金幣文字
    public static int totalCoins = 0; // 靜態變數：紀錄玩家現在有多少錢

    private int correctAnswer;

    void OnEnable()
    {
        GenerateQuestion();
        resultText.text = "";
        answerInput.text = "";
        // 每次打開視窗時，順便更新一下金幣顯示，確保數字是對的
        UpdateCoinUI();
    }

    void GenerateQuestion()
    {
        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);
        correctAnswer = a + b;
        questionText.text = a + " + " + b + " = ?";
    }

    public void CheckAnswer()
    {
        // 嘗試把輸入的文字轉成數字
        if (int.TryParse(answerInput.text, out int playerAnswer))
        {
            if (playerAnswer == correctAnswer)
            {
                // --- 答對了！發錢！ ---
                resultText.text = "答對了！金幣 +10";
                resultText.color = Color.green;

                totalCoins += 10; // 錢包增加 10 塊
                UpdateCoinUI();   // 更新畫面上的數字

                Invoke("CloseWindow", 1f);
            }
            else
            {
                resultText.text = "答錯囉，再試一次！";
                resultText.color = Color.red;
            }
        }
        else
        {
            resultText.text = "請輸入數字！";
        }
    }

    // 這個功能要給按鈕呼叫
    public void CloseWindow()
    {
        // 呼叫總管來關閉視窗
        if (TaskManager.instance != null)
        {
            TaskManager.instance.CloseTask(taskWindow);
        }
        else
        {
            // 防呆：如果找不到總管，就自己關
            gameObject.SetActive(false);
        }
    }

    // 更新介面上的金幣文字
    void UpdateCoinUI()
    {
        if (coinUI != null)
        {
            coinUI.text = "金幣: " + totalCoins;
        }
    }
}