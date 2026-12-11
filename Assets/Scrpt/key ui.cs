using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class keyui : MonoBehaviour
{
    public int keyCount = 0;
    public Image[] keyImages;
    public AudioSource keySound; 

    private void Start()
    {
        
        foreach (Image img in keyImages)
        {
            if (img != null)
                img.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Key"))
        {
            
            if (keyCount < keyImages.Length)
            {
                
                if (keyImages[keyCount] != null)
                    keyImages[keyCount].enabled = true;

                keyCount++;

               
                if (keySound != null)
                    keySound.Play();  

            }

          
            Destroy(collision.gameObject);
        }
    }
}
