// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlayerPrefsPreferences.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlayerPrefsPreferences
// ========================================================================

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace GameFramework.Core
{
    public class PlayerPrefsPreferences : Preferences
    {
        /// <summary>
        /// 默认Keys。
        /// </summary>
        protected static readonly string KEYS = "_KEYS_";

        /// <summary>
        /// 序列换器。
        /// </summary>
        protected readonly ISerializer Serializer;
        /// <summary>
        /// 加密器。
        /// </summary>
        protected readonly IEncryptor Encryptor;

        /// <summary>
        /// Keys列表。
        /// </summary>
        protected readonly List<string> keys = new List<string>();

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="serializer"></param>
        /// <param name="encryptor"></param>
        public PlayerPrefsPreferences(string name, ISerializer serializer, IEncryptor encryptor) : base(name)
        {
            this.Serializer = serializer;
            this.Encryptor = encryptor;
            this.Load();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Load()
        {
            LoadKeys();
        }

        /// <summary>
        /// 默认Key构造器。
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected string Key(string key)
        {
            StringBuilder buf = new StringBuilder(this.Name);
            buf.Append(".").Append(key);
            return buf.ToString();
        }

        /// <summary>
        /// 加载所有Keys。
        /// </summary>
        protected virtual void LoadKeys()
        {
            if (!PlayerPrefs.HasKey(Key(KEYS)))
            {
                return;
            }
            string value = PlayerPrefs.GetString(Key(KEYS));
            if (string.IsNullOrEmpty(value))
            {
                return;
            }
            string[] keyValues = value.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string key in keyValues)
            {
                if (string.IsNullOrEmpty(key))
                {
                    continue;
                }
                this.keys.Add(key);
            }
        }

        /// <summary>
        /// 保存所有Keys。
        /// </summary>
        protected virtual void SaveKeys()
        {
            if (this.keys == null || this.keys.Count <= 0)
            {
                PlayerPrefs.DeleteKey(Key(KEYS));
                return;
            }

            string[] values = keys.ToArray();

            StringBuilder buf = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                if (string.IsNullOrEmpty(values[i]))
                {
                    continue;
                }
                buf.Append(values[i]);
                if (i < values.Length - 1)
                {
                    buf.Append(",");
                }
            }
            PlayerPrefs.SetString(Key(KEYS), buf.ToString());
        }

        /// <summary>
        /// 获取指定key的对象。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override object GetObject(string key, Type type, object defaultValue)
        {
            if (!PlayerPrefs.HasKey(Key(key)))
            {
                return defaultValue;
            }
            string str = PlayerPrefs.GetString(Key(key));
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            if (this.Encryptor != null)
            {
                byte[] data = Convert.FromBase64String(str);
                data = this.Encryptor.Decode(data);
                str = Encoding.UTF8.GetString(data);
            }
            return Serializer.Deserialize(str, type);
        }

        /// <summary>
        /// 设置对象到缓存中。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public override void SetObject(string key, object value)
        {
            string str = value == null ? "" : Serializer.Serialize(value);
            if (this.Encryptor != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(str);
                data = this.Encryptor.Encode(data);
                str = Convert.ToBase64String(data);
            }

            PlayerPrefs.SetString(Key(key), str);

            if (!this.keys.Contains(key))
            {
                this.keys.Add(key);
                this.SaveKeys();
            }
        }

        /// <summary>
        /// 从缓存中获取指定类型对象。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override T GetObject<T>(string key, T defaultValue)
        {
            if (!PlayerPrefs.HasKey(Key(key)))
            {
                return defaultValue;
            }
            string str = PlayerPrefs.GetString(Key(key));
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            if (this.Encryptor != null)
            {
                byte[] data = Convert.FromBase64String(str);
                data = this.Encryptor.Decode(data);
                str = Encoding.UTF8.GetString(data);
            }

            return (T)Serializer.Deserialize(str, typeof(T));
        }

        /// <summary>
        /// 设置指定类型的对象到缓存中。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public override void SetObject<T>(string key, T value)
        {
            string str = value == null ? "" : Serializer.Serialize(value);
            if (this.Encryptor != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(str);
                data = this.Encryptor.Encode(data);
                str = Convert.ToBase64String(data);
            }

            PlayerPrefs.SetString(Key(key), str);

            if (!this.keys.Contains(key))
            {
                this.keys.Add(key);
                this.SaveKeys();
            }
        }

        /// <summary>
        /// 从缓存获取数组格式的数据。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override object[] GetArray(string key, Type type, object[] defaultValue)
        {
            if (!PlayerPrefs.HasKey(Key(key)))
            {
                return defaultValue;
            }
            string str = PlayerPrefs.GetString(Key(key));
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            if (this.Encryptor != null)
            {
                byte[] data = Convert.FromBase64String(str);
                data = this.Encryptor.Decode(data);
                str = Encoding.UTF8.GetString(data);
            }

            string[] items = str.Split(PrefsConst.ARRAY_SEPARATOR_CHAR);
            List<object> list = new List<object>();
            for (int i = 0; i < items.Length; i++)
            {
                string item = items[i];
                if (string.IsNullOrEmpty(item))
                {
                    list.Add(null);
                }
                else
                {
                    list.Add(Serializer.Deserialize(items[i], type));
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 设置数组格式的缓存对象。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        public override void SetArray(string key, object[] values)
        {
            StringBuilder buf = new StringBuilder();
            if (values != null && values.Length > 0)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    object value = values[i];
                    buf.Append(Serializer.Serialize(value));
                    if (i < values.Length - 1)
                    {
                        buf.Append(PrefsConst.ARRAY_SEPARATOR_CHAR);
                    }
                }
            }
            string str = buf.ToString();
            if (this.Encryptor != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(str);
                data = this.Encryptor.Encode(data);
                str = Convert.ToBase64String(data);
            }

            PlayerPrefs.SetString(Key(key), str);

            if (!this.keys.Contains(key))
            {
                this.keys.Add(key);
                this.SaveKeys();
            }
        }

        /// <summary>
        /// 从缓存获取指定类型数组。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public override T[] GetArray<T>(string key, T[] defaultValue)
        {
            if (!PlayerPrefs.HasKey(Key(key)))
            {
                return defaultValue;
            }
            string str = PlayerPrefs.GetString(Key(key));
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            if (this.Encryptor != null)
            {
                byte[] data = Convert.FromBase64String(str);
                data = this.Encryptor.Decode(data);
                str = Encoding.UTF8.GetString(data);
            }

            string[] items = str.Split(PrefsConst.ARRAY_SEPARATOR_CHAR);
            List<T> list = new List<T>();
            for (int i = 0; i < items.Length; i++)
            {
                string item = items[i];
                if (string.IsNullOrEmpty(item))
                {
                    list.Add(default(T));
                }
                else
                {
                    list.Add((T)Serializer.Deserialize(items[i], typeof(T)));
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 设置指定类型数组索引。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        /// <typeparam name="T"></typeparam>
        public override void SetArray<T>(string key, T[] values)
        {
            StringBuilder buf = new StringBuilder();
            if (values != null && values.Length > 0)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    var value = values[i];
                    buf.Append(Serializer.Serialize(value));
                    if (i < values.Length - 1)
                    {
                        buf.Append(PrefsConst.ARRAY_SEPARATOR_CHAR);
                    }
                }
            }
            string str = buf.ToString();
            if (this.Encryptor != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(str);
                data = this.Encryptor.Encode(data);
                str = Convert.ToBase64String(data);
            }

            PlayerPrefs.SetString(Key(key), str);

            if (!this.keys.Contains(key))
            {
                this.keys.Add(key);
                this.SaveKeys();
            }
        }

        /// <summary>
        /// 是否包含指定key。
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public override bool ContainsKey(string key)
        {
            return PlayerPrefs.HasKey(Key(key));
        }

        /// <summary>
        /// 移除指定格式key。
        /// </summary>
        /// <param name="key"></param>
        public override void Remove(string key)
        {
            PlayerPrefs.DeleteKey(Key(key));
            if (this.keys.Contains(key))
            {
                this.keys.Remove(key);
                this.SaveKeys();
            }
        }

        /// <summary>
        /// 移除所有数据。
        /// </summary>
        public override void RemoveAll()
        {
            foreach (string key in keys)
            {
                PlayerPrefs.DeleteKey(Key(key));
            }
            PlayerPrefs.DeleteKey(Key(KEYS));
            this.keys.Clear();
        }

        /// <summary>
        /// 保存数据。
        /// </summary>
        public override void Save()
        {
            PlayerPrefs.Save();
        }

        /// <summary>
        /// 删除缓存。
        /// </summary>
        public override void Delete()
        {
            RemoveAll();
            PlayerPrefs.Save();
        }
    }
}
