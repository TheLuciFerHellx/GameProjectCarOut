using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public enum UIScreenType
    {
        Splash,
        MainMenu,
        GameView
    }
    [System.Serializable]
    public class Screen
    {
        public UIScreenType type;
        public UIBase ui;
    }

    public List<Screen> screens;

    private Dictionary<UIScreenType , UIBase> screenDict;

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
        screenDict = new Dictionary<UIScreenType, UIBase>();

        foreach(var s in screens)
        {
            screenDict[s.type] = s.ui;
            s.ui.Hide();
        }

        // ShowScreen(UIScreenType.MainMenu);
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        Time.timeScale = 1;
        ShowScreen(UIScreenType.Splash);

        yield return new WaitForSeconds(5f);

        ShowScreen(UIScreenType.MainMenu);
        // Time.timeScale=0;
    }


    public void ShowScreen(UIScreenType type)
    {
        if(current != null)
        {
            current.Hide();
        }

        current = screenDict[type];
        current.Show();
    }
}
