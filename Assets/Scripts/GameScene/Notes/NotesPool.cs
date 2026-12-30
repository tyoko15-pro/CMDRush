using System.Collections;
using UnityEngine;

public class NotesPool : MonoBehaviour
{
    public static NotesPool Instance;

    [Header("ê›íË")]
    [SerializeField] GameObject notesPrefab;
    [SerializeField] int maxPoolSize;

    GameObject[] pool;
    int currentIndex = 0;

    void Awake()
    {
        Instance = this;
        pool = new GameObject[maxPoolSize];
    }

    void Start()
    {
        StartCoroutine(InitializePoolCoroutine());
    }

    IEnumerator InitializePoolCoroutine()
    {
        int i = 0;
        while (i < maxPoolSize)
        {
            pool[i] = Instantiate(notesPrefab, transform);
            pool[i].SetActive(false); // ç≈èâÇÕîÒï\é¶
            yield return pool[i];
            i++;
        }
    }

    public GameObject GetNotes(Vector2 position, Quaternion rotation)
    {
        GameObject obj = pool[currentIndex];
        obj.SetActive(false);

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.GetComponent<Rigidbody2D>().gravityScale = 0f;
        obj.SetActive(true);

        currentIndex = (currentIndex + 1) % maxPoolSize;

        return obj;
    }

    public void ReturnNotes(GameObject obj, float time = 0)
    {
        StartCoroutine(ReturnNotesCoroutine(obj, time));
    }

    IEnumerator ReturnNotesCoroutine(GameObject obj, float time = 0)
    {
        yield return new WaitForSeconds(time);
        obj.SetActive(false);
        obj.GetComponent<Rigidbody2D>().gravityScale = 0f;
        obj.transform.position = Vector3.zero;
    }
}
