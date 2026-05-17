using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class GameOverPopup : MonoBehaviour
{
    public Button ResetThisLevelBtn;
    public void RestartGame()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        LevelManager.Instance.RestartLevel();
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale=1;
    }

    public void ResetThisLevel()
    {
        // ResetThisLevelBtn.transform.DOPunchScale(new Vector3(0.2f, -0.2f, 0), 0.5f, 4, 0.5f);

        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        LevelManager.Instance.RestartLevel();
        StartCoroutine(buttonCoolDown());
        
    }

    IEnumerator buttonCoolDown()
    {
        ResetThisLevelBtn.interactable = false;
        yield return new WaitForSeconds(3f);
        ResetThisLevelBtn.interactable = true;
    }


    public void QuitGame()
    {
        Application.Quit();
    }

}
