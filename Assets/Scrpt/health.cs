using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class health : MonoBehaviour
{
    public Player player;
    [Header("Health Settings")]
    public int maxHearts = 3;
    private int currentHearts;

    [Header("UI References")]
    public Image[] heartImages;
    public Sprite fullHeart;

    private void Start()
    {
        currentHearts = maxHearts;
        UpdateHeartsUI();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("health"))
        {
            Debug.Log("s");
            TakeDamage(1);
            player.health--;
        }

    }

    public void TakeDamage(int amount)
    {
        currentHearts -= amount;
        if (currentHearts < 0)
            currentHearts = 0;

        UpdateHeartsUI();
    }

    public void UpdateHeartsUI()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentHearts)
            {
                heartImages[i].sprite = fullHeart;
                heartImages[i].enabled = true;
            }
            else
            {
                heartImages[i].enabled = false;
            }
        }
    }




}



