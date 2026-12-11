using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bell : MonoBehaviour
{
    public int bell1 = 0;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("bell"))
        {
            bell1++;
            Destroy(other.gameObject);
        }
    }
}
