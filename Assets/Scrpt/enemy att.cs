using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class enemyatt : MonoBehaviour
{
    private Animator animator;
    private float lastAttackTime;
    public float attackCooldown = 1f;
    public Player player;
    public int health = 1;
    public health s;
    bool canAttack = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // ÇáÊÍŞŞ ÅĞÇ ßÇä ÇáÚÏæ ÍíğÇ
        if (health > 0)
        {
            if (canAttack)
            {
                AttackPlayer();
                StartCoroutine(delay());
            }
        }

        // ÅĞÇ ßÇäÊ ÇáÕÍÉ ÕİÑğÇ Ãæ ÃŞá¡ íÊã ÅíŞÇİ ÇáåÌæã æíÈÏÃ ÇáãæÊ
        if (health <= 0)
        {
            // ÊÚØíá ÇáßæáíÏÑ áãäÚ ÇáÊÕÇÏãÇÊ ÈÚÏ ÇáãæÊ
            gameObject.GetComponent<Collider2D>().enabled = false;
            gameObject.GetComponent<Rigidbody2D>().gravityScale = 0;  // ÊÚØíá ÇáÌÇĞÈíÉ 
            animator.SetTrigger("Die");  // ÊÔÛíá ÃäíãÔä ÇáãæÊ
            Destroy(gameObject, 2f);  // ÊÏãíÑ ÇáÚÏæ ÈÚÏ İÊÑÉ ŞÕíÑÉ
        }
    }

    public void AttackPlayer()
    {
        // ÅĞÇ ßÇä ÇáÚÏæ ÍíğÇ¡ íåÇÌã ÇááÇÚÈ
        if (health > 0)
        {
            s.TakeDamage(1);  // ÊÃËÑ ÕÍÉ ÇááÇÚÈ
            animator.SetTrigger("Attack");  // ÊÔÛíá ÃäíãÔä ÇáåÌæã
            player.health--;  // ÊŞáíá ÕÍÉ ÇááÇÚÈ
        }
    }

    IEnumerator delay()
    {
        canAttack = false;  // ÅíŞÇİ ÇáåÌæã ãÄŞÊğÇ
        yield return new WaitForSeconds(attackCooldown);  // ÇáÇäÊÙÇÑ ŞÈá ÇáåÌæã ÇáÊÇáí
        canAttack = true;  // ÇáÓãÇÍ ÈÇáåÌæã ãÑÉ ÃÎÑì
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ÚäÏ ÇáÊÕÇÏã ãÚ ÇáßÇÆä "gg"¡ íÈÏÃ ÇáÚÏæ ÈÇáåÌæã
        if (collision.gameObject.CompareTag("gg"))
        {
            StartCoroutine(delay());
            canAttack = true;
        }
    }
}
