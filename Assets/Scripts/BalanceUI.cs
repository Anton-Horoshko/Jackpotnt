using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BalanceUI : MonoBehaviour
{
    public Wallet wallet;
    public TextMeshProUGUI balanceText;

    void Start()
    {
        wallet.OnBalanceChanged += UpdateUI;
        UpdateUI(wallet.Balance);
    }

    private void UpdateUI(int newAmount)
    {
        balanceText.text = $"{newAmount}";
    }

    private void OnDestroy()
    {
        wallet.OnBalanceChanged -= UpdateUI;
    }
}