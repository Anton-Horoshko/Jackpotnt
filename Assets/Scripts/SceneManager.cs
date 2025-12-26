using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchSceneManager : MonoBehaviour
{
    public CanvasGroup canvasUi;
    public Wallet playerWallet;
    public float fadeSpeed = 0.2f;

    private void Start()
    {
        canvasUi.alpha = 1f;
    }

    public void GoToScene(int index)
    {
        if (index == 0)
            GlobalMoney.Instance.Transfer(playerWallet.Balance);
        StartCoroutine(LoadSceneWithDelay(index));
    }

    public IEnumerator LoadSceneWithDelay(int index)
    {
        while (canvasUi.alpha > 0f)
        {
            canvasUi.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(index);
    }
}
