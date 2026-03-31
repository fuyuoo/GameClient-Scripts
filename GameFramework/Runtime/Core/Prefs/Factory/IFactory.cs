// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    IFactory.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: IFactory
// ========================================================================

namespace GameFramework.Core
{
    public interface IFactory
    {
        /// <summary>
        /// 创建一个缓存存储对象。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        Preferences Create(string name);
    }
}
