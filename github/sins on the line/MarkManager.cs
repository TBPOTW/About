using UnityEngine;

public class MarkManager : MonoBehaviour
{
    public static MarkManager Instance;

    [SerializeField] private MarkData markData;

    private void Awake() => Instance = this; 

    public char CountFinalMark(float score, float accuracy)
    {
        // сигмоидная нормализация score в диапазон 0..1
        float k = 0.001f; // коэффициент крутизны, можно регулировать под баланс
        float normalized = 1f / (1f + Mathf.Exp(-k * score));

        // перевод в базовый ранг 0..5
        int baseRank = Mathf.RoundToInt(normalized * 5f);

        // финальный ранг с модификатором от аккуратности
        int finalRank = Mathf.Clamp(baseRank + AccuracyModifier(accuracy), 0, 5);

        // возвращаем букву
        return markData.marks[finalRank];
    }

    private int AccuracyModifier(float accuracy)
    {
        if (accuracy >= 0.85)
            return 1;
        else if (accuracy >= 0.60)
            return 0;
        else if (accuracy >= 0.40)
            return -1;
        else 
            return -2;
    }
}
