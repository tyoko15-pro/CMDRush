using UnityEngine;

public class ChallengeGameManager : GameGeneral
{
    public override void AdditionInit()
    {
        limitGameMinute = 99;
        if (gamePlay == GamePlay.OnePlay)
        {
            notesControllers[0].countDownTime = 1f;
            notesControllers[0].totalCorrectAnswner = 5;
            notesControllers[0].challengeFlag = true;
        }
        else 
        {
            for (int i = 0; i < 2; i++)
            {
                notesControllers[i].countDownTime = 1f;
                notesControllers[i].totalCorrectAnswner = 5;
                notesControllers[i].challengeFlag = true;
            }
        }
    }
    public override void CreateNotesTypeList()
    {
        for (int i = 0; i < 275; i++)
        {
            int type = UnityEngine.Random.Range(0, 4);
            notesTypeList.Add((NotesType)type);
        }
    }

    public override int GetNotesTypeList(int round, int currect)
    {
        int i = ((round - 1) * 5) + currect;
        return (int)notesTypeList[i];
    }
}
