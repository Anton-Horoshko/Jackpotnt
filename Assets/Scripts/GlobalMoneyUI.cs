using TMPro;
using UnityEngine;

public class GlobalMoneyUI : MonoBehaviour
{
    public TMP_Text moneyText;

    private void Start()
    {
        if (GlobalMoney.Instance != null)
        {
            UpdateText(GlobalMoney.Instance.TotalMoney);

            GlobalMoney.Instance.OnMoneyChanged += UpdateText;
        }
    }

    private void OnDestroy()
    {
        if (GlobalMoney.Instance != null)
            GlobalMoney.Instance.OnMoneyChanged -= UpdateText;
    }

    private void UpdateText(int value)
    {
        moneyText.text = value.ToString();
    }
}