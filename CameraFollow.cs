using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("跟隨目標")]
    public Transform target; // 這裡要放主角 (Player)

    [Header("平滑數值 (0~1)")]
    public float smoothSpeed = 0.125f; // 越小越慢(越平滑)，越大越快(黏越緊)

    public Vector3 offset; // 相機要跟玩家保持多少距離 (尤其是 Z 軸)

    void LateUpdate() // 攝影機通常要在 LateUpdate 執行，避免畫面抖動
    {
        if (target == null) return;

        // 1. 計算目標位置：玩家的位置 + 我們設定的距離
        Vector3 desiredPosition = target.position + offset;

        // 2. 平滑移動 (Lerp)：讓相機從「現在位置」慢慢滑到「目標位置」
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // 3. 更新相機位置
        transform.position = smoothedPosition;
    }
}