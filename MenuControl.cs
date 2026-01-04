using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 用來處理場景

public class MenuControl : MonoBehaviour
{
    public Button hostBtn;    // 拖入建立房間按鈕
    public Button clientBtn;  // 拖入加入遊戲按鈕
    public string gameSceneName = "這裡填你遊戲場景的名字";

    private void Start()
    {
        // 當按下「建立房間」時
        hostBtn.onClick.AddListener(() => {
            // 1. 啟動 Host 模式
            if (NetworkManager.Singleton.StartHost())
            {
                // 2. 成功後，由主機帶領所有人切換到遊戲關卡
                NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
            }
        });

        // 當按下「加入遊戲」時
        clientBtn.onClick.AddListener(() => {
            // Client 只需要啟動連線，大腦會自動帶他去主機所在的場景
            NetworkManager.Singleton.StartClient();
        });
    }
}