using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clock : MonoBehaviour
{
    int time = 0;
    public Text clockText;
    GameController gm;
    private void Awake()
    {
        gm = FindObjectOfType<GameController>();
        clockText = gameObject.GetComponent<Text>();
        InvokeRepeating("Timer", 60f, 60f);
    }
    public void Timer()
    {
        time++;
        clockText.text = time.ToString() + "AM";
        if (time == 7)
        {
            CancelInvoke();
            gm.Win();
        }
    }
}
