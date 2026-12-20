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
        if (startSceneInputManager.contactPlayerNumber != playerNumber) return;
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
                        else registerManager.selectVector.x = 0;
                        currentX = (int)registerManager.selectVector.x;
                    }
                    else
                    {
                        if (registerManager.selectVector.x < 2) registerManager.selectVector.x++;
                        else registerManager.selectVector.x = 0;
                    }
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (registerManager.selectVector.y != 4)
                    {
                        if (registerManager.selectVector.x > 0) registerManager.selectVector.x--;
                        else registerManager.selectVector.x = 9;
                        currentX = (int)registerManager.selectVector.x;
                    }
                    else
                    {
                        if (registerManager.selectVector.x > 0) registerManager.selectVector.x--;
                        else registerManager.selectVector.x = 2;
                    }
                    StartCoroutine(Delay(0.1f));
                }
                
                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (registerManager.selectVector.y == 4) registerManager.selectVector.x = currentX;
                    if (registerManager.selectVector.y > 0) registerManager.selectVector.y--;
                    else
                    {
                        registerManager.selectVector.y = 4;
                        registerManager.selectVector.x = 0;
                    }
                    StartCoroutine(Delay(0.1f));
                }
                if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (registerManager.selectVector.y < 4)
                    {
                        registerManager.selectVector.y++;
                        if (registerManager.selectVector.y == 4) registerManager.selectVector.x = 0;
                    }
                    else
                    {
                        registerManager.selectVector.x = currentX;
                        registerManager.selectVector.y = 0;
                    }
                    StartCoroutine(Delay(0.1f));
                }
                break;
            case StartSceneState.Ranking:
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (rankingManager.selectRankNumber < 5) rankingManager.selectRankNumber++;
                    else rankingManager.selectRankNumber = 0;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (rankingManager.selectRankNumber > 0) rankingManager.selectRankNumber--;
                    else rankingManager.selectRankNumber = 5;
                    StartCoroutine(Delay(0.1f));
                }

                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (rankingManager.selectDataNumber > 0) rankingManager.selectDataNumber--;
                    else rankingManager.selectDataNumber = 10;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (rankingManager.selectDataNumber < 10) rankingManager.selectDataNumber++;
                    else rankingManager.selectDataNumber = 0;
                    StartCoroutine(Delay(0.1f));
                }
                break;
            case StartSceneState.Game:

                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (startSceneManager.selectPlayNumber < 2) startSceneManager.selectPlayNumber++;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                {
                    if (startSceneManager.selectPlayNumber > 0) startSceneManager.selectPlayNumber--;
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
            case StartSceneState.Kind:
                //if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                //{
                //    if (startSceneManager.selectKindNumber <= 3) startSceneManager.selectKindNumber = 4;
                //    else if (startSceneManager.selectKindNumber > 3) startSceneManager.selectKindNumber = 0;
                //    StartCoroutine(Delay(0.1f));
                //}
                //else if (!delayFlag && context.ReadValue<Vector2>().x < 0)
                //{
                //    if (startSceneManager.selectKindNumber <= 3) startSceneManager.selectKindNumber = 4;
                //    else if (startSceneManager.selectKindNumber > 3) startSceneManager.selectKindNumber = 0;
                //    StartCoroutine(Delay(0.1f));
                //}

                if (!delayFlag && context.ReadValue<Vector2>().y > 0)
                {
                    if (startSceneManager.selectKindNumber > 0) startSceneManager.selectKindNumber--;
                    else startSceneManager.selectKindNumber = 4;
                    StartCoroutine(Delay(0.1f));
                }
                else if (!delayFlag && context.ReadValue<Vector2>().y < 0)
                {
                    if (startSceneManager.selectKindNumber < 4) startSceneManager.selectKindNumber++;
                    else startSceneManager.selectKindNumber = 0;
                    StartCoroutine(Delay(0.1f));
                }
                break;
        }
        
    }

    public void InputEnter(InputAction.CallbackContext context)
    {
        if (startSceneInputManager.contactPlayerNumber != playerNumber) return;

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
                    startSceneManager.PlayMenuEnter();
                    break;
                case StartSceneState.Kind:
                    startSceneManager.KindMenuEnter();
                    break;
            }
        }        
    }

    public void InputChangeName(InputAction.CallbackContext context)
    {
        switch (startSceneManager.state) 
        {
            case StartSceneState.Main:
            case StartSceneState.Register:
            case StartSceneState.Ranking:
            case StartSceneState.Kind:
                break;
            case StartSceneState.Game:
                if (!delayFlag && context.ReadValue<float>() > 0)
                {
                    if (startSceneManager.selectPlayerNumbers[playerNumber] < DataManager.Instance.db.players.Count - 1) startSceneManager.selectPlayerNumbers[playerNumber]++;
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
                break;
        }
    }
}
