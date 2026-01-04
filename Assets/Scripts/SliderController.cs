using UnityEngine;
using UnityEngine.UI;

public class RealisticSliderController : MonoBehaviour
{
    [Header("Links")]
    public SlotMachine slotMachine;
    public Slider slider;

    [Header("Auto movement settings")]
    public float minSpeed = 25f;
    public float maxSpeed = 100f;
    public float changeInterval = 1.5f;

    [Header("Player influence")]
    [Tooltip("How long the player keeps control after touching the slider")]
    public float playerInfluenceTime = 1.2f;

    private float targetSpeed;
    private float currentSpeed = 100;
    private float direction = 1f;
    private float timeToNextChange;

    // 1 = full player control, 0 = full demon control
    private float playerInfluence = 0f;

    private void Start()
    {
        slider.wholeNumbers = true;
        PickNewBehavior();
    }

    private void FixedUpdate()
    {
        // Постепенно ослабевает влияние игрока
        playerInfluence = Mathf.MoveTowards(
            playerInfluence,
            0f,
            Time.deltaTime / playerInfluenceTime
        );

        MoveSlider();
        HandleBehaviorTimer();
    }

    private void MoveSlider()
    {
        // Плавно подгоняем текущую скорость
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 2f);

        // Чем меньше влияние игрока — тем сильнее демон
        float demonPower = 1f - playerInfluence;

        slider.value += direction * currentSpeed * Time.deltaTime * demonPower;
        slider.value = Mathf.Clamp(slider.value, slider.minValue, slider.maxValue);

        // Отскок от границ
        if (slider.value == slider.maxValue || slider.value == slider.minValue)
        {
            direction *= -1f;
            PickNewBehavior();
        }

        slotMachine.repeatChance = Mathf.RoundToInt(slider.value);
    }

    private void HandleBehaviorTimer()
    {
        timeToNextChange -= Time.deltaTime;
        if (timeToNextChange <= 0f)
        {
            PickNewBehavior();
        }
    }

    private void PickNewBehavior()
    {
        targetSpeed = Random.Range(minSpeed, maxSpeed);

        // Иногда меняем направление специально
        if (Random.value < 0.3f)
            direction *= -1f;

        timeToNextChange = Random.Range(0.5f, changeInterval);
    }

    // Вызывается слайдером (On Value Changed)
    public void OnSliderChanged(float value)
    {
        // Игрок вмешался — даём ему контроль
        playerInfluence = 1f;

        slider.value = value;
        slotMachine.repeatChance = Mathf.RoundToInt(value);
    }
}