using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject mainCharacterObj;
    public GameObject mainCharacterIns;
    Transform MainCharacterLayer;
    string MainCharacterName;

    void Awake()
    {
        MainCharacterName = "LadyMaid";


        // 确保只有一个实例
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);


        if (mainCharacterObj == null) mainCharacterObj = Resources.Load<GameObject>($"Prefabs/MainCharacter/{MainCharacterName}");


        if (mainCharacterIns == null)
            mainCharacterIns = GameObject.FindWithTag("Player").gameObject;



        MainCharacterLayer = GameObject.Find("MainCharacter").transform;


        Debug.Log("游戏管理器已启动");
    }

    void Start()
    {
        //StartGame();
    }

    // 示例方法
    public void StartGame()
    {
        Debug.Log("游戏开始！");

        foreach (Transform child in MainCharacterLayer)
        {
            Destroy(child.gameObject);
            Debug.LogWarning(child.name + "已销毁！请不要在该节点挂物体！");
        }

        mainCharacterIns = Instantiate(mainCharacterObj, MainCharacterLayer);









    }
}

