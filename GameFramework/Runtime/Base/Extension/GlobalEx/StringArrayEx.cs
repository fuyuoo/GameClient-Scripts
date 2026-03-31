// using System;
// /// <summary>
// /// string数据 进行数据类型转换的帮助类
// /// </summary>
// public static class StringArrayEx
// {
//     private const string nullStr = "NULL"; // 表格中空的单元格在导表时会被转换成NULL，python导表脚本中进行修改！
//     private const string nullStr_s = "null";
//     private const char sharpStr = '#';
//     private const string _Str1 = "-1";
//     private const string ggN = "\\n";
//     private const string gN = "\n";
//     
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换int类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static int GetInt32(this string[] spliteData,ref int index)
//     {
//         string NumberStr = spliteData[index++];
//         if (NumberStr == nullStr)
//             return -1;
//         int s = int.Parse(NumberStr, System.Globalization.NumberStyles.Float);
//         return s;
//     }
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并返回
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static string GetString(this string[] spliteData, ref int index)
//     {
//         string NumberStr = spliteData[index++];
//         string strTemp = NumberStr.Equals(nullStr_s) || NumberStr.Equals(_Str1) || NumberStr.Equals(nullStr) ? string.Empty : NumberStr;
//         if (strTemp.Contains(ggN))
//         {
//             return strTemp.Replace(ggN, gN);
//         }
//         return strTemp;
//     }
//
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Float类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static float GetFloat(this string[] spliteData, ref int index)
//     {
//         string NumberStr = spliteData[index++];
//         if (NumberStr == nullStr)
//             return -1.0f;
//         return float.Parse(NumberStr);
//     }
//
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换int数组类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static int[] GetIntArray(this string[] spliteData, ref int index)
//     {
//         string[] ss = spliteData[index++].Split(sharpStr);
//         int[] v = new int[ss.Length];
//         for (int i = 0; i < ss.Length; ++i)
//         {
//             string NumberStr = ss[i];
//             if (NumberStr == nullStr)
//                 v[i] = -1;
//             else
//                 v[i] = int.Parse(NumberStr, System.Globalization.NumberStyles.Float);
//         }
//         return v;
//     }
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Float数组类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static float[] GetFloatArray(this string[] spliteData, ref int index)
//     {
//         string[] ss = spliteData[index++].Split(sharpStr);
//         float[] v = new float[ss.Length];
//         for (int i = 0; i < ss.Length; ++i)
//         {
//             string NumberStr = ss[i];
//             if (NumberStr == nullStr)
//                 v[i] = -1.0f;
//             else
//                 v[i] = float.Parse(ss[i]);
//         }
//         return v;
//     }
//
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换string数组类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static string[] GetStringArray(this string[] spliteData, ref int index)
//     {
//         string[] ss = spliteData[index++].Split(sharpStr);
//         return ss;
//     }
//
//     /// <summary>
//     /// 自定义扩展方法：string数组读取index位置的字符串数据，并将其转换Bool类型。
//     /// </summary>
//     /// <param name="spliteData">需要执行扩展方法的string数组</param>
//     /// <param name="index">索引位置</param>
//     public static bool GetBoolArray(this string[] spliteData, ref int index)
//     {
//         string NumberStr = spliteData[index++];
//         string low = NumberStr.ToLower();
//         if (low == "true" || low == "1")
//             return true;
//         else
//             return false;
//     }
//
// }