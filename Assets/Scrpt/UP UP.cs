using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UPUP : MonoBehaviour
{
 
    public Animator animator;
    public AudioSource doorSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetTrigger("UPP");
            doorSound.Play();
        }
    }


}
