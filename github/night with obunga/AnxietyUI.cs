using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnxietyUI : MonoBehaviour
{
    public Text AnxietyText;
    AnxietyScript anxietyScr;
    private void Start()
    {
        anxietyScr = FindObjectOfType<AnxietyScript>();
    }
    private void Update()
    {
        chooseColor();
        AnxietyText.text = "FEAR: " + anxietyScr.returnAnxiety();
    }
    public void chooseColor()
    {
        if (anxietyScr.returnAnxiety() >= 80f)
        {
            AnxietyText.color = Color.red;
        }
        else if (anxietyScr.returnAnxiety() >= 50f)
        {
            AnxietyText.color = Color.yellow;
        }
        else
        {
            AnxietyText.color = Color.white;
        }
    }
}
