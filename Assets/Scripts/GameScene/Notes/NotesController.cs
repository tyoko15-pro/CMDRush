using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class NotesController : MonoBehaviour
{
    // Player情報とコントローラ情報
    public int controllerNumber;
    public int playerNumber;
    public Gamepad gamepad;
    ControllerKind controllerKind;
    public ControllerKind ControllerKind
    {
        get => controllerKind;
        set
        {
            controllerKind = value;
            notesDesignNumber = (int)controllerKind;
        }
    }
    int notesDesignNumber = 0;
    public int NotesDesignNumber
    {
        get => notesDesignNumber;
        set
        {
            notesDesignNumber = value;
            ChangeNotesDesign();
        }
    }
    // Notes情報
    [SerializeField] GameObject notesPrefab;
    [SerializeField] Sprite[] notesSprites;
    public float[] lanePosiX = new float[5];
    [HideInInspector] List<Notes> notesList = new List<Notes>();

    // UI
    [SerializeField] GameObject playerUI;
    TextMeshProUGUI nameText;
    TextMeshProUGUI roundText;
    TextMeshProUGUI scoreText;
    TextMeshProUGUI correctAnswerRateText;
    Image countDownImage;
    float currentCountDownImageAmount;
    bool countDownFlag;
    public float countDownTime;
    float countDownTimer;

    // 記録        
    public int round;
    public int correct;
    public int miss;
    public int score;
    public float avgSpeed;
    public int maxCombo;

    // ゲーム
    int notesCount;
    int correctAnswnerRate;
    public int totalCorrectAnswner;
    int addQuestion = 5;
    int combo;
    int scoreRate = 1;

    bool inputFlag;

    // Challengeモード用限定
    public bool challengeFlag;
    public bool stopFlag;

    /* Notes生成関連 */
    [SerializeField] float setupTestNotesDelayTime;
    [SerializeField] float setupNotesDelayTime;
    // 生成
    [SerializeField] float generateTime;
    // 移動
    [SerializeField] float moveTime;
    // 正解
    [SerializeField] float correctTime;
    // 不正解
    [SerializeField] float incorrectTime;
    // チャンス
    [SerializeField] float chanceTime;

    void Start()
    {
        Init();
    }

    void Update()
    {
        UpdateUI();

        if (GameGeneral.Instance.gameFlag && !stopFlag)
        {
            if (inputFlag) CountDown();
        }        
    }

    void Init()
    {
        for (int i = 0; i < lanePosiX.Length; i++) lanePosiX[i] = transform.GetChild(0).GetChild(i).transform.position.x;
        nameText = playerUI.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>();
        roundText = playerUI.transform.GetChild(0).GetChild(2).GetComponent<TextMeshProUGUI>();
        scoreText = playerUI.transform.GetChild(0).GetChild(3).GetComponent<TextMeshProUGUI>();
        correctAnswerRateText = playerUI.transform.GetChild(4).GetComponent<TextMeshProUGUI>();
        countDownImage = playerUI.transform.GetChild(2).GetChild(1).GetComponent<Image>();

        GameSceneInputManager.Instance.notesControllers[controllerNumber] = this;
        GameGeneral.Instance.notesControllers[controllerNumber] = this;
        playerNumber = GameGeneral.Instance.playerNumbers[controllerNumber];
        if (GameGeneral.Instance.gameMode == GameMode.Practice) nameText.gameObject.SetActive(false);

        round = 1;        
    }

    void UpdateUI()
    {
        if (GameGeneral.Instance.gameMode == GameMode.Match) nameText.text = $"{DataManager.Instance.db.players[playerNumber].name}";
        if (GameGeneral.Instance.gamePlay == GamePlay.OnePlay && controllerNumber == 1) nameText.gameObject.SetActive(false); 
        roundText.text = $"{round.ToString("00")}";
        scoreText.text = $"{score.ToString("000000")}";
        correctAnswerRateText.text = $"{correctAnswnerRate.ToString("00")} / {totalCorrectAnswner.ToString("00")}";
    }

    void RoundUp()
    {
        round++;
        totalCorrectAnswner += addQuestion;
        scoreRate = 3;

        correctAnswnerRate = 0;
        notesCount = 0;
        notesList.Clear();
        SetupNotes();
        ResetCountDown();
    }

    public void JudgeNotes(int i)
    {
        if (inputFlag)
        {
            if (GameGeneral.Instance.testFlag)      // 準備
            {
                // 正解
                if (notesList.Count == 0) return;
                if ((int)notesList[0].data.type == i)
                {
                    notesList[0].CorrectAnimation(correctTime);
                    notesList.RemoveAt(0);
                    for (int n = 0; n < notesList.Count; n++) notesList[n].MoveAnimation(moveTime);

                    if (notesList.Count == 0) GameGeneral.Instance.readyFlags[controllerNumber] = true;
                }
                // 不正解
                else
                {
                    notesList[0].ChanceAnimation(chanceTime);
                }
            }
            else if (GameGeneral.Instance.gameFlag) // 本番
            {
                // 4方向
                if (challengeFlag)
                {
                    // 正解
                    if ((int)notesList[0].data.type == i)
                    {
                        // Notes更新
                        notesList[0].CorrectAnimation(correctTime);
                        notesList.RemoveAt(0);

                        // 情報更新
                        score += 100 * scoreRate;
                        correct++;
                        combo++;
                        if (maxCombo < combo) maxCombo = combo;

                        ResetCountDown();
                        correctAnswnerRate++;
                        if (totalCorrectAnswner == correctAnswnerRate) RoundUp();
                        else if (notesCount < totalCorrectAnswner) AddNotes();
                        else for (int n = 0; n < notesList.Count; n++) notesList[n].MoveAnimation(moveTime);
                    }
                    // 不正解
                    else
                    {
                        // Notes更新
                        for (int n = 0; n < notesList.Count; n++) notesList[n].IncorrectAnimation();
                        notesList.Clear();

                        // 情報更新
                        score -= 50;
                        scoreRate = 1;
                        miss++;
                        if (maxCombo < combo) maxCombo = combo;
                        combo = 0;

                        ResetCountDown();
                        correctAnswnerRate = 0;
                        notesCount = 0;

                        GameGeneral.Instance.grayout[controllerNumber].SetActive(true);
                        stopFlag = true;
                    }
                }
                else if ((int)notesList[0].data.type != 5)
                {
                    // 正解
                    if ((int)notesList[0].data.type == i)
                    {
                        // Notes更新
                        notesList[0].CorrectAnimation(correctTime);
                        notesList.RemoveAt(0);

                        // 情報更新
                        score += 100 * scoreRate;
                        correct++;
                        combo++;
                        if (maxCombo < combo) maxCombo = combo;

                        ResetCountDown();
                        correctAnswnerRate++;
                        if (totalCorrectAnswner == correctAnswnerRate) RoundUp();
                        else if (notesCount < totalCorrectAnswner) AddNotes();
                        else for (int n = 0; n < notesList.Count; n++) notesList[n].MoveAnimation(moveTime);
                    }
                    // 不正解
                    else
                    {
                        // Notes更新
                        for (int n = 0; n < notesList.Count; n++) notesList[n].IncorrectAnimation();
                        notesList.Clear();
                        ResetNotes();

                        // 情報更新
                        score -= 50;
                        scoreRate = 1;
                        miss++;
                        if (maxCombo < combo) maxCombo = combo;
                        combo = 0;

                        ResetCountDown();
                        correctAnswnerRate = 0;
                        notesCount = 0;
                    }
                }
                // 全方向
                else
                {
                    // Notes更新
                    notesList[0].CorrectAnimation(correctTime);
                    notesList.RemoveAt(0);

                    // 情報更新
                    score += 100 * scoreRate;
                    correct++;
                    combo++;
                    if (maxCombo < combo) maxCombo = combo;

                    ResetCountDown();
                    correctAnswnerRate++;
                    if (totalCorrectAnswner == correctAnswnerRate) RoundUp();
                    else if (notesCount < totalCorrectAnswner) AddNotes();
                    else for (int n = 0; n < notesList.Count; n++) notesList[n].MoveAnimation(moveTime);
                }

                // avgSpeedの計算
                avgSpeed = (correct + miss) / (GameGeneral.Instance.limitGameMinute * 60f);
            }
        }
    }

    void CountDown()
    {
        if (challengeFlag)
        {
            if (countDownTimer > countDownTime)
            {
                // タイムアウト処理
                // Notes更新
                for (int n = 0; n < notesList.Count; n++) notesList[n].IncorrectAnimation();
                notesList.Clear();

                // 情報更新
                score -= 50;
                scoreRate = 1;
                miss++;
                if (maxCombo < combo) maxCombo = combo;
                combo = 0;

                ResetCountDown();
                correctAnswnerRate = 0;
                notesCount = 0;

                GameGeneral.Instance.grayout[controllerNumber].SetActive(true);
                stopFlag = true;
            }
            else
            {
                countDownTimer += Time.deltaTime;
                float amount = Mathf.Lerp(1f, 0f, countDownTimer / countDownTime);
                countDownImage.fillAmount = amount;
            }
        }
        else
        {
            if (countDownTimer > countDownTime)
            {
                // タイムアウト処理
                // Notes更新
                for (int n = 0; n < notesList.Count; n++) notesList[n].IncorrectAnimation();
                notesList.Clear();
                ResetNotes();

                // 情報更新
                score -= 50;
                scoreRate = 1;
                miss++;
                if (maxCombo < combo) maxCombo = combo;
                combo = 0;

                correctAnswnerRate = 0;
                notesCount = 0;
                countDownImage.fillAmount = 0f;
                countDownTimer = 0f;
                gamepad.SetMotorSpeeds(0f, 0f);
            }
            else
            {
                countDownTimer += Time.deltaTime;
                float amount = Mathf.Lerp(1f, 0f, countDownTimer / countDownTime);
                countDownImage.fillAmount = amount;
            }
        }
    }
    void ResetCountDown()
    {
        countDownTimer = 0f;
        currentCountDownImageAmount = countDownImage.fillAmount;
        StartCoroutine(ResetCountDownCoroutine());
    }
    IEnumerator ResetCountDownCoroutine()
    {
        float timer = 0f;
        while (timer < moveTime)
        {
            timer += Time.deltaTime;
            float amount = Mathf.Lerp(currentCountDownImageAmount, 1f, timer / moveTime);
            countDownImage.fillAmount = amount;
            yield return null;
        }
        countDownImage.fillAmount = 1f;
    }

    /* Note処理 */

    // Notes生成
    void InstantiateNotes(int i)
    {
        if (i != 5)
        {
            GameObject n = NotesPool.Instance.GetNotes(new Vector2(lanePosiX[0], 0f), Quaternion.identity);
            //GameObject n = Instantiate(notesPrefab, new Vector2(lanePosiX[0], 0f), Quaternion.identity);
            NotesData d = new NotesData();
            d.number = 0;
            d.type = (NotesType)i;
            n.GetComponent<Notes>().data = d;
            n.GetComponent<Notes>().sr.sprite = notesSprites[(int)d.type + notesDesignNumber * 4];
            n.transform.SetParent(transform, true);
            notesList.Add(n.GetComponent<Notes>());
            notesList[notesList.Count - 1].SetLanePosiX(lanePosiX);
            notesList[notesList.Count - 1].currectNumber = 1;
            notesCount++;
        }
        else
        {
            GameObject n = Instantiate(notesPrefab, new Vector2(lanePosiX[0], 0f), Quaternion.identity);
            NotesData d = new NotesData();
            d.number = 0;
            d.type = (NotesType)i;
            n.GetComponent<Notes>().data = d;
            n.GetComponent<Notes>().sr.sprite = notesSprites[16];
            n.transform.SetParent(transform, true);
            notesList.Add(n.GetComponent<Notes>());
            notesList[notesList.Count - 1].SetLanePosiX(lanePosiX);
            notesList[notesList.Count - 1].currectNumber = 1;
            notesCount++;
        }
    }

    // Notesテストセットアップ
    public void SetupTestNotes()
    {
        StartCoroutine(SetupTestNotesCoroutine());
    }

    IEnumerator SetupTestNotesCoroutine()
    {
        // 開始
        inputFlag = false;
        int count = 0;
        while (count < 4)   // 4つ生成
        {
            // 生成
            InstantiateNotes(count);
            yield return StartCoroutine(notesList[count].GenerateAnimationCoroutine(generateTime));

            // 遅延            
            yield return new WaitForSeconds(setupTestNotesDelayTime);

            // 移動
            for (int i = 0; i < notesList.Count; i++)
            {
                notesList[i].MoveAnimation(moveTime);
            }
            yield return new WaitForSeconds(moveTime);
            count++;
        }
        // 終了
        inputFlag = true;
    }

    // Notes本番セットアップ
    public void SetupNotes()
    {
        StartCoroutine(SetupNotesCoroutine());
    }

    IEnumerator SetupNotesCoroutine()
    {
        // 開始
        inputFlag = false;
        int count = 0;
        while (count < 5)
        {
            // 生成
            InstantiateNotes(GameGeneral.Instance.GetNotesTypeList(round, count));
            yield return StartCoroutine(notesList[count].GenerateAnimationCoroutine(generateTime));

            // 遅延            
            yield return new WaitForSeconds(setupNotesDelayTime);

            // 移動
            if (notesList.Count < 5)
            {
                for (int i = 0; i < notesList.Count; i++) notesList[i].MoveAnimation(moveTime);
                yield return new WaitForSeconds(moveTime);
            }
            count++;
        }
        // 終了
        inputFlag = true;
    }

    // Notes追加

    public void AddNotes()
    {
        StartCoroutine(AddNotesCoroutine());
    }

    IEnumerator AddNotesCoroutine()
    {
        // 開始
        inputFlag = false;
        int current = (round - 1) * 5 + correctAnswnerRate;        
        InstantiateNotes(GameGeneral.Instance.GetNotesTypeList(round, correctAnswnerRate));
        yield return StartCoroutine(notesList[notesList.Count - 1].GenerateAnimationCoroutine(generateTime));

        // 移動
        for (int i = 0; i < notesList.Count - 1; i++)
        {
            notesList[i].MoveAnimation(moveTime);
        }
        yield return new WaitForSeconds(moveTime);

        // 終了
        inputFlag = true;
    }

    // Reset
    public void ResetNotes()
    {
        StartCoroutine(ResetupNotesCoroutine());
    }

    IEnumerator ResetupNotesCoroutine()
    {
        // 開始
        inputFlag = false;
        if (gamepad != null) gamepad.SetMotorSpeeds(1f, 1f);
        yield return new WaitForSeconds(incorrectTime);
        SetupNotes();
        StopController();
        // 終了
    }

    // Notesデザイン変更
    void ChangeNotesDesign()
    {
        for (int i = 0; i < notesList.Count; i++)
        {
            NotesData d = new NotesData();
            d = notesList[i].data;
            if ((int)d.type == 5) return;
            notesList[i].sr.sprite = notesSprites[(int)d.type + notesDesignNumber * 4];
        }
    }

    public void RecordData()
    {
        string name = DataManager.Instance.db.players[playerNumber].name;
        DataManager.Instance.RegisterResult(name, round, correct, miss, score, avgSpeed, maxCombo);
    }

    // Controller振動
    void StopController()
    {
        if (gamepad != null) gamepad.SetMotorSpeeds(0f, 0f);
    }

    private void OnDisable()
    {
        StopController();
    }
}
