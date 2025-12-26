using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    [Header("Characters by difficulty")]
    public List<CharacterData> easyCharacters;
    public List<CharacterData> mediumCharacters;
    public List<CharacterData> hardCharacters;

    public GameObject gamblerPrefab;
    public Transform spawnPoint;
    public SlotMachine slotMachine;
    public GamblerMood gamblerMood;
    public InfoCanvasManager infoCanvasManager;
    public ShadowRunAnimation shadowRunAnimation;

    private Gambler currentGambler;
    private int gamblersServed = 0; // сколько клиентов уже было

    public void Start()
    {
        SpawnNext();
    }

    public void SpawnNext()
    {
        // Удаляем предыдущего, если был
        if (currentGambler != null)
        {
            Destroy(currentGambler.gameObject);
            currentGambler = null;
            shadowRunAnimation.PlayShadowRunAnimation();
        }


        // Выбираем список по сложности
        var list = GetCharacterListByProgress();

        if (list == null || list.Count == 0)
        {
            Debug.LogWarning("No characters available for current difficulty!");
            return;
        }

        // Берём случайного из выбранного списка
        var data = list[Random.Range(0, list.Count)];

        // Создаём нового игрока
        var go = Instantiate(gamblerPrefab, spawnPoint.position, spawnPoint.rotation);
        var gambler = go.GetComponent<Gambler>();
        gambler.Initialize(data);

        // Связываем со SlotMachine
        if (slotMachine != null)
        {
            slotMachine.currentGambler = gambler;
        }

        currentGambler = gambler;
        gamblerMood.SetMood(gambler.startMood);
        gamblersServed++;

        var introUI = go.GetComponentInChildren<CharacterUI>(true);
        if (introUI != null)
            introUI.ShowIntro();

        if (infoCanvasManager != null)
        {
            infoCanvasManager.SetGambler(currentGambler);
        }

        Debug.Log($"Зашёл новый клиент: {data.characterName}. ({gamblersServed}-й по счёту)");
    }

    private List<CharacterData> GetCharacterListByProgress()
    {
        if (gamblersServed < 3)
            return easyCharacters;
        else if (gamblersServed < 7)
            return mediumCharacters;
        else
            return hardCharacters;
    }
}