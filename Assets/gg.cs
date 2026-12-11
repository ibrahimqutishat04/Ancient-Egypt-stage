using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gg : MonoBehaviour
{
    public Player player;
    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("s");
            if (other.CompareTag("Enemy"))
            {
                Debug.Log("collision");
                player.isAttacking = true;
            }

        }
    }
}
