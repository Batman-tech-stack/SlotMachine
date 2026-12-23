
using UnityEngine;
using System;

public class WalletManager : MonoBehaviour
{
    [SerializeField] private int startingBalance = 1000;

    public int Balance { get; private set; }

    public event Action<int> OnBalanceChanged;

    private void Awake()
    {
        Balance = startingBalance;
        OnBalanceChanged?.Invoke(Balance);
    }

    public bool TryDeduct(int amount)
    {
        if (amount <= 0 || amount > Balance)
            return false;

        Balance -= amount;

        OnBalanceChanged?.Invoke(Balance);

        return true;
    }

    public void AddFunds(int amount)
    {
        if (amount <= 0)
            return;

        Balance += amount;

        OnBalanceChanged?.Invoke(Balance);
    }
}
