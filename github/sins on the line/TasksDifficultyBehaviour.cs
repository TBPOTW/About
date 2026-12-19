using UnityEngine;

using UnityEngine;

public class TasksDifficultyBehaviour : MonoBehaviour
{
    public static TasksDifficultyBehaviour Instance;

    [SerializeField] private TaskDifficultySettings[] settings;

    private int npcCount;
    private float progress; // 0..1 — общая сложность

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void GrowDifficulty(int npcCounter)
    {
        // каждые 3 NPC увеличиваем прогресс сложности
        if (npcCounter % 3 != 0)
            return;

        progress += 0.1f;
        progress = Mathf.Clamp01(progress);
    }

    public float GetTaskTime(NpcType type)
    {
        TaskDifficultySettings setting = System.Array.Find(
            settings, s => s.taskType == type
        );

        if (setting == null)
            return 0f;

        float curveValue = setting.difficultyCurve.Evaluate(progress);
        return Mathf.Lerp(setting.startTime, setting.minTime, curveValue);
    }
}


[System.Serializable]
public class TaskDifficultySettings
{
    public NpcType taskType;

    public float startTime;
    public float minTime;

    public AnimationCurve difficultyCurve;
}
