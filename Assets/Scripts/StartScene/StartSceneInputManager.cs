using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem;
using UnityEngine;

// コントローラの種類
public enum ControllerKind
{
    Keyboard,       // キーボード
    Xbox,           // Xbox
    Nintendo,       // 任天堂
    PlayStaytion,   // プレステ
}

/* StartScene内の入力スクリプトを生成実装 */
public class StartSceneInputManager : MonoBehaviour
{
    public static StartSceneInputManager Instance;

    public StartSceneInput[] startSceneInputs = new StartSceneInput[2];     // 入力スクリプト
    [HideInInspector] public int gameMasterControllerNumber;                       // GameMasterのコントローラ番号

    [SerializeField] GameObject inputPrefab;                    // 入力スクリプトのプレファブ
    ControllerKind[] controllerKinds = new ControllerKind[2];   // コントローラの種類

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ConnectionController();
    }

    /// <summary>
    /// 入力スクリプトを生成
    /// </summary>
    void ConnectionController()
    {
        var gamepads = Gamepad.all;

        if (gamepads.Count >= 1 && inputPrefab != null)
        {
            PlayerInput p1 = PlayerInput.Instantiate(
                inputPrefab,
                playerIndex: 0,
                controlScheme: "Gamepad", // InputActionsで設定したスキーム名
                pairWithDevice: gamepads[0]
            );
            startSceneInputs[0] = p1.GetComponent<StartSceneInput>();
            p1.GetComponent<StartSceneInput>().controllerNumber = 0;
            p1.GetComponent<StartSceneInput>().gamepad = gamepads[0];
            switch (gamepads[0])
            {
                case XInputController:
                    controllerKinds[0] = ControllerKind.Xbox;
                    break;
                case SwitchProControllerHID:
                    controllerKinds[0] = ControllerKind.Nintendo;
                    break;
                case DualSenseGamepadHID:
                case DualShockGamepad:
                    controllerKinds[0] = ControllerKind.PlayStaytion;
                    break;
            }
            StartSceneManager.Instance.UpdateControllerImage(0, controllerKinds[0]);

            p1.transform.parent = transform;
        }
        if (gamepads.Count >= 2 && inputPrefab != null)
        {
            PlayerInput p2 = PlayerInput.Instantiate(
                inputPrefab,
                playerIndex: 1,
                controlScheme: "Gamepad", // InputActionsで設定したスキーム名
                pairWithDevice: gamepads[1]
            );
            startSceneInputs[1] = p2.GetComponent<StartSceneInput>();
            p2.GetComponent<StartSceneInput>().controllerNumber = 1;
            p2.GetComponent<StartSceneInput>().gamepad = gamepads[1]; 
            switch (gamepads[1])
            {
                case XInputController:
                    controllerKinds[1] = ControllerKind.Xbox;
                    break;
                case SwitchProControllerHID:
                    controllerKinds[1] = ControllerKind.Nintendo;
                    break;
                case DualSenseGamepadHID:
                case DualShockGamepad:
                    controllerKinds[1] = ControllerKind.PlayStaytion;
                    break;
            }
            StartSceneManager.Instance.UpdateControllerImage(1, controllerKinds[1]);

            p2.transform.parent = transform;
        }

        if (gamepads.Count == 0)
        {
            PlayerInput p1 = PlayerInput.Instantiate(
                inputPrefab,
                playerIndex: 0,
                controlScheme: "Keyboard&Mouse", // InputActionsで設定したスキーム名
                pairWithDevice: Keyboard.current
            );
            startSceneInputs[0] = p1.GetComponent<StartSceneInput>();
            p1.GetComponent<StartSceneInput>().controllerNumber = 0;
            controllerKinds[0] = ControllerKind.Keyboard;
            controllerKinds[1] = ControllerKind.Keyboard;

            StartSceneManager.Instance.UpdateControllerImage(0, controllerKinds[0]);
            StartSceneManager.Instance.UpdateControllerImage(1, controllerKinds[1]);

            p1.transform.parent = transform;
        }   // Test用
    }
}
