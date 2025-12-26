using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Gambler : MonoBehaviour
{
    public CharacterData data;
    public Wallet wallet;
    public Image portraitUI;
    public Image gameSprite;
    public Image stars;
    public TMP_Text nameTextUI;
    public TMP_Text talkTextUI;

    public float startMood;

    private void Awake()
    {
        if (wallet == null) wallet = GetComponent<Wallet>();
    }

    public void Initialize(CharacterData characterData)
    {
        data = characterData;

        startMood = data.startMood;
        if (wallet != null) wallet.SetMoney(data.startMoney);
        if (nameTextUI != null) nameTextUI.text = data.characterName;
        if (portraitUI != null) 
        {
            portraitUI.sprite = data.portrait;
            portraitUI.SetNativeSize();
        }
        if (stars != null)
        {
            stars.sprite = data.stars;
            stars.SetNativeSize();
        }
        if (gameSprite != null)
        {
            gameSprite.sprite = data.gameSprite;
            gameSprite.SetNativeSize();
        }

        SayRandom(data.onEnterLines);
    }

    public void Leave()
    {
        Debug.Log($"{data.characterName} ушел");
        gameObject.SetActive(false);
    }

    private void SayRandom(string[] lines)
    {
        if (talkTextUI == null || lines == null || lines.Length == 0) return;
        talkTextUI.text = lines[Random.Range(0, lines.Length)];
    }
}