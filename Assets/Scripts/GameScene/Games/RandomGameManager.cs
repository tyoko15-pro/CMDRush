using System.Collections.Generic;
using System;
using UnityEngine;

public class RandomGameManager : GameGeneral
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
        //testFlag = true;
        gameFlag = true;//‰¼’u‚«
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

    }

    public override int GetNotesTypeList(int i)
    {
        return UnityEngine.Random.Range(0, 4);
    }
}
