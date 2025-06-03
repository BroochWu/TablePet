// UI管理器
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public List<GameObject> uiInstances = new List<GameObject>();
    public string uiPrefPath = "Prefabs/UI";
    GameObject TipsInstance;
    Coroutine TipsCor;



    [Header("=========预制体=========")]
    public GameObject uiPrefTips;

    [Header("=========地址=========")]
    public Transform uiLayer;
    public Transform tipsLayer;


    GameObject[] UIPrefabs;
    // [SerializeField] Transform uiParent;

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

        if (uiLayer == null) uiLayer = GameObject.Find("Canvas/UI_Layer")?.transform;
        if (tipsLayer == null) tipsLayer = GameObject.Find("Canvas/Tips_Layer")?.transform;

    }

    void Start()
    {
        UIPrefabs = Resources.LoadAll<GameObject>(uiPrefPath);
        foreach (Transform child in uiLayer)
        {
            Destroy(child.gameObject);
            Debug.LogWarning(child.name + "已销毁！请不要在该节点挂物体！");
        }
        foreach (Transform child in tipsLayer)
        {
            Destroy(child.gameObject);
            Debug.LogWarning(child.name + "已销毁！请不要在该节点挂物体！");
        }


    }

    /// <summary>
    /// 检测应用程序的聚焦状态
    /// </summary>
    /// <param name="hasFocus"></param>
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            //切换焦点时关闭menuview
            ShowUI("MenuView", false);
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
            //查找预制体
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

            //以防万一先检测父节点在不在
            if (uiLayer == null)
            {
                Debug.LogError("找不到UI父节点!");
                return;
            }

            instance = Instantiate(prefab, uiLayer);
            instance.name = name; // 确保名称一致
            uiInstances.Add(instance);

            UICustom(name, instance);
            Debug.Log($"创建UI: {name}");
        }
        else //隐藏/销毁UI
        {
            if (instance != null)
            {
                //从游戏和实例列表中移除并销毁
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


    public void Tips(string tipsStr)
    {
        if (TipsInstance != null)
        {
            Destroy(TipsInstance);
        }


        if (TipsCor != null)
        {
            StopCoroutine(TipsCor);
        }
        TipsCor = StartCoroutine(ShowTips(tipsStr));


    }

    IEnumerator ShowTips(string tipsStr)
    {
        TipsInstance = Instantiate(uiPrefTips, tipsLayer);

        //tips位置和角色绑定
        TipsInstance.transform.position = Input.mousePosition;

        TipsInstance.GetComponentInChildren<Text>().text = tipsStr;


        yield return new WaitForSeconds(3);
        Destroy(TipsInstance);
    }

}