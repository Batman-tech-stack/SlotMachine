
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
    private float currentSpeed;
    private bool isSpinning;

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

    // Starts reel spinning
    public void StartSpin()
    {
        if (spinCoroutine != null)
            StopCoroutine(spinCoroutine);

        currentSpeed = 0f;
        isSpinning = true;

        if (reelAnimator != null)
            reelAnimator.PlaySpinEffect();

        spinCoroutine = StartCoroutine(SpinMovement());
    }

    // Accelerate once, then maintain constant speed
    private IEnumerator SpinMovement()
    {
        float timer = 0f;

        while (timer < accelerationTime)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / accelerationTime);

            currentSpeed = Mathf.Lerp(
                0f,
                maxSpeed,
                Mathf.SmoothStep(0f, 1f, t)
            );

            MoveReel();

            yield return null;
        }

        currentSpeed = maxSpeed;

        while (isSpinning)
        {
            MoveReel();
            yield return null;
        }
    }

    // Moves symbols downward
    private void MoveReel()
    {
        float movement = currentSpeed * Time.deltaTime;

        reelContent.anchoredPosition += Vector2.down * movement;

        float boundary = symbolHeight * 2f;
        float totalHeight = symbolCount * symbolHeight;

        foreach (ReelSymbol symbol in symbols)
        {
            RectTransform rect = symbol.GetComponent<RectTransform>();

            if (rect.anchoredPosition.y +
                reelContent.anchoredPosition.y < -boundary)
            {
                rect.anchoredPosition += Vector2.up * totalHeight;
                SetRandomSymbol(symbol);
            }
        }
    }

    // Decelerates and stops at the selected RNG result

    public IEnumerator StopAtResult(SymbolType result)
    {
        if (!isSpinning)
            yield break;

        // Stop continuous spinning
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
            spinCoroutine = null;
        }

        // Find a symbol above the center that will land on the center
        ReelSymbol targetSymbol = null;
        float targetDistance = float.MaxValue;

        foreach (ReelSymbol symbol in symbols)
        {
            RectTransform rect = symbol.GetComponent<RectTransform>();

            float worldY = rect.anchoredPosition.y +
                           reelContent.anchoredPosition.y;

            if (worldY >= symbolHeight * 4f &&
                worldY < targetDistance)
            {
                targetDistance = worldY;
                targetSymbol = symbol;
            }
        }

        if (targetSymbol == null)
        {
            Debug.LogError("Could not find target symbol!");
            isSpinning = false;
            yield break;
        }

        // Set the RNG result on the upcoming symbol
        targetSymbol.SetSymbol(GetSprite(result));

        float startSpeed = currentSpeed;

        // Calculate stopping time based on distance and speed
        float stopTime = startSpeed > 0.01f
            ? (2f * targetDistance) / startSpeed
            : 0.1f;

        float timer = 0f;

        // Gradually decelerate while moving downward
        while (timer < stopTime)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / stopTime);

            currentSpeed = Mathf.Lerp(
                startSpeed,
                0f,
                Mathf.SmoothStep(0f, 1f, t)
            );

            MoveReel();

            yield return null;
        }

        // Precisely align the selected symbol with the center
        RectTransform targetRect =
            targetSymbol.GetComponent<RectTransform>();

        reelContent.anchoredPosition = new Vector2(
            reelContent.anchoredPosition.x,
            -targetRect.anchoredPosition.y
        );

        isSpinning = false;
        currentSpeed = 0f;

        if (reelAnimator != null)
            reelAnimator.PlayStopEffect();

        spinCoroutine = null;
    }

}
