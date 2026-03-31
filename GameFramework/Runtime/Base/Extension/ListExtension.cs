// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ListExtension.cs
// Time:        2021-06-24 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 列表的扩展实现。
// ========================================================================

using System;
using System.Collections.Generic;
using System.Text;

public static class ListExtension
{
    /// <summary>
    /// 洗牌数组。
    /// </summary>
    /// <param name="list"></param>
    /// <param name="seed"></param>
    /// <typeparam name="T"></typeparam>
    public static void Shuffle<T>(this IList<T> list, int? seed = null)
    {
        System.Random random = seed != null ? new System.Random((int)seed) : new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    /// <summary>
    /// 从后向前遍历List，并删除List中Value等于null的索引位置，删除后List长度会发生变化。
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="targetList"></param>
    public static void RemoveNullValue<T>(this List<T> targetList)
    {
        if (targetList == null) return;
        for (int i = targetList.Count - 1; i >= 0; i--)
        {
            if (targetList[i] == null)
            {
                targetList.RemoveAt(i);
            }
        }
    }

    /// <summary>
    /// 将数组转换为是字符串格式。
    /// </summary>
    /// <param name="list"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static String ListToString<T>(this List<T> list)
    {
        if (list == null || list.Count <= 0)
        {
            return null;
        }

        StringBuilder sb = new StringBuilder();
        int count = list.Count;
        sb.Append('[');
        for (var i = 0; i < count; i++)
        {
            sb.Append(list[i].ToString());
            sb.Append(',');
        }

        sb.Append(']');
        return sb.ToString();
    }

    /// <summary>
    /// 排序接口。
    /// </summary>
    /// <param name="list"></param>
    /// <param name="act"></param>
    /// <typeparam name="T"></typeparam>
    public static void Sort<T>(this List<T> list, Comparison<T> act)
    {
        list.Sort(act);
    }

    /// <summary>
    /// 堆排序 时间复杂度O(n*lgn) 空间复杂度O(1)
    /// </summary>
    /// <param name="heapList"></param>
    /// <param name="act"></param>
    /// <typeparam name="T"></typeparam>
    public static void SortHeap<T>(this List<T> heapList, Comparison<T> act)
    {
        #region 构造一个堆CreateMinHeap

        for (int i = heapList.Count / 2; i > 0; i--)
        {
            DownHeapSort(i, heapList.Count, heapList, act);
        }

        #endregion

        for (int i = heapList.Count - 1; i >= 0; i--)
        {
            T temp = heapList[0];
            heapList[0] = heapList[i];
            heapList[i] = temp;
            DownHeapSort(1, i, heapList, act);
        }
    }

    /// <summary>
    /// 堆排序调用的接口 节点下沉操作。
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="len"></param>
    /// <param name="heapList"></param>
    /// <param name="act"></param>
    /// <typeparam name="T"></typeparam>
    private static void DownHeapSort<T>(int parent, int len, List<T> heapList, Comparison<T> act)
    {
        int leftChild = parent * 2;
        int rightChild = parent * 2 + 1;
        if (leftChild > len)
        {
            return;
        }

        if (rightChild > len)
        {
            rightChild = len;
        }

        int minChildIndex = act(heapList[leftChild - 1], heapList[rightChild - 1]) < 0 ? leftChild : rightChild;
        if (act(heapList[parent - 1], heapList[minChildIndex - 1]) > 0)
        {
            (heapList[parent - 1], heapList[minChildIndex - 1]) = (heapList[minChildIndex - 1], heapList[parent - 1]);
            //DownHeap(leftChild);
            //DownHeap(rightChild);
            DownHeapSort<T>(minChildIndex, len, heapList, act);
        }
    }

    /// <summary>
    /// 二分查找法。
    /// </summary>
    /// <param name="data"></param>
    /// <param name="low"></param>
    /// <param name="high"></param>
    /// <param name="target"></param>
    /// <param name="act"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static int BinarySearch<T>(this List<T> data, int low, int high, T target, Comparison<T> act)
    {
        int middle = -1;
        while (low <= high)
        {
            middle = (low + high) / 2;
            if (act(target, data[middle]) == 0)
            {
                return middle;
            }
            else if (act(target, data[middle]) > 0)
            {
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        if (low > middle)
            return middle + 1;
        return middle;
    }
}