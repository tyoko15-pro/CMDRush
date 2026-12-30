using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    GameObject audioMangerObject;

    // BGM
    AudioSource[] bgmSources;
    AudioClip[] bgmClips;

    // SE
    AudioSource[] seSources;
    AudioClip[] seClips;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        Init();
    }

    void Init()
    {
        audioMangerObject = gameObject;

        // BGMÇ∆SEÇÃèâä˙âª
        bgmSources = new AudioSource[audioMangerObject.transform.GetChild(0).childCount];
        bgmClips = new AudioClip[audioMangerObject.transform.GetChild(0).childCount];
        for (int i = 0; i < audioMangerObject.transform.GetChild(0).childCount; i++)
        {
            bgmSources[i] = audioMangerObject.transform.GetChild(0).GetChild(i).GetComponent<AudioSource>();
            bgmClips[i] = audioMangerObject.transform.GetChild(0).GetChild(i).GetComponent<AudioClip>();
        }

        seSources = new AudioSource[audioMangerObject.transform.GetChild(1).childCount];
        seClips = new AudioClip[audioMangerObject.transform.GetChild(1).childCount];
        for (int i = 0; i < audioMangerObject.transform.GetChild(1).childCount; i++)
        {
            seSources[i] = audioMangerObject.transform.GetChild(1).GetChild(i).GetComponent<AudioSource>();
            seClips[i] = audioMangerObject.transform.GetChild(1).GetChild(i).GetComponent<AudioClip>();
        }
    }

    /* BGMÇÃëÄçÏ */
    public void BGMPlay(int i)
    {
        bgmSources[i].Play();
    }
    public void BGMPause(int i)
    {
        bgmSources[i].Pause();
    }
    public void BGMStop(int i)
    {
        bgmSources[i].Stop();
    }

    /* SEÇÃëÄçÏ */
    public void SEPlayOneShot(int i)
    {
        seSources[i].PlayOneShot(seClips[i]);
    }
}
