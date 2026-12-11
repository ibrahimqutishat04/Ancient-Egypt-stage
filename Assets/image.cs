using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageManager : MonoBehaviour
{
    public Image imageToChange;  // ÇáÕæÑÉ ÇáÊí ÓíÊã ÊÛííÑåÇ
    public Sprite firstImage;    // ÇáÕæÑÉ ÇáÃæáì
    public Sprite secondImage;   // ÇáÕæÑÉ ÇáËÇäíÉ

    private bool isFirstImage = true;  // ÍÇáÉ ÇáÕæÑÉ ÇáÍÇáíÉ

    public void ToggleImage()
    {
        isFirstImage = !isFirstImage;  // ÇáÊÈÏíá Èíä ÇáÕæÑ

        if (isFirstImage)
        {
            imageToChange.sprite = firstImage;  // ÊÚííä ÇáÕæÑÉ ÇáÃæáì
        }
        else
        {
            imageToChange.sprite = secondImage;  // ÊÚííä ÇáÕæÑÉ ÇáËÇäíÉ
        }

        // ÅíŞÇİ ÇáÕæÊ İí ÇááÚÈÉ ÚäÏ ÊÈÏíá ÇáÕæÑÉ
        AudioListener.pause = true;  // ÅíŞÇİ ÇáÕæÊ ÈÇáßÇãá İí ÇááÚÈÉ
    }

    // ÏÇáÉ áÅáÛÇÁ ÇáãíæÊ æÅÚÇÏÉ ÊÔÛíá ÇáÕæÊ
    public void UnmuteAudio()
    {
        AudioListener.pause = false;  // ÅÚÇÏÉ ÊÔÛíá ÇáÕæÊ
    }
}
