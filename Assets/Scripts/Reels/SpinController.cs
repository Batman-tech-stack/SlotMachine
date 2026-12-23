
using UnityEngine;
using System;
using System.Collections;

public class SpinController : MonoBehaviour
{
    [SerializeField] private SymbolDatabase symbolDatabase;

    private SlotRandomizer randomizer = new SlotRandomizer();
    private WinEvaluator winEvaluator = new WinEvaluator();
    private PayoutManager payoutManager = new PayoutManager();

    public IEnumerator ExecuteSpin(
        int betAmount,
        Action<SpinResult> onCompleted)
    {
        // Generate three random symbols
        SpinResult result = randomizer.GenerateResult(symbolDatabase);

        // Check winning condition
        bool isWin = winEvaluator.CheckWin(result);

        // Calculate payout
        int payout = payoutManager.CalculatePayout(result, betAmount);

        // Store results
        result.isWin = isWin;
        result.payoutAmount = payout;

        // Return result immediately
        onCompleted?.Invoke(result);

        yield break;
    }
}
