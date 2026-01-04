using UnityEngine;
using UnityEngine.UI;

public class ShopInteract : MonoBehaviour
{
    [Header("介面設定")]
    public GameObject shopWindow; // 商店視窗

    // 雖然這裡不處理買賣，但在打開商店時更新一下金幣顯示是個好習慣
    public Text coinText;

    private bool isPlayerInRange = false;

    void Update()
    {
        // 玩家在範圍內 + 按下 E 鍵 (或空白鍵，看你習慣)
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (!shopWindow.activeSelf) OpenShop();
            else CloseShop();
        }
    }

    public void OpenShop()
    {
        shopWindow.SetActive(true);
        UpdateCoinUI(); // 打開時更新金幣顯示
    }

    public void CloseShop()
    {
        shopWindow.SetActive(false);
    }

    // 更新金幣文字
    public void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "金幣: " + MathGame.totalCoins;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("按 E 打開商店");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            CloseShop();
        }
    }
}