using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OdometerUI : MonoBehaviour
{
    public Slider odoSlider;
    public TextMeshProUGUI odoText;

    void Update()
    {
        odoSlider.value = OdometerManager.instance.Path;
        odoText.text = $"{(odoSlider.value)}m";
    }
}
