using UnityEngine.SceneManagement;
using System.Collections;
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

    [SerializeField] GameObject gameManagerPrefab;

    // GameÇÃê›íË
    public GamePlay gamePlay;
    public GameMode gameMode;
    public GameKind gameKind;
    // PlayerÇÃê›íË
    public int[] playerNumbers = new int[2];
    public int contactPlayerNumber;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void CreateGameManager()
    {
        StartCoroutine(CreateGameManagerCoroutine());
    }

    IEnumerator CreateGameManagerCoroutine()
    {
        yield return SceneManager.LoadSceneAsync("GameScene");
        FadeManager.Instance.fade.StartFadeSceneStart(0.5f, 0.5f);

        GameObject game = Instantiate(gameManagerPrefab);
        GameGeneral manager = null;

        switch (gameKind)
        {            
            case GameKind.Random:
                manager =  game.AddComponent<RandomGameManager>();
                manager.gamePlay = gamePlay;
                manager.gameMode = gameMode;
                manager.limitGameMinute = 1;
                break;
            case GameKind.Battle:
                manager =  game.AddComponent<BattleGameManager>();
                manager.gamePlay = gamePlay;
                manager.gameMode = gameMode; 
                manager.limitGameMinute = 1; 
                break;
            case GameKind.Tapping:
                manager =  game.AddComponent<TappingGameManager>();
                manager.gamePlay = gamePlay;
                manager.gameMode = gameMode; 
                manager.limitGameMinute = 0.1666667f;
                break;
            case GameKind.Challenge:
                manager =  game.AddComponent<ChallengeGameManager>();
                manager.gamePlay = gamePlay;
                manager.gameMode = gameMode; 
                manager.limitGameMinute = 99;
                break;
        }
        
        switch (gamePlay)
        {
            case GamePlay.OnePlay:
                manager.playerNumbers[0] = playerNumbers[0];
                break;
            case GamePlay.TwoPlay:
                for (int i = 0; i < 2; i++) manager.playerNumbers[i] = playerNumbers[i];
                break;
        }
        game.transform.SetParent(null);
    }

    public void ReturnStartScene()
    {
        StartCoroutine(ReturnStartSceneCoroutine());
    }

    IEnumerator ReturnStartSceneCoroutine()
    {
        FadeManager.Instance.fade.FadeRange(1f);
        yield return SceneManager.LoadSceneAsync("StartScene");
        FadeManager.Instance.fade.StartFadeSceneStart(0.5f, 0.5f);
    }
}
