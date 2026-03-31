// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DefaultSerializer.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DefaultSerializer
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Core
{
    public class DefaultSerializer : ISerializer
    {
        private readonly object m_Lock = new object();
        private static readonly ComparerImpl<ITypeEncoder> s_Comparer = new ComparerImpl<ITypeEncoder>();
        private readonly List<ITypeEncoder> m_Encoders = new List<ITypeEncoder>();

        /// <summary>
        /// 构造函数
        /// </summary>
        public DefaultSerializer()
        {
            AddTypeEncoder(new PrimitiveTypeEncoder());
            AddTypeEncoder(new EnumTypeEncoder());
            AddTypeEncoder(new JsonTypeEncoder());
            AddTypeEncoder(new RectTypeEncoder());
            AddTypeEncoder(new VectorTypeEncoder());
            AddTypeEncoder(new ColorTypeEncoder());
        }

        /// <summary>
        /// 添加类型编码器
        /// </summary>
        /// <param name="encoder"></param>
        public void AddTypeEncoder(ITypeEncoder encoder)
        {
            lock (m_Lock)
            {
                if (m_Encoders.Contains(encoder))
                {
                    return;
                }
                m_Encoders.Add(encoder);
                m_Encoders.Sort(s_Comparer);
            }
        }

        /// <summary>
        /// 移除类型编码器
        /// </summary>
        /// <param name="encoder"></param>
        public virtual void RemoveTypeEncoder(ITypeEncoder encoder)
        {
            lock (m_Lock)
            {
                if (!m_Encoders.Contains(encoder))
                {
                    return;
                }
                m_Encoders.Remove(encoder);
            }
        }

        /// <summary>
        /// 反序列换对象
        /// </summary>
        /// <param name="input"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public virtual object Deserialize(string input, Type type)
        {
            lock (m_Lock)
            {
                for (int i = 0; i < m_Encoders.Count; i++)
                {
                    try
                    {
                        ITypeEncoder encoder = m_Encoders[i];
                        if (!encoder.IsSupport(type))
                        {
                            continue;
                        }
                        return encoder.Decode(type, input);
                    }
                    catch (Exception) { }
                }
            }
            throw new NotSupportedException(string.Format("This value \"{0}\" cannot be converted to the type \"{1}\"", input, type.Name));
        }

        /// <summary>
        /// 序列化对象
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public virtual string Serialize(object value)
        {
            lock (m_Lock)
            {
                for (int i = 0; i < m_Encoders.Count; i++)
                {
                    try
                    {
                        ITypeEncoder encoder = m_Encoders[i];
                        if (!encoder.IsSupport(value.GetType()))
                        {
                            continue;
                        }
                        return encoder.Encode(value);
                    }
                    catch (Exception) { }
                }
            }
            throw new NotSupportedException(string.Format("Unsupported type, this value \"{0}\" cannot be serialized", value));
        }

        /// <summary>
        /// 解码器优先级对比
        /// </summary>
        /// <typeparam name="T"></typeparam>
        class ComparerImpl<T> : IComparer<T> where T : ITypeEncoder
        {
            public int Compare(T x, T y)
            {
                return y.Priority.CompareTo(x.Priority);
            }
        }
    }
}
