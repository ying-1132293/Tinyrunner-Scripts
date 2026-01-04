using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    [Header("背包格子")]
    public GameObject[] slots; // 請在 Inspector 把那 3 個格子(Button)拖進來

    [Header("道具資料")]
    public string[] itemNames; // 記錄每一格放了什麼

    void Awake()
    {
        instance = this;
        // 初始化陣列 (跟格子一樣多)
        itemNames = new string[slots.Length];
    }

    void Update()
    {
        // 按鍵盤上的數字鍵 1 -> 使用第 1 格 (索引 0)
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UseItem(0);
        }

        // 按鍵盤上的數字鍵 2 -> 使用第 2 格 (索引 1)
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UseItem(1);
        }

        // 按鍵盤上的數字鍵 3 -> 使用第 3 格 (索引 2)
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            UseItem(2);
        }
    }

    //  修復關鍵：這裡改成接收 (string name, Sprite icon) 兩個參數
    public void AddItem(string name, Sprite icon)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            // 找到一個空位 (名字是空的)
            if (string.IsNullOrEmpty(itemNames[i]))
            {
                // 1. 存名字
                itemNames[i] = name;

                // 2. 顯示圖片 (這就是之前缺少的！)
                // 假設你的格子按鈕上有 Image 元件，或是子物件有 Image
                // 我們嘗試直接改按鈕本身的圖片
                Image slotImage = slots[i].GetComponent<Image>();
                if (slotImage != null)
                {
                    slotImage.sprite = icon;
                    slotImage.enabled = true; // 確保圖片顯示
                    // 顏色設為不透明
                    slotImage.color = Color.white;
                }

                Debug.Log("獲得道具：" + name);
                return; // 放進去後就結束，不要把所有格子都填滿
            }
        }
        Debug.Log("背包滿了！");
    }

    // 使用道具
    public void UseItem(int slotIndex)
    {
        // 如果這格是空的，就沒反應
        if (string.IsNullOrEmpty(itemNames[slotIndex])) return;

        string itemToUse = itemNames[slotIndex];

        // --- 判斷道具功能 ---
        // ... 在 UseItem 函式裡面 ...
        if (itemToUse == "Invisibility")
        {
            // 1. 找到玩家
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                // 2. 呼叫剛剛寫的隱形功能 (假設腳本叫 PlayerMovement)
                // 如果你的腳本叫 PlayerHealth，請改成 GetComponent<PlayerHealth>()
                player.GetComponent<PlayerMovement>().BecomeInvisible(5f);
                Debug.Log("使用了隱形藥水");
            }
        }
        else if (itemToUse == "Clock") // 這裡要跟商店的名字一模一樣
        {
            Debug.Log("嘗試使用時鐘..."); // 加入這行偵錯

            if (GameTimer.instance != null)
            {
                GameTimer.instance.ReduceTime(10f);
            }
            else
            {
                Debug.Log("找不到 GameTimer！請確認場景裡有掛載 GameTimer 腳本");
            }
        }
        else if (itemToUse == "Ice")
        {
            // 冰凍槍：凍結所有鬼
            SmartGhost[] allGhosts = FindObjectsOfType<SmartGhost>();
            foreach (SmartGhost ghost in allGhosts)
            {
                ghost.Freeze(5f);
            }
        }

        // --- 用完後清除格子 ---
        itemNames[slotIndex] = ""; // 清空名字

        // 恢復格子圖片 (變回預設圖或透明)
        Image slotImg = slots[slotIndex].GetComponent<Image>();
        if (slotImg != null)
        {
            slotImg.sprite = null; // 或者換成你的 "空格子圖"
                                   // slotImg.enabled = false; // 如果你想讓它隱藏
            slotImg.color = new Color(1, 1, 1, 0.5f); // 變半透明代表空
        }
    }
}