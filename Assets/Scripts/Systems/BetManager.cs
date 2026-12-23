
using UnityEngine;
using System;

public class BetManager : MonoBehaviour
{
    [SerializeField] private int minimumBet = 10;
    [SerializeField] private int maximumBet = 100;
    [SerializeField] private int betStep = 10;

    public int CurrentBet { get; private set; }

    public event Action<int> OnBetChanged;

    private void Awake()
    {
        CurrentBet = minimumBet;
    }

    public void IncreaseBet()
    {
        SetBet(CurrentBet + betStep);
    }

    public void DecreaseBet()
    {
        SetBet(CurrentBet - betStep);
    }

    public bool SetBet(int amount)
    {
        if (!ValidateBet(amount))
            return false;

        CurrentBet = amount;

        OnBetChanged?.Invoke(CurrentBet);

        return true;
    }

    public bool ValidateBet(int amount)
    {
        return amount >= minimumBet &&
               amount <= maximumBet &&
               amount % betStep == 0;
    }

    public bool CanAffordBet(int balance)
    {
        return CurrentBet <= balance;
    }
}
