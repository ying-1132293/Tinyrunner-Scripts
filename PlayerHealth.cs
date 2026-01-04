using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.Netcode; // 必須引用這個才能用連線功能

public class PlayerHealth : NetworkBehaviour // 修改為 NetworkBehaviour
{
    [Header("組件引用")]
    public Animator animator;
    private SpriteRenderer sr;
    private PlayerMovement movementScript;

    [Header("血量設定")]
    public int maxHealth = 5; // 你想要五顆心，這裡預設改 5
    public int currentHealth;

    [Header("UI設定")]
    public GameObject[] hearts; // 在 Inspector 拉入你的五顆愛心物件

    [Header("無敵設定")]
    public float iframeDuration = 3f;
    public bool isInvincible = false;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        movementScript = GetComponent<PlayerMovement>();
    }

    // 只有 Server (當鬼的主機) 才有權限執行扣血邏輯
    public bool TakeDamage()
    {
        if (isInvincible || currentHealth <= 0) return false;

        currentHealth--;
        Debug.Log("受傷了！剩餘血量: " + currentHealth);

        // 1. 播放受傷動畫 (對應你剛剛拉的 doHit)
        if (animator != null)
        {
            animator.SetTrigger("doHit");
        }

        // 2. 更新 UI (隱藏愛心)
        if (currentHealth >= 0 && currentHealth < hearts.Length)
        {
            hearts[currentHealth].SetActive(false);
        }

        // 3. 判斷死亡
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityRoutine());
        }

        return true;
    }

    void Die()
    {
        Debug.Log("角色死亡");

        // 1. 播放死亡動畫 (對應你剛拉的 isDead)
        if (animator != null)
        {
            animator.SetBool("isDead", true);
        }

        // 2. 禁用移動腳本，防止屍體滑行
        if (movementScript != null)
        {
            movementScript.enabled = false;
        }

        // 3. 停止物理模擬
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
    }

    IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        Color originalColor = sr.color;

        // 變半透明紅色
        sr.color = new Color(1f, 0.5f, 0.5f, 0.7f);

        yield return new WaitForSeconds(iframeDuration);

        // 恢復顏色
        if (currentHealth > 0)
        {
            sr.color = originalColor;
        }
        isInvincible = false;
    }
}