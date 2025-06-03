//通用方法，静态，不挂载场景中

using System.IO;
using SimpleJSON;
using UnityEngine;


namespace cfg
{
    public partial class Tables
    {
        public static Tables tb = new cfg.Tables(file => JSON.Parse(File.ReadAllText($"Assets/Output/Json/{file}.json")));

    }
}


// namespace Utilities
// { 
// public class Tips : MonoBehaviour
// {
    
// }

// }
