using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProfilePopup : MonoBehaviour
{
    public void ShowProfilePopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupOpen);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.Profile);
        Time.timeScale =0;
    }

    public void CloseProfilePopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale=1;
    }
}
