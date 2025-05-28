using UnityEngine;

public class GameManager : MonoBehaviour
{
    //单例
    public static GameManager Instance;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject); // 如果已经有了，销毁自己
        }
        else
        {
            Instance = this;     // 否则，自己成为唯一实例
            DontDestroyOnLoad(gameObject); // 跨场景不销毁
        }
    }

}