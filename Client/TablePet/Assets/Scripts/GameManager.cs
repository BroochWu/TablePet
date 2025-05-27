using System.IO;
using SimpleJSON;


// public class GameManager : MonoBehaviour
// {
//     public static cfg.Tables tables;
//     void Awake()
//     {
//         string gameConfDir = "Assets/Output/Json"; // 替换为gen.bat中outputDataDir指向的目录
//         tables = new cfg.Tables(file => JSON.Parse(File.ReadAllText($"{gameConfDir}/{file}.json")));
//     }
// }
namespace cfg
{
    public partial class Tables
    {
        public static Tables tb = new cfg.Tables(file => JSON.Parse(File.ReadAllText($"Assets/Output/Json/{file}.json")));

    }
}