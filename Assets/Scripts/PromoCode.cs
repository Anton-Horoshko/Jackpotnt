using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PromoCode : MonoBehaviour
{
    public GlobalMoney globalMoney;
    public TMP_InputField inputCode;
    public string[] simpleCodes;

    public void ApplyPromoCode()
    {
        string code = inputCode.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            Debug.Log("Please enter a promo code.");
            return;
        }

        foreach (var promo in simpleCodes)
        {
            if (promo == inputCode.text.Trim())
            {
                GiveReward(1000);
                gameObject.SetActive(false);
                inputCode.text = "";
                return;
            }
        }
        
    }
    void GiveReward(int amount)
    {
        globalMoney.Transfer(amount);
    }
}
