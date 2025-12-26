using UnityEngine;
using UnityEngine.UIElements;

public class SpawnEffect : MonoBehaviour
{
    public ParticleSystem effectPrefab;
    public ParticleSystem effect;
    public Transform spawnPoint;

    public void Start()
    {
        effect = Instantiate(effectPrefab, spawnPoint.position, spawnPoint.rotation);
    }

    public void PlayEffect()
    {
        if (effectPrefab != null && spawnPoint != null)
        {
            effect.Play();
        }
    }
}