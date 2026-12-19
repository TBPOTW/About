using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    public static PlayerInteract instance; 
    private AudioSource source;
    [SerializeField] private Light flashlight;
    [SerializeField] private float lightIntensity; 
    [SerializeField] private float time; 
    [SerializeField] private AudioClip flash;
    private bool isChanging;
    private Coroutine flashRoutine;
    public Coroutine FlashRoutine => flashRoutine;
    void Awake()
    {
        instance = this; 
    }
    private void Start()
    {
        flashlight.intensity = 0f;
        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame) 
            NotMovingManager.instance.SpawnEnemy();
        if (Keyboard.current.fKey.wasPressedThisFrame && !isChanging)
        {
            source.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            source.PlayOneShot(flash);
            flashRoutine = StartCoroutine(FlashLightRoutine(0f, lightIntensity, time));
        }
    }

    IEnumerator FlashLightRoutine(float start, float end, float time)
    {
        isChanging = true;
        flashlight.intensity = start; 
        float t = 0f; 
        while (t < time)
        {
            t += Time.deltaTime;
            float percentageComplete = t / time;
            flashlight.intensity = Mathf.Lerp(start, end, percentageComplete);
            yield return null; 
        }
        flashlight.intensity = end; 
        t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float percentageComplete = t / time;
            flashlight.intensity = Mathf.Lerp(end, start, percentageComplete);
            yield return null; 
        }
        isChanging = false;
        flashRoutine = null;
    }
    public void Die()
    {
        Debug.Log("You are dead :(");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Spider"))
        {
            other.GetComponent<SpiderTrigger>().spider.Attack(); 
            Destroy(other.GetComponent<SpiderTrigger>().gameObject, 3f);
        }
    }

}
