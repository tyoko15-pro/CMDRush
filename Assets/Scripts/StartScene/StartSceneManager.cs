using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum StartSceneState
{
    Main,
    Register,
    Ranking,
    Game,
    Kind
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
    
    // 登録メニュー
    GameObject registerMenu;

    // ランキングメニュー
    GameObject rankingMenu;

    // ゲームメニュー
    GameObject gameMenu;
    GameObject playMenu;
    GameObject[] playerInfos = new GameObject[2];
    Image selectModeImage;
    Image selectPlayImage;
    [HideInInspector] public int selectModeNumber = 0;
    [HideInInspector] public int selectPlayNumber = 0;
    Image[] inputImages = new Image[2];
    [SerializeField] Sprite[] inputSprites;
    TextMeshProUGUI[] playerNameTexts = new TextMeshProUGUI[2];
    [HideInInspector] public int[] selectPlayerNumbers = new int[2];
    GameObject kindMenu;
    Image selectKindImage;
    [HideInInspector] public int selectKindNumber;

    TextMeshProUGUI gameMasterText;
    [HideInInspector] List<NotesType> changeCMDList = new List<NotesType>();
    bool gameMasterInputFlag;

    public Vector2 inputVector;
    bool delayFlag;
    int currentX;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Init();
        ChangeMenu(state);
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
                PlayMenuControl();
                break;
            case StartSceneState.Kind:
                KindMenuControl();
                break;
        }
    }

    void Init()
    {
        // 取得
        mainMenu = ui.transform.GetChild(1).gameObject;
        selectMainImage = mainMenu.transform.GetChild(1).GetChild(3).GetComponent<Image>();
        registerMenu = ui.transform.GetChild(2).gameObject;
        rankingMenu = ui.transform.GetChild(3).gameObject;
        gameMenu = ui.transform.GetChild(4).gameObject;
        playMenu = gameMenu.transform.GetChild(3).gameObject;
        for (int i = 0; i < 2; i++) playerInfos[i]  = gameMenu.transform.GetChild(i + 1).gameObject;
        selectModeImage = gameMenu.transform.GetChild(0).GetChild(1).GetComponent<Image>();
        selectPlayImage = gameMenu.transform.GetChild(3).GetChild(4).GetComponent<Image>();
        for (int i = 0; i < 2; i++)
        {
            playerNameTexts[i] = gameMenu.transform.GetChild(i + 1).GetChild(1).GetComponent<TextMeshProUGUI>();
            inputImages[i] = gameMenu.transform.GetChild(i + 1).GetChild(2).GetComponent<Image>();
        }
        kindMenu = gameMenu.transform.GetChild(4).gameObject;
        selectKindImage = kindMenu.transform.GetChild(kindMenu.transform.childCount -1).GetComponent<Image>();
        gameMasterText = ui.transform.GetChild(5).GetComponent<TextMeshProUGUI>();

        // 初期化
        selectPlayerNumbers[0] = 0;
        selectPlayerNumbers[1] = 1;
        gameMasterText.text = $"Game Master : 1P";
    }

    void MainMenuControl()
    {
        // 入力受付
        if (!delayFlag && inputVector.x != 0)
        {
            if (inputVector.x > 0)
            {
                selectMainNumber++;
                if (selectMainNumber > 2) selectMainNumber = 2;
            }
            else if (inputVector.x < 0)
            {
                selectMainNumber--;
                if (selectMainNumber < 0) selectMainNumber = 0;
            }
            Delay();
        }

        // 実行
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

        // GameMaster

    }

    void PlayMenuControl()
    {
        // 入力受付
        if (!delayFlag && inputVector.x != 0)
        {
            if (inputVector.x > 0.5f)
            {
                selectPlayNumber++;
                if (selectPlayNumber > 2) selectPlayNumber = 2;
                Delay();
            }
            else if (inputVector.x < -0.5f)
            {
                selectPlayNumber--;
                if (selectPlayNumber < 0) selectPlayNumber = 0;
                Delay();
            }      
        }
        if (!delayFlag && inputVector.y != 0)
        {
            if (inputVector.y > 0.5f)
            {
                selectModeNumber--;
                if (selectModeNumber < 0) selectModeNumber = 0;
                Delay();
            }
            else if (inputVector.y < -0.5f)
            {
                selectModeNumber++;
                if (selectModeNumber > 1) selectModeNumber = 1;
                Delay();
            }
        }

        // Game選択
        RectTransform gameRect = selectPlayImage.GetComponent<RectTransform>();        
        if (selectPlayNumber == 0)
        {
            gameRect.anchoredPosition = new Vector2(-630f, gameRect.anchoredPosition.y);
        }
        else if (selectPlayNumber == 1)
        {
            gameRect.anchoredPosition = new Vector2(-185f, gameRect.anchoredPosition.y);
        }
        else if (selectPlayNumber == 2)
        {
            gameRect.anchoredPosition = new Vector2(265f, gameRect.anchoredPosition.y);
        }

        // Mode選択
        RectTransform modeRect = selectModeImage.GetComponent<RectTransform>();
        if (selectModeNumber == 0)
        {
            for (int i = 0; i < 2; i++) playerNameTexts[i].gameObject.SetActive(true);
            modeRect.anchoredPosition = new Vector2(modeRect.anchoredPosition.x, -25f);
        }
        else if (selectModeNumber == 1)
        {
            for (int i = 0; i < 2; i++) playerNameTexts[i].gameObject.SetActive(false);
            modeRect.anchoredPosition = new Vector2(modeRect.anchoredPosition.x, -85f);
        }

        // Player選択
        for (int i = 0; i < selectPlayerNumbers.Length; i++)
        {
            playerNameTexts[i].text = DataManager.Instance.db.players[selectPlayerNumbers[i]].name;
        }
    }

    public void SelectPlayerName(int p, float select)
    {
        // 入力受付
        int o = (p == 0) ? 1 : 0;   // 相手
        if (select > 0)
        {
            selectPlayerNumbers[p]++;
            if (selectPlayerNumbers[p] > DataManager.Instance.db.players.Count -1) selectPlayerNumbers[p] = 0;
            if (selectPlayerNumbers[p] == selectPlayerNumbers[o])   // 選択が一緒
            {
                if (selectPlayerNumbers[p] < DataManager.Instance.db.players.Count - 1) selectPlayerNumbers[p]++;
                else selectPlayerNumbers[p] --;
            }
        }
        else if (select < 0)
        {
            selectPlayerNumbers[p]--;
            if (selectPlayerNumbers[p] < 0) selectPlayerNumbers[p] = DataManager.Instance.db.players.Count -1;
            if (selectPlayerNumbers[p] == selectPlayerNumbers[o])   // 選択が一緒
            {
                if (selectPlayerNumbers[p] > 0) selectPlayerNumbers[p]--;
                else selectPlayerNumbers[p] ++;
            }
        }
    }

    void KindMenuControl()
    {
        // 入力受付
        if (!delayFlag && inputVector.x != 0)
        {
            if (inputVector.x > 0.5f)
            {
                if (selectKindNumber != 4) selectKindNumber = 4;
                else
                {
                    if (currentX == 4) selectKindNumber = 0;                    
                    else selectKindNumber = currentX;
                }
                Delay();
            }
            else if (inputVector.x < -0.5f)
            {
                if (selectKindNumber != 4) selectKindNumber = 4;
                else
                {
                    if (currentX == 4) selectKindNumber = 0;
                    else selectKindNumber = currentX;
                }
                Delay();
            }
        }
        if (!delayFlag && inputVector.y != 0)
        {
            if (inputVector.y > 0.5f)
            {
                selectKindNumber--;
                if (selectKindNumber < 0) selectKindNumber = 4;
                currentX = selectKindNumber;
                Delay();
            }
            else if (inputVector.y < -0.5f)
            {
                selectKindNumber++;
                if (selectKindNumber > 4) selectKindNumber = 0;
                currentX = selectKindNumber;
                Delay();
            }
        }

        // 実行
        RectTransform rect = selectKindImage.GetComponent<RectTransform>();
        if (selectKindNumber < 4)
        {
            float y = -250f - 60f * selectKindNumber;
            rect.localPosition = new Vector2(-400f, y);
        }
        else
        {
            float y = -250f - 60f * (selectKindNumber - 4);
            rect.localPosition = new Vector2(100f, y);
        }
    }

    public void MainMenuEnter()
    {
        if (selectMainNumber == 0)
        {
            ChangeFadeMenu(StartSceneState.Register);
        }
        else if (selectMainNumber == 1)
        {
            ChangeFadeMenu(StartSceneState.Game);
        }
        else if (selectMainNumber == 2)
        {
            ChangeFadeMenu(StartSceneState.Ranking);
        }
    }

    public void PlayMenuEnter()
    {
        switch (selectPlayNumber)
        {
            case 0:
                playerInfos[1].SetActive(false);
                ChangeFadeMenu(StartSceneState.Kind);
                break;
            case 1:
                ChangeFadeMenu(StartSceneState.Kind);
                break;
            case 2:
                ResetGameInfo();
                ChangeFadeMenu(StartSceneState.Main);
                break;
        }
    }

    public void KindMenuEnter()
    {
        switch (selectKindNumber)
        {
            case 0:
            case 1:
            case 2:
            case 3:
                // Gameの設定
                GameSetting.Instance.gamePlay = (selectPlayNumber == 0) ? GamePlay.OnePlay : GamePlay.TwoPlay;          // Play設定
                GameSetting.Instance.gameMode = (selectModeNumber == 0) ? GameMode.Match : GameMode.Practice;           // Mode設定
                GameSetting.Instance.gameKind = (GameKind)selectKindNumber;                                             // Kind設定
                // Playerの設定
                if (selectModeNumber == 0) for (int i = 0; i < 2; i++) GameSetting.Instance.playerNumbers[i] = selectPlayerNumbers[i];  // Player設定
                else for (int i = 0; i < 2; i++) GameSetting.Instance.playerNumbers[i] = -1;
                // Scene遷移
                
                FadeManager.Instance.fade.StartFadeIn(0.5f, LoadGameGameScene);
                
                break;
            case 4:
                ChangeFadeMenu(StartSceneState.Game); 
                break;
        }
    }

    public void Ruturn()
    {
        switch (state)
        {
            case StartSceneState.Register:
                RegisterManager.Instance.InfoReset();
                ChangeFadeMenu(StartSceneState.Main);
                break;
            case StartSceneState.Ranking:
                RankingManager.Instance.InfoReset();
                ChangeFadeMenu(StartSceneState.Main);
                break;
            case StartSceneState.Game:
                ResetGameInfo();
                ChangeFadeMenu(StartSceneState.Main);
                break;
            case StartSceneState.Kind:
                ChangeFadeMenu(StartSceneState.Game);
                break;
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
                playMenu.SetActive(true);
                for (int i = 0;i < 2; i++) playerInfos[i].SetActive(true);
                kindMenu.SetActive(false);
                gameMasterText.gameObject.SetActive(true);
                state = StartSceneState.Game;
                break;
            case StartSceneState.Kind:
                mainMenu.SetActive(false);
                registerMenu.SetActive(false);
                rankingMenu.SetActive(false);
                gameMenu.SetActive(true);
                playMenu.SetActive(false);
                kindMenu.SetActive(true);
                gameMasterText.gameObject.SetActive(true);
                state = StartSceneState.Kind;
                break;
        }

        ResetMainInfo();
        ResetGameInfo();
    }

    public void ChangeFadeMenu(StartSceneState state)
    {
        StartCoroutine(ChangeMenuCoroutine(state));
    }
    void LoadGameGameScene()
    {
        GameSetting.Instance.CreateGameManager();
    }
    IEnumerator ChangeMenuCoroutine(StartSceneState state)
    {
        yield return FadeManager.Instance.fade.StartFadeFast(0.2f, 0.1f, 0.2f, () => ChangeMenu(state));
    }
    
    public void ChangeGameMaster(int i)
    {
        if (gameMasterInputFlag) return;
        changeCMDList.Add((NotesType)i);

        // 判定
        if (changeCMDList.Count == 4)
        {
            gameMasterInputFlag = true;
            bool failure = false;
            for (int n = 0; n < changeCMDList.Count; n++)
            {
                if ((int)changeCMDList[n] != n) failure = true;
            }
            // 成功
            if (!failure)
            {
                // GameMaster交代
                int p = StartSceneInputManager.Instance.contactPlayerNumber = (StartSceneInputManager.Instance.contactPlayerNumber == 0) ? 1 : 0;
                StartCoroutine(StopGamePad(p, 0.2f));
                gameMasterText.text = $"Game Master : {p + 1}P";
            }
            // 失敗
            else
            {
                // コントローラの振動
                int p = (StartSceneInputManager.Instance.contactPlayerNumber == 0) ? 1 : 0;
                StartCoroutine(StopGamePad(p, 3f));
            }
            changeCMDList.Clear();
            changeCMDList = new List<NotesType>();
        }
    }
    
    IEnumerator StopGamePad(int p, float t)
    {
        StartSceneInputManager.Instance.startSceneInputs[p].gamepad.SetMotorSpeeds(1f, 1f);
        yield return new WaitForSeconds(t);
        StartSceneInputManager.Instance.startSceneInputs[p].gamepad.SetMotorSpeeds(0f, 0f);
        gameMasterInputFlag = false;
    }
    
    void ResetMainInfo()
    {
        selectMainNumber = 1;
    }

    void ResetGameInfo()
    {
        if (state != StartSceneState.Kind && state != StartSceneState.Game) selectModeNumber = 0;
        if (state != StartSceneState.Kind && state != StartSceneState.Game) selectPlayNumber = 0;
        selectKindNumber = 0;
    }

    void Delay()
    {
        delayFlag = true;
        StartCoroutine(DelayCoroutine());
    }
    IEnumerator DelayCoroutine()
    {
        yield return new WaitForSeconds(0.2f);
        delayFlag = false;
    }
}
