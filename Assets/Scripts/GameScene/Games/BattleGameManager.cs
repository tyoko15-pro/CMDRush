using UnityEngine;

public class BattleGameManager : GameGeneral
{
    public override void CreateNotesTypeList()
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
