using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuPopup : MonoBehaviour
{
    [Header("CarControllerScript")]
    public CarController carController;
    public void ShowMenuPopup()
    {
        carController.enabled = false;
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupOpen);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.Menu);
        Time.timeScale =0;
    }

    public void CloseMenuPopup()
    {
        carController.enabled = true;
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale =1;
    }
}
