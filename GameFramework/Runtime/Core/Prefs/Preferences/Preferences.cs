// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Preferences.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: Preferences
// ========================================================================

using System;

namespace GameFramework.Core
{
    public abstract class Preferences
    {
        private string m_Name;

        public Preferences(string name)
        {
            this.m_Name = name;
        }

        public string Name
        {
            get { return this.m_Name; }
            protected set { this.m_Name = value; }
        }

        protected abstract void Load();

        public string GetString(string key)
        {
            return this.GetObject<string>(key, null);
        }

        public string GetString(string key, string defaultValue)
        {
            return this.GetObject<string>(key, defaultValue);
        }

        public void SetString(string key, string value)
        {
            this.SetObject<string>(key, value);
        }

        public float GetFloat(string key)
        {
            return this.GetObject<float>(key, 0f);
        }

        public float GetFloat(string key, float defaultValue)
        {
            return this.GetObject<float>(key, defaultValue);
        }

        public void SetFloat(string key, float value)
        {
            this.SetObject<float>(key, value);
        }

        public double GetDouble(string key)
        {
            return this.GetObject<double>(key, 0d);
        }

        public double GetDouble(string key, double defaultValue)
        {
            return this.GetObject<double>(key, defaultValue);
        }

        public void SetDouble(string key, double value)
        {
            this.SetObject<double>(key, value);
        }

        public bool GetBool(string key)
        {
            return this.GetObject<bool>(key, false);
        }

        public bool GetBool(string key, bool defaultValue)
        {
            return this.GetObject<bool>(key, defaultValue);
        }

        public void SetBool(string key, bool value)
        {
            this.SetObject<bool>(key, value);
        }

        public int GetInt(string key)
        {
            return this.GetObject<int>(key, 0);
        }

        public int GetInt(string key, int defaultValue)
        {
            return this.GetObject<int>(key, defaultValue);
        }

        public void SetInt(string key, int value)
        {
            this.SetObject<int>(key, value);
        }

        public long GetLong(string key)
        {
            return this.GetObject<long>(key, 0L);
        }

        public long GetLong(string key, long defaultValue)
        {
            return this.GetObject<long>(key, defaultValue);
        }

        public void SetLong(string key, long value)
        {
            this.SetObject<long>(key, value);
        }

        public object GetObject(string key, Type type)
        {
            return this.GetObject(key, type, null);
        }

        public abstract object GetObject(string key, Type type, object defaultValue);

        public abstract void SetObject(string key, object value);

        public T GetObject<T>(string key)
        {
            return this.GetObject<T>(key, default(T));
        }

        public abstract T GetObject<T>(string key, T defaultValue);

        public abstract void SetObject<T>(string key, T value);

        public object[] GetArray(string key, Type type)
        {
            return GetArray(key, type, null);
        }

        public abstract object[] GetArray(string key, Type type, object[] defaultValue);

        public abstract void SetArray(string key, object[] values);

        public T[] GetArray<T>(string key)
        {
            return GetArray<T>(key, null);
        }

        public abstract T[] GetArray<T>(string key, T[] defaultValue);

        public abstract void SetArray<T>(string key, T[] values);

        public abstract bool ContainsKey(string key);

        public abstract void Remove(string key);

        public abstract void RemoveAll();

        public abstract void Save();

        public abstract void Delete();
    }
}
