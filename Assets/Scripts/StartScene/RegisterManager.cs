using TMPro;
using UnityEngine;
using UIAnimator;
using UnityEngine.UI;


public class RegisterManager : MonoBehaviour
{
    public static RegisterManager Instance;

    [SerializeField] GameObject registerUI;

    TextMeshProUGUI[] nameTexts = new TextMeshProUGUI[8];
    TextMeshProUGUI limitText;
    string playerName;
    int limitNumber;

    Vector2[,] inputVector = new Vector2[10, 4];
    Image selectImage;
    [HideInInspector] public Vector2 selectVector;
    RectTransform completionWindow;
    TextMeshProUGUI newNameText;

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
        SelectImageControl();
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
                inputVector[x, y] = new Vector2(col, row);
            }
        }
        selectImage = registerUI.transform.GetChild(12).GetComponent<Image>();
        completionWindow = registerUI.transform.GetChild(11).GetComponent<RectTransform>();
        newNameText = registerUI.transform.GetChild(11).GetChild(3).GetComponent<TextMeshProUGUI>();
        
        // Textを初期化        
        InfoReset();
    }

    void SelectImageControl()
    {
        if(selectVector.y != 4) selectImage.rectTransform.localPosition = inputVector[(int)selectVector.x, (int)selectVector.y];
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
        "UVWXYZ-~!?", // y = 2（Zのあとに記号を配置する例）
        "0123456789"  // y = 3（x=0〜8が1〜9、x=9が0）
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
                if (!string.IsNullOrEmpty(playerName))
                {
                    playerName = playerName.Substring(0, playerName.Length - 1);
                    nameTexts[limitNumber - 1].text = $"";
                    limitNumber--;
                    limitText.text = $"{limitNumber}/8";
                }
            }
            else if (selectVector.x == 1)
            {
                InfoReset();
                StartSceneManager.Instance.ChangeFadeMenu(StartSceneState.Main);
            }
            else if (selectVector.x == 2)
            {
                DataManager.Instance.RegisterPlayer(playerName);
                UIAnimation.Expand(completionWindow, this, 0.1f);
                newNameText.text = playerName;

                UIAnimation.DelayShrink(completionWindow, this, 1f, 0.1f);
                InfoReset();
            }
        }
    }

    void InfoReset()
    {
        for (int i = 0; i < nameTexts.Length; i++)
        {
            nameTexts[i].text = $"";
        }
        limitText.text = $"0/8";

        selectVector = Vector2.zero;
        selectImage.rectTransform.localPosition = inputVector[0, 0];
        playerName = null;
        limitNumber = 0;
    }
}
