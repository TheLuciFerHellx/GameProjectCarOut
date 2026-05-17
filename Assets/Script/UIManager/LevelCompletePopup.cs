using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LevelCompletePopup : MonoBehaviour
{
    public TextMeshProUGUI Coin;
    public TextMeshProUGUI CoinTextOnMainScreen;
    private int _coin =0;
    private int _star =0;
    public void CollecCoinAndCloseTheLevelPopup()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundName.Click);
        UIPopupManager.Instance.ClosePopup();
        _coin+=5;
        _star+=3;
        LevelManager.Instance.CompleteLevel();   
        Coin.text = _coin.ToString();
        CoinTextOnMainScreen.text = _coin.ToString();
        Time.timeScale =1; 
    }




}
