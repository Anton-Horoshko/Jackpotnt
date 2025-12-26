using UnityEngine;
using UnityEngine.UI;

public class RealisticSliderController : MonoBehaviour
{
    public SlotMachine slotMachine;
    public Slider slider;

    [Header("Настройки движения")]
    public float minSpeed = 5f;
    public float maxSpeed = 50f;
    public float changeInterval = 1.5f; // Как часто менять поведение

    private float targetSpeed;
    private float currentSpeed;
    private float direction = 1f;
    private float timeToNextChange;

    private void Start()
    {
        PickNewBehavior();
    }

    private void Update()
    {
        MoveSlider();
        HandleBehaviorTimer();
    }

    private void MoveSlider()
    {
        // Плавно меняем скорость к целевой
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 2f);

        slider.value += direction * currentSpeed * Time.deltaTime;

        // Отскок от границ
        if (slider.value >= slider.maxValue)
        {
            slider.value = slider.maxValue;
            direction = -1f;
            PickNewBehavior();
        }
        else if (slider.value <= slider.minValue)
        {
            slider.value = slider.minValue;
            direction = 1f;
            PickNewBehavior();
        }

        slotMachine.repeatChance = (int)slider.value;
    }

    private void HandleBehaviorTimer()
    {
        timeToNextChange -= Time.deltaTime;
        if (timeToNextChange <= 0)
            PickNewBehavior();
    }

    private void PickNewBehavior()
    {
        // Случайно поменять скорость
        targetSpeed = Random.Range(minSpeed, maxSpeed);

        // Иногда он меняет направление просто так :)
        if (Random.value < 0.3f)
            direction *= -1f;

        // Следующее изменение поведения через случайное время
        timeToNextChange = Random.Range(0.5f, changeInterval);
    }

    public void OnSliderChanged(float value)
    {
        slider.value = value;
        slotMachine.repeatChance = (int)value;
    }
}