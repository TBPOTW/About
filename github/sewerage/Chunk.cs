using UnityEngine;

public class Chunk : MonoBehaviour
{
    public Transform begin, end;

    private void Awake()
    {
        foreach (Light lamp in GetComponentsInChildren<Light>(true))
        {
            if (LampFlicker.IsTunnelLamp(lamp) && !lamp.TryGetComponent<LampFlicker>(out _))
                lamp.gameObject.AddComponent<LampFlicker>();
        }
    }
}
