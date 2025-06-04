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


    public void OpenTodolist()
    {
        UIManager.Instance.Tips("暂未开发");
    }




    // void GetIP(out string iptext)
    // {
    //     UnityWebRequest request = UnityWebRequest.Get("https://api.map.baidu.com/location/ip?ip=111.206.214.37&coor=bd09ll&ak=JtK7R851zZbhBixtq55B9ORoVN8Vwtpl");
    //     string ip = null;
    //     request.SendWebRequest().completed += operation =>
    //     {
    //         if (request.result == UnityWebRequest.Result.Success)
    //         {
    //             ip = request.downloadHandler.text; // 解析JSON获取IP地址，例如使用JsonUtility或Newtonsoft.Json库
    //         }
    //         else
    //         {
    //             ip = "未知";
    //             Debug.Log("Error: " + request.error);
    //         }
    //     };
    //     iptext = ip;
    // }
    // void GetWeather(string apiKey, string location)
    // {
    //     string url = $"http://api.openweathermap.org/data/2.5/weather?q={location}&appid={apiKey}&units=metric"; // 使用metric单位获取摄氏度温度
    //     UnityWebRequest request = UnityWebRequest.Get(url);
    //     request.SendWebRequest().completed += operation =>
    //     {
    //         if (request.result == UnityWebRequest.Result.Success)
    //         {
    //             string json = request.downloadHandler.text;
    //             WeatherResponse response = JsonConvert.DeserializeObject<WeatherResponse>(json); // 反序列化JSON到对象中，需要定义WeatherResponse类结构来匹配JSON数据结构
    //             Debug.Log("Weather: " + response.weather[0].description + ", Temperature: " + response.main.temp + "°C"); // 打印天气描述和温度信息
    //         }
    //         else
    //         {
    //             Debug.Log("Error: " + request.error);
    //         }
    //     };
    // }
}