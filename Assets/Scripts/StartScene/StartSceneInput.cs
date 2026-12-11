using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;

public class StartSceneInput : MonoBehaviour
{
    public int playerNumber;

    StartSceneManager startSceneManager;
    StartSceneInputManager startSceneInputManager;
    RegisterManager registerManager;
    RankingManager rankingManager;

    bool delayFlag;

    // Registeróp
    int currentX;

    void Start()
    {
        startSceneManager = StartSceneManager.Instance;
        startSceneInputManager = StartSceneInputManager.Instance;
        registerManager = RegisterManager.Instance;
        rankingManager = RankingManager.Instance;
    }

    void Update()
    {
        
    }

    IEnumerator Delay(float time)
    {
        float timer = 0;
        delayFlag = true;
        while (timer < time)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        delayFlag = false;
    }

    public void InputLeftStick(InputAction.CallbackContext context)
    {
        if (startSceneInputManager.contactPlayerNumber == playerNumber) return;
        
        switch (startSceneManager.state)
        {
            case StartSceneState.Main:
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (startSceneManager.selectMainNumber < 2) startSceneManager.selectMainNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (startSceneManager.selectMainNumber > 0) startSceneManager.selectMainNumber--;
                    StartCoroutine(Delay(0.1f));
                }
                break;
            case StartSceneState.Register:
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (registerManager.selectVector.y != 4)
                    {
                        if (registerManager.selectVector.x < 9) registerManager.selectVector.x++;
                        currentX = (int)registerManager.selectVector.x;
                        StartCoroutine(Delay(0.1f));
                    }
                    else
                    {
                        if (registerManager.selectVector.x < 2) registerManager.selectVector.x++;
                        StartCoroutine(Delay(0.1f));
                    }
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (registerManager.selectVector.x > 0) registerManager.selectVector.x--;
                    if (registerManager.selectVector.y != 4) currentX = (int)registerManager.selectVector.x;
                    StartCoroutine(Delay(0.1f));
                }
                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (registerManager.selectVector.y == 4) registerManager.selectVector.x = currentX;
                    if (registerManager.selectVector.y > 0) registerManager.selectVector.y--;
                    StartCoroutine(Delay(0.1f));
                }
                if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (registerManager.selectVector.y < 4)
                    {
                        registerManager.selectVector.y++;
                        if (registerManager.selectVector.y == 4) registerManager.selectVector.x = 0;
                    }
                    StartCoroutine(Delay(0.1f));
                }
                break;
            case StartSceneState.Ranking:
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (rankingManager.selectRankNumber < 5) rankingManager.selectRankNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (rankingManager.selectRankNumber > 0) rankingManager.selectRankNumber--;
                    StartCoroutine(Delay(0.1f));
                }

                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (rankingManager.selectDataNumber > 0) rankingManager.selectDataNumber--;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (rankingManager.selectDataNumber < 10) rankingManager.selectDataNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                break;
            case StartSceneState.Game:
                Debug.Log("aa");
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (startSceneManager.selectGameNumber < 2) startSceneManager.selectGameNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (startSceneManager.selectGameNumber > 0) startSceneManager.selectGameNumber--;
                    StartCoroutine(Delay(0.1f));
                }

                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (startSceneManager.selectModeNumber > 0) startSceneManager.selectModeNumber--;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (startSceneManager.selectModeNumber < 1) startSceneManager.selectModeNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                break;
        }
        
    }

    public void InputEnter(InputAction.CallbackContext context)
    {
        if (startSceneInputManager.contactPlayerNumber == playerNumber) return;

        if (context.started)
        {
            switch (startSceneManager.state)
            {
                case StartSceneState.Main:
                    startSceneManager.MainMenuEnter();
                    break;
                case StartSceneState.Register:
                    registerManager.Enter();
                    break;
                case StartSceneState.Ranking:
                    rankingManager.Enter();
                    break;
                case StartSceneState.Game:
                    startSceneManager.GameMenuEnter();
                    break;
            }
        }        
    }

    public void InputChangeName(InputAction.CallbackContext context)
    {
        if (!delayFlag && context.ReadValue<float>() > 0)
        {
            if (startSceneManager.selectPlayerNumbers[playerNumber] < DataManager.Instance.db.players.Count -1) startSceneManager.selectPlayerNumbers[playerNumber]++;
            // PlayerÇ™îÌÇ¡ÇΩèÍçá
            int more = (playerNumber == 0) ? 1 : 0;
            if (startSceneManager.selectPlayerNumbers[playerNumber] == startSceneManager.selectPlayerNumbers[more])
            {
                if (startSceneManager.selectPlayerNumbers[playerNumber] + 1 < DataManager.Instance.db.players.Count - 1) startSceneManager.selectPlayerNumbers[playerNumber]++;
                else startSceneManager.selectPlayerNumbers[playerNumber]--;
            }
            StartCoroutine(Delay(0.1f));
        }
        else if (!delayFlag && context.ReadValue<float>() < 0)
        {
            if (startSceneManager.selectPlayerNumbers[playerNumber] > 0) startSceneManager.selectPlayerNumbers[playerNumber]--;
            // PlayerÇ™îÌÇ¡ÇΩèÍçá
            int more = (playerNumber == 0) ? 1 : 0;
            if (startSceneManager.selectPlayerNumbers[playerNumber] == startSceneManager.selectPlayerNumbers[more])
            {
                if (startSceneManager.selectPlayerNumbers[playerNumber] - 1 < DataManager.Instance.db.players.Count - 1) startSceneManager.selectPlayerNumbers[playerNumber]--;
                else startSceneManager.selectPlayerNumbers[playerNumber]++;
            }
            StartCoroutine(Delay(0.1f)); 
        }
    }
}
