using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ask : MonoBehaviour
{
    public void j()
    {
        StartCoroutine(LoadSceneWithDelay("Japan Stage", 0.5f));  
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
