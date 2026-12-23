using UnityEngine;

public class TappingGameManager : GameGeneral
{
    public override void AdditionInit()
    {
        limitGameMinute = 0.1666667f;
        if (gamePlay == GamePlay.OnePlay)
        {
            notesControllers[0].countDownTime = 999;
            notesControllers[0].totalCorrectAnswner = 999;
        }
        else             
        {
            for (int i = 0; i < 2; i++)
            {
                notesControllers[i].countDownTime = 999;
                notesControllers[i].totalCorrectAnswner = 999;
            }
        }
    }
    public override void CreateNotesTypeList()
    {

    }

    public override int GetNotesTypeList(int round, int currect)
    {
        return 5;
    }
}
