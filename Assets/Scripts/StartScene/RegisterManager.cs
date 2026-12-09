using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

public class RegisterManager : MonoBehaviour
{
    public static RegisterManager Instance;

    TextMeshProUGUI[] nameTexts = new TextMeshProUGUI[8];
    TextMeshProUGUI limitText;

    Vector2[,] inputVecter = new Vector2[10, 4];
    Image selectImage;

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
        
    }

    void Init()
    {
        // æ“¾
        for (int i = 0; i < nameTexts.Length; i++)
        {
            nameTexts[i] = transform.GetChild(4).GetChild(i).GetComponent<TextMeshProUGUI>();
        }
        limitText = transform.GetChild(3).GetComponent<TextMeshProUGUI>();
        // c93.75 c•112.5
        // ‰¡-675  ‰¡•133.75
        for (int y = 0; y < 4; y++)
        {
            float row = 93.75f - 112.5f * y;
            for (int x = 0; x < 10; x++)
            {
                float col = -675f +133.75f * x;
                inputVecter[x, y] = new Vector2(col, row);
            }
        }
        selectImage = transform.GetChild(10).GetComponent<Image>();

        // Text‚ğ‰Šú‰»        
        for (int i = 0; i < nameTexts.Length; i++)
        {
            nameTexts[i].text = $"";
        }
        limitText.text = $"0/8";

        selectImage.rectTransform.localPosition = inputVecter[0, 0];
    }
}
