using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UIAnimator;
using System;
using TMPro;
using UnityEngine.SceneManagement;

public abstract class GameGeneral : MonoBehaviour
{
    public static GameGeneral Instance;
    // ‘SGame‹¤’Ê
    public GamePlay gamePlay;
    public GameMode gameMode;
    public int[] playerNumbers = new int[2];
    public NotesController[] notesControllers = new NotesController[2];
    public List<NotesType> notesTypeList = new List<NotesType>();

    // UI
    GameObject uis;
    GameObject gameUI;
    TextMeshProUGUI startCountDownText;
    TextMeshProUGUI timerText;
    public GameObject[] grayout = new GameObject[2];
    GameObject resultUI;
    TextMeshProUGUI winnerText;
    TextMeshProUGUI[] roundTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] correctTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] missesTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] avgSpeedTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] maxComboTexts = new TextMeshProUGUI[2];
    TextMeshProUGUI[] scoreTexts = new TextMeshProUGUI[2];
    GameObject inputObject;
    GameObject blackImage;

    [SerializeField] float startDelayTime = 1.5f;
    public float limitGameMinute;
    float gameTime;
    float gameTimer;
    public float endDelayTime = 2f;
    public bool testFlag;
    public bool[] readyFlags = new bool[2];
    public bool startFlag;
    public bool gameFlag;
    public bool endFlag;



    void Awake()
    {
        Instance = this;
    }

    void SetupInfo()
    {
        StartCoroutine(SetupInfoCoroutine());
    }

    IEnumerator SetupInfoCoroutine()
    {
        while (uis == null)
        {
            uis = GameObject.Find("UIs");
            yield return null;
        }
        gameUI = uis.transform.GetChild(2).gameObject;
        resultUI = uis.transform.GetChild(3).gameObject;
        resultUI.SetActive(false);

        AdditionInit();
        Init();
        CreateNotesTypeList();
        StartDelay();
    }

    void Start()
    {
        SetupInfo();
    }

    void Setup()
    {        
        testFlag = true;
        if (gamePlay == GamePlay.OnePlay) notesControllers[0].SetupTestNotes();
        else for (int i = 0; i < 2; i++) notesControllers[i].SetupTestNotes();
    }

    void Init()
    {
        startCountDownText = gameUI.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        timerText = gameUI.transform.GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>();
        for (int i = 0; i < grayout.Length; i++) grayout[i] = uis.transform.GetChild(1).GetChild(i + 2).gameObject;
        if (gamePlay == GamePlay.OnePlay) grayout[1].SetActive(true);
        else grayout[1].SetActive(false);

        gameTime = limitGameMinute * 60f;
        float t = Mathf.Max(0, gameTime - gameTimer);
        float m = Mathf.FloorToInt(t / 60f);
        float s = Mathf.FloorToInt(t % 60f);
        timerText.text = $"{m:00} : {s:00}";

        winnerText = resultUI.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>();
        for (int i = 0; i < 2; i++)
        {
            roundTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(0).GetComponent<TextMeshProUGUI>();
            correctTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(1).GetComponent<TextMeshProUGUI>();
            missesTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(2).GetComponent<TextMeshProUGUI>();
            avgSpeedTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(3).GetComponent<TextMeshProUGUI>();
            maxComboTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(4).GetComponent<TextMeshProUGUI>();
            scoreTexts[i] = resultUI.transform.GetChild(0).GetChild(i + 2).GetChild(5).GetComponent<TextMeshProUGUI>();
        }
        inputObject = resultUI.transform.GetChild(0).GetChild(6).gameObject;
        inputObject.SetActive(false);
        blackImage = uis.transform.GetChild(4).GetChild(0).gameObject;
        blackImage.SetActive(false);
    }

    public abstract void AdditionInit();

    void Update()
    {
        switch (gamePlay) 
        {
            case GamePlay.OnePlay:
                if (testFlag && readyFlags[0])
                {
                    testFlag = false;
                    StartCountDown();
                    notesControllers[0].SetupNotes();
                }
                else if (gameFlag)
                {
                    GameTimer(); 
                    if (notesControllers[0].stopFlag)
                    {
                        gameTimer = 0;

                        DisplayResultUI();
                        Record();
                        gameFlag = false;
                        StartEndDelay();
                    }
                }
                else if (endFlag)
                {

                }
                break;
            case GamePlay.TwoPlay:
                if (testFlag && readyFlags[0] && readyFlags[1])
                {
                    testFlag = false;
                    StartCountDown();
                    for (int i = 0; i < 2; i++) notesControllers[i].SetupNotes();
                }
                else if (gameFlag)
                {
                    GameTimer();
                    if (notesControllers[0].stopFlag && notesControllers[1].stopFlag)
                    {
                        gameTimer = 0;

                        DisplayResultUI();
                        // DataManager‚É‹L˜^
                        Record();
                        gameFlag = false;
                        StartEndDelay();
                    }
                }
                else if (endFlag)
                {

                }
                break;
        }
    }

    public abstract void CreateNotesTypeList();

    public abstract int GetNotesTypeList(int round, int correct);

    public void StartDelay()
    {
        StartCoroutine(StartDelayCoroutine());
    }
    IEnumerator StartDelayCoroutine()
    {
        yield return new WaitForSeconds(startDelayTime);
        Setup();
    }

    void StartCountDown()
    {
        StartCoroutine(StartCountDownCoroutine());
    }

    IEnumerator StartCountDownCoroutine()
    {
        yield return new WaitForSeconds(0.5f);
        startCountDownText.gameObject.SetActive(true);
        startCountDownText.text = $"3";
        yield return new WaitForSeconds(1f);
        startCountDownText.text = $"2"; 
        yield return new WaitForSeconds(1f);
        startCountDownText.text = $"1"; 
        yield return new WaitForSeconds(1f);
        startCountDownText.text = $"GO";
        yield return new WaitForSeconds(1f);
        startCountDownText.gameObject.SetActive(false);
        gameFlag = true;
    }

    public void GameTimer()
    {
        if (gameTimer > gameTime)
        {
            gameTimer = 0;          

            DisplayResultUI();
            // DataManager‚É‹L˜^
            //if (gameMode == GameMode.Match)
            //{
            //    if (gamePlay == GamePlay.OnePlay) notesControllers[0].RecordData();
            //    else for (int i = 0; i < 2; i++) notesControllers[i].RecordData();
            //}
            gameFlag = false;
            StartEndDelay();
        }
        else
        {
            gameTimer += Time.deltaTime;
            float t = Mathf.Max(0, gameTime - gameTimer);

            float m = Mathf.FloorToInt(t / 60f);
            float s = Mathf.FloorToInt(t % 60f);
            timerText.text = $"{m:00} : {s:00}";
        }
    }

    void DisplayResultUI()
    {
        resultUI.SetActive(true);
        UIAnimation.Expand(resultUI.transform.GetChild(0).GetComponent<RectTransform>(), this, 0.1f);
        winnerText.text = (notesControllers[0].score > notesControllers[1].score) ? $"Player 1 Win" : $"Player 2 Win";
        for (int i = 0; i < 2; i++)
        {
            roundTexts[i].text = $"{notesControllers[i].round:000}";
            correctTexts[i].text = $"{notesControllers[i].correct:000}";
            missesTexts[i].text = $"{notesControllers[i].miss:000}";
            avgSpeedTexts[i].text = $"{notesControllers[i].avgSpeed:00.00}";
            maxComboTexts[i].text = $"{notesControllers[i].maxCombo:000}";
            scoreTexts[i].text = $"{notesControllers[i].score:000000}";
        }
    }
    void Record()
    {
        if (gameMode == GameMode.Match)
        {
            if (gamePlay == GamePlay.OnePlay) notesControllers[0].RecordData();
            else for (int i = 0; i < 2; i++) notesControllers[i].RecordData();
        }
    }
    public void AgainEnter()
    {
        FadeManager.Instance.fade.StartFadeIn(0.5f, LoadGameScene);
    }
    void LoadGameScene()
    {
        GameSetting.Instance.CreateGameManager();
    }
    public void ReturnEnter()
    {        
        FadeManager.Instance.fade.StartFadeIn(0.5f, LoadStartScene);        
    }
    void LoadStartScene()
    {
        blackImage.gameObject.SetActive(true);
        GameSetting.Instance.ReturnStartScene();
    }
    void StartEndDelay()
    {
        StartCoroutine(StartEndDelayCoroutine());
    }
    IEnumerator StartEndDelayCoroutine()
    {
        yield return new WaitForSeconds(endDelayTime);
        inputObject.SetActive(true);
        endFlag = true;
    }
}
