using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;

public class NicknameController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text nickname;
    public TMP_InputField nicknameInput;
    public TextMeshProUGUI errorText;
    public GameObject nicknamePanel;

    [Header("Settings")]
    public int minLength = 3;
    public int maxLength = 12;

    private const string NicknameKey = "PlayerNickname";

    // Простейший список запрещённых слов
    private string[] bannedWords =
    {
        "fuck", "fucking", "shit", "shitty", "bitch", "asshole",
        "dick", "cock", "pussy", "cunt", "whore", "slut",
        "motherfucker", "mf", "fck", "sht",

        "хуй", "хуе", "хуё", "хуя", "хуи",
        "пизд", "пезд",
        "еб", "ёб", "еба", "ёба",
        "бля", "бляд",
        "сука",
        "мудак",
        "гандон",
        "залуп",
        "пидор", "пидар", "пидр",
        "дроч",
        "сперм",
        "еблан"
    };


    void Start()
    {
        nicknameInput.characterLimit = maxLength;
        //errorText.gameObject.SetActive(false);

        // Если ник уже есть — подставляем его
        if (PlayerPrefs.HasKey(NicknameKey))
        {
            string savedNickname = PlayerPrefs.GetString(NicknameKey);
            nickname.text = savedNickname;

            // Можно скрыть панель, если не нужно редактирование
            // nicknamePanel.SetActive(false);
        }
        else
        {
            nicknameInput.text = "";
            nicknameInput.ActivateInputField();
        }
    }

    public void ConfirmNickname()
    {
        string nickText = nicknameInput.text.Trim();

        // Убираем пробелы
        nickText = nickText.Replace(" ", "");

        // Только буквы и цифры
        if (!Regex.IsMatch(nickText, @"^[a-zA-Z0-9а-яА-Я]+$"))
        {
            ShowText("Letters and numbers only");
            return;
        }

        // Минимальная длина
        if (nickText.Length < minLength)
        {
            ShowText($"At least {minLength} characters");
            return;
        }

        // Проверка на мат
        foreach (string word in bannedWords)
        {
            if (nickText.ToLower().Contains(word))
            {
                ShowText("Invalid nickname");
                return;
            }
        }

        // Сохраняем ник и флаг туториала
        PlayerPrefs.SetString(NicknameKey, nickText);
        PlayerPrefs.Save();

        ShowText("Your name is " + nickText);
        nickname.text = nickText;
        nicknamePanel.SetActive(false);
        Debug.Log("Nickname saved: " + nickText);
    }

    private void ShowText(string message)
    {
        errorText.text = message;
        errorText.gameObject.SetActive(true);
    }

    // Полный сброс
    public void ResetNickname()
    {
        PlayerPrefs.DeleteKey(NicknameKey);
        PlayerPrefs.Save();

        nicknamePanel.SetActive(true);
        nicknameInput.text = "";
        nicknameInput.ActivateInputField();
    }
}