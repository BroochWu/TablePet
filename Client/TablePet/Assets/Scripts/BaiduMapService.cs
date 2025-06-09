using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class BaiduMapService : MonoBehaviour
{
    // 百度地图API的授权密钥（AK）
    private const string AK = "JtK7R851zZbhBixtq55B9ORoVN8Vwtpl";

    // 服务状态属性
    public bool IsInitialized { get; private set; } = false;  // 服务是否初始化完成
    public WeatherData weatherIns { get; private set; }       // 当前天气数据
    public string LastError { get; private set; }             // 最后错误信息
    public string LocationName { get; private set; } = "未知"; // 位置名称（默认为"未知"）
    public string CityName { get; private set; } = "未知"; // 位置名称（默认为"未知"）

    // 默认位置设置（当无法获取用户位置时使用）
    [Header("默认位置设置")]
    [Tooltip("当无法获取用户位置时使用的默认行政区划代码")]
    public int defaultAdcode = 110105; // 北京市的adcode

    [Tooltip("当无法获取天气数据时使用的默认天气")]
    public DefaultWeather defaultWeather = new DefaultWeather();

    // 默认天气数据类
    [System.Serializable]
    public class DefaultWeather
    {
        public string locationName = "未知";
        public string temp = "--";
        public string feelsLike = "--";
        public string text = "晴";
        public string windDir = "东风";
        public string humidity = "50";
    }

    // IP定位API返回的数据结构
    [System.Serializable]
    public class IPLocationResult
    {
        public int status;        // 状态码（0表示成功）
        public string address;    // 状态信息
        public IPLocationContent content; // 定位结果内容
    }

    [System.Serializable]
    public class IPLocationContent
    {
        public string address;      // 地址描述
        public AddressDetail address_detail; // 详细地址信息
        public LocationPoint point; // 经纬度坐标
    }

    [System.Serializable]
    public class LocationPoint
    {
        public float x; // 经度(longitude)
        public float y; // 纬度(latitude)
    }

    [System.Serializable]
    public class AddressDetail
    {
        public int adcode; // 行政区划代码(关键字段)
        public string city; // 所在城市
    }

    // 天气API返回的数据结构
    [System.Serializable]
    public class WeatherResult
    {
        public int status;       // 状态码（0表示成功）
        public string message;   // 状态信息
        public WeatherData result; // 天气数据
    }

    [System.Serializable]
    public class WeatherData
    {
        public NowWeather now;     // 当前天气数据
        public Location location; // 位置信息
    }

    [System.Serializable]
    public class NowWeather
    {
        public string temp;      // 温度(℃)
        public string feelsLike; // 体感温度(℃)
        public string text;      // 天气现象文字描述(如"晴")
        public string windDir;   // 风向描述(如"东北风")
        public string humidity;  // 相对湿度(%)
    }

    [System.Serializable]
    public class Location
    {
        public string name;      // 地区名称(如"北京市")
    }

    // 初始化方法
    void Start()
    {
        // 开始获取天气信息
        StartCoroutine(GetPlayerWeatherInfo());
    }

    // 获取玩家天气信息的主协程
    IEnumerator GetPlayerWeatherInfo()
    {
        // 重置状态
        IsInitialized = false;
        LastError = null;
        LocationName = "未知"; // 默认位置名称

        // 步骤1：通过IP定位获取玩家位置信息
        string ipUrl = $"https://api.map.baidu.com/location/ip?ak={AK}";

        // 使用UnityWebRequest发起HTTP GET请求
        using (UnityWebRequest ipRequest = UnityWebRequest.Get(ipUrl))
        {
            // 设置请求超时时间为10秒
            ipRequest.timeout = 10;

            // 发送请求并等待完成
            yield return ipRequest.SendWebRequest();

            // 检查请求结果
            if (ipRequest.result == UnityWebRequest.Result.Success)
            {
                // 获取原始响应数据
                string rawResponse = ipRequest.downloadHandler.text;
                //Debug.Log($"IP定位API响应: {rawResponse}");

                // 将JSON响应反序列化为对象
                IPLocationResult ipData = JsonUtility.FromJson<IPLocationResult>(rawResponse);

                // 检查定位数据是否有效
                if (ipData != null && ipData.status == 0)
                {
                    // 确保结果对象不为空
                    if (ipData.content != null)
                    {
                        // 记录位置地址
                        Debug.Log($"玩家位置：{ipData.content.address}");

                        // 检查是否有详细地址信息
                        if (ipData.content.address_detail != null)
                        {
                            // 获取行政区划代码
                            int adcode = ipData.content.address_detail.adcode;
                            CityName = ipData.content.address_detail.city;
                            Debug.Log($"得到了服务器的adcode！{adcode}");

                            // 步骤2：使用adcode查询天气
                            yield return StartCoroutine(GetWeatherByAdcode(adcode));
                        }
                        else
                        {
                            // 详细地址信息缺失的处理
                            LastError = "地址详情数据缺失！无法获取adcode";
                            Debug.LogWarning(LastError);

                            // 使用默认位置获取天气
                            yield return StartCoroutine(GetWeatherByAdcode(defaultAdcode));
                        }
                    }
                    else
                    {
                        // 定位结果为空
                        LastError = "IP定位结果为空！";
                        Debug.LogWarning(LastError);

                        // 使用默认位置获取天气
                        yield return StartCoroutine(GetWeatherByAdcode(defaultAdcode));
                    }
                }
                else
                {
                    // IP定位失败的处理
                    string errorMsg = ipData?.address ?? "未知错误";
                    LastError = $"IP定位失败：{errorMsg}";
                    Debug.LogWarning(LastError);

                    // 使用默认位置获取天气
                    yield return StartCoroutine(GetWeatherByAdcode(defaultAdcode));
                }
            }
            else
            {
                // 网络请求失败的处理
                LastError = $"网络请求失败：{ipRequest.error}";
                Debug.LogWarning(LastError);

                // 直接应用默认天气（避免再次调用可能失败的API）
                ApplyDefaultWeather();
            }
        }

        // 确保服务标记为已初始化
        IsInitialized = true;
    }

    // 根据行政区划代码(adcode)获取天气信息的协程
    IEnumerator GetWeatherByAdcode(int adcode)
    {
        // 构建天气API请求URL
        // 添加了data_type=now参数，避免"缺少data_type字段"的错误
        string weatherUrl = $"https://api.map.baidu.com/weather/v1/?district_id={adcode}&data_type=now&ak={AK}";
        
        //Debug.Log($"请求天气API: {weatherUrl}");

        // 使用UnityWebRequest发起HTTP GET请求
        using (UnityWebRequest weatherRequest = UnityWebRequest.Get(weatherUrl))
        {
            // 设置请求超时时间为10秒
            weatherRequest.timeout = 10;

            // 发送请求并等待完成
            yield return weatherRequest.SendWebRequest();

            // 检查请求结果
            if (weatherRequest.result == UnityWebRequest.Result.Success)
            {
                // 获取原始响应数据
                string rawResponse = weatherRequest.downloadHandler.text;
                //Debug.Log($"天气API响应: {rawResponse}");

                // 将JSON响应反序列化为对象
                WeatherResult weatherData = JsonUtility.FromJson<WeatherResult>(rawResponse);

                // 检查天气数据是否有效
                if (weatherData != null)
                {
                    // 处理状态码
                    if (weatherData.status == 0) // 成功
                    {
                        // 保存天气数据
                        weatherIns = weatherData.result;

                        // 确保天气数据不为空
                        if (weatherIns != null)
                        {
                            // 设置位置名称
                            if (weatherIns.location != null && !string.IsNullOrEmpty(weatherIns.location.name))
                            {
                                LocationName = weatherIns.location.name;
                                //Debug.Log($"【{LocationName}今日天气】");
                            }
                            else
                            {
                                // 位置信息缺失时使用默认位置名称
                                LocationName = defaultWeather.locationName;
                                Debug.LogWarning("地区信息缺失，使用默认位置");
                            }

                            // 确保当前天气数据有效
                            if (weatherIns.now != null)
                            {
                                // 记录各项天气指标
                                // Debug.Log($"天气状况：{weatherIns.now.text}");
                                // Debug.Log($"当前温度：{weatherIns.now.temp}℃");
                                // Debug.Log($"体感温度：{weatherIns.now.feelsLike}℃");
                                // Debug.Log($"风向风力：{weatherIns.now.windDir}");
                                // Debug.Log($"空气湿度：{weatherIns.now.humidity}%");
                            }
                            else
                            {
                                // 当前天气数据缺失时使用默认天气
                                Debug.LogError("实时天气数据缺失！使用默认天气");
                                ApplyDefaultWeather();
                            }
                        }
                        else
                        {
                            // 天气结果为空时使用默认天气
                            LastError = "天气结果数据为空！";
                            Debug.LogError(LastError);
                            ApplyDefaultWeather();
                        }
                    }
                    else // 状态码非0表示错误
                    {
                        // 状态码40表示无效的区域编码
                        switch (weatherData.status)
                        {
                            case 4://配额校验失败
                                LastError = $"配额校验失败！今日已达上限！";
                                Debug.LogError(LastError);
                                break;


                            case 40: // 无效区域编码错误
                                LastError = $"区域编码无效: {adcode}，使用默认天气";
                                Debug.LogError(LastError);
                                break;

                            default:// 其他错误处理
                                string errorMsg = weatherData.message ?? "未知错误";
                                LastError = $"天气查询失败：状态码 {weatherData.status}，错误：{errorMsg}，查询官方文档【https://lbsyun.baidu.com/faq/api?title=webapi/guide/webservice-geocoding-base#%E6%9C%8D%E5%8A%A1%E7%8A%B6%E6%80%81%E7%A0%81】";
                                Debug.LogError(LastError);

                                break;

                        }
                        // 使用默认天气
                        ApplyDefaultWeather();
                    }
                }
                else
                {
                    // JSON解析失败
                    LastError = "天气API响应解析失败";
                    Debug.LogError(LastError);

                    // 使用默认天气
                    ApplyDefaultWeather();
                }
            }
            else
            {
                // 网络请求失败的处理
                LastError = $"网络请求失败：{weatherRequest.error}";
                Debug.LogError(LastError);

                // 使用默认天气
                ApplyDefaultWeather();
            }
        }
    }

    // 应用默认天气数据
    private void ApplyDefaultWeather()
    {
        // 创建默认天气对象
        weatherIns = new WeatherData
        {
            location = new Location { name = defaultWeather.locationName },
            now = new NowWeather
            {
                temp = defaultWeather.temp,
                feelsLike = defaultWeather.feelsLike,
                text = defaultWeather.text,
                windDir = defaultWeather.windDir,
                humidity = defaultWeather.humidity
            }
        };

        // 设置位置名称
        LocationName = defaultWeather.locationName;

        Debug.Log("已应用默认天气数据");
    }

    // 刷新天气信息
    public void RefreshWeather()
    {
        // 停止所有正在运行的协程
        StopAllCoroutines();

        // 重新获取天气信息
        StartCoroutine(GetPlayerWeatherInfo());
    }

    // 设置默认位置（供其他脚本调用）
    public void SetDefaultLocation(string locationName, int adcode)
    {
        defaultWeather.locationName = locationName;
        defaultAdcode = adcode;
        Debug.Log($"已设置默认位置: {locationName} ({adcode})");
    }

}