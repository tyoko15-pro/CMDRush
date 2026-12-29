using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

/* StartSceneのステート */
public enum StartSceneState
{
    Main,           // 最初のメニュー画面
    Register,       // プレイヤーネーム登録画面
    Ranking,        // ランキング画面
    Game,           // ゲームモード選択メニュー画面
    Kind            // ゲーム種類選択メニュー画面
}


/* StartScene内の実装 */
public class StartSceneManager : MonoBehaviour
{
    public static StartSceneManager Instance;
    public StartSceneState state;       // 現在の進行
    
    // メニュー
    [SerializeField] GameObject ui;

    /* メインメニュー */
    GameObject mainMenu;                                // メインメニュー
    Image selectMainImage;                              // メインメニューの選択Image
    [HideInInspector] public int selectMainNumber = 1;  // メインメニューの選択
    
    /* 登録メニュー */
    GameObject registerMenu;                            // 登録メニュー

    // ランキングメニュー
    GameObject rankingMenu;                             // ランキングメニュー

    /* ゲームメニュー */
    GameObject gameMenu;                                // ゲームメニュー
    GameObject playMenu;                                // ゲームモード選択メニュー
    GameObject[] playerInfos = new GameObject[2];       // プレイヤーの情報
    Image selectModeImage;                              // ゲームモードの選択矢印
    Image selectPlayImage;                              // ゲームモードの選択矢印
    [HideInInspector] public int selectModeNumber = 0;  // ゲームモードの選択
    [HideInInspector] public int selectPlayNumber = 0;  // ゲームモードの選択
    Image[] inputImages = new Image[2];                 // コントローラのImage
    [SerializeField] Sprite[] inputSprites;             // コントローラのデザイン
    TextMeshProUGUI[] playerNameTexts = new TextMeshProUGUI[2];         // プレイヤーネームText
    [HideInInspector] public int[] selectPlayerNumbers = new int[2];    // 選択しているプレイヤー
    GameObject kindMenu;                                // ゲーム種類選択メニュー
    Image selectKindImage;                              // ゲーム種類の選択矢印
    [HideInInspector] public int selectKindNumber;      // ゲーム種類の選択

    /* ゲーム選択の主導権 */
    TextMeshProUGUI gameMasterText;                     // ゲームマスターText
    [HideInInspector] List<NotesType> changeCMDList = new List<NotesType>();    // 乗っ取りコマンド
    bool gameMasterInputFlag;                           // 入力許可

    /* 入力 */
    public Vector2 inputVector;                         // 入力
    bool delayFlag;                                     // 入力遅延
    int currentX;                                       // 選択現在位置記録用

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Init();
        ChangeMenu(state);      // 画面を表示
    }

    void Update()
    {
        switch (state) 
        {
            case StartSceneState.Main:          // メインメニュー
                MainMenuControl();
                break;
            case StartSceneState.Register:      // 登録画面
                break;
            case StartSceneState.Ranking:       // ランキング画面
                break;
            case StartSceneState.Game:          // ゲーム選択メニュー
                PlayMenuControl();
                break;
            case StartSceneState.Kind:          // ゲーム種類選択メニュー
                KindMenuControl();
                break;
        }
    }

    /// <summary>
    /// 初期化
    /// </summary>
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

    /// <summary>
    /// メインメニューの操作
    /// </summary>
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

    /// <summary>
    /// ゲームモードメニューの操作
    /// </summary>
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
            // 登録されたPlayerが2人より少ない場合
<<<<<<< HEAD
            if (DataManager.Instance.db.players.Count < 2 && selectPlayNumber == 1) selectModeNumber = 1; 

=======
            if (DataManager.Instance.db.players.Count < 2 && selectPlayNumber == 1) selectModeNumber = 1;
>>>>>>> main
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
        if (DataManager.Instance.db.players.Count == 0 ||
            (selectPlayNumber == 1 && DataManager.Instance.db.players.Count == 1)) selectModeNumber = 1;

<<<<<<< HEAD
=======

