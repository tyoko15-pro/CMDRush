using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UIAnimator;
using TMPro;

/* StartScene内のプレイヤーネーム登録の実装 */
public class RegisterManager : MonoBehaviour
{
    public static RegisterManager Instance;

    /* UI */
    [SerializeField] GameObject registerUI;
    TextMeshProUGUI[] nameTexts = new TextMeshProUGUI[8];
    TextMeshProUGUI limitText;
    string playerName;
    int limitNumber;
    Vector2[,] inputPositions = new Vector2[10, 4];
    Image selectImage;
    [HideInInspector] public Vector2 selectVector;
    RectTransform completionWindow;
    TextMeshProUGUI newNameText;
    TextMeshProUGUI notifyText;
    [HideInInspector] public bool notifyFlag;
    [HideInInspector] public bool successFlag;
    [HideInInspector] public bool returnFlag;

    int currentX;
    [HideInInspector] public Vector2 inputVector;
    bool delayFlag;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Init();
    }

    void Update()
    {
        Control();
        SelectImageControl();
    }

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

    void Init()
    {
        // 取得
        for (int i = 0; i < nameTexts.Length; i++)
        {
            nameTexts[i] = registerUI.transform.GetChild(4).GetChild(i).GetComponent<TextMeshProUGUI>();
        }
        limitText = registerUI.transform.GetChild(3).GetComponent<TextMeshProUGUI>();
        // 縦93.75 縦幅112.5
        // 横-675  横幅133.75
        for (int y = 0; y < 4; y++)
        {
            float row = 93.75f - 112.5f * y;
            for (int x = 0; x < 10; x++)
            {
                float col = -675f +135f * x;
                inputPositions[x, y] = new Vector2(col, row);
            }
        }
        selectImage = registerUI.transform.GetChild(12).GetComponent<Image>();
        completionWindow = registerUI.transform.GetChild(11).GetComponent<RectTransform>();
        notifyText = registerUI.transform.GetChild(11).GetChild(3).GetComponent<TextMeshProUGUI>();
        newNameText = registerUI.transform.GetChild(11).GetChild(4).GetComponent<TextMeshProUGUI>();
        
        // Textを初期化        
        InfoReset();
    }

    void Control()
    {
        if (string.IsNullOrEmpty(playerName)) returnFlag = true;        
        else returnFlag = false;
    }

    void SelectImageControl()
    {
        // 入力受付
        if (!delayFlag && inputVector.x != 0)
        {            
            if (selectVector.y != 4)
            {
                if (inputVector.x > 0.5f)
                {
                    selectVector.x++;
                    if (selectVector.x > 9) selectVector.x = 0;
                    currentX = (int)selectVector.x;
                    Delay();
                }
                else if (inputVector.x < -0.5f)
                {
                    selectVector.x--;
                    if (selectVector.x < 0) selectVector.x = 9;
                    currentX = (int)selectVector.x; 
                    Delay();
                }
            }
            else
            {
                if (inputVector.x > 0.5f)
                {
                    selectVector.x++;
                    if (selectVector.x > 2) selectVector.x = 0;
                    Delay();
                }
                else if (inputVector.x < -0.5f)
                {
                    selectVector.x--;
                    if (selectVector.x < 0) selectVector.x = 2;
                    Delay();
                }                
            }
        }
        if (!delayFlag && inputVector.y != 0)
        {
            if (inputVector.y > 0.5f)
            {
                if (selectVector.y == 4) selectVector.x = currentX;
                selectVector.y--;
                if (selectVector.y < 0)
                {
                    selectVector.y = 4;
                    selectVector.x = 0;
                }
                Delay();
            }
            else if (inputVector.y < -0.5f)
            {
                selectVector.y++;
                if (selectVector.y == 4) selectVector.x = 0;
                if (selectVector.y > 4)
                {
                    selectVector.y = 0;
                    selectVector.x = currentX;
                }
                Delay();
            }
        }

        // 実行
        if(selectVector.y != 4) selectImage.rectTransform.localPosition = inputPositions[(int)selectVector.x, (int)selectVector.y];
        else
        {
            if (selectVector.x == 0) selectImage.rectTransform.localPosition = new Vector2(-575f, -400f);
            else if (selectVector.x == 1) selectImage.rectTransform.localPosition = new Vector2(-175f, -400f);
            else if (selectVector.x == 2) selectImage.rectTransform.localPosition = new Vector2(225f, -400f);
        }
    }

    private readonly string[] keyRows = new string[]
    {
        "ABCDEFGHIJ", // y = 0
        "KLMNOPQRST", // y = 1
        "UVWXYZ+-!?", // y = 2
        "0123456789"  // y = 3
    };

    public void Enter()
    {
        if (selectVector.y != 4)
        {
            int x = Mathf.RoundToInt(selectVector.x);
            int y = Mathf.RoundToInt(selectVector.y);

            if (y >= 0 && y < keyRows.Length && x >= 0 && x < keyRows[y].Length && limitNumber < 8)
            {
                char selectedChar = keyRows[y][x];
                playerName += selectedChar;
                nameTexts[limitNumber].text = $"{selectedChar}";
                limitNumber++;
                limitText.text = $"{limitNumber}/8";
            }
        }
        else
        {
            if (selectVector.x == 0)
            {
                BackSpace();
            }
            else if (selectVector.x == 1)
            {
                InfoReset();
                StartSceneManager.Instance.ChangeFadeMenu(StartSceneState.Main);
            }
            else if (selectVector.x == 2)
            {
                if (limitNumber != 0) RegisterNotify();                
            }
        }
    }

    public void BackSpace()
    {
        if (!string.IsNullOrEmpty(playerName))
        {
            playerName = playerName.Substring(0, playerName.Length - 1);
            nameTexts[limitNumber - 1].text = $"";
            limitNumber--;
            limitText.text = $"{limitNumber}/8";
        }
    }

    public void RegisterNotify()
    {
        StartCoroutine(RegisterNotifyCoroutine());
    }

    IEnumerator RegisterNotifyCoroutine()
    {        
        yield return DataManager.Instance.RegisterPlayer(playerName);
        // 成功
        UIAnimation.Expand(completionWindow, this, 0.1f);
        if (successFlag)
        {            
            notifyText.text = $"New Player";
            newNameText.text = playerName;
            InfoReset();
        }
        // 既存
        else
        {
            notifyText.text = $"Already Registered";
            newNameText.text = playerName;
        }
        UIAnimation.DelayShrink(completionWindow, this, 1f, 0.1f);
    }

    public void InfoReset()
    {
        for (int i = 0; i < nameTexts.Length; i++)
        {
            nameTexts[i].text = $"";
        }
        limitText.text = $"0/8";

        selectVector = Vector2.zero;
        selectImage.rectTransform.localPosition = inputPositions[0, 0];
        playerName = null;
        limitNumber = 0;

        notifyFlag = false;
        successFlag = false;
    }
}
