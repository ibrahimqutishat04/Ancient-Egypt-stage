using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{

    public void OnPressStart()
    {
        StartCoroutine(LoadSceneWithDelay("M 1", 0.5f));  
    }
    public void q()
    {
        StartCoroutine(LoadSceneWithDelay("ask2", 0.5f));
    }

    public void E()
    {
        StartCoroutine(LoadSceneWithDelay("New Scene", 0.5f));  
    }

    public void j()
    {
        StartCoroutine(LoadSceneWithDelay("Japan Stage", 0.5f)); 
    }

    public void S()
    {
        StartCoroutine(LoadSceneWithDelay("setting", 0.5f));  
    }

    public void r()
    {
        StartCoroutine(LoadSceneWithDelay("m", 0.5f));  
    }

 
    private IEnumerator LoadSceneWithDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);  
        SceneManager.LoadScene(sceneName);  
    }
}