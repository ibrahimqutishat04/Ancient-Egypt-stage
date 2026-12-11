using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class soundm : MonoBehaviour
{
    public Button muteButton;  // ÒÑ ÇáãíæÊ
    public Image muteButtonImage;  // ÕæÑÉ ÒÑ ÇáãíæÊ
    public Sprite muteSprite;  // ÕæÑÉ ÇáãíæÊ
    public Sprite unmuteSprite;  // ÕæÑÉ ÇáÕæÊ ÇáÚÇÏí
    private bool isMuted = false;  // ÍÇáÉ ÇáãíæÊ

    void Start()
    {
        // ÅÖÇİÉ ÍÏË ÚäÏ ÇáÖÛØ Úáì ÇáÃÒÑÇÑ
        Button[] buttons = FindObjectsOfType<Button>();
        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(() => PlayClickSound());
        }

        // ÅÖÇİÉ ÍÏË ÚäÏ ÇáÖÛØ Úáì ÒÑ ÇáãíæÊ
        if (muteButton != null)
        {
            muteButton.onClick.AddListener(ToggleMute);
        }
    }

    void PlayClickSound()
    {
        // ÊÔÛíá ÇáÕæÊ ÚäÏ ÇáäŞÑ Úáì ÇáÃÒÑÇÑ¡ ÅĞÇ áã íßä ÇáãíæÊ ãİÚáğÇ
        if (!isMuted)
        {
            // íãßä æÖÚ ÇáßæÏ åäÇ áÊÔÛíá ÇáÕæÊ ÚäÏ ÇáÖÛØ Úáì ÇáÒÑ
            // ÅĞÇ ßÇä áÏíß ÃßËÑ ãä AudioSource İí ÇáãÔåÏ¡ íãßäß åäÇ ÊÍÏíÏ ÊÔÛíá ÇáÕæÊ ãä Ãí ãÕÏÑ ÊÑÛÈ İíå
        }
    }

    // ÏÇáÉ áÊÈÏíá ÇáãíæÊ
    void ToggleMute()
    {
        isMuted = !isMuted;  // ÇáÊÈÏíá Èíä ÇáãíæÊ æÛíÑ ÇáãíæÊ

        if (isMuted)
        {
            // ÅĞÇ ßÇä ãíæÊ¡ Şã ÈÅíŞÇİ ÌãíÚ ÇáÃÕæÇÊ İí ÇááÚÈÉ
            AudioListener.pause = true;  // ÅíŞÇİ ÇáÕæÊ ÈÇáßÇãá İí ÇááÚÈÉ
            if (muteButtonImage != null && muteSprite != null)
            {
                muteButtonImage.sprite = muteSprite;  // ÊÛííÑ ÕæÑÉ ÇáÒÑ Åáì ÕæÑÉ ÇáãíæÊ
            }
        }
        else
        {
            // ÅĞÇ áã íßä ãíæÊ¡ Şã ÈÅÚÇÏÉ ÊÔÛíá ÇáÃÕæÇÊ İí ÇááÚÈÉ
            AudioListener.pause = false;  // ÅÚÇÏÉ ÊÔÛíá ÇáÕæÊ
            if (muteButtonImage != null && unmuteSprite != null)
            {
                muteButtonImage.sprite = unmuteSprite;  // ÊÛííÑ ÕæÑÉ ÇáÒÑ Åáì ÕæÑÉ ÇáÕæÊ ÇáÚÇÏí
            }
        }
    }
}