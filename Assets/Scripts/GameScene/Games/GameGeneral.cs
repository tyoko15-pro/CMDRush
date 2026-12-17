using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;
using TMPro;

public abstract class GameGeneral : MonoBehaviour
{
    public static GameGeneral Instance;
    // ‘SGame‹¤’Ê
    public NotesController[] notesControllers = new NotesController[2];
    public List<NotesType> notesTypeList = new List<NotesType>();

    // UI
    [SerializeField] GameObject gameUI;
    TextMeshProUGUI timerText;

    [SerializeField] float startDelayTime = 1;
    [SerializeField] float limitGameMinute;
    float gameTime;
    float gameTimer;
    public bool testFlag;
    public bool[] readyFlags = new bool[2];
    public bool startFlag;
    public bool gameFlag;
    public bool endFlag;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Init();
        CreateNotesTypeList();
        StartDelay(Setup);
    }

    void Setup()
    {
        //testFlag = true;
        gameFlag = true;//‰¼’u‚«
    }

    void Init()
    {
        timerText = gameUI.transform.GetChild(1).GetChild(1).GetComponent<TextMeshProUGUI>();
        gameTime = limitGameMinute * 60f;
        float t = Mathf.Max(0, gameTime - gameTimer);
        float m = Mathf.FloorToInt(t / 60f);
        float s = Mathf.FloorToInt(t % 60f);
        timerText.text = $"{m:00} : {s:00}";
    }

    void Update()
    {
        if (!gameFlag && readyFlags[0] && readyFlags[1])
        {
            notesControllers[0].SetupNotes();
            notesControllers[1].SetupNotes();
            startFlag = true;
        }
        else if (gameFlag)
        {
            GameTimer();
        }
        else if (endFlag)
        {

        }
    }

    public abstract void CreateNotesTypeList();

    public abstract int GetNotesTypeList(int i);

    public void StartDelay(Action action = null)
    {
        StartCoroutine(StartDelayCoroutine(action));
    }
    IEnumerator StartDelayCoroutine(Action action)
    {
        yield return new WaitForSeconds(startDelayTime);
        if (action != null) action();
    }

    public void GameTimer()
    {
        if (gameTimer > gameTime)
        {
            gameTimer = 0;
            gameFlag = false;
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
}
