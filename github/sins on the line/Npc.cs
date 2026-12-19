using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Npc : MonoBehaviour
{
    [Header("Types")]
    public NpcGeneralType GenType;
    public NpcType type;

    [Header("Links")]
    private NavMeshAgent agent;
    private Animator anim;
    private SpriteRenderer sprite;

    [Header("General values/amounts")]
    [SerializeField] private float waitTime; // идет за игроком это время
    [SerializeField] private float patientTime; // ждет у кассы это время
    [SerializeField] private ParticleSystem angerEffect;
    [SerializeField] private GameObject interactСlue;
    public bool isGone;

    [Header("Specific values/amounts")]
    public string myArea = "";
    public string dialogueKey = "";
    public CashRegisterInteract cash;
    private bool isLeadServed = false;
    private bool isWaited = false;
    private Transform lastTarget;
    private Transform target = null;
    private Transform cashTarget;
    private NpcPatient patient;

    [Header("Expression-bodied property")]
    [HideInInspector] public string MyArea => myArea;
    public ParticleSystem AngerEffect => angerEffect;

    [Header("Skins")]
    public SpriteRenderer characterSkin;
    [SerializeField] private List<Sprite> characterSkins;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        patient = GetComponent<NpcPatient>();
        ChangeStateClue(true);
        if (GenType == NpcGeneralType.Classic && type == NpcType.Lead)
            myArea = AreasRandomizer.Instance.ChooseRandomArea();
        isGone = false;
    }
    private void Update()
    {
        GoToTarget();
        NeedableToGo();
        ChangeStoppingDistance();

        if (agent.remainingDistance <= agent.stoppingDistance)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
            {
                anim.SetBool("isWalk", false);

                if (type == NpcType.Crowd) // Если NPC в толпе
                    ChangeTargetPoint();   // То после прибытия меняем ему цель на рандомную

                else if (type != NpcType.Lead && !isWaited) // если нпс не ищет отдел, то как обычно и 
                    StartWaiting();                    // если не ждал у кассы еще, то начинает ждать
                else // если нпс ищет отдел, то StartWaiting() начинается только если его target - касса
                {
                    if (target != null && target.tag == "CashTarget" && !isWaited) // если не ждал у кассы еще, то начинает ждать
                    {
                        StartWaiting();
                    }
                }
            }
        }
    }

    public void ChangeTargetPoint() // For crowd
    {
        var points = NpcManager.Instance.PointsForCrowd;
        var trg = points[Random.Range(0, points.Count)].transform;
        SetTarget(trg);
    }

    public void ChangeStateClue(bool state)
    {
        if (interactСlue != null)
            interactСlue.SetActive(state);
    }

    public void SetTarget(Transform _target)
    {
        // запоминаем точку к которой подходил нпс
        lastTarget = target;

        target = _target;
        if (target == null)
            return;
        
        if (_target.TryGetComponent(out CashRegTarget cash))
            cashTarget = cash.transform;
        else if (_target.TryGetComponent(out ServiceYourselfTarget service))
            cashTarget = service.transform;

        //agent.SetDestination(target.position);
    }
    
    public void GoToTarget()
    {
        if (target == null)
            return;
        
        agent.SetDestination(target.position);
        anim.SetBool("isWalk", true);
    }
    
    public void StartWaitingForTask()
    {
        GetComponent<ColorChanger>().StartColoring(waitTime);
        angerEffect.Play();
    }

    public void StartWaiting()
    {
        GetComponent<ColorChanger>().StartColoring(patientTime);
        angerEffect.Play();
    }

    public void StopWaiting()
    {
        isWaited = true;
        GetComponent<ColorChanger>().StopColoring();
        angerEffect.Stop();
    }
   
    public void NeedableToGo()
    {
        if (type == NpcType.Lead)
        {
            if (target == PlayerInteract.Instance && !patient.IsTimerOn)
            {
                patient.StartTimer();
            }
            if (lastTarget != null && !patient.IsTimerOn)
                GoAway();
        }
    }
    
    public void GoAway() // отправляем нпс к спавн точке
    {
        if (angerEffect != null)
            angerEffect.Stop();

        if (cashTarget != null && cashTarget.TryGetComponent(out CashRegTarget cash))
            cash.isFree = true;
        else if (cashTarget != null && cashTarget.TryGetComponent(out ServiceYourselfTarget service))
            service.SetFree(true);

        switch (type)
        {
            case NpcType.Lead:
                NpcManager.Instance.isVignetteIncrActive = false; // отключаем эффект виньетки по бокам
                if (CameraShakeController.Instance.IsShaking)
                    CameraShakeController.Instance.StopShake();
                ShowAreasManager.Instance.RemoveArea(myArea);
                StartCoroutine(GoAwayAfterXSec(5));
                break;
            default:
                StartCoroutine(GoAwayAfterXSec(0));
                break;
        }
        isGone = true;
    }
    
    public void ChooseRandomSkin()
    {
        var rndSkin = Random.Range(0, characterSkins.Count);
        characterSkin.sprite = characterSkins[rndSkin];
        sprite.sprite = characterSkin.sprite;
    }

    private void ChangeStoppingDistance()
    {
        if (target != null && target.tag == "Player")
        {
            agent.stoppingDistance = 1.5f;
        } 
        else
        {
            agent.stoppingDistance = 0f;
        }
    }

    IEnumerator GoAwayAfterXSec(float x)
    {
        if (type == NpcType.Lead && !isLeadServed)
        {
            x = 0;
            if (!isGone)
            {
                NpcManager.Instance.AddAllServicedCounter();
                if (GenType == NpcGeneralType.Plot)
                    ProgressUI.Instance.AddProgress(false);
            }
        }

        yield return new WaitForSeconds(x);
        if (NpcSpawner.Instance.SpawnPosition != null)
            SetTarget(NpcSpawner.Instance.SpawnPosition);
        anim.SetBool("isWalk", true);
    }
    
    int cnt = 0;
    private void OnTriggerEnter(Collider other)
    {
        if (type == NpcType.Lead && other.name == myArea) // когда доводишь нпс до нужного отдела
        {
            cnt++;
            if (GenType == NpcGeneralType.Plot && cnt == 1)
            {
                Debug.Log(cnt + " Added progress");
                ProgressUI.Instance.AddProgress();
            }

            ShowAreasManager.Instance.RemoveArea(myArea);
            NpcManager.Instance.isVignetteIncrActive = false; // отключаем эффект виньетки по бокам
            if (CameraShakeController.Instance.IsShaking)
                CameraShakeController.Instance.StopShake();

            SetTarget(null);
            GetComponentInChildren<SpriteRenderer>().color = GetComponent<ColorChanger>().startColor;
            GetComponent<ColorChanger>().enabled = false;
            patient.StopTimer();
            if (!isLeadServed)
            {
                NpcManager.Instance.AddGoodServicedCounter(); // Игрок обслужил NPC
                isLeadServed = true;
            }
            GoAway();

            if (GenType == NpcGeneralType.Plot && NpcSpawner.Instance.PlotNpcIndex >= 7) // Все plot npc обслужены
            {
                NpcManager.Instance.AllNpcsServiced();
            }
        }

        if (other.tag == "Spawn")
        {
            if (isGone == true)
                Destroy(gameObject);
        }
    }
}
public enum NpcGeneralType
{
    Plot,
    Classic
}

public enum NpcType
{
    Lead,
    SelfService,
    Talk,
    Crowd
}