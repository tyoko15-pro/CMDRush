using UnityEngine.InputSystem;
using UnityEngine;

public class GameSceneInput : MonoBehaviour
{
    GameGeneral game;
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
    }
    public void InputDownButton(InputAction.CallbackContext context)
    {
        if (context.started && (game.testFlag || game.gameFlag))
        {
            notesController.JudgeNotes(3);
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
