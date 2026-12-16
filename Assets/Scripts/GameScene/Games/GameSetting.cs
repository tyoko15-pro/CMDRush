using UnityEngine;

public enum GamePlay
{
    OnePlay,
    TwoPlay
}

public enum GameMode
{
    Match,
    Practice
}

public enum GameKind
{
    Random,
    Battle,
    Tapping,
    Challenge
}

public class GameSetting : MonoBehaviour
{
    public static GameSetting Instance;
    // GameÇÃê›íË
    public GamePlay gamePlay;
    public GameMode gameMode;
    public GameKind gameKind;
    // PlayerÇÃê›íË
    public int[] playerNumbers = new int[2];

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
