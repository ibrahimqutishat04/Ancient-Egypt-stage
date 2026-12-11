using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class hh : MonoBehaviour
{
[Header("Health Settings")]
    public int maxHearts = 3;
private int currentHearts;

[Header("UI References")]
public Image[] heartImages;
public Sprite fullHeart;

[Header("Animation")]
public Animator animator;

private bool isDead = false;

private void Start()
{
    currentHearts = maxHearts;
    UpdateHeartsUI();
}

public void TakeDamage(int amount)
{
    if (isDead) return;

    currentHearts -= amount;
    if (currentHearts < 0)
        currentHearts = 0;

    UpdateHeartsUI();

    if (currentHearts == 0)
    {
        Die();
    }
}

private void Die()
{
    isDead = true;
    animator.SetTrigger("die");
    StartCoroutine(WaitAndLoadGameOver());
}

private IEnumerator WaitAndLoadGameOver()
{
    yield return new WaitForSeconds(3.5f); // æÞÊ ÇáÇäÊÙÇÑ ÈÚÏ ÇáãæÊ (Øæá ÇáÃäíãíÔä)
    SceneManager.LoadScene("GameOver");     // ÊÃßÏ Ãä ÇÓã ÇáãÔåÏ "GameOver" æãæÌæÏ Ýí Build Settings
}

private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("health"))
    {
        TakeDamage(1);
    }
}

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            Animator anim = heartImages[i].GetComponent<Animator>();

            if (i < currentHearts)
            {
                // ÚÑÖ ÇáÞáÈ ÇáããÊáÆ
                heartImages[i].sprite = fullHeart;

                // ÅáÛÇÁ Ãí ÃäíãíÔä "ÇÎÊÝÇÁ ÞáÈ"
                if (anim != null)
                {
                    anim.ResetTrigger("h1");
                }
            }
            else
            {
                // ÊÔÛíá ÃäíãíÔä ÇÎÊÝÇÁ ÇáÞáÈ
                if (anim != null)
                {
                    anim.SetTrigger("h1");
                }

                // íãßäß åäÇ ÃíÖðÇ ÊÛííÑ ÇáÕæÑÉ Åáì ÞáÈ ÝÇÑÛ ÅÐÇ ßÇä áÏíß sprite áÐáß
                // heartImages[i].sprite = emptyHeart; // ÝÞØ ÅÐÇ ßäÊ Êãáß åÐå ÇáÕæÑÉ
            }
        }
    }
}



