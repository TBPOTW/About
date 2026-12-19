using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterMove : MonoBehaviour
{
    public ChangeActivityMonsterAI change;
    public GameObject screamerObunga;
    GameController gameController;
    Switcher switcher;
    flashlight fl;
    PlayerInteract player;
    Modes modes;
    soundManager sm;

    public Transform checpoint;
    public static int toPlayerChance;
    public MonsterAI monsterAI;
    bool isAnalysing = false;
    public bool isScreamed = false;

    public void Awake()
    {
        modes = FindObjectOfType<Modes>();
        Invoke("Move", 10f / (modes.returnMode())); // время между переходами
        gameController = FindObjectOfType<GameController>();
        switcher = FindObjectOfType<Switcher>();
        player = FindObjectOfType<PlayerInteract>();
        sm = FindObjectOfType<soundManager>();
        fl = FindObjectOfType<flashlight>();
    }
    private void Update()
    {
        if (isAnalysing)
        {
            if (!switcher.isLight() && player.isHide() && !fl.returnFlashActivity())
            {
                gameController.Live();
            }
            else
            {
                screamerObunga.SetActive(true);
                if (!isScreamed)
                {
                    screamSound();
                }
                Invoke("LoseGameControll", 0.7f);
            }
        }
    }
    public void screamSound()
    {
        sm.PlayScreamerSound();
        isScreamed = true;
    }
    private void Move()
    {
        int rend = Random.Range(3, 10);//выбираем время между переходами
        NextPoints nextPoints = checpoint.GetComponent<NextPoints>();
        checpoint = nextPoints.getNext(); // получаем следующую точку

        Vector3 direction = checpoint.position - transform.position;
        direction.y = 0f; // обнуляем компоненту Y для плоского вращения
        Quaternion rotation = Quaternion.LookRotation(direction); // определяем поворот
        transform.rotation = rotation; // поворачиваем объект в сторону следующей точки

        transform.position = checpoint.position; // телепорт на точку
        Invoke("Move", rend / (modes.returnMode())); // время между переходами

    }
    void Attack()
    {
        change.changeActivity(); // меняем активность
        monsterAI.reachedTarget1 = false;
        monsterAI.reachedTarget2 = false;
        monsterAI.onPoint2 = true;
        monsterAI.ToMove(); // движем врага к шкафу
        isAnalysing = true;
        Invoke("stopAnalyse", 5f);
    }
    void stopAnalyse()
    {
        isAnalysing = false;
    }
    public void LoseGameControll()
    {
        gameController.Lose(); // проигрыш
    }
}
