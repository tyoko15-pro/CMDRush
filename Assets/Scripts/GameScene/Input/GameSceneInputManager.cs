using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem;
using UnityEngine;

public class GameSceneInputManager : MonoBehaviour
{
    public static GameSceneInputManager Instance;

    public NotesController[] notesControllers = new NotesController[2];

    [SerializeField] GameObject inputPrefab;
    ControllerKind[] controllerKinds = new ControllerKind[2];

    bool connectionFlag;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (!connectionFlag) ConnectionController();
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
            p1.GetComponent<GameSceneInput>().playerNumber = 0;
            p1.GetComponent<GameSceneInput>().controllerKind = controllerKinds[0];
            p1.GetComponent<GameSceneInput>().NotesController = notesControllers[0];
            p1.GetComponent<GameSceneInput>().Gamepad = gamepads[0];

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
            p2.GetComponent<GameSceneInput>().playerNumber = 1;
            p2.GetComponent<GameSceneInput>().controllerKind = controllerKinds[1];
            p2.GetComponent<GameSceneInput>().NotesController = notesControllers[1];
            p2.GetComponent<GameSceneInput>().Gamepad = gamepads[1];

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
            PlayerInput p2 = PlayerInput.Instantiate(
                inputPrefab,
                playerIndex: 1,
                controlScheme: "Keyboard&Mouse", // InputActionsで設定したスキーム名
                pairWithDevice: Keyboard.current
            );
            controllerKinds[0] = ControllerKind.Keyboard;
            controllerKinds[1] = ControllerKind.Keyboard;
            p1.GetComponent<GameSceneInput>().playerNumber = 0;
            p2.GetComponent<GameSceneInput>().playerNumber = 1;
            p1.GetComponent<GameSceneInput>().controllerKind = controllerKinds[0];
            p2.GetComponent<GameSceneInput>().controllerKind = controllerKinds[1];
            p1.GetComponent<GameSceneInput>().NotesController = notesControllers[0];
            p2.GetComponent<GameSceneInput>().NotesController = notesControllers[1];

            p1.transform.parent = transform;
            p2.transform.parent = transform;
        }
        connectionFlag = true;
    }
}
