using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject mainCharacterObj;


    Transform MainCharacterLayer;
    string MainCharacterName;

    void Awake()
    {
        //锁帧
        Application.targetFrameRate = 160;
        QualitySettings.vSyncCount = 0;




        // 确保只有一个实例
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MainCharacterLayer = GameObject.Find("MainCharacter").transform;



        Debug.Log("游戏管理器已启动");
    }

    void Start()
    {
        StartGame();
    }

    // 示例方法
    public void StartGame()
    {
        Debug.Log("游戏开始！");



        //创建角色
        ClearPathAndReCreateMainCharacter();



    }

    /// <summary>
    /// 重新创建角色，会清空目录
    /// </summary>
    void ClearPathAndReCreateMainCharacter()
    {
        //先清理目录，仅开始游戏时清理，以免后续需要出现多角色
        foreach (Transform child in MainCharacterLayer)
        {
            Destroy(child.gameObject);
            Debug.LogWarning(child.name + "已销毁！请不要在该节点挂物体！");
        }

        CreateMainCharacter();

    }


    /// <summary>
    /// 创建桌宠主角色
    /// </summary>
    void CreateMainCharacter()
    {
        // //如果实例已存在，就跳过创建
        // if (mainCharacterIns != null)
        // {
        //     Debug.LogWarning("主角已存在，跳过创建！");
        //     return;
        // }

        // //否则就试试看能否找到
        // mainCharacterIns = GameObject.FindWithTag("Player")?.gameObject;
        // if (mainCharacterIns != null)
        // {
        //     Debug.Log($"实例已加载：{mainCharacterIns}");
        //     return;
        // }

        //如果还找不到，就创建

        //要创建的预制体

        if (mainCharacterObj == null)
        {

            MainCharacterName = "LadyMaid";
            mainCharacterObj = Resources.Load<GameObject>($"Prefabs/MainCharacter/{MainCharacterName}");
        }



        Instantiate(mainCharacterObj, MainCharacterLayer);

    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void GameQuit()
    {
        MainCharacter.Instance.OnGameQuitRole();
        MainCharacter.Instance.lookTarget.ChangeCanEyesTrack(false);
        Invoke("InvokeGameQuit", 2f);

    }

    void InvokeGameQuit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

