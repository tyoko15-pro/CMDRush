using System;
using UnityEngine;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;
    [SerializeField] public Fade fade;

    [SerializeField] Texture maskTexture;
    [SerializeField, Range(0, 1)] float fadeRange;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);            
        }
        else Destroy(gameObject);
    }
    void Start()
    {
        fade = GetComponent<Fade>();
    }

    void OnValidate()
    {
        fade.maskTexture = maskTexture;
        fade.Range = fadeRange;
    }
}
