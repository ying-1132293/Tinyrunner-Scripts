using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public static GameTimer instance;

    [Header("設定")]
    public float totalTime = 180f; // 初始時間
    public Text timerText;         // 顯示用的 UI

    void Awake()
    {
        // 確保 instance 唯一性，避免多個計時器衝突
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject); // 刪除多餘的分身
            return;
        }

        // 自動接管：如果沒連好，就強制去找場景中顯示 "時間 : 180" 的那個物件
        if (timerText == null)
        {
            timerText = GameObject.Find("TimerText")?.GetComponent<Text>();
        }
    }

    void Update()
    {
        if (totalTime > 0)
        {
            totalTime -= Time.deltaTime; // 遊戲開始後的自動倒數
            UpdateUI();
        }
    }

    // 當使用道具 (Clock) 時會呼叫這個功能
    public void ReduceTime(float amount)
    {
        totalTime -= amount; // 數值減 10 秒
        if (totalTime < 0) totalTime = 0;

        Debug.Log("【道具生效】目前剩餘時間: " + totalTime); //
        UpdateUI();
    }

    void UpdateUI()
    {
        if (timerText != null)
        {
            // 強制改寫內容：只要看到 "NOW" 字樣，代表連線成功！
            timerText.text = "NOW : " + Mathf.Ceil(totalTime).ToString();
        }
    }
}