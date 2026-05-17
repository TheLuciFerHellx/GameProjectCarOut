using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopPopup : MonoBehaviour
{
    public void ShowShopPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupOpen);
        UIPopupManager.Instance.ShowPopup(UIPopupManager.UIPopupType.Shop);
        Time.timeScale =0;
    }

    public void CloseShopPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        SoundManager.Instance.PlaySound(SoundManager.SoundName.PopupClose);
        UIPopupManager.Instance.ClosePopup();
        Time.timeScale=1;
    }
}
