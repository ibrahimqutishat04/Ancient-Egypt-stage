using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class BindGlobalBrightness : MonoBehaviour
{
    void Awake()
    {
        var slider = GetComponent<Slider>();
        var gb = GlobalBrightness.Instance ?? FindObjectOfType<GlobalBrightness>();
        if (gb != null) gb.BindSlider(slider);
    }
}