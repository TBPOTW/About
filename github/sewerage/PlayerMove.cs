using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    public static PlayerMove instance; 
    private Rigidbody rb;
    public float distance = 2f; 
    public float speed = 5f;        
    private Quaternion quaternion;
    public float rotSpeed = 0.01f;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool isFlipping = false;
    private bool isFlipped = false;
    private AudioSource source; 
    [SerializeField] private float rotationTime;
    [SerializeField] private AudioClip step, flip;

    public bool IsFlipped => isFlipped;
    public bool IsMoving => isMoving;
    void Awake()
    {
        instance = this; 
    }
    void Start()
    {
        targetPosition = transform.position;
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
        source = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isMoving && !isFlipped && !isFlipping)
        {
            Vector3 nextTarget = transform.position + transform.forward * distance;
            nextTarget.z = transform.position.z; 
            StartCoroutine(MoveRoutine(nextTarget));
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(step);
        }

        if (Keyboard.current.qKey.wasPressedThisFrame && !isFlipped && !isFlipping)
        {
            quaternion = Quaternion.Euler(0f, -90f, 0f);
            StartCoroutine(RotRoutine(quaternion));
            isFlipped = true;
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(flip);
        }

        else if (Keyboard.current.qKey.wasPressedThisFrame && isFlipped && !isFlipping)
        {
            quaternion = Quaternion.Euler(0f, 90f, 0f);
            StartCoroutine(RotRoutine(quaternion));
            isFlipped = false;
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(flip);
        }
    }

    private IEnumerator MoveRoutine(Vector3 target)
    {
        isMoving = true;
        while (Vector3.Distance(transform.position, target) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target; 
        yield return new WaitForSeconds(0.5f);
        isMoving = false;
        // Adding step for odometer 
        OdometerManager.instance.AddStep();
    }

    private IEnumerator RotRoutine(Quaternion target)
    {
        isFlipping = true;
        while (transform.rotation != target)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, quaternion, rotationTime * rotSpeed);
            yield return null;
        }
        transform.rotation = target;
        isFlipping = false;
    }
}
