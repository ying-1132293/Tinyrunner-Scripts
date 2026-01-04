using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro; //  關鍵：加入 TextMeshPro 的支援庫

public class NumberKlotski : MonoBehaviour
{
    [Header("介面設定")]
    public GameObject gameWindow;
    public Button[] gridButtons; // 必須是 9 個按鈕
    public Text resultText; // 這裡如果是舊版 Text 沒關係，通常是按鈕裡的文字出問題

    private int[] board = new int[9];
    private int emptyIndex = 8;
    private bool isSolved = false;

    void OnEnable()
    {
        // 綁定按鈕點擊事件
        for (int i = 0; i < gridButtons.Length; i++)
        {
            int index = i;
            gridButtons[i].onClick.RemoveAllListeners();
            gridButtons[i].onClick.AddListener(() => OnGridClick(index));
        }
        StartGame();
    }

    void StartGame()
    {
        isSolved = false;
        if (resultText != null) resultText.text = "點擊移動，排成 1~8";

        // 初始化盤面
        for (int i = 0; i < 8; i++) board[i] = i + 1;
        board[8] = 0;
        emptyIndex = 8;

        // 洗牌
        StartCoroutine(Shuffle());
    }

    IEnumerator Shuffle()
    {
        foreach (var btn in gridButtons) btn.interactable = false;

        // 隨機移動 100 次
        for (int i = 0; i < 100; i++)
        {
            List<int> neighbors = GetNeighbors(emptyIndex);
            if (neighbors.Count > 0)
            {
                int rnd = neighbors[Random.Range(0, neighbors.Count)];
                Swap(rnd, emptyIndex);
                emptyIndex = rnd;
            }
        }

        UpdateUI();
        foreach (var btn in gridButtons) btn.interactable = true;
        yield return null;
    }

    void OnGridClick(int clickIndex)
    {
        if (isSolved) return;

        if (IsNeighbor(clickIndex, emptyIndex))
        {
            Swap(clickIndex, emptyIndex);
            emptyIndex = clickIndex;
            UpdateUI();
            CheckWin();
        }
    }

    //  這是修正最核心的地方：同時支援兩種文字 
    void UpdateUI()
    {
        for (int i = 0; i < 9; i++)
        {
            int num = board[i];

            // 嘗試抓取舊版 Text
            Text legacyTxt = gridButtons[i].GetComponentInChildren<Text>();
            // 嘗試抓取新版 TextMeshPro
            TMP_Text tmpTxt = gridButtons[i].GetComponentInChildren<TMP_Text>();

            Image img = gridButtons[i].GetComponent<Image>();

            // 設定文字內容
            string content = (num == 0) ? "" : num.ToString();

            // 兩個都試著設定，誰存在就設定誰
            if (legacyTxt != null) legacyTxt.text = content;
            if (tmpTxt != null) tmpTxt.text = content;

            // 設定透明度 (處理空格)
            if (num == 0)
            {
                if (img != null) img.color = new Color(0, 0, 0, 0); // 透明
                gridButtons[i].interactable = false;
            }
            else
            {
                if (img != null) img.color = Color.white; // 正常
                gridButtons[i].interactable = true;
            }
        }
    }

    void CheckWin()
    {
        // 1. 檢查是否真的排好了
        for (int i = 0; i < 8; i++)
        {
            if (board[i] != i + 1) return; // 如果有一個數字不對，就還沒贏
        }

        isSolved = true;

        // 2.  核心：增加金幣 
        MathGame.totalCoins += 30;
        Debug.Log("恭喜過關！獲得 30 金幣，現在總共有：" + MathGame.totalCoins);

        // 3.  關鍵修復：強制更新畫面上的金幣文字 
        // 嘗試在場景中找到叫做 "CoinText" 的物件 (請確認你的文字物件名稱是否叫這個)
        GameObject coinTextObj = GameObject.Find("CoinText");
        if (coinTextObj != null)
        {
            // 這裡假設你的金幣文字格式是 "金幣: 100"
            coinTextObj.GetComponent<Text>().text = "金幣: " + MathGame.totalCoins;
        }

        // 4. 顯示勝利訊息
        if (resultText != null) resultText.text = "太神了！金幣 +30";

        // 5. 關閉視窗 (延遲一點點讓玩家看到勝利訊息比較好，這裡先直接關)
        StartCoroutine(CloseDelay());
    }

    IEnumerator CloseDelay()
    {
        yield return new WaitForSeconds(1.5f); // 讓玩家開心 1.5 秒再關視窗
        if (TaskManager.instance != null)
        {
            TaskManager.instance.CloseTask(gameWindow);
        }
        else
        {
            gameWindow.SetActive(false);
        }
    }

    void Swap(int a, int b)
    {
        int temp = board[a];
        board[a] = board[b];
        board[b] = temp;
    }

    bool IsNeighbor(int a, int b)
    {
        int diff = Mathf.Abs(a - b);
        if (diff == 3) return true;
        if (diff == 1 && (a / 3 == b / 3)) return true;
        return false;
    }

    List<int> GetNeighbors(int index)
    {
        List<int> list = new List<int>();
        if (index - 3 >= 0) list.Add(index - 3);
        if (index + 3 < 9) list.Add(index + 3);
        if (index % 3 != 0) list.Add(index - 1);
        if (index % 3 != 2) list.Add(index + 1);
        return list;
    }
    public void CloseGame()
    {
        // 呼叫任務總管關閉我
        if (TaskManager.instance != null)
        {
            TaskManager.instance.CloseTask(gameWindow);
        }
        else
        {
            // 如果找不到總管，就自己關掉 (防呆)
            gameWindow.SetActive(false);
        }
    }
}