using System.Collections;
using UnityEngine;

public class NotLooking : MonoBehaviour
{
    [SerializeField] private PlayerMove player;
    [SerializeField] private float distance;
    [SerializeField] private float startSecs;
    [SerializeField] private Transform restartPos; 
    [SerializeField] private AudioClip step;

    private AudioSource source;
    private Coroutine moveRtn;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void Start()
    {
        transform.position = restartPos.position;
    }

    private void Update()
    {
        if (!player.IsFlipped && moveRtn == null)
        {
            moveRtn = StartCoroutine(moveRoutine(startSecs));
        }
        else if (player.IsFlipped && player.GetComponent<PlayerInteract>().FlashRoutine != null)
        {
            // Если игрок слишком далеко, то респавна не просиходит
            if (Mathf.Abs(transform.position.x - player.transform.position.x) > 4.5f) 
                return;
            
            if (moveRtn != null)
                StopCoroutine(moveRtn);
            moveRtn = null;
            transform.position = restartPos.position;
        }
    } 

    IEnumerator moveRoutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        Move();

        if (seconds / 2 < 0.25f)
            seconds = 0.25f;
        moveRtn = StartCoroutine(moveRoutine(seconds / 2));
    }

    private void Move()
    {
        transform.position += transform.forward * distance;
        source.pitch = Random.Range(0.9f, 1.1f);
        source.PlayOneShot(step);
    }
}
