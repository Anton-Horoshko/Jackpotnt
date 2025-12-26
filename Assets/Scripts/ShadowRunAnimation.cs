using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowRunAnimation : MonoBehaviour
{
    public Animator animator;
    public GameObject shadow;
    public string animationTrigger = "ShadowRun";
    private Vector2 startPosition;

    private void Start()
    {
        startPosition = shadow.transform.position;
    }

    public void PlayShadowRunAnimation()
    {
        shadow.transform.position = startPosition;
        if (animator != null)
        {
            animator.SetTrigger(animationTrigger);
        }
        else
        {
            Debug.LogWarning("Animator not assigned in ShadowRunAnimation script.");
        }
    }
}
