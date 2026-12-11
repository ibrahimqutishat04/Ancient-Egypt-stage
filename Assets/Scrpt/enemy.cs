using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public Transform pp;
    private bool isfollowing = false;

    void Update()
    {
        if (isfollowing == true) 
        {
            if (pp != null)
            {
                Vector3 dir = (pp.transform.position - transform.position).normalized;

                transform.position += dir * 2f * Time.deltaTime;
            }
        }

    }
    public void follow()
    {
        if (pp != null) 
        { 
           isfollowing = true;

        }
    }
}
