
using UnityEngine;
using TMPro;

public class BalanceUI : MonoBehaviour
{
    [SerializeField] private WalletManager walletManager;
    [SerializeField] private TextMeshProUGUI balanceText;

    private void OnEnable()
    {
        if (walletManager != null)
        {
            walletManager.OnBalanceChanged += UpdateBalance;
            UpdateBalance(walletManager.Balance);
        }
    }

    private void OnDisable()
    {
        if (walletManager != null)
        {
            walletManager.OnBalanceChanged -= UpdateBalance;
        }
    }

    private void UpdateBalance(int balance)
    {
        balanceText.text = balance + "G";
    }
}
