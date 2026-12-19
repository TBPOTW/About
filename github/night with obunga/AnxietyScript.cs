using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnxietyScript : MonoBehaviour
{
    float anxiety = 0f;
    Switcher switcher;
    TabController tabController;
    GameController gameController;
    MonsterMove monster;
    bool hasDied;
    private void Start()
    {
        hasDied = false;
        switcher = FindObjectOfType<Switcher>();
        tabController = FindObjectOfType<TabController>();
        gameController = FindObjectOfType<GameController>();
        monster = FindObjectOfType<MonsterMove>();
        addAnxiety();
    }
    private void Update()
    {
        if (anxiety < 0) anxiety = 0f;

        if (anxiety >= 100)
        {
            anxiety = 100f;
            if (!hasDied)
            {
                monster.screamerObunga.SetActive(true);
                if (!monster.isScreamed)
                {
                    monster.screamSound();
                    monster.isScreamed = true;
                }
                gameController.Lose();
                hasDied = true;
            }
        }
    }
    private void addAnxiety()
    {
        if (switcher.isLight()) // если включен свет
        {
            if (tabController.isOpen()) // если игрок смотрит на камеры
                anxiety -= 5f;
            else
                anxiety -= 3f;
            
        }
        else if (!switcher.isLight()) // если свет отключен
        {
            anxiety += 2f;
        }
        Invoke("addAnxiety", 1f);
    }
    public float returnAnxiety()
    {
        return anxiety;
    }
}
