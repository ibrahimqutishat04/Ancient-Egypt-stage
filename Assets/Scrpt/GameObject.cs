using System.Collections;
using System.Collections.Generic;
using TMPro.Examples;

using UnityEngine;

public class eneme22 : MonoBehaviour
{
    public enemy enemy1;
    public Transform pp;

  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            enemy1.follow();
        }
    }
}
