using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoCanvasManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image gameSprite;
    public Image stars;

    public TMP_Text nameText;
    public TMP_Text talkText;
    public TMP_Text moneyText;
    public TMP_Text moodText;
    public TMP_Text baseBetText;
    public TMP_Text patienceText;
    public TMP_Text stressText;

    private Gambler currentGambler;
    public SlotMachine slotMachine;

    public void SetGambler(Gambler gambler)
    {
        currentGambler = gambler;

        if (gambler == null || gambler.data == null)
        {
            ClearUI();
            return;
        }

        var data = gambler.data;

        gameSprite.sprite = data.gameSprite;
        gameSprite.SetNativeSize();
        stars.sprite = data.stars;
        stars.SetNativeSize();

        nameText.text = data.characterName;
        moneyText.text = $"Money: {gambler.wallet.Balance}";
        moodText.text = $"Mood: {slotMachine.gamblerMood.Mood * 100:F1} / 100";
        baseBetText.text = $"Base Bet: {data.baseBet}";
        patienceText.text = $"Patience: {(data.patience * 100) / 3:F1}";
        stressText.text = $"Stress: {data.stress * 100:F1}";
        SayRandom(data.onEnterLines);
    }

    public void RefreshInfo()
    {
        if (currentGambler == null) return;

        moneyText.text = $"Money: {currentGambler.wallet.Balance}";
        moodText.text = $"Mood: {slotMachine.gamblerMood.Mood * 100:F1} / 100";
    }

    public void SayRandom(string[] lines)
    {
        if (lines == null || lines.Length == 0) return;
        talkText.text = lines[Random.Range(0, lines.Length)];
    }

    private void ClearUI()
    {
        gameSprite.sprite = null;
        stars.sprite = null;
        nameText.text = "";
        talkText.text = "";
    }
}