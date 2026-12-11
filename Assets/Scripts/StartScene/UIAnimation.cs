using System.Collections;
using UnityEngine;

public class UIAnimation : MonoBehaviour
{
    public void Shrink(RectTransform rect, float time)
    {
        StartCoroutine(ShrinkCoroutine(rect, time));
    }
    public void Expand(RectTransform rect, float time)
    {
        StartCoroutine(ExpandCoroutine(rect, time));
    }

    public void DelayShrink(RectTransform rect, float delayTime, float time)
    {
        StartCoroutine(DelayShrinkCoroutine(rect, delayTime, time));
    }

    IEnumerator ShrinkCoroutine(RectTransform rect, float time)
    {
        float timer = 0;
        rect.gameObject.SetActive(true);
        rect.localScale = Vector3.one;
        while (timer < time)
        {
            timer += Time.deltaTime;
            float s = Mathf.Lerp(1f, 0f, timer / time);
            rect.localScale = new Vector3(s, s, s);
            yield return null;
        }
        rect.localScale = Vector3.zero;
        rect.gameObject.SetActive(false);
    }

    IEnumerator ExpandCoroutine(RectTransform rect, float time)
    {
        float timer = 0;
        rect.gameObject.SetActive(true);
        rect.localScale = Vector3.zero;
        while (timer < time)
        {
            timer += Time.deltaTime;
            float s = Mathf.Lerp(0f, 1f, timer / time);
            rect.localScale = new Vector3(s, s, s);
            yield return null;
        }
        rect.localScale = Vector3.one;
    }

    IEnumerator DelayShrinkCoroutine(RectTransform rect, float delayTime, float time)
    {
        float timer = 0;
        while (timer < delayTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        timer = 0f;

        rect.gameObject.SetActive(true);
        rect.localScale = Vector3.one;
        while (timer < time)
        {
            timer += Time.deltaTime;
            float s = Mathf.Lerp(1f, 0f, timer / time);
            rect.localScale = new Vector3(s, s, s);
            yield return null;
        }
        rect.localScale = Vector3.zero;
        rect.gameObject.SetActive(false);
    }
}
