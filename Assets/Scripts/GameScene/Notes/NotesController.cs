using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class NotesController : MonoBehaviour
{
    // Player情報とコントローラ情報
    public int playerNumber;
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
    List<Notes> notesList = new List<Notes>();

    // UI
    [SerializeField] GameObject playerUI;
    TextMeshProUGUI nameText;
    TextMeshProUGUI roundText;
    TextMeshProUGUI scoreText;
    TextMeshProUGUI correctAnswerRateText;
    Image countDownImage;
    float currentCountDownImageAmount;
    bool countDownFlag;
    [SerializeField] float countDownTime;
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
    int totalCorrectAnswner;
    int addQuestion = 5;

    bool inputFlag;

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

    bool testFlag;
    bool startFlag;

    void Start()
    {
        Init();
    }

    void Update()
    {
        UpdateUI();
        
        if (GameGeneral.Instance.testFlag)
        {
            if (!testFlag)
            {
                SetupTestNotes();
                testFlag = true;
            }
        }
        else if (GameGeneral.Instance.gameFlag)
        {
            if (!startFlag)
            {
                SetupNotes();
                startFlag = true;
            }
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

        GameSceneInputManager.Instance.notesControllers[playerNumber] = this;
        GameGeneral.Instance.notesControllers[playerNumber] = this;

        round = 1;
        totalCorrectAnswner = 5;
    }

    void UpdateUI()
    {
        //nameText.text = $"{DataManager.Instance.db.players[playerNumber].name}";
        roundText.text = $"{round.ToString("00")}";
        scoreText.text = $"{score.ToString("000000")}";
        correctAnswerRateText.text = $"{correctAnswnerRate.ToString("00")} / {totalCorrectAnswner.ToString("00")}";
    }

    void RoundUp()
    {
        round++;
        totalCorrectAnswner += addQuestion;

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

                    if (notesList.Count == 0) GameGeneral.Instance.readyFlags[playerNumber] = true;
                }
                // 不正解
                else
                {
                    notesList[0].ChanceAnimation(chanceTime);
                }
            }
            else if (GameGeneral.Instance.gameFlag) // 本番
            {
                // 正解
                if ((int)notesList[0].data.type == i)
                {
                    // Notes更新
                    notesList[0].CorrectAnimation(correctTime);
                    notesList.RemoveAt(0);

                    // 情報更新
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
                    ResetCountDown();
                    correctAnswnerRate = 0;
                    notesCount = 0;
                }
            }
        }
    }

    void CountDown()
    {
        if (countDownTimer > countDownTime)
        {
            // タイムアウト処理
            // 情報更新
            correctAnswnerRate = 0;
            notesCount = 0;
            // Notes更新
            for (int n = 0; n < notesList.Count; n++) notesList[n].IncorrectAnimation();
            notesList.Clear();
            ResetNotes();

            countDownImage.fillAmount = 0f;
            countDownTimer = 0f;
        }
        else
        {
            countDownTimer += Time.deltaTime;
            float amount = Mathf.Lerp(1f, 0f, countDownTimer / countDownTime);
            countDownImage.fillAmount = amount;
            //currentCountDownImageAmount = amount;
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
        GameObject n = Instantiate(notesPrefab, new Vector2(lanePosiX[0], 0f), Quaternion.identity);
        NotesData d = new NotesData();
        d.number = 0;
        d.type = (NotesType)i;
        //n.GetComponent<Notes>().notesManager = this;
        n.GetComponent<Notes>().data = d;
        n.GetComponent<Notes>().sr.sprite = notesSprites[(int)d.type + notesDesignNumber * 4];
        n.transform.SetParent(transform, true);
        notesList.Add(n.GetComponent<Notes>());
        notesList[notesList.Count - 1].SetLanePosiX(lanePosiX);
        notesList[notesList.Count - 1].currectNumber = 1;
        notesCount++;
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

            // 遅延
            yield return new WaitForSeconds(setupTestNotesDelayTime);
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
            InstantiateNotes(GameGeneral.Instance.GetNotesTypeList(count));
            yield return StartCoroutine(notesList[count].GenerateAnimationCoroutine(generateTime));

            // 遅延            
            yield return new WaitForSeconds(setupNotesDelayTime);

            // 移動
            if (notesList.Count < 5)
            {
                for (int i = 0; i < notesList.Count; i++) notesList[i].MoveAnimation(moveTime);
                yield return new WaitForSeconds(moveTime);
            }

            // 遅延
            yield return new WaitForSeconds(setupNotesDelayTime);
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
        InstantiateNotes(GameGeneral.Instance.GetNotesTypeList(current));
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
        yield return new WaitForSeconds(incorrectTime);
        SetupNotes();
        // 終了
    }

    // Notesデザイン変更
    void ChangeNotesDesign()
    {
        for (int i = 0; i < notesList.Count; i++)
        {
            NotesData d = new NotesData();
            d = notesList[i].data;
            notesList[i].sr.sprite = notesSprites[(int)d.type + notesDesignNumber * 4];
        }
    }
}
