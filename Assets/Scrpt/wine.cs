using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class wine : MonoBehaviour
{
    
   
   
   
   
    // ÇÓã ÇáãÔåÏ ÇáĞí ÊÑíÏ ÇáÇäÊŞÇá Åáíå ÚäÏ ÇáæÕæá
    public string sceneToLoad = "win"; // ÊÃßÏ ãä Ãä ÇÓã ÇáãÔåÏ ãßÊæÈ ÈÔßá ÕÍíÍ

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ÊÍŞŞ ÅĞÇ ßÇä ÇáßÇÆä ÇáĞí ÏÎá åæ ÇááÇÚÈ æÅĞÇ ßÇä ÇáÈÇÈ
        if (other.CompareTag("Player") && gameObject.CompareTag("Door"))
        {
            // ÊÍãíá ÇáãÔåÏ ÇáÌÏíÏ İæÑğÇ
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}