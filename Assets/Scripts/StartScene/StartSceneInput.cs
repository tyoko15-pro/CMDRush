using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;

public class StartSceneInput : MonoBehaviour
{
    StartSceneManager startSceneManager;
    RegisterManager registerManager;

    bool enterFlag;
    bool delayFlag;

    // Register—p
    int currentX;

    void Start()
    {
        startSceneManager = StartSceneManager.Instance;
        registerManager = RegisterManager.Instance;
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
                break;
            case StartSceneState.Game:
                if (!delayFlag && context.ReadValue<Vector2>().x > 0)
                {
                    if (startSceneManager.selectGameNumber < 1) startSceneManager.selectGameNumber++;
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
                    break;
                case StartSceneState.Game:
                    break;
            }
        }        
    }
}
