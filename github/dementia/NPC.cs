using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPC : SoundManager
{
    private float timer = 0;
    public float waitTime = 0f;
    public string dialogueKey;
    public List<Transform> points;
    private Transform curPoint;
    private NavMeshAgent agent;
    private Animator anim;
    private SmoothRotation sr;
    private AudioSource audS => GetComponent<AudioSource>();
    //public string dialogueKey = "";

    public bool isWalking = false, isWalkingContinued = true, isCanTalking = true;
    private void Start()
    {
        if (isWalking)
            agent = GetComponent<NavMeshAgent>(); // Hash navMesh
        anim = GetComponent<Animator>(); // Hash Animator
        //sr = FindObjectOfType<SmoothRotation>(); // ����������� �������� �� ������ ��� ��������� � �����
        sr = this.GetComponent<SmoothRotation>(); // ����������� �������� �� ������ ��� ��������� � �����

        if (points.Count > 0)
            curPoint = points[0]; // ���������� ���� � 1 �����
        if (isWalking) 
            agent.SetDestination(curPoint.position); // ���������� � ������ �����
    }
    private void Update()
    {
        if (isWalkingContinued) continueWalk();

        if (isWalking) // ���� �����
        {
            if (agent.remainingDistance <= agent.stoppingDistance) // If NPC is went
            {
                NPCWait(); // wait for 10 seconds     
                anim.SetBool("isWalk", false); // Change to idle anim
            }
            else
            {
                if (!agent.isStopped)
                {
                    anim.SetBool("isWalk", true); // Change to walk anim
                    if (!audS.isPlaying) audS.Play(); // start steps audio
                }
                else anim.SetBool("isWalk", false); // Change to idle anim
            }
        }
    }
    private void NPCWait() // ���������� ������ ���, ��� ��������� �����
    {
        timer += Time.deltaTime;
        // transform.rotation = curPoint.rotation;
        if (!sr.isTalking)
            transform.rotation = Quaternion.Euler(0, curPoint.localRotation.eulerAngles.y, 0);
        if (timer >= waitTime)
        {
            curPoint = points[Random.Range(0, points.Count)];
            agent.SetDestination(curPoint.transform.position); // ���������� � ����� 
            timer = 0;
        }
    }
    public void long_wait() // ���� ����� ������� ���������� � �����
    {
        if (isWalking) // ���� NPC �����
        { 
            agent.isStopped = true;  // ���������������
            isWalkingContinued = false; // ������� �� ������
            anim.SetBool("isWalk", false); // �������� �����
        }
    }
    public void continueWalk() // ������������ ����� ������� � �����
    {
        if (isWalking)
        {
            agent.isStopped = false; // ���������� ����
            sr.isTalking = false; // ������ �� ������� �� ������
        }
    }
}
