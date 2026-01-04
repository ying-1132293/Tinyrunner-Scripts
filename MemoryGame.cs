using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic; // 為了使用 List


public class MemoryGame : MonoBehaviour
{
    [Header("介面設定")]
    public GameObject gameWindow;   // 遊戲視窗
    public List<Button> cardButtons; // 那 4 個按鈕
    public Sprite cardBackImage;    // 卡片背面的圖 (問號或素色)
    public Sprite[] faceImages;     // 卡片正面的圖 (要有 2 張不同的圖)

    [Header("回饋")]
    public Text resultText;
    public Text coinText; //  1. 新增這一行：讓腳本知道金幣文字是誰

    private List<int> shuffledIndices = new List<int>(); // 洗牌後的順序
    private int firstPickIndex = -1; // 第一張翻開的卡片編號 (-1代表還沒翻)
    private int secondPickIndex = -1; // 第二張翻開的卡片編號
    private int matchCount = 0;       // 目前配對成功幾組
    private bool isChecking = false;  // 是否正在檢查中 (防止狂點)

    void OnEnable()
    {
        ResetGame();
    }

    // 重置遊戲
    void ResetGame()
    {
        matchCount = 0;
        firstPickIndex = -1;
        secondPickIndex = -1;
        isChecking = false;
        resultText.text = "找出所有配對！";

        // 1. 準備配對編號：0,0,1,1 (代表兩組圖案)
        shuffledIndices.Clear();
        shuffledIndices.Add(0);
        shuffledIndices.Add(0);
        shuffledIndices.Add(1);
        shuffledIndices.Add(1);

        // 2. 洗牌 (隨機交換位置)
        for (int i = 0; i < shuffledIndices.Count; i++)
        {
            int temp = shuffledIndices[i];
            int randomIndex = Random.Range(0, shuffledIndices.Count);
            shuffledIndices[i] = shuffledIndices[randomIndex];
            shuffledIndices[randomIndex] = temp;
        }

        // 3. 把所有卡片蓋起來 (換成背面圖)，並開啟按鈕
        for (int i = 0; i < cardButtons.Count; i++)
        {
            cardButtons[i].image.sprite = cardBackImage;
            cardButtons[i].interactable = true;
        }
    }

    // --- 給按鈕呼叫的功能：我是第幾張卡 ---
    public void OnCardClicked(int cardIndex)
    {
        // 如果正在檢查中，或這張卡已經被點過，就不理會
        if (isChecking || !cardButtons[cardIndex].interactable) return;

        // 1. 翻牌 (顯示正面圖)
        int imageID = shuffledIndices[cardIndex]; // 查表看這張卡是什麼圖
        cardButtons[cardIndex].image.sprite = faceImages[imageID];
        cardButtons[cardIndex].interactable = false; // 翻開後暫時不能再點

        // 2. 判斷是第一張還是第二張
        if (firstPickIndex == -1)
        {
            firstPickIndex = cardIndex; // 記錄第一張
        }
        else
        {
            secondPickIndex = cardIndex; // 記錄第二張
            StartCoroutine(CheckMatch()); // 開始檢查
        }
    }

    // 檢查兩張是否一樣
    IEnumerator CheckMatch()
    {
        isChecking = true;
        yield return new WaitForSeconds(0.5f);

        int id1 = shuffledIndices[firstPickIndex];
        int id2 = shuffledIndices[secondPickIndex];

        if (id1 == id2)
        {
            // --- 配對成功 ---
            matchCount++;
            if (matchCount >= 2) // 4張牌 = 2組，所以是 >= 2
            {
                resultText.text = "過關！金幣 +20";

                // 加錢
                MathGame.totalCoins += 20;

                //  2. 關鍵修正：通知會計更新帳本！
                if (coinText != null)
                {
                    coinText.text = "金幣: " + MathGame.totalCoins;
                }

                Invoke("CloseWindow", 1f);
            }
        }
        else
        {
            // --- 配對失敗 ---
            cardButtons[firstPickIndex].image.sprite = cardBackImage;
            cardButtons[secondPickIndex].image.sprite = cardBackImage;
            cardButtons[firstPickIndex].interactable = true;
            cardButtons[secondPickIndex].interactable = true;
        }

        firstPickIndex = -1;
        secondPickIndex = -1;
        isChecking = false;
    }

    public void CloseWindow()
    {
        // 呼叫任務總管來關閉
        if (TaskManager.instance != null)
        {
            TaskManager.instance.CloseTask(gameWindow);
        }
        else
        {
            // 防呆
            gameObject.SetActive(false);
        }
    }

}