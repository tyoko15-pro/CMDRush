using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;

public class StartSceneInput : MonoBehaviour
{
    StartSceneManager startSceneManager;
    RegisterManager registerManager;

    bool enterFlag;
    bool delayFlag;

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
                break;
            case StartSceneState.Ranking:
                break;
            case StartSceneState.Game:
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
                    break;
                case StartSceneState.Ranking:
                    break;
                case StartSceneState.Game:
                    break;
            }
        }        
    }
}
