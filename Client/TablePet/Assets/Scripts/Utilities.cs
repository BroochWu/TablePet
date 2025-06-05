//通用方法，静态，不挂载场景中

using System.IO;
using SimpleJSON;
using UnityEngine;


namespace cfg
{
    public partial class Tables
    {
#if UNITY_EDITOR
        public static Tables tb = new cfg.Tables(file => JSON.Parse(File.ReadAllText($"Assets/Output/Json/{file}.json")));
#endif
    }
}


// namespace Utilities
// { 
// public class Tips : MonoBehaviour
// {

// }

// }
