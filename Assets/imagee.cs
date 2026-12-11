using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class ImageSwitcher : MonoBehaviour
{
    public Image targetImage;   // «·’Ê—… «· Ì ”Ì „  €ÌÌ—Â«
    public Slider slider;       // «·‹ Slider «·–Ì ”Ì „ ≈ŸÂ«—Â ⁄‰œ «·÷€ÿ
    public Sprite firstImage;   // «·’Ê—… «·√Ê·Ï

    // œ«·… · €ÌÌ— «·’Ê—… ⁄‰œ «·÷€ÿ
    public void SwitchImage()
    {
        // ≈–« ﬂ«‰  «·’Ê—… „—∆Ì…° ‰ﬁÊ„ »≈Œ›«∆Â« Ê⁄—÷ «·‹ Slider
        if (targetImage.enabled)
        {
            targetImage.enabled = false; // ≈Œ›«¡ «·’Ê—…
            slider.gameObject.SetActive(true); // ≈ŸÂ«— «·‹ Slider
        }
        else
        {
            targetImage.enabled = true;  // ≈ŸÂ«— «·’Ê—…
            slider.gameObject.SetActive(false); // ≈Œ›«¡ «·‹ Slider
        }
    }
}