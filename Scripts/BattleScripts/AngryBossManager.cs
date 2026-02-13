using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AngryBossManager : MonoBehaviour
{
    [Header("移動設定")]
    public float moveDuration = 1.5f;
    public float arcHeight = 2f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool initialized = false;
    private bool isReturning = false;

    public void Initialize(Vector3 playerPosition)
    {
        startPos = transform.position;
        targetPos = playerPosition;
        initialized = true;
        StartCoroutine(MoveArcToTarget());
    }
    void Start()
    {
        SoundSEManager.Instance.PlayBallSound();

    }

    IEnumerator MoveArcToTarget()
    {
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            float t = elapsed / moveDuration;
            Vector3 midPos = Vector3.Lerp(startPos, targetPos, t);
            midPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = midPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;

        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MoveBackAndDestroy());
    }

    IEnumerator MoveBackAndDestroy()
    {
        if (isReturning) yield break;
        isReturning = true;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            float t = elapsed / moveDuration;
            Vector3 midPos = Vector3.Lerp(transform.position, startPos, t);
            midPos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = midPos;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = startPos;
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground") && !isReturning)
        {
            Debug.Log("AngryBossManager: Hit Ground, returning early.");
            StopAllCoroutines();
            StartCoroutine(MoveBackAndDestroy());
        }
    }
}
