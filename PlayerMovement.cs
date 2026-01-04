using UnityEngine;
using UnityEngine.InputSystem; //  必須引入這個！
using System.Collections;
using Unity.Netcode; // 新增這行

public class PlayerMovement : NetworkBehaviour
{
    [Header("組件引用")]
    public Rigidbody2D rb;
    public Animator animator;   //  記得在 Inspector 把 Animator 拖進來
    public SpriteRenderer sr;
    // public InventoryManager inventory; // 如果你有背包腳本，請解除註解並拖入

    [Header("基本設定")]
    public float moveSpeed = 5f;
    private Vector2 moveInput;  // 儲存移動輸入
    private int currentSlot = 0; // 滾輪選道具用

    [Header("狀態標記")]
    public bool isShrunk = false;     // 是否變小
    public bool isInvisible = false;  // 是否隱形
    private Coroutine invisibilityCoroutine;

    // 當角色在網路上「出生」時會執行的代碼
    public override void OnNetworkSpawn()
    {
        // 獲取這台物件上的組件
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Animator anim = GetComponent<Animator>();

        if (IsServer) // 如果我是主機 (Host)，我就是鬼
        {
            gameObject.name = "Ghost_Player";
            moveSpeed = 7f; // 鬼跑比較快

            // 【關鍵】如果這個物件上有掛 Animator，就把它的 Controller 換成鬼的那一張
            // 假設你的鬼 Controller 放在 Assets/Resources 裡，或者你可以用 public 變數拉進來
            // 這裡我們先用你手動在 Inspector 換好的即可，或者用代碼換：
            // anim.runtimeAnimatorController = ghostController; 

            Debug.Log("我是鬼，我出生了！");
        }
        else // 如果我是客機 (Client)，我就是人類
        {
            gameObject.name = "Human_Player";
            moveSpeed = 5f;
            // sr.color = Color.white;
            Debug.Log("我是人類，我出生了！");
        }

        // 只有自己控制的角色才需要攝影機跟隨
        if (IsOwner)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.transform.SetParent(transform);
                mainCam.transform.localPosition = new Vector3(0, 0, -10);
            }
        }
    }


    // =========================================================
    //  1. Input System 事件接收區 (對應你在 Controls 設定的名字)
    // =========================================================

    // 當按下 WASD 或 方向鍵
    public void OnMove(InputValue value)
    {
        //  修改 3：如果你不是這隻角色的主人，就不準接收按鍵輸入
        if (!IsOwner) return;

        moveInput = value.Get<Vector2>();

        //  自動翻轉邏輯：
        // 如果往左走 (x < 0)，X軸縮放變負數；往右走變正數
        // 同時要考慮是否處於「變小」狀態
        float scaleSize = isShrunk ? 0.6f : 1f;

        if (moveInput.x > 0)
        {
            transform.localScale = new Vector3(scaleSize, scaleSize, 1f); // 面向右
        }
        else if (moveInput.x < 0)
        {
            transform.localScale = new Vector3(-scaleSize, scaleSize, 1f); // 面向左 (翻轉)
        }
    }

    void FixedUpdate()
    {
        // 這一行負責真正的移動！
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    // 當按下 Space (交互/任務)
    public void OnInteract()
    {
        if (!IsOwner) return; //  這裡也要加
        if (isShrunk) return; //  縮小時禁止交互

        Debug.Log("嘗試開啟任務或對話...");
        // 這裡呼叫你的任務系統，例如: QuestManager.Instance.CheckQuest();
    }

    // 當按下 Q (變小技能)
    public void OnShrink()
    {
        if (!IsOwner) return; //  這裡也要加
        isShrunk = !isShrunk; // 切換開關

        // 根據目前的面向 (正或負)，決定變小後的 X 軸是 0.6 還是 -0.6
        float direction = transform.localScale.x > 0 ? 1f : -1f;
        float size = isShrunk ? 0.6f : 1f;

        transform.localScale = new Vector3(size * direction, size, 1f);

        Debug.Log(isShrunk ? "變小了！(鑽洞模式)" : "變回來了！");
    }

    // 當按下 Esc (取消/退出)
    public void OnCancel()
    {
        if (!IsOwner) return; //  這裡也要加
        Debug.Log("按下 Esc，關閉視窗");
        // QuestUI.Instance.CloseWindow();
    }

    // 當滑鼠滾輪滾動 (切換道具)
    public void OnScrollHotbar(InputValue value)
    {
        if (!IsOwner) return; //  這裡也要加
        float scrollY = value.Get<Vector2>().y;

        // 簡單的 0-8 循環邏輯 (假設背包有9格)
        if (scrollY > 0) currentSlot = (currentSlot + 1) % 9;
        else if (scrollY < 0) currentSlot = (currentSlot + 8) % 9;

        Debug.Log("切換到道具欄: " + currentSlot);
        // if(inventory != null) inventory.SelectSlot(currentSlot);
    }

    // 當按下滑鼠左鍵 (攻擊)
    public void OnAttack()
    {
        if (!IsOwner) return; //  這裡也要加
        if (isShrunk) return; //  縮小時禁止攻擊

        // 這裡通常會加個檢查：手上拿的是不是武器？
        // if (inventory.HasWeapon()) { ... }

        animator.SetTrigger("doAttack"); //  播放攻擊動畫
        Debug.Log("攻擊！");
    }

    // =========================================================
    //  2. 核心循環與隱形邏輯
    // =========================================================

    void Update()
    {

        if (!IsOwner) return;
        // 1. 取得輸入的強度 (用來判斷是否在移動)
        float inputMagnitude = moveInput.sqrMagnitude;

        //  關鍵修正：只有在「真的有移動」時，才更新 Animator 的 X 和 Y
        if (inputMagnitude > 0.01f)
        {
            // 翻轉邏輯 (保持原本的設計)
            float scale = isShrunk ? 0.6f : 1f;
            if (moveInput.x > 0) transform.localScale = new Vector3(scale, scale, 1f);
            else if (moveInput.x < 0) transform.localScale = new Vector3(-scale, scale, 1f);

            // 更新動畫方向 (因為往左是用翻轉的，所以 X 永遠傳正數)
            animator.SetFloat("moveX", Mathf.Abs(moveInput.x));
            animator.SetFloat("moveY", moveInput.y);
        }

        // 2. 更新速度參數 (讓 Animator 知道現在是跑動還是停止)
        // 任何時候都要更新這個，這樣 Animator 才知道何時切換到「待機」
        animator.SetFloat("speed", inputMagnitude);
    }

    // --- 隱形功能 (維持原本邏輯) ---
    public void BecomeInvisible(float duration)
    {
        if (invisibilityCoroutine != null) StopCoroutine(invisibilityCoroutine);
        invisibilityCoroutine = StartCoroutine(InvisibilityRoutine(duration));
    }

    IEnumerator InvisibilityRoutine(float time)
    {
        isInvisible = true;
        Color c = sr.color;
        c.a = 0.3f;
        sr.color = c;
        Debug.Log("隱形開始！");

        yield return new WaitForSeconds(time);

        isInvisible = false;
        c.a = 1f;
        sr.color = c;
        Debug.Log("隱形結束！");
    }
}