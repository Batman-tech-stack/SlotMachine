
using UnityEngine;
using System;
using System.Collections;

public class SpinController : MonoBehaviour
{
    [SerializeField] private SymbolDatabase symbolDatabase;
    [SerializeField] private float spinDuration = 2f;

    public IEnumerator ExecuteSpin(
        int betAmount,
        Action<SpinResult> onCompleted)
    {
        yield return new WaitForSeconds(spinDuration);

        // Generate three random symbols
        SymbolData reel1 = GetRandomSymbol();
        SymbolData reel2 = GetRandomSymbol();
        SymbolData reel3 = GetRandomSymbol();

        // Check winning condition
        bool isWin =
            reel1.symbolType == reel2.symbolType &&
            reel2.symbolType == reel3.symbolType;

        int multiplier = isWin ? reel1.payoutMultiplier : 0;
        int payout = betAmount * multiplier;

        // Store symbols in array
        SpinResult result = new SpinResult
        {
            symbols = new SymbolType[]
            {
                reel1.symbolType,
                reel2.symbolType,
                reel3.symbolType
            },

            isWin = isWin,
            payoutMultiplier = multiplier,
            payoutAmount = payout
        };

        onCompleted?.Invoke(result);
    }

    private SymbolData GetRandomSymbol()
    {
        if (symbolDatabase == null ||
            symbolDatabase.symbols == null ||
            symbolDatabase.symbols.Count == 0)
        {
            Debug.LogError("Symbol Database is missing or empty.");
            return null;
        }

        float totalProbability = 0f;

        foreach (SymbolData symbol in symbolDatabase.symbols)
        {
            totalProbability += symbol.probability;
        }

        if (totalProbability <= 0f)
        {
            Debug.LogError("Total symbol probability must be greater than zero.");
            return null;
        }

        float randomValue = UnityEngine.Random.Range(
            0f, totalProbability);

        float cumulativeProbability = 0f;

        foreach (SymbolData symbol in symbolDatabase.symbols)
        {
            cumulativeProbability += symbol.probability;

            if (randomValue <= cumulativeProbability)
                return symbol;
        }

        return symbolDatabase.symbols[
            symbolDatabase.symbols.Count - 1];
    }
}
