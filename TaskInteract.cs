using UnityEngine;

public class TaskInteract : MonoBehaviour
{
    // 注意：這裡已經沒有 taskWindow 了，因為我們不需要它了

    private bool isPlayerInRange = false;

    void Update()
    {
        // 當玩家在範圍內 + 按下空白鍵
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.Space))
        {
            // 直接呼叫總管：給我一個隨機任務！
            if (TaskManager.instance != null)
            {
                TaskManager.instance.OpenRandomTask();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            Debug.Log("按空白鍵解隨機任務");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }
}