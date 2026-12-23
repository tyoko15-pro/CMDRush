using System.Collections;
using UnityEngine;

/* UIÉAÉjÉÅÅ[ÉVÉáÉìÇÃé¿ëï */
namespace UIAnimator
{
    public static class UIAnimation
    {
        // èkè¨
        public static void Shrink(this RectTransform rect, MonoBehaviour runner, float time)
        {
            runner.StartCoroutine(ShrinkCoroutine(rect, time));
        }
        // ägëÂ
        public static void Expand(this RectTransform rect, MonoBehaviour runner, float time)
        {
            runner.StartCoroutine(ExpandCoroutine(rect, time));
        }

        // íxâÑå„èkè¨
        public static void DelayShrink(this RectTransform rect, MonoBehaviour runner, float delayTime, float time)
        {
            runner.StartCoroutine(DelayShrinkCoroutine(rect, delayTime, time));
        }

        static IEnumerator ShrinkCoroutine(RectTransform rect, float time)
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

        static IEnumerator ExpandCoroutine(RectTransform rect, float time)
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

        static IEnumerator DelayShrinkCoroutine(RectTransform rect, float delayTime, float time)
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
}