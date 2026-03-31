// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Assembly.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助程序集工具类。
// ========================================================================

using System;
using System.Collections.Generic;

namespace GameFramework.Base
{
    public static partial class Utility
    {
        public static class Assembly
        {
            private static readonly System.Reflection.Assembly[] Assemblies;
            private static readonly Dictionary<string, Type> CachedTypes;

            static Assembly()
            {
                Assemblies = AppDomain.CurrentDomain.GetAssemblies();
                CachedTypes = new Dictionary<string, Type>();
            }

            /// <summary>
            /// 获取已加载的程序集。
            /// </summary>
            /// <returns></returns>
            public static System.Reflection.Assembly[] GetAssemblies()
            {
                return Assemblies;
            }

            /// <summary>
            /// 获取已加载程序集所有程序。
            /// </summary>
            /// <returns></returns>
            public static Type[] GetTypes()
            {
                List<Type> results = new List<Type>();
                foreach (System.Reflection.Assembly assembly in Assemblies)
                {
                    results.AddRange(assembly.GetTypes());
                }

                return results.ToArray();
            }

            /// <summary>
            /// 从已加载的程序集中获取类型。
            /// </summary>
            /// <param name="typeName">要获取的类型名</param>
            /// <returns>获取的类型</returns>
            public static Type GetType(string typeName)
            {
                if (string.IsNullOrEmpty(typeName))
                {
                    throw new FrameworkException("Type name is invalid.");
                }

                Type type = null;
                if (CachedTypes.TryGetValue(typeName, out type))
                {
                    return type;
                }

                type = Type.GetType(typeName);
                if (type != null)
                {
                    CachedTypes.Add(typeName, type);

                    return type;
                }

                foreach (System.Reflection.Assembly assembly in Assemblies)
                {
                    type = Type.GetType(string.Format("{0}, {1}", typeName, assembly.FullName));
                    if (type != null)
                    {
                        CachedTypes.Add(typeName, type);

                        return type;
                    }
                }

                return null;
            }
            
            /// <summary>
            /// 获取当前程序集制定类型的子类型
            /// </summary>
            /// <param name="baseType"></param>
            /// <returns></returns>
            public static Type[] GetSubTypes(Type baseType)
            {
                List<Type> subTypes = new List<Type>();
                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(Assembly));
                Type[] types = assembly.GetTypes();
                for (int i = 0; i < types.Length; i++)
                {
                    Type type = types[i];
                    if (type.IsSubclassOf(baseType))
                    {
                        subTypes.Add(type);
                    }
                }
                return subTypes.ToArray();
            }
        }
    }
}