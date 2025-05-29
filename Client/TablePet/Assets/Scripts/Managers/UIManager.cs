// UI管理器
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public List<GameObject> uiInstances = new List<GameObject>();



    GameObject[] UIPrefabs;
    [SerializeField] Transform uiParent;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("UI管理器已启动");

        if (uiParent == null) uiParent = GameObject.Find("Canvas")?.transform;

    }

    void Start()
    {
        UIPrefabs = Resources.LoadAll<GameObject>("UI");
        foreach (Transform child in uiParent)
        {
            Destroy(child.gameObject);
            Debug.LogWarning(child.name + "已销毁！请不要在该节点挂物体！");
        }


    }

    //加载UI
    public void ShowUI(string name, bool isshow)
    {
        GameObject instance = uiInstances.Find(obj => obj.name == name);
        if (isshow)
        {
            if (instance != null)
            {
                Debug.Log($"物体已存在 {name}");
                instance.SetActive(true);
                UICustom(name, instance);
                return;
            }
            // 查找预制体
            GameObject prefab = null;
            foreach (var p in UIPrefabs)
            {
                if (p.name == name)
                {
                    prefab = p;
                    break;
                }
            }

            if (prefab == null)
            {
                Debug.LogError($"找不到UI预制体: {name}");
                return;
            }

            // 修复4：使用安全的父节点获取方式
            Transform parent = uiParent != null ? uiParent : GameObject.Find("Canvas")?.transform;
            if (parent == null)
            {
                Debug.LogError("找不到UI父节点!");
                return;
            }

            instance = Instantiate(prefab, parent);
            instance.name = name; // 确保名称一致
            uiInstances.Add(instance);

            UICustom(name, instance);
            Debug.Log($"创建UI: {name}");
        }
        else // 隐藏/销毁UI
        {
            if (instance != null)
            {
                // 修复5：从列表中移除并销毁
                uiInstances.Remove(instance);
                Destroy(instance);
                Debug.Log($"销毁UI: {name}");
            }
            else
            {
                Debug.Log($"未找到UI: {name}");
            }
        }
    }


    /// <summary>
    /// 根据不同类型的UI进行设置
    /// </summary>
    /// <param name="isshow"></param>
    public void UICustom(string name, GameObject instance)
    {
        switch (name)
        {
            case "MenuView":
                Camera mainCam = Camera.main;
                if (mainCam == null)
                {
                    Debug.LogWarning("主摄像机未找到!");
                    return;
                }

                Vector2 viewportPos = mainCam.ScreenToViewportPoint(Input.mousePosition);
                float pivotX = viewportPos.x <= 0.5f ? 0 : 1;
                float pivotY = viewportPos.y <= 0.5f ? 0 : 1;

                instance.GetComponent<RectTransform>().pivot = new Vector2(pivotX, pivotY);
                instance.transform.position = Input.mousePosition;
                break;

            default:
                Debug.Log("UI不需要单独设置");
                break;
        }

    }

}