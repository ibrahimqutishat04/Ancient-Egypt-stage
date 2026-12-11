using System.Collections;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro.Examples;

public class NewBehaviourScript : MonoBehaviour
{
    
    public float countdownTime = 15f; 
    private float currentTime;
    public Text timerText;
    private bool timeStopped = false;
  

    void Start()
    {
        currentTime = countdownTime; 
    }

    void Update()
    {
        if (!timeStopped)
        {
            currentTime -= Time.deltaTime;
            timerText.text = currentTime.ToString("F2");
        }


        if (currentTime <= 0f)
        {
            LoadGameOverScene();
        }

    }
    public void StopTimer()
    {
        timeStopped = true; 
    }


    void LoadGameOverScene()
    {
        SceneManager.LoadScene("game over"); 
    }
    void OnTriggerEnter2D(Collider2D other)
    {
       
        if (other.CompareTag("bell"))
        {
            Debug.Log("s");
            StopTimer();  
           
        }
    }
}

