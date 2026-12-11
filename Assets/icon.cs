using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class icon : MonoBehaviour
{
   
  
    public void RestartGame()
    {
        SceneManager.LoadScene("Japan Stage"); 
    }
    public void Restart()
    {
        SceneManager.LoadScene("New Scene");
    }
    public void Restart9()
    {
        SceneManager.LoadScene("m");
    }
}
