// UI管理器
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public enum UI_LAYER_TYPES
    {
        UI_LAYER,
        TIPS_LAYER
    }


    public static UIManager Instance;
    public List<GameObject> uiInstances = new List<GameObject>();

    // GameObject[] UIPrefabs;//所有的UI预制体都预先加载





    public string uiPrefPath = "Prefabs/UI";
    //预制体名称
    const string tipsPrefabName = "CommonTips";
    public GameObject MenuviewObj;


    GameObject TipsInstance;
    Coroutine TipsCor;



    [Header("=========预制体=========")]
    public GameObject uiPrefTips;





    [Header("=========地址=========")]
    Camera uiCamera;
    Canvas uiCanvas;
    Transform uiLayer;
    Transform tipsLayer;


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

        if (uiCamera == null) uiCamera = GameObject.Find("UI Camera")?.GetComponent<Camera>();
        if (uiCanvas == null) uiCanvas = GameObject.Find("UI/Canvas")?.GetComponent<Canvas>();

        if (uiLayer == null) uiLayer = uiCanvas.transform.Find("UI_Layer")?.transform;
        if (tipsLayer == null) tipsLayer = uiCanvas.transform.Find("Tips_Layer")?.transform;

        // UIPrefabs = Resources.LoadAll<GameObject>(uiPrefPath);



    }

    void Start()
    {
        if (uiPrefTips == null) uiPrefTips = Resources.Load<GameObject>($"{uiPrefPath}/{tipsPrefabName}");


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
            ShowMenu(false);
        }
    }


    /// <summary>
    /// 显示菜单
    /// </summary>
    /// <param name="_isShow">True显示，False隐藏</param>
    public void ShowMenu(bool _isShow)
    {

        //打开菜单期间无法眼动,关闭就可以眼动
        MainCharacter.Instance.lookTarget.ChangeCanEyesTrack(!_isShow);


        //【可优化】如果是隐藏UI的话，为啥还得加载预制体？
        if (MenuviewObj == null) MenuviewObj = Resources.Load<GameObject>($"{uiPrefPath}/Menu/MenuView");
        BaseShowSingletonUI(MenuviewObj, _isShow, UI_LAYER_TYPES.UI_LAYER);
    }



    /// <summary>
    /// （基类）加载单例UI
    /// </summary>
    /// <param name="uiprefab"></param>
    /// <param name="isshow"></param>
    /// <param name="layer"></param>
    void BaseShowSingletonUI(GameObject uiprefab, bool isshow, UI_LAYER_TYPES layer)
    {
        //依靠名称检索该UI是否已存在实例
        GameObject instance = uiInstances.Find(obj => obj.name == uiprefab.name);
        if (isshow)
        {
            if (instance != null)
            {
                Debug.Log($"物体已存在 {instance.name}");
                instance.SetActive(true);
                UICustom(name, instance);
                return;
            }


            if (uiprefab == null)
            {
                Debug.LogError($"找不到UI预制体: {uiprefab.name}");
                return;
            }

            // //以防万一先检测父节点在不在
            // if (uiLayer == null)
            // {
            //     layer = uiLayer;
            //     Debug.LogError($"找不到UI父节点!采用默认ui节点{layer.name}");
            //     return;
            // }


            instance = Instantiate(uiprefab, GetUILayerTransformByEnums(layer));

            instance.name = uiprefab.name; // 确保名称一致
            uiInstances.Add(instance);

            UICustom(instance.name, instance);
            Debug.Log($"创建UI: {instance.name}");
        }
        else //隐藏/销毁UI
        {
            DestroyUiInstance(instance);
        }
    }


    /// <summary>
    /// 销毁UI
    /// </summary>
    /// <param name="instance">要被销毁的实例</param>
    void DestroyUiInstance(GameObject instance)
    {
        if (instance == null)
        {
            Debug.Log($"未找到UI,跳过销毁");
            return;
        }

        //从游戏和实例列表中移除并销毁
        uiInstances.Remove(instance);
        Destroy(instance);
        Debug.Log($"销毁UI: {instance.name}");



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
                //鼠标点击的位置就是菜单生成的位置
                // instance.transform.position = Input.mousePosition;

                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    uiCanvas.GetComponent<RectTransform>(),
                    Input.mousePosition,
                    uiCamera,
                    out Vector3 worldPoint);

                instance.transform.position = worldPoint;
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
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            uiCanvas.GetComponent<RectTransform>(),
            Input.mousePosition,
            uiCamera,
            out Vector3 worldPoint);
        TipsInstance.transform.position = worldPoint;


        TipsInstance.GetComponentInChildren<Text>().text = tipsStr;


        yield return new WaitForSeconds(3);
        DestroyUiInstance(TipsInstance);
    }


    /// <summary>
    /// 根据ui的层级类型，获取transform地址
    /// </summary>
    /// <param name="uI_LAYER_TYPES">uimanager的枚举</param>
    /// <returns></returns>
    public Transform GetUILayerTransformByEnums(UI_LAYER_TYPES uI_LAYER_TYPES)
    {
        switch (uI_LAYER_TYPES)
        {
            case UI_LAYER_TYPES.UI_LAYER:
                return uiLayer;

            case UI_LAYER_TYPES.TIPS_LAYER:
                return tipsLayer;
            default:
                Debug.Log("未指定UI层，使用默认UILAYER！");
                return uiLayer;
        }
    }


    public Vector3 ScreenPosToUiPos(Vector3 vector3, bool clearZ)
    {
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            uiCanvas.GetComponent<RectTransform>(),
            vector3,
            uiCamera,
            out Vector3 worldPoint);

        if (clearZ) worldPoint.z = 0;
        return worldPoint;
    }

}