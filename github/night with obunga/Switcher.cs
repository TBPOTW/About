using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switcher : MonoBehaviour
{
    PlayerInteract player;
    Energy _energy;
    bool isInteractable, f;
    public GameObject _light;
    soundManager sm;
    private void Start()
    {
        _energy = FindObjectOfType<Energy>();
        player = FindObjectOfType<PlayerInteract>();
        sm = FindObjectOfType<soundManager>();
        isInteractable = false;
        f = false;
    }
    private void Update()
    {
        if (isInteractable)
        {
            if (Input.GetKeyDown(KeyCode.E) && _energy.returnEnergy() > 0)
            {
                if (f)
                {
                    _light.SetActive(false);
                    f = false;
                }
                else
                {
                    _light.SetActive(true);
                    f = true;
                }
                sm.PlayFlashLghtSound();
            }
        }
        if (_energy.returnEnergy() <= 0) _light.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isInteractable = true;
            f = true;
            player.interactText.text = "PRESS E TO INTERACT";
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            isInteractable = false;
            f = false;
            player.interactText.text = "";
        }
    }
    public bool isLight()
    {
        return _light.activeSelf;
    }
}
