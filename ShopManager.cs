using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static ShopManager instance;

    [Header("圖片素材")]
    public Sprite invisibleIcon; // 隱形藥水圖
    public Sprite clockIcon;     // 時鐘圖
    public Sprite iceIcon;       // 冰凍槍圖

    void Awake()
    {
        instance = this;
    }

    // --- 購買通用流程 (避免重複寫程式) ---
    void BuyProcess(string itemName, int cost, Sprite icon)
    {
        // 1. 檢查錢夠不夠
        if (MathGame.totalCoins >= cost)
        {
            // 2. 嘗試放進背包 (如果有空位才扣錢)
            // 注意：AddItem 應該要回傳 bool (成功/失敗)，如果你的 AddItem 沒回傳 bool，
            // 建議去 InventoryManager 改一下，或者這裡先假設一定成功

            // 這裡我們先直接扣錢給東西
            MathGame.totalCoins -= cost; //  扣除金幣 (關鍵！)

            InventoryManager.instance.AddItem(itemName, icon);
            Debug.Log("購買成功：" + itemName + "，花費：" + cost);

            // 3.  重要：更新畫面上的金幣文字 
            UpdateCoinText();
        }
        else
        {
            Debug.Log("錢不夠！你需要 " + cost + " 金幣");
        }
    }

    // --- 讓按鈕呼叫的功能 ---

    public void BuyInvisibility()
    {
        BuyProcess("Invisibility", 20, invisibleIcon);
    }

    public void BuyClock()
    {
        BuyProcess("Clock", 30, clockIcon);
    }

    public void BuyIce()
    {
        BuyProcess("Ice", 30, iceIcon);
    }

    // --- 更新介面功能 ---
    void UpdateCoinText()
    {
        // 嘗試呼叫 ShopInteract (店員) 來更新文字，因為文字是它在管的
        ShopInteract shopScript = FindObjectOfType<ShopInteract>();
        if (shopScript != null)
        {
            shopScript.UpdateCoinUI();
        }
        else
        {
            // 如果找不到店員，試著自己找文字物件 (備案)
            GameObject textObj = GameObject.Find("CoinText");
            // 請確認你的金幣文字物件名稱是不是叫 CoinText
            if (textObj != null)
                textObj.GetComponent<Text>().text = "金幣: " + MathGame.totalCoins;
        }
    }
}