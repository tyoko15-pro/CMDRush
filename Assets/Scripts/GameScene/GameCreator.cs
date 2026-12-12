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

public class GameCreator : MonoBehaviour
{
    public static GameCreator Instance;

    public GamePlay gamePlay;
    public GameMode gameMode;
    public GameKind gameKind;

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
