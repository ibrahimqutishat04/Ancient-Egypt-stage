using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class b1 : MonoBehaviour
{
    public Animator animator;
    public AudioSource doorSound;  // ≈÷«›… «·„ €Ì— ·—»ÿ «·‹ AudioSource

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetTrigger("top");  // —›⁄ «·»«» ( ‘€Ì· «·‹ Animator)
            doorSound.Play();  //  ‘€Ì· «·’Ê  ⁄‰œ —›⁄ «·»«»
        }
    }
}
