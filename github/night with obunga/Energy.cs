using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Energy : MonoBehaviour
{
    float energy;
    bool isCharge, played = false;
    public Text chargeText;
    Modes modes;
    soundManager sm;
    void Start()
    {
        chargeText.gameObject.SetActive(false);
        isCharge = false;
        energy = 1000f;
        modes = FindObjectOfType<Modes>();
        sm = FindObjectOfType<soundManager>();
    }
    void Update()
    {
        chargeText.text = Mathf.Round(energy / 10) + "%";
        if (energy > 0) 
            energy -= Time.deltaTime * 5 * modes.returnMode();
        if (energy < 998f && isCharge)
            energy += Time.deltaTime * 25 * modes.returnMode() / 2;
        if (energy < 0)
        {
            energy = 0f;
            if (played == false)
            {
                sm.PlayLightOffSound();
                played = true;
            }
        }
    }
    public void ChargeOn()
    {
        isCharge = true;
    } 
    public void ChargeOff()
    {
        isCharge = false;
    }
    public float returnEnergy()
    {
        return energy;
    }
}
