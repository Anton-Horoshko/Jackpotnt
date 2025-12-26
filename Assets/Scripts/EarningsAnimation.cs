using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EarningsAnimation : MonoBehaviour
{
    public Animator animator;
    public TMP_Text earningText;

    void Start()
    {
        if (GlobalMoney.Instance.earning != 0)
            Trigger("EnterMainMenu");
    }

    public void Trigger(string triggerName)
    {
        if (animator != null)
        {
            if (GlobalMoney.Instance.earning >= 0)
                earningText.text = "+" + GlobalMoney.Instance.earning.ToString();
            else
                earningText.text =GlobalMoney.Instance.earning.ToString();
            animator.SetTrigger(triggerName);
        }
    }
}