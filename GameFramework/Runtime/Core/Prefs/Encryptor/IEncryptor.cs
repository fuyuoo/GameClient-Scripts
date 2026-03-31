// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IEncryptor.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IEncryptor
// ========================================================================

namespace GameFramework.Core
{
    public interface IEncryptor
    {
        /// <summary>
        /// 编码。
        /// </summary>
        /// <param name="plainData"></param>
        /// <returns></returns>
        byte[] Encode(byte[] plainData);

        /// <summary>
        /// 解码。
        /// </summary>
        /// <param name="cipherData"></param>
        /// <returns></returns>
        byte[] Decode(byte[] cipherData);
    }
}