>>>>>>> main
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
        if (DataManager.Instance.db.players.Count >= 2)
        {
            for (int i = 0; i < selectPlayerNumbers.Length; i++) playerNameTexts[i].text = DataManager.Instance.db.players[selectPlayerNumbers[i]].name;
        }
        else if (DataManager.Instance.db.players.Count == 1)
        {
            playerNameTexts[0].text = DataManager.Instance.db.players[selectPlayerNumbers[0]].name;
            playerNameTexts[1].text = $"";
        }
    }

    /// <summary>
    /// プレイヤーネームの選択
    /// </summary>
    /// <param name="p"></param>
    /// <param name="select"></param>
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

    /// <summary>
    /// ゲーム種類メニューの操作
    /// </summary>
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
    
    /// <summary>
    /// メインメニューの決定
    /// </summary>
    public void MainMenuEnter()
    {
        switch (selectMainNumber)
        {
            case 0:         // 登録画面へ
                ChangeFadeMenu(StartSceneState.Register);
                break;
            case 1:         // ゲームモード選択メインへ
                ChangeFadeMenu(StartSceneState.Game);
                break;
            case 2:         // ランキング画面へ
                if (RankingManager.Instance.displayFlag) return;
                ChangeFadeMenu(StartSceneState.Ranking);
                break;
        }
    }

    /// <summary>
    /// ゲームモード選択メニュー
    /// </summary>
    public void PlayMenuEnter()
    {
        switch (selectPlayNumber)
        {
            case 0:         // OnePlayモード
                playerInfos[1].SetActive(false);
                ChangeFadeMenu(StartSceneState.Kind);
                break;
            case 1:         // TwoPlayモード
                ChangeFadeMenu(StartSceneState.Kind);
                break;
            case 2:         // 戻る
                ResetGameInfo();
                ChangeFadeMenu(StartSceneState.Main);
                break;
        }
    }

    /// <summary>
    /// ゲーム種類選択メニュー
    /// </summary>
    public void KindMenuEnter()
    {
        switch (selectKindNumber)
        {
            case 0:
            case 1:
            case 2:
            case 3:         // GameSceneへ
                // Gameの設定
                GameSetting.Instance.gamePlay = (selectPlayNumber == 0) ? GamePlay.OnePlay : GamePlay.TwoPlay;          // Play設定
                GameSetting.Instance.gameMode = (selectModeNumber == 0) ? GameMode.Match : GameMode.Practice;           // Mode設定
                GameSetting.Instance.gameKind = (GameKind)selectKindNumber;                                             // Kind設定
                GameSetting.Instance.contactPlayerNumber = StartSceneInputManager.Instance.gameMasterControllerNumber;         // GameMaster設定

                // Playerの設定
                if (selectModeNumber == 0) for (int i = 0; i < 2; i++) GameSetting.Instance.playerNumbers[i] = selectPlayerNumbers[i];  // Player設定
                else for (int i = 0; i < 2; i++) GameSetting.Instance.playerNumbers[i] = -1;
                
                // Scene遷移                
                FadeManager.Instance.fade.StartFadeIn(0.5f, LoadGameGameScene);
                
                break;
            case 4:         // 戻る
                ChangeFadeMenu(StartSceneState.Game); 
                break;
        }
    }

    /// <summary>
    /// 戻るボタンの実装
    /// </summary>
    public void Ruturn()
    {
        switch (state)
        {
            case StartSceneState.Register:
                if (RegisterManager.Instance.returnFlag)
                {
                    RegisterManager.Instance.InfoReset();
                    ChangeFadeMenu(StartSceneState.Main);
                }
                else RegisterManager.Instance.BackSpace();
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

    /// <summary>
    /// コントローラのImageを操作
    /// </summary>
    /// <param name="i"></param>
    /// <param name="kind"></param>
    public void UpdateControllerImage(int i, ControllerKind kind)
    {
        switch (kind) 
        {
            case ControllerKind.Keyboard:           // キーボード
                if (i == 0) inputImages[0].sprite = inputSprites[0];
                if (i == 1) inputImages[1].sprite = inputSprites[4];
                break;
            case ControllerKind.Xbox:               // Xbox
                inputImages[i].sprite = inputSprites[1];
                break;
            case ControllerKind.Nintendo:           // Nintendo
                inputImages[i].sprite = inputSprites[2];
                break;
            case ControllerKind.PlayStaytion:       // PlayStaytion
                inputImages[i].sprite = inputSprites[3];
                break;
        }
    }

    /// <summary>
    /// 画面を変更
    /// </summary>
    /// <param name="s"></param>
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

    /// <summary>
    /// シーン遷移前にフェード
    /// </summary>
    /// <param name="state"></param>
    public void ChangeFadeMenu(StartSceneState state)
    {
        StartCoroutine(ChangeMenuCoroutine(state));
    }
    void LoadGameGameScene()
    {
        GameSetting.Instance.CreateGameManager();
    }
    
    /// <summary>
    /// StartScene内フェード遷移
    /// </summary>
    /// <param name="state"></param>
    /// <returns></returns>
    IEnumerator ChangeMenuCoroutine(StartSceneState state)
    {
        yield return FadeManager.Instance.fade.StartFadeFast(0.2f, 0.1f, 0.2f, () => ChangeMenu(state));
    }
    
    /// <summary>
    /// ゲームマスターの奪取操作
    /// </summary>
    /// <param name="i"></param>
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
                int p = StartSceneInputManager.Instance.gameMasterControllerNumber = (StartSceneInputManager.Instance.gameMasterControllerNumber == 0) ? 1 : 0;
                StartCoroutine(StopGamePad(p, 0.2f));
                gameMasterText.text = $"Game Master : {p + 1}P";
            }
            // 失敗
            else
            {
                // コントローラの振動
                int p = (StartSceneInputManager.Instance.gameMasterControllerNumber == 0) ? 1 : 0;
                StartCoroutine(StopGamePad(p, 3f));
            }
            changeCMDList.Clear();
            changeCMDList = new List<NotesType>();
        }
    }
    
    /// <summary>
    /// コントローラの振動を停止
    /// </summary>
    /// <param name="p"></param>
    /// <param name="t"></param>
    /// <returns></returns>
    IEnumerator StopGamePad(int p, float t)
    {
        StartSceneInputManager.Instance.startSceneInputs[p].gamepad.SetMotorSpeeds(1f, 1f);
        yield return new WaitForSeconds(t);
        StartSceneInputManager.Instance.startSceneInputs[p].gamepad.SetMotorSpeeds(0f, 0f);
        gameMasterInputFlag = false;
    }
    
    /// <summary>
    /// メインメニューの情報をリセット
    /// </summary>
    void ResetMainInfo()
    {
        selectMainNumber = 1;
    }

    /// <summary>
    /// ゲーム選択メニューの情報をリセット
    /// </summary>
    void ResetGameInfo()
    {
        if (state != StartSceneState.Kind && state != StartSceneState.Game) selectModeNumber = 0;
        if (state != StartSceneState.Kind && state != StartSceneState.Game) selectPlayNumber = 0;
        selectKindNumber = 0;
    }

    /// <summary>
    /// ゲームを終了
    /// </summary>
    public void GemeEnd()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
#else
    Application.Quit();//ゲームプレイ終了
#endif
    }

    /// <summary>
    /// 遅延発動
    /// </summary>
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
