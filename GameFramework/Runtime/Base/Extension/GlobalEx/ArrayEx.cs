// using System;
// using System.Text;
// /// <summary>
// /// Array帮助类
// /// </summary>
// public static class ArrayEx
// {
// 	public static Boolean IsNullOrEmpty<T>(this T[] array)
// 	{
// 		return array == null || array.Length <= 0;
// 	}
// 	public static String ArrayToString<T>(this T[] array)
// 	{
// 		if(array == null || array.Length <= 0)
// 		{
// 			return null;
// 		}
// 		var sb = new StringBuilder();
// 		var count = array.Length;
// 		sb.Append('[');
// 		for (var i = 0; i < count; i++)
// 		{
// 			sb.Append(array[i]);
// 			sb.Append(',');
// 		}
// 		sb.Append(']');
// 		return sb.ToString();
// 	}
// }