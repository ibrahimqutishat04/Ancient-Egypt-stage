using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class he : MonoBehaviour
{
  
    public int totalLives = 3; // ÅÌãÇáí ÇáÃÑæÇÍ
    private int currentLives;
    private bool isDead = false; // áãÚÑİÉ ÅĞÇ ßÇä ÇááÇÚÈ ãíÊ
    public Animator playerAnimator; // ÇáÃäãíÔä
    public GameObject[] souls; // ÇáÃÑæÇÍ ÇáÊí ÓÊÙåÑ ÚäÏ ÊáŞí ÇáÖÑÈÉ

    void Start()
    {
        currentLives = totalLives; // ÊÍÏíÏ ÚÏÏ ÇáÃÑæÇÍ ÚäÏ ÈÏÇíÉ ÇááÚÈÉ
        UpdateSoulsDisplay();
    }

    void UpdateSoulsDisplay()
    {
        for (int i = 0; i < souls.Length; i++)
        {
            if (i < currentLives)
                souls[i].SetActive(true); // ÅÙåÇÑ ÇáÑæÍ ÅĞÇ ßÇäÊ ãæÌæÏÉ
            else
                souls[i].SetActive(false); // ÅÎİÇÁ ÇáÑæÍ ÅĞÇ Êã ÇÓÊåáÇßåÇ
        }
    }

    public void TakeDamage()
    {
        if (isDead) return;

        currentLives--; // ÊŞáíá ÚÏÏ ÇáÃÑæÇÍ ÚäÏ ÊáŞí ÇáÖÑÈÉ
        UpdateSoulsDisplay();

        if (currentLives <= 0)
        {
            Die(); // ÅĞÇ äİÏÊ ÇáÃÑæÇÍ¡ íÊã ÇÓÊÏÚÇÁ æÙíİÉ ÇáãæÊ
        }
    }

    void Die()
    {
        isDead = true;
        playerAnimator.SetTrigger("Die"); // ÊäİíĞ ÇáÃäãíÔä ÇáÎÇÕ ÈÇáãæÊ
        // íãßä åäÇ Ãä ÊÖíİ ÃíÉ ÅÌÑÇÁÇÊ ÃÎÑì ãËá ÊÚØíá ÇáÍÑßÉ Ãæ ÅÖÇİÉ ÊÃËíÑÇÊ ÃÎÑì
    }

}
