using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainScreen : MonoBehaviour
{
    void Awake()
    {
        Time.timeScale =0;
    }
    public void GameStart()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        UIManager.Instance.ShowScreen(UIManager.UIScreenType.GameView);
        Time.timeScale =1;
    }

    public void showSettingPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.Setting);
    }

    public void Exit()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        Application.Quit();
    }
}
