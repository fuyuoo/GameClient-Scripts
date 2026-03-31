// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    DefaultEncryptor.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: DefaultEncryptor
// ========================================================================

using System;
using System.Text;
using System.Security.Cryptography;

namespace GameFramework.Core
{
    public class DefaultEncryptor : IEncryptor
    {
        private const int IV_SIZE = 16;
        private static readonly byte[] DEFAULT_IV = Encoding.ASCII.GetBytes("5CyM5tcL3yDFiWlN");
        private static readonly byte[] DEFAULT_KEY = Encoding.ASCII.GetBytes("W8fnmqMynlTJXPM1");
        private readonly RijndaelManaged m_Cipher;
        private readonly byte[] m_Iv = null;
        private readonly byte[] m_Key = null;

        static DefaultEncryptor()
        {
            
        }

        /// <summary>
        /// 加密器构造函数。
        /// </summary>
        public DefaultEncryptor() : this(null, null)
        {
        }

        /// <summary>
        /// 加密器构造函数。
        /// </summary>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        public DefaultEncryptor(byte[] key, byte[] iv)
        {
            this.m_Iv = iv != null ? iv : DEFAULT_IV;
            this.m_Key = key != null ? key : DEFAULT_KEY;

            CheckIV(this.m_Iv);
            CheckKey(this.m_Key);

            m_Cipher = new RijndaelManaged()
            {
                Mode = CipherMode.CBC,//use CBC
                Padding = PaddingMode.PKCS7,//default PKCS7
                KeySize = 128,//default 256
                BlockSize = 128,//default 128
                FeedbackSize = 128      //default 128
            };
        }

        /// <summary>
        /// 检查key。
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected bool CheckKey(byte[] bytes)
        {
            if (bytes == null || (bytes.Length != 16 && bytes.Length != 24 && bytes.Length != 32))
            {
                throw new ArgumentException("The 'Key' must be 16byte 24byte or 32byte!");
            }
            return true;
        }

        protected bool CheckIV(byte[] bytes)
        {
            if (bytes == null || bytes.Length != IV_SIZE)
            {
                throw new ArgumentException("The 'IV' must be 16byte!");
            }
            return true;
        }

        /// <summary>
        /// 编码。
        /// </summary>
        /// <param name="plainData"></param>
        /// <returns></returns>
        public byte[] Encode(byte[] plainData)
        {
            ICryptoTransform encryptor = m_Cipher.CreateEncryptor(m_Key, m_Iv);
            return encryptor.TransformFinalBlock(plainData, 0, plainData.Length);
        }

        /// <summary>
        /// 解码。
        /// </summary>
        /// <param name="cipherData"></param>
        /// <returns></returns>
        public byte[] Decode(byte[] cipherData)
        {
            ICryptoTransform decryptor = m_Cipher.CreateDecryptor(m_Key, m_Iv);
            return decryptor.TransformFinalBlock(cipherData, 0, cipherData.Length);
        }
    }
}