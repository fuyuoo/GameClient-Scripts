// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    Utitity.Random.cs
// Time:        2021-06-23 04:47:23
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: 辅助随机数工具类。
// ========================================================================

namespace GameFramework.Base
{
    public static partial class Utility
    {
        public static class Random
        {
            private static readonly System.Random RandomInst = new System.Random();

            /// <summary>
            /// 返回非负随机数
            /// </summary>
            /// <returns>大于等于零且小于 System.Int32.MaxValue 的 32 位带符号整数</returns>
            public static int GetRandom()
            {
                return RandomInst.Next();
            }

            /// <summary>
            /// 返回一个小于所指定最大值的非负随机数
            /// </summary>
            /// <param name="maxValue">要生成的随机数的上界（随机数不能取该上界值）maxValue 必须大于等于零</param>
            /// <returns>大于等于零且小于 maxValue 的 32 位带符号整数，即：返回值的范围通常包括零但不包括 maxValue不过，如果 maxValue 等于零，则返回 maxValue</returns>
            public static int GetRandom(int maxValue)
            {
                return RandomInst.Next(maxValue);
            }

            /// <summary>
            /// 返回一个指定范围内的随机数
            /// </summary>
            /// <param name="minValue">返回的随机数的下界（随机数可取该下界值）</param>
            /// <param name="maxValue">返回的随机数的上界（随机数不能取该上界值）maxValue 必须大于等于 minValue</param>
            /// <returns>一个大于等于 minValue 且小于 maxValue 的 32 位带符号整数，即：返回的值范围包括 minValue 但不包括 maxValue如果 minValue 等于 maxValue，则返回 minValue</returns>
            public static int GetRandom(int minValue, int maxValue)
            {
                return RandomInst.Next(minValue, maxValue);
            }

            /// <summary>
            /// 返回一个介于 0.0 和 1.0 之间的随机数
            /// </summary>
            /// <returns>大于等于 0.0 并且小于 1.0 的双精度浮点数</returns>
            public static double GetRandomDouble()
            {
                return RandomInst.NextDouble();
            }

            /// <summary>
            /// 返回一个bool随机值
            /// </summary>
            /// <returns></returns>
            public static bool GetRandomBool()
            {
                return System.Convert.ToBoolean(RandomInst.Next(2));
            }

            /// <summary>
            /// 用随机数填充指定字节数组的元素
            /// </summary>
            /// <param name="buffer">包含随机数的字节数组</param>
            public static void GetRandomBytes(byte[] buffer)
            {
                RandomInst.NextBytes(buffer);
            }
        }
    }
}