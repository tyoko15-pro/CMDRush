using System.Collections.Generic;
using System;
using UnityEngine;

public class RandomGameManager : GameGeneral
{
    public override void AdditionInit()
    {
        limitGameMinute = 1;

        if (gamePlay == GamePlay.OnePlay)
        {
            notesControllers[0].countDownTime = 1f;
            notesControllers[0].totalCorrectAnswner = 5;
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                notesControllers[i].countDownTime = 1f;
                notesControllers[i].totalCorrectAnswner = 5;
            }
        }
    }

    public override void CreateNotesTypeList()
    {

    }

    public override int GetNotesTypeList(int round, int currect)
    {
        return UnityEngine.Random.Range(0, 4);
    }
}
