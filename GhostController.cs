using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class GhostController : NetworkBehaviour
{
    [Header("設定值")]
    public float moveSpeed = 5f;
    public int health = 5;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sprite;
    private Vector2 moveInput;
    private PlayerInput playerInput; // 新增這行

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        playerInput = GetComponent<PlayerInput>(); // 直接抓組件
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            playerInput.enabled = false;
        }
    }

    void Update()
    {
        if (!IsOwner) return;

        // 【新路徑】直接讀取 Input Action 的數值，不經過 Event
        moveInput = playerInput.actions["Move"].ReadValue<Vector2>();

        // 偵測攻擊 (滑鼠左鍵或空白鍵)
        if (playerInput.actions["Attack"].WasPressedThisFrame())
        {
            DoAttack();
        }

        HandleMovement();
        HandleFlip();
    }

    void HandleMovement()
    {
        rb.velocity = moveInput * moveSpeed;
        anim.SetFloat("Speed", moveInput.magnitude);
    }

    void HandleFlip()
    {
        if (moveInput.x > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput.x < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    void DoAttack()
    {
        if (health <= 0) return;
        anim.SetTrigger("Attack");
    }

    public void TakeDamage(int amount)
    {
        if (health <= 0) return;
        health -= amount;
        anim.SetTrigger("Hit");
        if (health <= 0) Die();
    }

    void Die()
    {
        anim.SetBool("IsDead", true);
        rb.velocity = Vector2.zero;
    }
}