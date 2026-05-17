using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPopupManager : MonoBehaviour
{
    public static UIPopupManager Instance;

    public enum UIPopupType
    {
        GameOver,
        Reward,
        Setting,
        Cancel,
        LevelComplete,
        TopPlayers,
        Menu,
        Profile,
        Shop,
        GamePause   
    }

    [System.Serializable]
    public class Popup
    {
        public UIPopupType type;
        public UIBase ui;
    }

    public List<Popup> popups;

    private Dictionary<UIPopupType, UIBase> popupDict;

    private UIBase current;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        popupDict = new Dictionary<UIPopupType, UIBase>();

        foreach(var  p in popups)
        {
            popupDict[p.type] = p.ui;
            p.ui.Hide();
        }
    }

    public void ShowPopup(UIPopupType type)
    {
        if(current != null)
        {
            current.Hide();
        }

        current = popupDict[type];
        current.Show();
    }

    public void ClosePopup()
    {
        if(current != null)
        {
            current.Hide();
        }
    }
}
