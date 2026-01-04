using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostAI : MonoBehaviour
{
    [Header("鬼的數值")]
    public float speed = 3.5f; // 鬼的速度 (可以比玩家慢一點點，製造緊張感)

    private Transform playerTarget; // 儲存玩家的位置

    // Start is called before the first frame update
    void Start()
    {
        // 遊戲開始時，自動去尋找標籤是 "Player" 的物件
        // 記得回去把你的 Player 物件 Tag 設為 "Player" 喔！
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
        else
        {
            Debug.LogError("找不到玩家！請確定 Player 物件的 Tag 有設定為 'Player'");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTarget != null)
        {
            // 計算目前與玩家的距離
            float distance = Vector2.Distance(transform.position, playerTarget.position);

            // 【修改這裡】只有距離大於 1.5 (公尺) 時才移動
            // 這樣鬼追到你旁邊就會停下來，不會疊在一起
            if (distance > 1.5f)
            {
                Vector2 direction = playerTarget.position - transform.position;
                direction.Normalize();
                transform.Translate(direction * speed * Time.deltaTime);
            }
        }
    }

    // 這裡是用來偵測「抓到人」的
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 呼叫總管執行 GameOver
            GameManager.instance.GameOver();
        }
    }
}
