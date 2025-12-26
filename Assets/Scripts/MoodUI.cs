using UnityEngine;
using UnityEngine.UI;

public class MoodUI : MonoBehaviour
{
    [SerializeField] private GamblerMood gamblerMood;
    [SerializeField] private Slider moodSlider;

    private void Start()
    {
        if (gamblerMood != null)
        {
            gamblerMood.OnMoodChanged += UpdateSlider;
            UpdateSlider(gamblerMood.Mood);
        }
    }

    private void OnDestroy()
    {
        if (gamblerMood != null)
            gamblerMood.OnMoodChanged -= UpdateSlider;
    }

    private void UpdateSlider(float value)
    {
        if (moodSlider != null)
            moodSlider.value = value;
    }
}