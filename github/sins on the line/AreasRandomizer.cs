using System.Collections.Generic;
using UnityEngine;

public class AreasRandomizer : MonoBehaviour
{
    public static AreasRandomizer Instance;

    public List<AreaClass> Areas;

    private void Awake() => Instance = this;

    public string ChooseRandomArea()
    {
        int totalWeight = 0;

        foreach (var d in Areas)
            totalWeight += d.weight;

        int rnd = Random.Range(0, totalWeight);

        foreach (var d in Areas)
        {
            rnd -= d.weight;
            if (rnd < 0)
                return d.name;
        }

        return Areas[0].name;
    }
}

[System.Serializable]
public class AreaClass
{
    public string name;
    public int weight;
}
