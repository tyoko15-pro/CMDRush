using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using System.Linq;
using TMPro;

/* StartScene内のランキング実装 */
public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance;
    GameDatabase db;

    /* UI */
    [SerializeField] GameObject rankingUI;
    TextMeshProUGUI unitText;
    TextMeshProUGUI[] nameTexts = new TextMeshProUGUI[10];
    TextMeshProUGUI[] contentTexts = new TextMeshProUGUI[10];
    TextMeshProUGUI[] detailTexts = new TextMeshProUGUI[8];
    Image selectImage;

    /* 入力情報 */
    [HideInInspector] public int selectRankNumber;
    [HideInInspector] public int selectDataNumber;

    /* 入力 */
    [HideInInspector] public Vector2 inputVector;
    bool delayFlag;

<<<<<<< HEAD
    public bool displayFlag;
=======
    [HideInInspector] public bool displayFlag;
>>>>>>> main

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        db = DataManager.Instance.db;
        if (db.details.Count == 0) displayFlag = true;
        Init();
        UpdateUI();
    }

    void Update()
    {
        SelectImageControl();
        UpdateUI();

        if (displayFlag && db.details.Count > 0) displayFlag = false;
    }

    /// <summary>
    /// 初期化
    /// </summary>
    void Init()
    {
        unitText = rankingUI.transform.GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>();
        for (int i = 0; i < 10; i++)
        {
            nameTexts[i] = rankingUI.transform.GetChild(2).GetChild(4).GetChild(i).GetComponent<TextMeshProUGUI>();
            contentTexts[i] = rankingUI.transform.GetChild(2).GetChild(5).GetChild(i).GetComponent<TextMeshProUGUI>();
        }
        for (int i = 0; i < 8; i++)
        {
            detailTexts[i] = rankingUI.transform.GetChild(3).GetChild(3).GetChild(i).GetComponent<TextMeshProUGUI>();
        }

        selectImage = rankingUI.transform.GetChild(2).GetChild(2).GetComponent<Image>();
    }

    void UpdateUI()
    {
        if (displayFlag) return;

        List<DetailTable> sortedDetails = db.details.OrderByDescending(d => d.score).ToList();
        string unit = null;
        switch (selectRankNumber)
        {
            case 0:     // score
                sortedDetails = db.details.OrderByDescending(d => d.score).ToList();
                unit = $"SCORE";
                break;
            case 1:     // round
                sortedDetails = db.details.OrderByDescending(d => d.round).ToList();
                unit = $"ROUND";
                break;
            case 2:     // correct
                sortedDetails = db.details.OrderByDescending(d => d.correct).ToList();
                unit = $"CORRECT";
                break;
            case 3:     // miss
                sortedDetails = db.details.OrderBy(d => d.miss).ToList();
                unit = $"MISS";
                break;
            case 4:     // avgSpeed
                sortedDetails = db.details.OrderByDescending(d => d.avgSpeed).ToList();
                unit = $"INPUT/SEC";
                break;
            case 5:     // maxCombo
                sortedDetails = db.details.OrderByDescending(d => d.maxCombo).ToList();
                unit = $"MAXCOMBO";
                break;
        }

        unitText.text = $"Top 10 ({unit})";

        DetailTable detail;
        RecordTable record;
        PlayerTable player;

        string playerName;

        // Ranking表示
        for (int i = 0; i < contentTexts.Length; i++)
        {
            if (sortedDetails.Count > i)
            {
                detail = sortedDetails[i];

                // detail の recordID から記録データとプレイヤー名を取得
                record = db.records.FirstOrDefault(r => r.recordID == detail.recordID);
                player = record != null ? db.players.FirstOrDefault(p => p.playerID == record.playerID) : null;

                playerName = player != null ? player.name : "--------";
                nameTexts[i].text = playerName;

                string content = null;
                switch (selectRankNumber)
                {
                    case 0:     // score
                        content = $"{detail.score:D6}";
                        break;
                    case 1:     // round
                        content = $"{detail.round:D3}";
                        break;
                    case 2:     // correct
                        content = $"{detail.correct:D3}";
                        break;
                    case 3:     // miss
                        content = $"{detail.miss:D3}";
                        break;
                    case 4:     // avgSpeed
                        content = $"{detail.avgSpeed:F2}";
                        break;
                    case 5:     // maxCombo
                        content = $"{detail.maxCombo:D3}";
                        break;
                }
                contentTexts[i].text = content;
            }
            else
            {
                // 記録がまだない順位の枠は空欄（またはハイフン）にする
                contentTexts[i].text = "--------";
            }
        }

        if (selectDataNumber == 10) return;
        detail = sortedDetails[selectDataNumber];
        record = db.records.FirstOrDefault(r => r.recordID == detail.recordID);
        player = record != null ? db.players.FirstOrDefault(p => p.playerID == record.playerID) : null;

        playerName = player != null ? player.name : "--------";
        detailTexts[0].text = playerName;               // name
        detailTexts[1].text = $"{(record.playDate / 10000).ToString("0000/00/00")}";     // date
        detailTexts[2].text = $"{detail.round}";        // round
        detailTexts[3].text = $"{detail.correct}";      // correct
        detailTexts[4].text = $"{detail.miss}";         // miss
        detailTexts[5].text = $"{detail.score}";        // score
        detailTexts[6].text = $"{detail.avgSpeed}";     // avgSpeed
        detailTexts[7].text = $"{detail.maxCombo}";     // maxCombo
    }

    /// <summary>
    /// 選択Imageの操作
    /// </summary>
    void SelectImageControl()
    {
        // 入力受付
        if (inputVector.x != 0 && selectDataNumber != 10)
        {
            if (!delayFlag && inputVector.x > 0.5f)
            {
                selectRankNumber++;
                if (selectRankNumber > 5) selectRankNumber = 0;
                Delay();
            }
            else if (!delayFlag && inputVector.x < -0.5f)
            {
                selectRankNumber--;
                if (selectRankNumber < 0) selectRankNumber = 5;
                Delay();
            }
        }
        if (inputVector.y != 0)
        {
            if (!delayFlag && inputVector.y > 0.5f)
            {
                selectDataNumber--;
                if (selectDataNumber < 0) selectDataNumber = 10;
                Delay();
            }
            else if (!delayFlag && inputVector.y < -0.5f)
            {
                selectDataNumber++;
                if (selectDataNumber > 10) selectDataNumber = 0;
                Delay();
            }
        }

        // 実行
        float y = 245f - (60f * selectDataNumber);

        RectTransform rect = selectImage.transform.GetComponent<RectTransform>();
        if (selectDataNumber != 10) rect.localPosition = new Vector3(-325f, y, 0f);
        else rect.localPosition = new Vector3(875f, -450f, 0f);
    }


    /// <summary>
    /// 決定
    /// </summary>
    public void Enter()
    {
        if (selectDataNumber == 10)
        {
            InfoReset();
            StartSceneManager.Instance.ChangeFadeMenu(StartSceneState.Main);
        }        
    }

    /// <summary>
    /// 情報をリセット
    /// </summary>
    public void InfoReset()
    {
        selectRankNumber = 0;
        selectDataNumber = 0;
    }

    /// <summary>
    /// 遅延
    /// </summary>
    void Delay()
    {
        delayFlag = true;
        StartCoroutine(DelayCoroutine());
    }
    IEnumerator DelayCoroutine()
    {
        yield return new WaitForSeconds(0.15f);
        delayFlag = false;
    }

}
