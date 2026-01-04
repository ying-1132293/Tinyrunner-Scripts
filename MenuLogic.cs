using Unity.Netcode;
using UnityEngine;

public class MenuLogic : MonoBehaviour
{
    // 在 Inspector 把你的 GhostPlayer 和 Player 1 的 Prefab 拉進來
    public GameObject ghostPrefab;
    public GameObject humanPrefab;

    public void StartAsGhost()
    {
        // 這裡需要稍微進階的 Connection Approval 邏輯
        // 但為了讓你現在就能測試，我們先手動 StartHost
        NetworkManager.Singleton.StartHost();
    }

    public void StartAsHuman()
    {
        NetworkManager.Singleton.StartClient();
    }
}