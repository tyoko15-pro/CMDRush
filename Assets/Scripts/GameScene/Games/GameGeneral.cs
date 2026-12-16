using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;
using TMPro;

public abstract class GameGeneral : MonoBehaviour
{
    public static GameGeneral Instance;
    // ‘SGame‹¤’Ê
    public NotesController[] notesControllers = new NotesController[2];
    public List<NotesType> notesTypeList = new List<NotesType>();

    // UI
    [SerializeField] GameObject gameUI;
    TextMeshProUGUI timerText;

    [SerializeField] float startDelayTime = 1;
    [SerializeField] float limitTime;
    public bool testFlag;
    public bool[] readyFlags = new bool[2];
    public bool startFlag;
    public bool gameFlag;

    public abstract int GetNotesTypeList(int i);
    
    public void StartDelay(Action action = null)
    {
        StartCoroutine(StartDelayCoroutine(action));
    }
    IEnumerator StartDelayCoroutine(Action action)
    {
        yield return new WaitForSeconds(startDelayTime);
        if (action != null) action();
    }
}
