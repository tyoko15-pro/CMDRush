using UnityEngine.InputSystem;
using UnityEngine;

/* StartSceneのInput実装 */
public class StartSceneInput : MonoBehaviour
{
    public int controllerNumber;        // コントローラの番号
    public Gamepad gamepad;             // コントローラ情報

    /* 各Manager */
    StartSceneManager startSceneManager;
    StartSceneInputManager startSceneInputManager;
    RegisterManager registerManager;
    RankingManager rankingManager;

    void Start()
    {
        // 各Managerを取得
        startSceneManager = StartSceneManager.Instance;
        startSceneInputManager = StartSceneInputManager.Instance;
        registerManager = RegisterManager.Instance;
        rankingManager = RankingManager.Instance;
    }

    /// <summary>
    /// 左スティック入力
    /// </summary>
    /// <param name="context"></param>
    public void InputLeftStick(InputAction.CallbackContext context)
    {
        if (FadeManager.Instance.fade.fadeFlag) return;

        if (startSceneInputManager.gameMasterControllerNumber != controllerNumber) return;
        switch (startSceneManager.state)
        {
            case StartSceneState.Main:
                if (context.performed) startSceneManager.inputVector.x = context.ReadValue<Vector2>().x;                
                else if (context.canceled) startSceneManager.inputVector.x = 0f;
                break;
            case StartSceneState.Register:
                if (context.performed)
                {
                    registerManager.inputVector.x = context.ReadValue<Vector2>().x;
                    registerManager.inputVector.y = context.ReadValue<Vector2>().y;
                }
                else if (context.canceled) registerManager.inputVector = Vector2.zero;                
                break;
            case StartSceneState.Ranking:
                if (context.performed)
                {
                    rankingManager.inputVector.x = context.ReadValue<Vector2>().x;
                    rankingManager.inputVector.y = context.ReadValue<Vector2>().y;
                }
                else if (context.canceled) rankingManager.inputVector = Vector2.zero;
                break;
            case StartSceneState.Game:
                if (context.performed)
                {
                    startSceneManager.inputVector.x = context.ReadValue<Vector2>().x;
                    startSceneManager.inputVector.y = context.ReadValue<Vector2>().y;
                }
                else if (context.canceled) startSceneManager.inputVector = Vector2.zero;
                break;
            case StartSceneState.Kind:
                if (context.performed)
                {
                    startSceneManager.inputVector.x = context.ReadValue<Vector2>().x;
                    startSceneManager.inputVector.y = context.ReadValue<Vector2>().y;
                }
                else if (context.canceled) startSceneManager.inputVector = Vector2.zero;
                break;
        }
    }
    /// <summary>
    /// 決定入力
    /// </summary>
    /// <param name="context"></param>
    public void InputEnter(InputAction.CallbackContext context)
    {
        if (FadeManager.Instance.fade.fadeFlag) return;

        if (startSceneInputManager.gameMasterControllerNumber != controllerNumber) return;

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
    /// <summary>
    /// 戻る入力
    /// </summary>
    /// <param name="context"></param>
    public void InputReturn(InputAction.CallbackContext context)
    {
        if (FadeManager.Instance.fade.fadeFlag) return;

        if (startSceneInputManager.gameMasterControllerNumber != controllerNumber) return;
        
        if (context.started) startSceneManager.Ruturn();
    }
    /// <summary>
    /// プレイヤーネーム変更入力
    /// </summary>
    /// <param name="context"></param>
    public void InputChangeName(InputAction.CallbackContext context)
    {
        if (FadeManager.Instance.fade.fadeFlag) return;

        if (startSceneManager.state == StartSceneState.Game)
        {
            if (context.started) startSceneManager.SelectPlayerName(controllerNumber, context.ReadValue<float>());
        }
    }
    /// <summary>
    /// ゲームマスター奪取入力
    /// </summary>
    /// <param name="context"></param>
    public void InputChangeGameMaster(InputAction.CallbackContext context)
    {
        // GameMasterの権利を奪取
        // Command : 右、左、上、下
        if (startSceneInputManager.gameMasterControllerNumber == controllerNumber) return;

        int i = 0;
        if (context.ReadValue<Vector2>().x > 0.5f) i = 0;
        else if (context.ReadValue<Vector2>().x < -0.5f) i = 1;
        else if (context.ReadValue<Vector2>().y > 0.5f) i = 2;
        else if (context.ReadValue<Vector2>().y < -0.5f) i = 3;

        if (context.started) startSceneManager.ChangeGameMaster(i);
    }

    public void InputGameEnd(InputAction.CallbackContext context)
    {
        if (context.started) StartSceneManager.Instance.GemeEnd();
    }
}
