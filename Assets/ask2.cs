using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SceneManagement;

public class ask2 : MonoBehaviour
{
    public void r()
    {
        StartCoroutine(LoadSceneWithDelay("m", 0.5f));

    }
    public void Quit()
    {
        Application.Quit();

    }
    private IEnumerator LoadSceneWithDelay(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
}
