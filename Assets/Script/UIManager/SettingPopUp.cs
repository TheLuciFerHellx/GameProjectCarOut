using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPopUp : MonoBehaviour
{
    [Header("Sounds")]
    public GameObject SoundOn;
    public GameObject SoundOff;

    [Header("Music")]
    public GameObject PlayMusic;
    public GameObject MuteMusic;

    public void SoundMute()
    {
        SoundOn.SetActive(false);
        SoundOff.SetActive(true);
        SoundManager.Instance.MuteSound(true);
    }
    public void SoundUnmute()
    {
        SoundOn.SetActive(true);
        SoundOff.SetActive(false);
        SoundManager.Instance.MuteSound(false);
    }

    public void MusicMute()
    {
        PlayMusic.SetActive(false);
        MuteMusic.SetActive(true);
        SoundManager.Instance.MuteMusic(true);
    }

    public void MusicUnmute()
    {
        PlayMusic.SetActive(true);
        MuteMusic.SetActive(false);
        SoundManager.Instance.MuteMusic(false);
    }
    public void ShowSettingsPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupOpen);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.Setting);
        Time.timeScale=0;
    }

    public void CloseSettingsPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale=1;
    }

    public void OpenMainMenu()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        UIManager.Instance.ShowScreen(UIManager.UIScreenType.MainMenu);
    }

    public void QuitTheGame()
    {
        Application.Quit();
    }
}
