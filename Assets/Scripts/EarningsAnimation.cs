using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EarningsAnimation : MonoBehaviour
{
    public Animator animator;
    public TMP_Text earningText;

    public SlotMachine slotMachine;

    void Start()
    {
        var isMenuScene = SceneManager.GetActiveScene().name == "MenuScene";

        if (GlobalMoney.Instance.earning != 0 && isMenuScene)
            Trigger("Earn");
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

    public void ShowEarning()
    {
        if(animator != null)
        {
            earningText.text = "+" + slotMachine.currentGambler.data.baseBet;
            animator.SetTrigger("Earn");
        }
    }
}