using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GameFramework.Base
{
    public class StringBuilderEx
    {

        #region ================ 单例 ===================
        // 单例
        private static StringBuilderEx m_Inst;
        // private 构造函数, 禁止外部new操作，如果使用单例工厂需要暴露public构造函数，所以不使用单例工厂
        //private StringBuilderEx() { }
        /// <summary>
        /// 单例, 注意，每次调用 Inst 的时候 都回去调用Clear()操作，所以如果要多次使用同一个Builder，请使用局部变量对Inst进行赋值引用，
        /// <para>例如：StringBuilderEx temp = StringBuilderEx.Inst;</para>
        /// </summary>
        public static StringBuilderEx Inst
        {
            get
            {
                if (m_Inst == null)
                {
                    m_Inst = new StringBuilderEx();
                }
                else
                {
                    m_Inst.Clear();
                }
                return m_Inst;
            }
        }
        #endregion

        private int m_length;
        private int m_MaxBufferSize;
        public char[] charArray;
        // 这里申请20位空间。 UInt64 MaxValue = 18446744073709551615; 和 Int64 MinValue = -9223372036854775808; 都是20位，
        private byte[] longValueArray = new byte[20]; 
        // 之前默认是32，还是太小了会触发增量，索性这里改成初始大小；
        public const  int defaultSize = 128;
        
        public int Length { get { return m_length; } }

        private StringBuilderEx(int bufferSize = defaultSize)
        {
            m_MaxBufferSize = bufferSize;
            m_length = 0;
            charArray = new char[bufferSize];
        }

        /// <summary>
        ///  除了特殊情况下需要new一个StringBuilderEx之外，其他地方都请使用 StringBuilderEx.inst 进行操作
        /// </summary>
        /// <returns></returns>
        public static StringBuilderEx GetNewBuilder()
        {
            return new StringBuilderEx();
        }

        public int MaxSize { get { return m_MaxBufferSize; } }

        //public StringBuilderEx(string str, int bufferSize = defaultSize)
        //{
        //    m_MaxBufferSize = bufferSize;
        //    m_length = 0;
        //    charArray = new char[bufferSize];
        //    Append(str);
        //}

        unsafe public StringBuilderEx ClearAndAppend(string str)
        {
            this.Clear();
            this.Append(str);
            return this;
        }

        unsafe public StringBuilderEx Append(bool value)
        {
            if(value)
                Append("True");
            else
                Append("False");
            return this;
        }

        unsafe public StringBuilderEx Append(GameObject go)
        {
            Append(go.name);
            return this;
        }

        unsafe public StringBuilderEx Append(string str)
        {
            if (string.IsNullOrEmpty(str))
                return this;
            CheckAndResetBufferSize(str.Length);
            fixed (char* pStr1 = charArray)
            {
                char* p1 = pStr1 + m_length;
                fixed (char* pStr2 = str)
                {
                    char* p2 = pStr2;
                    int len = str.Length;
                    for (int i = 0; i < len; i++)
                    {
                        *p1 = *p2;
                        p1++;
                        p2++;
                        m_length++;
                    }
                }
            }
            return this;
        }
        

        unsafe public StringBuilderEx Append(object value)
        {
            this.Append(value.ToString());
            return this;
        }

        unsafe public StringBuilderEx Append(float value)
        {
            this.Append(value.ToString());
            return this;
        }


        unsafe public StringBuilderEx Append(char value)
        {
            CheckAndResetBufferSize(1);
            fixed(char* pstr = charArray)
            {
                char* p = pstr + m_length;
                *p = value;
                m_length++;
            }
            return this;
        }

        unsafe public StringBuilderEx Append(sbyte value)
        {
            Append(unchecked((long)value));
            return this;
        }
        
        unsafe public StringBuilderEx Append(byte value)
        {
            Append(unchecked((long)value));
            return this;
        }
        
        unsafe public StringBuilderEx Append(UInt16 value)
        {
            Append(unchecked((long)value));
            return this;
        }

        unsafe public StringBuilderEx Append(Int16 value)
        {
            Append(unchecked((long)value));
            return this;
        }

        unsafe public StringBuilderEx Append(UInt32 value)
        {
            Append(unchecked((long)value));
            return this;
        }

        unsafe public StringBuilderEx Append(Int32 value)
        {
            Append(unchecked((long)value));
            return this;
        }
        
        unsafe public StringBuilderEx Append(Int64 value)
        {
           // longValueArray.ClearAll();
            int count = longValueArray.Length;
            for (int i = 0; i < count; ++i)
            {
                longValueArray[i] = 0;
            }
            int headPos = 0;
            int pos = 10;
            bool isMinus = false; // 是否是负数
            if (value < 0)
            {
                isMinus = true;
                // 避免负数转正数越界问题
                if (value == long.MinValue)
                {
                    value = long.MaxValue;
                }
                else
                {
                    value *= -1;
                }
            }
            while (value >= pos)
            {
                byte p = unchecked((byte)(value % pos));
                value /= 10;
                longValueArray[headPos] = p;
                headPos++;
            }
            if (value < pos)
            {
                longValueArray[headPos] = unchecked((byte)value);
                headPos++;
            }

            CheckAndResetBufferSize(headPos);
            fixed(char* pStr = charArray)
            {
                char* p1 = null;
                if(isMinus)
                    p1 = pStr + m_length + headPos; // 负数要多一个符号位 - 
                else
                    p1 = pStr + m_length + headPos - 1;
                for (int i = 0; i < headPos; i++)
                {
                    switch (longValueArray[i])
                    {
                        case 0: *p1 = '0'; break;
                        case 1: *p1 = '1'; break;
                        case 2: *p1 = '2'; break;
                        case 3: *p1 = '3'; break;
                        case 4: *p1 = '4'; break;
                        case 5: *p1 = '5'; break;
                        case 6: *p1 = '6'; break;
                        case 7: *p1 = '7'; break;
                        case 8: *p1 = '8'; break;
                        case 9: *p1 = '9'; break;
                        default:
                            Debug.LogError("不支持的整形值格式！");
                            break;
                    }
                    p1--;
                    m_length++;
                }
                if(isMinus)
                {
                    *p1 = '-';
                    m_length++;
                }
            }
            return this;
        }

        unsafe public StringBuilderEx Append(StringBuilderEx builder)
        {
            CheckAndResetBufferSize(builder.Length);
            fixed (char* pStr1 = charArray)
            {
                char* p1 = pStr1 + m_length;
                fixed(char* pStr2 = builder.charArray)
                {
                    char* p2 = pStr2;
                    int len = builder.Length;
                    for (int i = 0; i < len; i++)
                    {
                        *p1 = *p2;
                        p1++;
                        p2++;
                        m_length++;
                    }
                }
            }
            return this;
        }
        
        unsafe public void Clear()
        {
            fixed (char* pStr1 = charArray)
            {
                char* p = pStr1;
                for (int i = 0; i < m_length; i++)
                {
                    *p = '\0';
                    p++;
                }
                m_length = 0;
            }
        }

        unsafe public string Build()
        {
            string result = "";
            fixed(char* pstr = charArray)
            {
                result =  new string(pstr);
            }
            Clear();
            return result;
        }

        public override string ToString()
        {
            return Build();
        }


        unsafe private void CheckAndResetBufferSize(int targetSize)
        {
            int needSize = m_length + targetSize;
            if (needSize >= m_MaxBufferSize)
            {
                int newsize = m_MaxBufferSize * 2;
                while(newsize< needSize)
                {
                    newsize *= 2;
                }
                Debug.Log("newsize = " + newsize);
                m_MaxBufferSize = newsize;
                char[] tempArray = new char[newsize];
                fixed(char* pStr1 = tempArray)
                {
                    char* p1 = pStr1;
                    fixed(char* pStr2 = charArray)
                    {
                        char* p2 = pStr2;
                        for (int i = 0; i < m_length; i++)
                        {
                            *p1 = *p2;
                            p1++;
                            p2++;
                        }
                    }
                }
                charArray = tempArray;
            }
        }

    }
}
