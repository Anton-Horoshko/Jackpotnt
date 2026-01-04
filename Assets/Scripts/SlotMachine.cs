using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SlotMachine : MonoBehaviour
{
    [System.Serializable]
    public class Reel
    {
        public Transform reelTransform;
        public int symbolsCount = 9;
        [HideInInspector] public int resultIndex;
    }

    public Gambler currentGambler;
    public GamblerMood gamblerMood;
    public CharacterManager characterManager;
    public Wallet wallet;
    public SpawnEffect fireEffectOnWin;
    public EarningsAnimation earningsAnimation;

    [Header("Sounds")]
    public AudioClip slotSpinAudioClip;
    public AudioClip leverSoundAudioClip;
    public AudioClip[] winAudioClips;
    public AudioClip[] loseAudioClips;

    [Header("Slot Machine Settings")]
    public Reel[] reels;
    public float spinTime = 2f;
    public float spinSpeed = -720f;
    public float delayBetweenReels = 0.5f;
    public int repeatChance = 1;
    //public int baseBet = 25;
    private bool isSpinning = false;

    public void Spin()
    {
        SoundFXManager.Instance.PlaySound(leverSoundAudioClip, 1f);

        if (isSpinning)
            return;

        earningsAnimation.ShowEarning();

        SoundFXManager.Instance.PlaySound(slotSpinAudioClip, 1f);

        currentGambler.wallet.Spend(currentGambler.data.baseBet);
        wallet.Add(currentGambler.data.baseBet);

        if (currentGambler == null)
        {
            Debug.LogWarning("Нет активного игрока!");
            return;
        }

        StartCoroutine(SpinReelsRoutine());
    }

    private IEnumerator SpinReelsRoutine()
    {
        isSpinning = true;

        int[] chosenSymbols;

        if (repeatChance >= 100)
        {
            int symbol = Random.Range(0, reels[0].symbolsCount);
            chosenSymbols = new int[reels.Length];
            for (int i = 0; i < reels.Length; i++)
                chosenSymbols[i] = symbol;
        }
        else if (repeatChance <= -100)
        {
            chosenSymbols = GenerateLosingCombination(reels[0].symbolsCount, reels.Length);
        }
        else
        {
            chosenSymbols = new int[reels.Length];
            int currentSymbol = Random.Range(0, reels[0].symbolsCount);

            for (int i = 0; i < reels.Length; i++)
            {
                chosenSymbols[i] = GetSymbolWithChance(repeatChance, ref currentSymbol, reels[i].symbolsCount);
                currentSymbol = chosenSymbols[i];
            }
        }

        // крутим барабаны
        for (int i = 0; i < reels.Length; i++)
        {
            StartCoroutine(SpinSingleReel(reels[i], chosenSymbols[i]));
            yield return new WaitForSeconds(delayBetweenReels);
        }

        yield return new WaitForSeconds(spinTime);
        CheckWin();
        isSpinning = false;
    }

    private IEnumerator SpinSingleReel(Reel reel, int targetSymbol)
    {
        float elapsed = 0f;

        while (elapsed < spinTime)
        {
            reel.reelTransform.Rotate(Vector3.forward * spinSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // стоп на переданном символе
        float anglePerSymbol = 360f / reel.symbolsCount;
        reel.reelTransform.localEulerAngles = new Vector3(0, 0, targetSymbol * anglePerSymbol);

        reel.resultIndex = targetSymbol;

        Debug.Log($"{reel.reelTransform.name} выпал символ: {targetSymbol}");
    }

    private void CheckWin()
    {
        if (currentGambler == null)
        {
            Debug.LogWarning("Нет активного игрока для начисления выигрыша!");
            return;
        }

        int a = reels[0].resultIndex;
        int b = reels[1].resultIndex;
        int c = reels[2].resultIndex;

        // суммы выигрышей
        int jackpot = currentGambler.data.baseBet * 5;
        int doubleWin = currentGambler.data.baseBet * 2;

        if (a == b && b == c)
        {
            Debug.Log("Джекпот! Все 3 символа совпали!");
            MakeEffects();
            SoundFXManager.Instance.PlayRandomSoundFXClip(winAudioClips, 1f);
            currentGambler.wallet.Add(jackpot);
            wallet.Spend(jackpot);
            gamblerMood.ChangeMoodLevel(currentGambler.data.patience);
        }
        else if (a == b || b == c || a == c)
        {
            Debug.Log("Выигрыш! Совпали 2 символа.");
            MakeEffects();
            SoundFXManager.Instance.PlayRandomSoundFXClip(winAudioClips, 1f);
            currentGambler.wallet.Add(doubleWin);
            wallet.Spend(doubleWin);
            gamblerMood.ChangeMoodLevel(currentGambler.data.patience / 3);
        }
        else
        {
            Debug.Log("Проигрыш.");
            SoundFXManager.Instance.PlayRandomSoundFXClip(loseAudioClips, 1f);
            gamblerMood.ChangeMoodLevel(-currentGambler.data.stress);
            if (currentGambler.wallet.Balance <= 0) 
            {
                currentGambler.Leave();
                if (!gamblerMood.isGameOver)
                    characterManager.SpawnNext();
            }
        }
    }

    private int GetSymbolWithChance(int repeatChance, ref int currentSymbol, int symbolsCount)
    {
        int roll = Random.Range(0, 100);

        if (repeatChance > 0)
        {
            if (roll < repeatChance)
                return currentSymbol;
            else
                return Random.Range(0, symbolsCount);
        }
        else if (repeatChance < 0)
        {
            if (roll < Mathf.Abs(repeatChance))
                return GetDifferentSymbol(new int[] { currentSymbol }, symbolsCount);
            else
                return Random.Range(0, symbolsCount);
        }
        else
        {
            return Random.Range(0, symbolsCount);
        }
    }

    private int[] GenerateLosingCombination(int symbolsCount, int reelsCount)
    {
        if (symbolsCount < reelsCount)
        {
            // защитная проверка: если символов меньше, чем барабанов, возвращаем случайный набор
            int[] fallback = new int[reelsCount];
            for (int i = 0; i < reelsCount; i++)
                fallback[i] = Random.Range(0, symbolsCount);
            return fallback;
        }

        List<int> available = new List<int>();
        for (int i = 0; i < symbolsCount; i++) available.Add(i);

        for (int i = 0; i < available.Count; i++)
        {
            int rand = Random.Range(i, available.Count);
            (available[i], available[rand]) = (available[rand], available[i]);
        }

        return available.GetRange(0, reelsCount).ToArray();
    }

    private int GetDifferentSymbol(int[] excludedSymbols, int symbolsCount)
    {
        if (excludedSymbols.Length >= symbolsCount)
            return Random.Range(0, symbolsCount);

        int newSymbol;
        do
        {
            newSymbol = Random.Range(0, symbolsCount);
        }
        while (System.Array.Exists(excludedSymbols, x => x == newSymbol));

        return newSymbol;
    }

    public void SetReelResult(int reelIndex, int symbolIndex)
    {
        reels[reelIndex].resultIndex = symbolIndex;
    }

    public void MakeEffects()
    {
        fireEffectOnWin.PlayEffect();
    }
}