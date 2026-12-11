using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class iconn : MonoBehaviour
{
    public Animator animator;
    public AudioSource liftSound;  // ≈÷«›… „ €Ì— · Œ“Ì‰ «·‹ AudioSource

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Ground"))
        {
            animator.SetTrigger("UP");  //  ‘€Ì· «·√‰Ì„« Ê— ·—›⁄ «·Â—„
            liftSound.Play();  //  ‘€Ì· ’Ê  —›⁄ «·Â—„
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        animator.SetTrigger("Down");  //  ‘€Ì· «·√‰Ì„« Ê— ·Œ›÷ «·Â—„
    }
}
