using UnityEngine;

public class TaskManager : MonoBehaviour
{
    public static TaskManager instance; // 單例模式，讓箱子容易找到我

    [Header("任務池 (把所有小遊戲視窗拖進來)")]
    public GameObject[] allTaskPanels; // 陣列：可以放無限多個任務

    // 紀錄目前是否有任務正在進行 (避免玩家一直狂按空白鍵開新視窗)
    public bool isTaskActive = false;

    void Awake()
    {
        instance = this;
    }

    // --- 主要功能：隨機開一個任務 ---
    public void OpenRandomTask()
    {
        // 如果已經有任務在開著，就不能再開新的
        if (isTaskActive) return;

        // 1. 隨機選一個號碼 (0 ~ 數量-1)
        int randomIndex = Random.Range(0, allTaskPanels.Length);

        // 2. 取得那個任務視窗
        GameObject selectedTask = allTaskPanels[randomIndex];

        // 3. 打開它！
        // (因為你的 MathGame 和 MemoryGame 都有寫 OnEnable 自動重置，所以直接打開就會是新局)
        selectedTask.SetActive(true);
        isTaskActive = true;

        Debug.Log("隨機出現了任務：" + selectedTask.name);
    }

    // --- 給小遊戲呼叫：任務結束了 ---
    public void CloseTask(GameObject taskPanel)
    {
        taskPanel.SetActive(false);
        isTaskActive = false; // 解鎖，允許再開下一個任務
    }
}