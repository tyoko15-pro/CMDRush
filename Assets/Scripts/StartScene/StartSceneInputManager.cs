using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem;
using UnityEngine;

public enum ControllerKind
{
    Keyboard,
    Xbox,
    Nintendo,
    PlayStaytion,    
}

public class StartSceneInputManager : MonoBehaviour
{
    public static StartSceneInputManager Instance;

    public StartSceneInput[] startSceneInputs = new StartSceneInput[2];
    [HideInInspector] public int contactPlayerNumber;

    [SerializeField] GameObject inputPrefab;
    ControllerKind[] controllerKinds = new ControllerKind[2];

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ConnectionController();
    }

    void Update()
    {
        
    }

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
            p1.GetComponent<StartSceneInput>().playerNumber = 0;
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
            p2.GetComponent<StartSceneInput>().playerNumber = 1;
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
            p1.GetComponent<StartSceneInput>().playerNumber = 0;
            controllerKinds[0] = ControllerKind.Keyboard;
            controllerKinds[1] = ControllerKind.Keyboard;

            StartSceneManager.Instance.UpdateControllerImage(0, controllerKinds[0]);
            StartSceneManager.Instance.UpdateControllerImage(1, controllerKinds[1]);

            p1.transform.parent = transform;
        }
    }
}
