using UnityEngine;

public class BattleGameManager : GameGeneral
{

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CreateNotesTypeList();
        StartDelay(Setup);
    }

    void Setup()
    {
        testFlag = true;
    }

    void Update()
    {
        if (!gameFlag && readyFlags[0] && readyFlags[1])
        {
            notesControllers[0].SetupNotes();
            notesControllers[1].SetupNotes();
            startFlag = true;
        }
    }

    void CreateNotesTypeList()
    {
        for (int i = 0; i < 275; i++)
        {
            int type = UnityEngine.Random.Range(0, 4);
            notesTypeList.Add((NotesType)type);
        }
    }

    public override int GetNotesTypeList(int i)
    {
        return (int)notesTypeList[i];
    }
}
