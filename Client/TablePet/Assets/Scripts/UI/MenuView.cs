using UnityEngine;
using UnityEngine.UI;
using System;

public class MainMenu : MonoBehaviour
{
    [Header("========按钮组========")]
    public GameObject calendar;
    public GameObject calendar_date;
    public GameObject calendar_ip;
    public GameObject calendar_weather;
    public GameObject calendar_Temperature;
    public GameObject todolist;
    public GameObject alermclock;
    public GameObject settings;
    public GameObject exit;



    BaiduMapService mapService;

    void Awake()
    {
        mapService = FindFirstObjectByType<BaiduMapService>();
        if (mapService == null) Debug.LogError("找不到天气组件");
    }

    void Start()
    {
        calendar_date.GetComponent<Text>().text = DateTime.Now.ToString();
        GetCalendar();
    }

    void Update()
    {
        calendar_date.GetComponent<Text>().text = DateTime.Now.ToString();
    }


    void GetCalendar()
    {
        // string ip;
        // GetIP(out ip);
        // calendar_ip.GetComponent<Text>().text = ip;

        if (mapService.IsInitialized)
        {
            if (mapService.weatherIns != null)
            {
                // 显示天气数据
                calendar_ip.GetComponent<Text>().text = mapService.CityName;
                calendar_weather.GetComponent<Text>().text = mapService.weatherIns.now.text;
                calendar_Temperature.GetComponent<Text>().text = mapService.weatherIns.now.temp + "℃";
            }
            else if (!string.IsNullOrEmpty(mapService.LastError))
            {
                // 显示错误信息
                Debug.LogError("没找到天气信息");
                calendar_ip.GetComponent<Text>().text = "未知";
                calendar_weather.GetComponent<Text>().text = "晴";
            }
        }
        else
        {
            // 显示加载中
        }


        Debug.LogWarning("现在IP和天气还是没写进存档的哦！一天可就只能请求5000次！");
        //目前是这么想的，未知的每次登录请求一次
        //已知的每可能3天请求一次
        //百度地图个人开发者一天只能请求5000次
    }


    /// <summary>
    /// 菜单：打开todolist
    /// </summary>
    public void OpenTodolist()
    {
        UIManager.Instance.Tips("暂未开发");
    }


    /// <summary>
    /// 菜单：退出游戏
    /// </summary>
    public void ExitGame()
    {
        UIManager.Instance.ShowMenu(false);
        GameManager.Instance.GameQuit();
    }




}