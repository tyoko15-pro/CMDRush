using UnityEngine.InputSystem;
using UnityEngine;

public class GameSceneInput : MonoBehaviour
{
    public int playerNumber;
    GameGeneral game;
    Gamepad gamepad;
    public Gamepad Gamepad
    {
        get => gamepad;
        set
        {
            gamepad = value;
            notesController.gamepad = value;
        }
    }
    NotesController notesController;    
    public NotesController NotesController
    {
        get => notesController;
        set
        {
            notesController = value;
            notesController.ControllerKind = controllerKind;
        }
    }

    public ControllerKind controllerKind;

    // Notesデザイン変更
    bool changeNotesDesignFlag;

    bool onceFlag;

    void Start()
    {
        game = GameGeneral.Instance;
    }

    public void InputRightButton(InputAction.CallbackContext context)
    {
        if (context.started && (game.testFlag || game.gameFlag))
        {
            notesController.JudgeNotes(0);
        }
    }
    public void InputLeftButton(InputAction.CallbackContext context)
    {
        if (context.started && (game.testFlag || game.gameFlag))
        {
            notesController.JudgeNotes(1);
        }
    }
    public void InputUpButton(InputAction.CallbackContext context)
    {
        if (context.started && (game.testFlag || game.gameFlag))
        {
            notesController.JudgeNotes(2);
        }
        else if (context.started && game.endFlag && !onceFlag)
        {
            if (GameSetting.Instance.contactPlayerNumber != playerNumber) return; 

            game.AgainEnter();
            onceFlag = true;
        }
    }
    public void InputDownButton(InputAction.CallbackContext context)
    {
        if (context.started && (game.testFlag || game.gameFlag))
        {
            notesController.JudgeNotes(3);
        }
        else if (context.started && game.endFlag && !onceFlag)
        {
            if (GameSetting.Instance.contactPlayerNumber != playerNumber) return;

            game.ReturnEnter();
            onceFlag = true;
        }
    }

    public void InputChangeNotesDesign(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            changeNotesDesignFlag = (!changeNotesDesignFlag) ? true : false;
            if (!changeNotesDesignFlag) notesController.NotesDesignNumber = (int)controllerKind;
            else notesController.NotesDesignNumber = 0;
        }
    }
}
