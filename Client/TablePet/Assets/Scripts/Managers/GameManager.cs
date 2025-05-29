using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    void Awake()
    {
        // 确保只有一个实例
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("游戏管理器已启动");
    }
    
    // 示例方法
    public void StartGame()
    {
        Debug.Log("游戏开始！");
        // 这里可以添加游戏开始逻辑
    }
}

