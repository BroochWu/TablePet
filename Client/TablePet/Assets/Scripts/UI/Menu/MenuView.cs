using UnityEngine;
using UnityEngine.UI;
using System;

public class MainMenu : MonoBehaviour
{
    [Header("========按钮组========")]
    public GameObject calendar;
    public GameObject calendar_ip;
    public GameObject calendar_date;
    public GameObject calendar_time;
    public GameObject calendar_weather;
    public GameObject calendar_Temperature;
    public Animator calendar_image_weather;
    public GameObject todolist;
    public GameObject alermclock;
    public GameObject settings;
    public GameObject exit;
    [Header("========Memo备忘录========")]
    public GameObject menu_memo_window;



    GameObject memoInstance;
    BaiduMapService mapService;
    string date, time;

    void Awake()
    {
        mapService = FindFirstObjectByType<BaiduMapService>();
        if (mapService == null) Debug.LogError("找不到天气组件");
    }

    void Start()
    {
        SetDateAndTime();
        GetCalendar();
    }

    void Update()
    {
        // calendar_time.GetComponent<Text>().text = DateTime.Now.TimeOfDay.ToString();
        SetDateAndTime();
    }

    void SetDateAndTime()
    {
        calendar_date.GetComponent<Text>().text = DateTime.Now.GetDateTimeFormats('D')[0].ToString();
        calendar_time.GetComponent<Text>().text = DateTime.Now.ToString("T");

        // SplitDate(out date, out time);
        // calendar_date.GetComponent<Text>().text = date;
        // calendar_time.GetComponent<Text>().text = time;
    }


    // /// <summary>
    // /// 将日期拆成日期+时间
    // /// </summary>
    // /// <param name="date"></param>
    // /// <param name="time"></param>
    // void SplitDate(out string date, out string time)
    // {
    //     date = "";
    //     time = "";
    //     string[] parts = DateTime.Now.ToString().Split(' ', 2);
    //     date = parts[0];
    //     time = parts[1];
    // }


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
            SetWeatherImage(calendar_weather.GetComponent<Text>().text);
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
    /// 根据当前天气，设置对应的天气动画
    /// </summary>
    void SetWeatherImage(string str)
    {
        try
        {
            calendar_image_weather.Play(cfg.Tables.tb.MenuAnim.Get(str)?.AnimclipName ?? cfg.Tables.tb.MenuAnim.DataList[0].AnimclipName);

        }
        catch
        {
            Debug.LogWarning($"对应天气未配表: {str}，执行默认的天气动画：{cfg.Tables.tb.MenuAnim.DataList[0].AnimclipName}");
            calendar_image_weather.Play(cfg.Tables.tb.MenuAnim.DataList[0].AnimclipName);


        }
    }








    /// <summary>
    /// 打开备忘录
    /// </summary>
    protected void OpenTodolist()
    {
        if (memoInstance == null)
            memoInstance = Instantiate(
                menu_memo_window,
                UIManager.Instance.GetUILayerTransformByEnums(UIManager.UI_LAYER_TYPES.UI_LAYER));
        UIManager.Instance.ShowMenu(false);
    }


    /// <summary>
    /// 暂未开发
    /// </summary>
    public void NotNow()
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