using UnityEngine.UI;
using UnityEngine;
using TMPro;

public enum StartSceneState
{
    Main,
    Register,
    Ranking,
    Game,
}

public class StartSceneManager : MonoBehaviour
{
    public static StartSceneManager Instance;
    public StartSceneState state;
    // メニュー
    [SerializeField] GameObject ui;

    // メインメニュー
    GameObject mainMenu;
    Image selectMainImage;
    public int selectMainNumber = 1;

    GameObject registerMenu;
    GameObject rankingMenu;
    GameObject gameMenu;

    TextMeshProUGUI gameMasterText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Init();
        //ChangeMenu(StartSceneState.Main);
    }

    void Update()
    {
        switch (state) 
        {
            case StartSceneState.Main:
                MainMenuControl();
                break;
            case StartSceneState.Register:
                break;
            case StartSceneState.Ranking:
                break;
            case StartSceneState.Game:
                break;
        }
    }

    void Init()
    {
        mainMenu = ui.transform.GetChild(1).gameObject;
        selectMainImage = mainMenu.transform.GetChild(1).GetChild(3).GetComponent<Image>();
        registerMenu = ui.transform.GetChild(2).gameObject;
        rankingMenu = ui.transform.GetChild(3).gameObject;
        gameMenu = ui.transform.GetChild(4).gameObject;
        gameMasterText = ui.transform.GetChild(5).GetComponent<TextMeshProUGUI>();
    }

    void MainMenuControl()
    {
        if (selectMainNumber == 0)
        {
            RectTransform rect = selectMainImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(-635, rect.anchoredPosition.y);
        }
        else if (selectMainNumber == 1)
        {
            RectTransform rect = selectMainImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(-185, rect.anchoredPosition.y);
        }
        else if (selectMainNumber == 2)
        {
            RectTransform rect = selectMainImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(265, rect.anchoredPosition.y);
        }
    }

    public void MainMenuEnter()
    {
        if (selectMainNumber == 0)
        {
            ChangeMenu(StartSceneState.Register);
        }
        else if (selectMainNumber == 1)
        {
            ChangeMenu(StartSceneState.Game);
        }
        else if (selectMainNumber == 2)
        {
            ChangeMenu(StartSceneState.Ranking);
        }
    }
    
    void ChangeMenu(StartSceneState state)
    {
        switch (state)
        {
            case StartSceneState.Main:
                mainMenu.SetActive(true);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(false);
                gameMasterText.gameObject.SetActive(true);
                break;
            case StartSceneState.Register:
                mainMenu.SetActive(false);
                registerMenu.SetActive(true);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(false); 
                gameMasterText.gameObject.SetActive(false);
                break;
            case StartSceneState.Ranking:
                mainMenu.SetActive(false);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(true);
                gameMenu.SetActive(false);
                gameMasterText.gameObject.SetActive(false);
                break;
            case StartSceneState.Game:
                mainMenu.SetActive(false);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(true); 
                gameMasterText.gameObject.SetActive(true);
                break;
        }
    }
}
