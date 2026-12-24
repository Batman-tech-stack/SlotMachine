
using System.Collections;
using UnityEngine;
using System;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Game Systems")]
    [SerializeField] private WalletManager walletManager;
    [SerializeField] private BetManager betManager;
    [SerializeField] private SpinController spinController;
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private ReelManager reelManager;

    public event Action<SpinResult> OnSpinFinished;

    // Called by the Spin Button
    public void RequestSpin()
    {
        if (gameStateManager.CurrentState == GameState.Result)
        {
            ResetGameState();
        }

        // Prevent duplicate spins
        if (!gameStateManager.IsIdle())
        {
            Debug.Log("Cannot spin right now.");
            return;
        }

        // Require bet selection
        if (!betManager.HasSelectedBet)
        {
            Debug.LogWarning("Please select a bet before spinning!");
            return;
        }

        int bet = betManager.CurrentBet;

        // Validate bet
        if (!betManager.ValidateBet(bet))
        {
            Debug.Log("Invalid bet.");
            return;
        }

        // Check player balance
        if (!betManager.CanAffordBet(walletManager.Balance))
        {
            Debug.Log("Insufficient balance.");
            return;
        }

        // Deduct bet
        if (!walletManager.TryDeduct(bet))
            return;

        // Change game state
        if (!gameStateManager.ChangeState(GameState.Spinning))
        {
            walletManager.AddFunds(bet);
            return;
        }

        // Consume bet selection
        betManager.ClearBetSelection();

        // Start complete spin sequence
        StartCoroutine(RunSpin(bet));
    }

    private IEnumerator RunSpin(int bet)
    {
        SpinResult result = default;
        bool resultReceived = false;

        yield return StartCoroutine(
            spinController.ExecuteSpin(bet, r =>
            {
                result = r;
                resultReceived = true;
            })
        );

        if (!resultReceived)
            yield break;

        yield return StartCoroutine(
            reelManager.PlaySpin(result.symbols, () =>
            {
                HandleSpinResult(result);
            })
        );
    }

    private void HandleSpinResult(SpinResult result)
    {
        // Enter result evaluation state
        gameStateManager.ChangeState(GameState.Evaluating);

        // Add winnings to wallet
        if (result.isWin)
        {
            walletManager.AddFunds(result.payoutAmount);
            Debug.Log("You Won: " + result.payoutAmount);
        }
        else
        {
            Debug.Log("You Lost!");
        }

        // Finish the spin
        gameStateManager.ChangeState(GameState.Result);

        // Notify UI and other observers
        OnSpinFinished?.Invoke(result);
    }

    // Called when the player wants to spin again
    public void ResetGameState()
    {
        if (gameStateManager.CurrentState == GameState.Result)
        {
            gameStateManager.ChangeState(GameState.Idle);
        }
    }
}
