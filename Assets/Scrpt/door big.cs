using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorbig : MonoBehaviour
{
    public Animator animator;
    public AudioSource doorSound;
    public NewBehaviourScript player;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.StopTimer();
            animator.SetTrigger("gg");
            doorSound.Play();
        }
    }

}
