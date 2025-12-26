using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialController : MonoBehaviour
{
    public GameObject tutorial;

    [Header("Steps")]
    public CanvasGroup[] steps;

    [Header("Fade Settings")]
    public float fadeDuration = 0.5f;

    public Animator tutorialAnimator;

    private int currentIndex = 0;
    private bool isTransitioning = false;

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "MenuScene")
        {
            if (PlayerPrefs.GetInt("MenuTutorialCompleted", 0) == 0)
            {
                tutorial.SetActive(true);
                PlayerPrefs.SetInt("MenuTutorialCompleted", 1);
            }
        }else
        {
            if (PlayerPrefs.GetInt("GameTutorialCompleted", 0) == 0)
            {
                tutorial.SetActive(true);
                PlayerPrefs.SetInt("GameTutorialCompleted", 1);
            }
        }

        for (int i = 0; i < steps.Length; i++)
        {
            steps[i].alpha = i == 0 ? 1 : 0;
            steps[i].interactable = i == 0;
            steps[i].blocksRaycasts = i == 0;
        }
    }

    public void NextStep()
    {
        if (isTransitioning) return;
        if (currentIndex >= steps.Length - 1) 
        {
            tutorial.SetActive(false);
            Debug.Log("Tutorial completed.");
            return;
        }
        tutorialAnimator.SetTrigger("Speak");
        StartCoroutine(SwitchStep());
    }

    public void ClearTutorial()
    {
        PlayerPrefs.SetInt("MenuTutorialCompleted", 0);
        PlayerPrefs.SetInt("GameTutorialCompleted", 0);
        Debug.Log("Tutorial cleared.");
    }

    IEnumerator SwitchStep()
    {
        isTransitioning = true;

        CanvasGroup current = steps[currentIndex];
        CanvasGroup next = steps[currentIndex + 1];

        yield return Fade(current, 1, 0);
        current.interactable = false;
        current.blocksRaycasts = false;

        currentIndex++;

        yield return Fade(next, 0, 1);
        next.interactable = true;
        next.blocksRaycasts = true;

        isTransitioning = false;
    }

    IEnumerator Fade(CanvasGroup cg, float from, float to)
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        cg.alpha = to;
    }
}