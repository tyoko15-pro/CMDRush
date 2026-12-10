using UnityEngine;
using UnityEngine.InputSystem;

public class StartSceneInputManager : MonoBehaviour
{
    [SerializeField] GameObject inputPrefab;
    void Start()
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

            p1.transform.parent = transform;
        }
    }

    void Update()
    {
        
    }
}
