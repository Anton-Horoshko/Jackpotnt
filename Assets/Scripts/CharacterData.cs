using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "CreateNewCharacter/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public int startMoney = 100;
    public int baseBet = 25;
    public Sprite portrait;
    public Sprite gameSprite;
    public Sprite background;
    public Sprite stars;
    [Range(0f, 1f)] public float startMood = 0.8f;
    [Range(0f, 1f)] public float patience = 0.5f;  // чем выше — дольше терпит проигрыши
    [Range(0f, 1f)] public float stress = 0.5f;
    [Range(0f, 1f)] public float riskiness = 0.5f; // склонность повышать ставки / продолжать играть
    [TextArea] public string[] onEnterLines;
}