
using UnityEngine;
using System.Collections;

public class ReelAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float spinScale = 1.05f;
    [SerializeField] private float bounceScale = 1.12f;
    [SerializeField] private float animationDuration = 0.2f;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void PlaySpinEffect()
    {
        StartAnimation(
            ScaleAnimation(originalScale * spinScale)
        );
    }

    public void PlayStopEffect()
    {
        StartAnimation(StopAnimation());
    }

    private IEnumerator StopAnimation()
    {
        yield return ScaleAnimation(originalScale * bounceScale);

        yield return ScaleAnimation(originalScale);
    }

    private IEnumerator ScaleAnimation(Vector3 targetScale)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / animationDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale =
                Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        transform.localScale = targetScale;
    }

    private void StartAnimation(IEnumerator animation)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(animation);
    }
}
