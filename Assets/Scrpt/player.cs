using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    public float jumpspeed = 2f;
    public int keysCount = 0;
    public Animator animator;
    public Rigidbody2D rb;
    public bool isGrounded = true;
    public int health = 3;
    public enemyatt enemy;
    private float attackCoolDown = 1f;
    private float delay;
    public bool isAttacking = false;
    public AudioSource jumpSound;  // ≈÷«›… „ €Ì— «·’Ê  ··ﬁ›“
    public AudioSource swordSound;  // ≈÷«›… „ €Ì— «·’Ê  ··”Ì›

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");

    
        if (moveX > 0.01f)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (moveX < -0.01f)
            transform.rotation = Quaternion.Euler(0, 180, 0);

      
        transform.position += new Vector3(speed * moveX * Time.deltaTime, 0, 0);

     
        if (moveX != 0)
        {
            animator.SetTrigger("Running");
        }
        else
        {
            animator.SetTrigger("Idle");
        }

      
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                rb.AddForce(Vector3.up * jumpspeed, ForceMode2D.Impulse);
                animator.SetTrigger("Jump");
                isGrounded = false;
                jumpSound.Play();  
            }
        }

     
        if (health == 0)
        {
            animator.SetTrigger("die");
            Destroy(gameObject, 3f);
            StartCoroutine(DelayAndLoadGameOver());


        }


     
        if (Input.GetMouseButtonDown(0))  
        {
            animator.SetTrigger("Attack");  
            swordSound.Play();  
            if (isAttacking)
            {
                Debug.Log("Hit");
                enemy.health--;
                isAttacking = false;
            }
        }
    }
    private IEnumerator DelayAndLoadGameOver()
    {
    
        yield return new WaitForSeconds(1f);

    
        SceneManager.LoadScene("game over");
    }
  
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("key"))
        {
            keysCount++;
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        //if (collision.gameObject.CompareTag("Enemy"))
        //{
        //    Debug.Log("collision");
        //    isAttacking = true;
        //}
    }
}
