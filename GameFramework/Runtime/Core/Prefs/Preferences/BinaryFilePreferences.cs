// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BinaryFilePreferences.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BinaryFilePreferences
// ========================================================================

using System;
using System.IO;
using System.Text;
using UnityEngine;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public class BinaryFilePreferences : Preferences
    {
        private readonly string m_Root;
        
        /// <summary>
        /// 缓存字典。
        /// </summary>
        protected readonly Dictionary<string, string> Dict = new Dictionary<string, string>();
        /// <summary>
        /// 序列化器。
        /// </summary>
        protected readonly ISerializer Serializer;
        /// <summary>
        /// 加密器。
        /// </summary>
        protected readonly IEncryptor Encryptor;

        /// <summary>
        /// 二进制存储引用。
        /// </summary>
        /// <param name="name"></param>
        /// <param name="serializer"></param>
        /// <param name="encryptor"></param>
        public BinaryFilePreferences(string name, ISerializer serializer, IEncryptor encryptor) : base(name)
        {
            this.m_Root = Application.persistentDataPath;
            this.Serializer = serializer;
            this.Encryptor = encryptor;
            
            this.Load();
        }

        /// <summary>
        /// 获取根目录。
        /// </summary>
        /// <returns></returns>
        public virtual StringBuilder GetDirectory()
        {
            StringBuilder buf = new StringBuilder(this.m_Root);
            buf.Append("/").Append(this.Name).Append("/");
            return buf;
        }

        /// <summary>
        /// 获取文件名称。
        /// </summary>
        /// <returns></returns>
        public virtual StringBuilder GetFullFileName()
        {
            return this.GetDirectory().Append("prefs.dat");
        }

        /// <summary>
        /// 加载缓存文件到缓存中。
        /// </summary>
        protected override void Load()
        {
            try
            {
                string filename = this.GetFullFileName().ToString();
                if (!File.Exists(filename))
                {
                    return;
                }
                byte[] data = File.ReadAllBytes(filename);
                if (data.Length <= 0)
                {
                    return;
                }
                if (this.Encryptor != null)
                {
                    data = Encryptor.Decode(data);
                }

                this.Dict.Clear();
                using (MemoryStream stream = new MemoryStream(data))
                {
                    using (BinaryReader reader = new BinaryReader(stream))
                    {
                        int count = reader.ReadInt32();
                        for (int i = 0; i < count; i++)
                        {
                            string key = reader.ReadString();
                            string value = reader.ReadString();
                            this.Dict.Add(key, value);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                GameLog.LogWarning(string.Format("Load failed,{0}", e));
            }
        }

        /// <summary>
        /// 从缓存对象中获取一个对象。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override object GetObject(string key, Type type, object defaultValue)
        {
            if (!this.Dict.ContainsKey(key))
            {
                return defaultValue;
            }
            string str = this.Dict[key];
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            return Serializer.Deserialize(str, type);
        }

        /// <summary>
        /// 设置一个对象到缓存中。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public override void SetObject(string key, object value)
        {
            if (value == null)
            {
                this.Dict.Remove(key);
                return;
            }
            this.Dict[key] = Serializer.Serialize(value);
        }

        /// <summary>
        /// 从缓存对象中获取数组格式数据。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override T GetObject<T>(string key, T defaultValue)
        {
            if (!this.Dict.ContainsKey(key))
            {
                return defaultValue;
            }
            string str = this.Dict[key];
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
            }
            return (T)Serializer.Deserialize(str, typeof(T));
        }

        /// <summary>
        /// 设置数据对象。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public override void SetObject<T>(string key, T value)
        {
            if (value == null)
            {
                this.Dict.Remove(key);
                return;
            }
            this.Dict[key] = Serializer.Serialize(value);
        }

        /// <summary>
        /// 获取数组缓存数据。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override object[] GetArray(string key, Type type, object[] defaultValue)
        {
            if (!this.Dict.ContainsKey(key))
            {
                return defaultValue;
            }
            string str = this.Dict[key];
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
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
        /// 设置数组格式缓存。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        public override void SetArray(string key, object[] values)
        {
            if (values == null || values.Length == 0)
            {
                this.Dict.Remove(key);
                return;
            }

            StringBuilder buf = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                var value = values[i];
                buf.Append(Serializer.Serialize(value));
                if (i < values.Length - 1)
                {
                    buf.Append(PrefsConst.ARRAY_SEPARATOR_CHAR);
                }
            }
            this.Dict[key] = buf.ToString();
        }

        /// <summary>
        /// 获取数组格式缓存。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public override T[] GetArray<T>(string key, T[] defaultValue)
        {
            if (!this.Dict.ContainsKey(key))
            {
                return defaultValue;
            }

            string str = this.Dict[key];
            if (string.IsNullOrEmpty(str))
            {
                return defaultValue;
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
        /// 设置数组格式缓存。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="values"></param>
        /// <typeparam name="T"></typeparam>
        public override void SetArray<T>(string key, T[] values)
        {
            if (values == null || values.Length == 0)
            {
                this.Dict.Remove(key);
                return;
            }

            StringBuilder buf = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                var value = values[i];
                buf.Append(Serializer.Serialize(value));
                if (i < values.Length - 1)
                {
                    buf.Append(PrefsConst.ARRAY_SEPARATOR_CHAR);
                }
            }
            this.Dict[key] = buf.ToString();
        }

        /// <summary>
        /// 是否存在指定Key数据
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public override bool ContainsKey(string key)
        {
            return this.Dict.ContainsKey(key);
        }

        /// <summary>
        /// 移除指定key数据。
        /// </summary>
        /// <param name="key"></param>
        public override void Remove(string key)
        {
            if (this.Dict.ContainsKey(key))
            {
                this.Dict.Remove(key);
            }
        }

        /// <summary>
        /// 移除所有数据。
        /// </summary>
        public override void RemoveAll()
        {
            this.Dict.Clear();
        }

        /// <summary>
        /// 保存所有数据。
        /// </summary>
        public override void Save()
        {
            if (this.Dict.Count <= 0)
            {
                this.Delete();
                return;
            }

            Directory.CreateDirectory(this.GetDirectory().ToString());
            using (MemoryStream stream = new MemoryStream())
            {
                using (BinaryWriter writer = new BinaryWriter(stream))
                {
                    writer.Write(this.Dict.Count);
                    foreach (KeyValuePair<string, string> kv in this.Dict)
                    {
                        writer.Write(kv.Key);
                        writer.Write(kv.Value);
                    }
                    writer.Flush();
                }
                byte[] data = stream.ToArray();
                if (this.Encryptor != null)
                {
                    data = Encryptor.Encode(data);
                }
                string filename = this.GetFullFileName().ToString();
                File.WriteAllBytes(filename, data);
            }
        }

        /// <summary>
        /// 删除缓存文件。
        /// </summary>
        public override void Delete()
        {
            this.Dict.Clear();
            string filename = this.GetFullFileName().ToString();
            if (File.Exists(filename))
            {
                File.Delete(filename);
            }
        }
    }
}
