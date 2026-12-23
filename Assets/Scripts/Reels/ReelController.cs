
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ReelController : MonoBehaviour
{
    [System.Serializable]
    public class SymbolVisual
    {
        public SymbolType symbolType;
        public Sprite sprite;
    }

    [Header("References")]
    [SerializeField] private RectTransform reelContent;
    [SerializeField] private ReelSymbol symbolPrefab;
    [SerializeField] private List<SymbolVisual> symbolVisuals;
    [SerializeField] private ReelAnimator reelAnimator;

    [Header("Settings")]
    [SerializeField] private int symbolCount = 15;
    [SerializeField] private float symbolHeight = 120f;
    [SerializeField] private float spinDuration = 2f;
    [SerializeField] private float accelerationTime = 0.4f;
    [SerializeField] private float maxSpeed = 1200f;

    private List<ReelSymbol> symbols = new List<ReelSymbol>();
    private Coroutine spinCoroutine;

    private void Start()
    {
        CreateSymbolStrip();
    }

    private void CreateSymbolStrip()
    {
        for (int i = 0; i < symbolCount; i++)
        {
            ReelSymbol symbol = Instantiate(symbolPrefab, reelContent);

            RectTransform rect = symbol.GetComponent<RectTransform>();

            rect.anchoredPosition = new Vector2(
                0,
                (symbolCount / 2 - i) * symbolHeight
            );

            symbols.Add(symbol);

            SetRandomSymbol(symbol);
        }
    }

    private void SetRandomSymbol(ReelSymbol symbol)
    {
        int index = Random.Range(0, symbolVisuals.Count);
        symbol.SetSymbol(symbolVisuals[index].sprite);
    }

    private Sprite GetSprite(SymbolType type)
    {
        foreach (SymbolVisual visual in symbolVisuals)
        {
            if (visual.symbolType == type)
                return visual.sprite;
        }

        return null;
    }

    public IEnumerator Spin(SymbolType result)
    {
        if (spinCoroutine != null)
            StopCoroutine(spinCoroutine);

        bool completed = false;

        spinCoroutine = StartCoroutine(
            SpinRoutine(result, () => completed = true)
        );

        yield return new WaitUntil(() => completed);
    }

    private IEnumerator SpinRoutine(
        SymbolType result,
        System.Action onComplete)
    {
        // Play spin visual effect
        if (reelAnimator != null)
            reelAnimator.PlaySpinEffect();

        float elapsed = 0f;
        float distance = 0f;

        float acceleration = Mathf.Max(0.01f, accelerationTime);
        float deceleration = Mathf.Max(0.01f, spinDuration - acceleration);

        while (elapsed < spinDuration)
        {
            elapsed += Time.deltaTime;

            float speed;

            if (elapsed < acceleration)
            {
                speed = Mathf.Lerp(
                    0f,
                    maxSpeed,
                    Mathf.SmoothStep(0f, 1f, elapsed / acceleration)
                );
            }
            else
            {
                float t = Mathf.Clamp01(
                    (elapsed - acceleration) / deceleration
                );

                speed = Mathf.Lerp(
                    maxSpeed,
                    0f,
                    Mathf.SmoothStep(0f, 1f, t)
                );
            }

            float movement = speed * Time.deltaTime;

            distance += movement;

            reelContent.anchoredPosition +=
                Vector2.up * movement;

            float boundary = symbolHeight * 2f;
            float totalHeight = symbolCount * symbolHeight;

            foreach (ReelSymbol symbol in symbols)
            {
                RectTransform rect =
                    symbol.GetComponent<RectTransform>();

                if (rect.anchoredPosition.y +
                    reelContent.anchoredPosition.y > boundary)
                {
                    rect.anchoredPosition -=
                        Vector2.up * totalHeight;

                    SetRandomSymbol(symbol);
                }
            }

            yield return null;
        }

        // Reset the strip after spinning.
        reelContent.anchoredPosition = Vector2.zero;

        for (int i = 0; i < symbols.Count; i++)
        {
            RectTransform rect =
                symbols[i].GetComponent<RectTransform>();

            rect.anchoredPosition = new Vector2(
                0,
                (symbolCount / 2 - i) * symbolHeight
            );

            SetRandomSymbol(symbols[i]);
        }

        // Display the actual RNG-selected result in the center.
        symbols[symbolCount / 2].SetSymbol(GetSprite(result));

        // Play stop visual effect
        if (reelAnimator != null)
            reelAnimator.PlayStopEffect();

        spinCoroutine = null;

        onComplete?.Invoke();
    }
}
