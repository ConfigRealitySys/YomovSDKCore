using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Yomov
{
    
    /// <summary>
    /// 反序列化json.添加try catch
    /// </summary>
    public static class JsonTool
    {

        public static T DeserializeObject<T>(string value,JsonSerializerSettings settings  = default)
        {
            try 
            {
                return JsonConvert.DeserializeObject<T>(value,settings);
            }
            catch (Exception e)
            {
                Debug.LogError($"{value}\n{e.Message}");
                return default;
            }
        }
        public static T DeserializeObject<T>(string value,Type type,JsonSerializerSettings settings  = default)
        {
            try 
            {
                return (T)JsonConvert.DeserializeObject(value,type,settings);
            }
            catch (Exception e)
            {
                Debug.LogError($"{value}\n{e.Message}");
                return default;
            }
        }

        public static string SerializeObject(object value,JsonSerializerSettings settings  = default)
        {
            try
            {
                return JsonConvert.SerializeObject(value,settings);
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
                return null;
            }
        }
    }
    
    
}