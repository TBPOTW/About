using System.Collections;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    private const float MinimumInterval = 4f;
    private const float MaximumInterval = 10f;
    private const float DimSeconds = 0.18f;
    private const float RecoverySeconds = 0.22f;
    private const float SpawnRiseSeconds = 0.25f;
    private const float SpawnFadeSeconds = 0.45f;
    private const float SpawnPeakMultiplier = 3f;

    // Chunks clone a live scene object, so the authored intensity must survive a mid-flicker clone.
    [SerializeField, HideInInspector] private float normalIntensity = -1f;
    private Light lamp;
    [SerializeField, HideInInspector] private AudioSource flickSource;
    private Coroutine flickerRoutine;

    internal static bool IsTunnelLamp(Light light)
    {
        return light.type == LightType.Spot && Vector3.Dot(light.transform.forward, Vector3.down) >= 0.9f;
    }

    private void Awake()
    {
        lamp = GetComponent<Light>();
        if (normalIntensity < 0f)
            normalIntensity = lamp.intensity;
    }

    private void OnEnable()
    {
        lamp.intensity = normalIntensity;
        flickerRoutine = StartCoroutine(Flicker(false));
    }

    private void OnDisable()
    {
        if (flickerRoutine != null)
            StopCoroutine(flickerRoutine);
        lamp.intensity = normalIntensity;
    }

    internal void PlaySpawnBurst()
    {
        if (!isActiveAndEnabled)
            return;

        StopCoroutine(flickerRoutine);
        flickerRoutine = StartCoroutine(Flicker(true));
    }

    private IEnumerator Flicker(bool spawnBurst)
    {
        var dim = new WaitForSeconds(DimSeconds);
        var recovery = new WaitForSeconds(RecoverySeconds);
        if (spawnBurst)
        {
            for (int pulse = 0; pulse < 2; pulse++)
            {
                lamp.intensity = normalIntensity * (1.5f + pulse * 0.75f);
                yield return recovery;
                lamp.intensity = normalIntensity * 0.05f;
                PlayFlick(0.65f);
                yield return dim;
            }

            yield return FadeTo(normalIntensity * SpawnPeakMultiplier, SpawnRiseSeconds);
            yield return FadeTo(normalIntensity, SpawnFadeSeconds);
        }

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(MinimumInterval, MaximumInterval));
            for (int pulse = 0; pulse < 2; pulse++)
            {
                lamp.intensity = normalIntensity * 0.2f;
                PlayFlick(0.4f);
                yield return dim;
                lamp.intensity = normalIntensity;
                yield return recovery;
            }
        }
    }

    private IEnumerator FadeTo(float target, float seconds)
    {
        float startIntensity = lamp.intensity;
        float startTime = Time.time;
        while (Time.time - startTime < seconds)
        {
            lamp.intensity = Mathf.Lerp(startIntensity, target, (Time.time - startTime) / seconds);
            yield return null;
        }

        lamp.intensity = target;
    }

    private void PlayFlick(float volume)
    {
        TunnelAudio clips = TunnelAudio.Clips;
        if (!clips || !clips.Flick)
            return;

        if (!flickSource)
        {
            flickSource = gameObject.AddComponent<AudioSource>();
            flickSource.playOnAwake = false;
            flickSource.spatialBlend = 1f;
            flickSource.dopplerLevel = 0f;
            flickSource.rolloffMode = AudioRolloffMode.Linear;
            flickSource.minDistance = 4f;
            flickSource.maxDistance = 16f;
        }
        flickSource.pitch = Random.Range(0.9f, 1.1f);   
        flickSource.PlayOneShot(clips.Flick, volume);
    }
}
