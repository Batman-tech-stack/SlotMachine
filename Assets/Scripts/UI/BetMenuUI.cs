
using UnityEngine;
using UnityEngine.UI;

public class BetMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BetManager betManager;
    [SerializeField] private WalletManager walletManager;
    [SerializeField] private SlotMachineManager slotMachineManager;
    [SerializeField] private GameObject betMenuPanel;

    [Header("Bet Buttons")]
    [SerializeField] private Button bet10Button;
    [SerializeField] private Button bet50Button;
    [SerializeField] private Button bet100Button;
    [SerializeField] private Button exitButton;

    private void OnEnable()
    {
        if (slotMachineManager != null)
            slotMachineManager.OnSpinFinished += HandleSpinFinished;
    }

    private void Start()
    {
        bet10Button.onClick.AddListener(SelectBet10);
        bet50Button.onClick.AddListener(SelectBet50);
        bet100Button.onClick.AddListener(SelectBet100);
        exitButton.onClick.AddListener(ExitMenu);

        OpenMenu();
    }

    private void OnDisable()
    {
        if (slotMachineManager != null)
            slotMachineManager.OnSpinFinished -= HandleSpinFinished;
    }

    private void OnDestroy()
    {
        bet10Button.onClick.RemoveListener(SelectBet10);
        bet50Button.onClick.RemoveListener(SelectBet50);
        bet100Button.onClick.RemoveListener(SelectBet100);
        exitButton.onClick.RemoveListener(ExitMenu);
    }

    private void SelectBet10() => SelectBet(10);
    private void SelectBet50() => SelectBet(50);
    private void SelectBet100() => SelectBet(100);

    private void SelectBet(int amount)
    {
        if (!betManager.ValidateBet(amount))
            return;

        if (amount > walletManager.Balance)
        {
            Debug.LogWarning("Insufficient balance!");
            return;
        }

        if (betManager.SetBet(amount))
        {
            Debug.Log("Selected bet: " + amount + "G");
            CloseMenu();
        }
    }

    private void ExitMenu()
    {
        CloseMenu();
        Debug.Log("Bet menu closed.");
    }

    private void HandleSpinFinished(SpinResult result)
    {
        OpenMenu();
        Debug.Log("Spin finished. Betting menu reopened.");
    }

    public void OpenMenu()
    {
        betMenuPanel.SetActive(true);
    }

    public void CloseMenu()
    {
        betMenuPanel.SetActive(false);
    }
}
