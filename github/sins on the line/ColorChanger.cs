using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    public Color startColor;
    [SerializeField] private Color targetColor;
    [HideInInspector] public bool isTimerStarted = false;
    public float k = 1;
    private float duration;
    public float Duration => duration;
    private float t = 0f;
    public float T => t;
    private SpriteRenderer rend;

    private Npc me;
    private void Start()
    {
        me = GetComponent<Npc>();
        rend = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (isTimerStarted)
            Timer(duration);
        else
            StopColoring();
    }

    private void Timer(float _duration)
    {
        if (t < 1f)
        {
            t += k * (Time.deltaTime / _duration); // Увеличиваем прогресс во времени
            rend.color = Color.Lerp(startColor, targetColor, t); // Плавный переход цвета
        }
        else
        {
            SetStateTimer(false); // Останавливаем таймер, когда переход завершён
            if (!me.isGone)
            {
                me.GoAway();
                NpcManager.Instance.SetNpcInteractable(me, false);
                NpcManager.Instance.AddAllServicedCounter();

                if (me.GenType == NpcGeneralType.Plot && NpcSpawner.Instance.PlotNpcIndex >= 7)
                    NpcManager.Instance.AllNpcsServiced();
            }
        }
    }
    public void StartColoring(float _duration)
    {
        SetStateTimer(true);
        duration = _duration;
    }

    public void StopColoring()
    {
        t = 0;
        SetStateTimer(false);
        rend.color = startColor;
    }
    public void SetStateTimer(bool state) => isTimerStarted = state;
}
