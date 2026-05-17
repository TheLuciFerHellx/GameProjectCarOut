using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   

public class FakeProgress : MonoBehaviour
{
  public Slider loadingBar;

    void OnEnable()
    {
        loadingBar.value = 0f;
        StartCoroutine(FakeLoading());
    }

    IEnumerator FakeLoading()
    {
        float duration = 5f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            // Smoothly move from 0 -> 1
            loadingBar.value = Mathf.Lerp(0f, 1f, timer / duration);

            yield return null;
        }

        loadingBar.value = 1f;
    }
}
