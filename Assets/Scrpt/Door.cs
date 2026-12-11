using System;  // للكول-باكات
using System.Collections;  // هنا تضيف المكتبة التي تحتوي على IEnumerator
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // تحقق إذا كان الإعلان الجائزة جاهزًا
            if (AdsManager.Instance != null && AdsManager.Instance.IsRewardedReady)
            {
                StartCoroutine(WaitForAd()); // الانتظار حتى يصبح الإعلان جاهزًا
            }
            else
            {
                // إذا لم يكن الإعلان الجائزة جاهزًا، ننتقل مباشرة إلى المشهد
                Debug.Log("Rewarded not ready, go directly to next scene");
                SceneManager.LoadScene("ask");
            }
        }
    }

    // Coroutine للتحقق من جاهزية الإعلان المكافئ
    IEnumerator WaitForAd()
    {
        // محاولة عرض الإعلان المكافئ
        bool adClosed = false;

        AdsManager.Instance.TryShowRewarded(() =>
        {
            // بعد إغلاق الإعلان، نضع المتغير adClosed إلى true
            adClosed = true;
            Debug.Log("Ad Closed, transitioning to next scene.");
        });

        // الانتظار حتى يتم إغلاق الإعلان
        while (!adClosed)
        {
            yield return null; // الانتظار في الإطار التالي
        }

        // بعد إغلاق الإعلان، ننتقل إلى المشهد التالي
        SceneManager.LoadScene("ask");
    }
}