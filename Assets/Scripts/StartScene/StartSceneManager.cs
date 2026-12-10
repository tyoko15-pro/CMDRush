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
    [HideInInspector] public int selectMainNumber = 1;

    GameObject registerMenu;
    GameObject rankingMenu;
    GameObject gameMenu;


    TextMeshProUGUI gameMasterText;
    Image selectModeImage;
    Image selectGameImage;
    [HideInInspector] public int selectModeNumber = 0;
    [HideInInspector] public int selectGameNumber = 0;
    Image[] inputImages = new Image[2];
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
                GameMenuControl();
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
        selectModeImage = gameMenu.transform.GetChild(0).GetChild(1).GetComponent<Image>();
        selectGameImage = gameMenu.transform.GetChild(3).GetChild(3).GetComponent<Image>();
        for (int i = 0; i < inputImages.Length; i++) inputImages[i] = gameMenu.transform.GetChild(i + 1).GetChild(2).GetComponent<Image>();
        gameMasterText = ui.transform.GetChild(5).GetComponent<TextMeshProUGUI>();

        gameMasterText.text = $"Game Master : 1P";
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

    void GameMenuControl()
    {
        if (selectGameNumber == 0)
        {
            RectTransform rect = selectGameImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(-410, rect.anchoredPosition.y);
        }
        else if (selectGameNumber == 1)
        {
            RectTransform rect = selectGameImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(40, rect.anchoredPosition.y);
        }

        if (selectModeNumber == 0)
        {
            RectTransform rect = selectModeImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -25);
        }
        else if (selectModeNumber == 1)
        {
            RectTransform rect = selectModeImage.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -85);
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

    public void GameMenuEnter()
    {
        if (selectModeNumber == 0)
        {
            // Match
        }
        else if (selectModeNumber == 1)
        {
            // Practice
        }

        if (selectGameNumber == 0)
        {
            // 1P
        }
        else if (selectGameNumber == 1)
        {
            // 2P
        }
    }
    
    public void ChangeMenu(StartSceneState s)
    {
        switch (s)
        {
            case StartSceneState.Main:
                mainMenu.SetActive(true);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(false);
                gameMasterText.gameObject.SetActive(true);
                state = StartSceneState.Main;
                break;
            case StartSceneState.Register:
                mainMenu.SetActive(false);
                registerMenu.SetActive(true);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(false); 
                gameMasterText.gameObject.SetActive(false);
                state = StartSceneState.Register;
                break;
            case StartSceneState.Ranking:
                mainMenu.SetActive(false);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(true);
                gameMenu.SetActive(false);
                gameMasterText.gameObject.SetActive(false);
                state = StartSceneState.Ranking;
                break;
            case StartSceneState.Game:
                mainMenu.SetActive(false);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(true); 
                gameMasterText.gameObject.SetActive(true);
                state = StartSceneState.Game;
                break;
        }

        ResetMainInfo();
        ResetGameInfo();
    }

    void ResetMainInfo()
    {
        selectMainNumber = 1;
    }

    void ResetGameInfo()
    {
        selectModeNumber = 0;
        selectGameNumber = 0;
    }
}
