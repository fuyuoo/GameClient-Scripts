// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utility.Json.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助文本操作辅助类。
// ========================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.Base
{
    public static partial class Utility
    {
        public static class Json
        {
            public static T[] ToObjectArray<T>(string json)
            {
                Wrapper<T> wrapper = LitJson.JsonMapper.ToObject<Wrapper<T>>(json);
                return wrapper.Items;
            }

            public static T ToObject<T>(string json)
            {
                return LitJson.JsonMapper.ToObject<T>(json);
            }

            public static string ToJson<T>(T[] array)
            {
                Wrapper<T> wrapper = new Wrapper<T>
                {
                    Items = array
                };
                return LitJson.JsonMapper.ToJson(wrapper);
            }

            public static string ToJson<T>(List<T> list)
            {
                Wrapper<T> wrapper = new Wrapper<T>
                {
                    Items = list.ToArray()
                };
                return LitJson.JsonMapper.ToJson(wrapper);
            }

            public static string ToJson<T>(T obj)
            {
                return LitJson.JsonMapper.ToJson(obj);
            }

            [Serializable]
            private class Wrapper<T>
            {
                public T[] Items;
            }
        }
    }
}