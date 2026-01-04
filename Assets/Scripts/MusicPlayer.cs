using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // убиваем дубликат
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}