
using UnityEngine;
using System;
using System.Collections;

public class SpinController : MonoBehaviour
{
    [SerializeField] private SymbolDatabase symbolDatabase;
    [SerializeField] private float spinDuration = 2f;

    private SlotRandomizer randomizer = new SlotRandomizer();
    private WinEvaluator winEvaluator = new WinEvaluator();
    private PayoutManager payoutManager = new PayoutManager();

    public IEnumerator ExecuteSpin(
    int betAmount,
    Action<SpinResult> onCompleted)
    {
        yield return new WaitForSeconds(spinDuration);

        // Generate three random symbols
        SpinResult result = randomizer.GenerateResult(symbolDatabase);

        // Check winning condition
        bool isWin = winEvaluator.CheckWin(result);

        // Calculate payout
        int payout = payoutManager.CalculatePayout(result, betAmount);

        // Store results
        result.isWin = isWin;
        result.payoutAmount = payout;

        onCompleted?.Invoke(result);
    }
}
