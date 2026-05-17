using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TopPlayerPopup : MonoBehaviour
{
    public void ShowTopPlayerPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupOpen);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.TopPlayers);
        Time.timeScale=0;
    }

    public void CloseTopPlayerPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale=1;
    }
}
