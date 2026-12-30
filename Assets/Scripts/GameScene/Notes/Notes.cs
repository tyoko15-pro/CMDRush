using System.Collections;
using UnityEngine;

public enum NotesType
{
    Right, Left, Up, Down, All
}

public class NotesData
{
    public int number;
    public NotesType type;
}

public class Notes : MonoBehaviour
{
    public NotesData data = new NotesData();
    public SpriteRenderer sr;
    Rigidbody2D rb;
    float[] lanePosiX;
    public int currectNumber;

    float nextX;
    float shakeAmount = 0.1f;
    void Start()
    {
        sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // 生成アニメーション
    public void GenerateAnimation(float time)
    {
        StartCoroutine(GenerateAnimationCoroutine(time));
    }

    public IEnumerator GenerateAnimationCoroutine(float time)
    {
        // 開始
        float timer = 0f;
        // 拡大
        while (timer < time)
        {
            timer += Time.deltaTime;
            float scale = Mathf.Lerp(0f, 1f, timer / time);
            transform.localScale = new Vector3 (scale, scale, scale);
            yield return null;
        }
        transform.localScale = Vector3.one;
        // 終了
    }

    // 移動アニメーション
    public void MoveAnimation(float time)
    {
        StartCoroutine(MoveAnimationCoroutine(time));
    }

    public IEnumerator MoveAnimationCoroutine(float time)
    {
        // 開始
        float timer = 0f;
        float currentX = transform.position.x;
        // 移動
        while (timer < time)
        {
            timer += Time.deltaTime;
            float x = Mathf.Lerp(currentX, nextX, timer / time);
            transform.position = new Vector3(x, transform.position.y, 0f);
            yield return null;
        }
        transform.position = new Vector3(nextX, transform.position.y, 0f);
        currectNumber++;
        if (currectNumber < 5) nextX = lanePosiX[currectNumber];
        // 終了
    }

    public void SetLanePosiX(float[] x)
    {
        lanePosiX = x;
        nextX = lanePosiX[1];
    }

    // 正解アニメーション
    public void CorrectAnimation(float time)
    {
        StartCoroutine(CorrectAnimationCoroutine(time));
    }

    public IEnumerator CorrectAnimationCoroutine(float time)
    {
        // 開始
        float timer = 0f;
        // 正解
        while (timer < time)
        {
            timer += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 2f, timer / time);
            transform.localScale = new Vector3(scale, scale, scale);
            yield return null;
        }
        transform.localScale = new Vector3(2f, 2f, 2f);
        NotesPool.Instance.ReturnNotes(gameObject);
        //Destroy(gameObject);
        // 終了
    }

    // 不正解アニメーション
    public void IncorrectAnimation()
    {
        float x = Random.Range(-0.5f, 0.5f);
        rb.AddForce(new Vector2(x, 4f), ForceMode2D.Impulse);
        rb.gravityScale = 1f;
        NotesPool.Instance.ReturnNotes(gameObject, 2f);
        //Destroy(gameObject, 2f);
    }

    // チャンスアニメーション
    public void ChanceAnimation(float time)
    {
        StartCoroutine(ChanceAnimationCoroutine(time));
    }

    public IEnumerator ChanceAnimationCoroutine(float time)
    {
        float timer = 0f;
        Vector3 currect = transform.localPosition;
        Vector2 randomOffset;

        while (timer < time)
        {
            timer += Time.deltaTime;
            randomOffset = Random.insideUnitCircle * shakeAmount;
            transform.localPosition = currect + new Vector3(randomOffset.x, randomOffset.y, 0f);
            yield return null;
        }
        transform.localPosition = currect;
    }
}
