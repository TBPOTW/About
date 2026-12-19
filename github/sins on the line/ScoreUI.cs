using TMPro;
using UnityEngine;
using System.Collections;
public class ScoreUI : MonoBehaviour
{
    public static ScoreUI Instance;

    public TMP_Text scoreText;
    private Coroutine scoreRoutine;

    private AudioSource source;
    [SerializeField] private AudioClip addScore;

    private void Awake() => Instance = this;

    private void Start()
    {
        source = GetComponent<AudioSource>();

        if (Main.Instance.LevelType != GameLevelType.EndlessMode)
        {
            scoreText.text = "";
            scoreText.gameObject.SetActive(false);
            return;
        }
        scoreText.text = "SCORE: ";
        scoreText.gameObject.SetActive(true);
    }

    public void AnimateScore(float from, float to)
    {
        if (scoreRoutine != null)
            StopCoroutine(scoreRoutine);

        scoreRoutine = StartCoroutine(ScoreAnimation(from, to));
    }

    IEnumerator ScoreAnimation(float from, float to)
    {
        float duration = 0.4f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            // easing (м€гка€ остановка)
            progress = Mathf.SmoothStep(0, 1, progress);

            int value = Mathf.RoundToInt(Mathf.Lerp(from, to, progress));
            scoreText.text = $"SCORE: {value}";
            source.PlayOneShot(addScore);

            yield return null;
        }

        scoreText.text = $"SCORE: {to}";
    }
}
