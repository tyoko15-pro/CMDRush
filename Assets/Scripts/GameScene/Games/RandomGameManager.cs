using System.Collections.Generic;
using System;
using UnityEngine;

public class RandomGameManager : GameGeneral
{





    public override void CreateNotesTypeList()
    {

    }

    public override int GetNotesTypeList(int i)
    {
        return UnityEngine.Random.Range(0, 4);
    }
}
