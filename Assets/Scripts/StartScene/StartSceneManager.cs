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
    [SerializeField] Sprite[] inputSprites;

    TextMeshProUGUI[] playerNameTexts = new TextMeshProUGUI[2];
    public int[] selectPlayerNumbers = new int[2];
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
        selectGameImage = gameMenu.transform.GetChild(3).GetChild(4).GetComponent<Image>();
        for (int i = 0; i < 2; i++)
        {
            playerNameTexts[i] = gameMenu.transform.GetChild(i + 1).GetChild(1).GetComponent<TextMeshProUGUI>();
            inputImages[i] = gameMenu.transform.GetChild(i + 1).GetChild(2).GetComponent<Image>();
        }
        selectPlayerNumbers[0] = 0;
        selectPlayerNumbers[1] = 1;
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
        // Game選択
        RectTransform gameRect = selectGameImage.GetComponent<RectTransform>();        
        if (selectGameNumber == 0)
        {
            gameRect.anchoredPosition = new Vector2(-630f, gameRect.anchoredPosition.y);
        }
        else if (selectGameNumber == 1)
        {
            gameRect.anchoredPosition = new Vector2(-185f, gameRect.anchoredPosition.y);
        }
        else if (selectGameNumber == 2)
        {
            gameRect.anchoredPosition = new Vector2(265f, gameRect.anchoredPosition.y);
        }

        // Mode選択
        RectTransform modeRect = selectModeImage.GetComponent<RectTransform>();
        if (selectModeNumber == 0)
        {
            modeRect.anchoredPosition = new Vector2(modeRect.anchoredPosition.x, -25f);
        }
        else if (selectModeNumber == 1)
        {            
            modeRect.anchoredPosition = new Vector2(modeRect.anchoredPosition.x, -85f);
        }

        // Player選択
        for (int i = 0; i < selectPlayerNumbers.Length; i++)
        {
            playerNameTexts[i].text = DataManager.Instance.db.players[selectPlayerNumbers[i]].name;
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
        if (selectGameNumber == 0)
        {
            // 1P
            if (selectModeNumber == 0)
            {
                // Match
            }
            else if (selectModeNumber == 1)
            {
                // Practice
            }
        }
        else if (selectGameNumber == 1)
        {
            // 2P
            if (selectModeNumber == 0)
            {
                // Match
            }
            else if (selectModeNumber == 1)
            {
                // Practice
            }
        }
        else if (selectGameNumber == 2)
        {
            // Return
            ResetGameInfo();
            ChangeMenu(StartSceneState.Main);
        }
    }

    public void UpdateControllerImage(int i, ControllerKind kind)
    {
        switch (kind) 
        {
            case ControllerKind.Keyboard:
                if (i == 0) inputImages[0].sprite = inputSprites[0];
                if (i == 1) inputImages[1].sprite = inputSprites[4];
                break;
            case ControllerKind.Xbox:
                inputImages[i].sprite = inputSprites[1];
                break;
            case ControllerKind.Nintendo:
                inputImages[i].sprite = inputSprites[2];
                break;
            case ControllerKind.PlayStaytion:
                inputImages[i].sprite = inputSprites[3];
                break;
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
