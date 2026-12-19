using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class Monster : SoundManager
{
    public static Monster Instance;
    public List<GameObject> pointsStreet, pointsShop;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        TeleportToPoint();
    }

    public void TeleportToPoint()
    {
        playSound(sounds[0], k: 3);

        // teleport monster to random point by position
        int rnd = Random.Range(0, pointsShop.Count);
        if (PlayerInteract.Instance.PlayerPosition == "Shop")
            transform.position = new Vector3(pointsShop[rnd].gameObject.transform.position.x, pointsShop[rnd].transform.position.y + 1, pointsShop[rnd].transform.position.z);
        else
            transform.position = new Vector3(pointsStreet[rnd].gameObject.transform.position.x, pointsStreet[rnd].transform.position.y + 1, pointsStreet[rnd].transform.position.z);
    }
}
