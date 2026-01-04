using UnityEngine;
using System.Collections;

public class SmartGhost : MonoBehaviour
{
    [Header("數值設定")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4.5f;
    public float detectionRange = 4f;
    public float attackCooldown = 3f;

    [Header("巡邏點設定")]
    public Transform[] patrolPoints;
    private int currentPointIndex = 0;

    //  修正 1: 刪除 playerTarget，統一使用 player 
    public Transform player;

    private bool isChasing = false;
    private bool isStunned = false;

    void Start()
    {
        // 自動找到標籤為 "Player" 的物件
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        // 1. 如果鬼正在暈眩 (CD中)，就完全不動
        if (isStunned) return;

        //  修正 2: 這裡改檢查 player，不再是 playerTarget
        if (player == null) return;

        // 2. 計算距離與判斷行為
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        PlayerMovement pm = player.GetComponent<PlayerMovement>();

        //  修正 3: 統一使用 isInvisible，並簡化邏輯
        // 如果玩家存在 且 正在隱形
        if (pm != null && pm.isInvisible)
        {
            // 視而不見，鬼留在原地發呆 (或是你可以讓它繼續巡邏)
            return;
        }

        // 只要距離夠近，就開始追 (前面已經檢查過隱形了，這裡不用再檢查)
        if (distanceToPlayer < detectionRange)
        {
            isChasing = true;
        }
        else
        {
            isChasing = false;
        }

        // 3. 執行移動
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    // --- 冰凍功能 (保持不變) ---
    public void Freeze(float duration)
    {
        if (!isStunned)
        {
            StartCoroutine(ManualStun(duration));
        }
    }

    IEnumerator ManualStun(float time)
    {
        isStunned = true;
        GetComponent<SpriteRenderer>().color = Color.cyan;
        Debug.Log("鬼被冰凍了！");

        yield return new WaitForSeconds(time);

        isStunned = false;
        GetComponent<SpriteRenderer>().color = Color.white;
        Debug.Log("鬼解凍了！");
    }

    //  修正 4: 這裡也改成追 player
    void ChasePlayer()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0) return;
        Transform targetPoint = patrolPoints[currentPointIndex];
        transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, patrolSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            currentPointIndex++;
            if (currentPointIndex >= patrolPoints.Length) currentPointIndex = 0;
        }
    }

    // --- 碰撞判定 (保持不變) ---
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isStunned) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHp = other.GetComponent<PlayerHealth>();

            if (playerHp != null)
            {
                bool attackSuccess = playerHp.TakeDamage();

                if (attackSuccess)
                {
                    StartCoroutine(StunRoutine());
                }
            }
        }
    }

    IEnumerator StunRoutine()
    {
        isStunned = true;
        Debug.Log("鬼攻擊成功，正在休息...");
        yield return new WaitForSeconds(attackCooldown);
        isStunned = false;
        Debug.Log("鬼醒來了！");
    }
}