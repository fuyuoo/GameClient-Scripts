// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AccountType.cs
// Time:        2022-03-23 11:36:00
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AccountType
// ========================================================================

namespace GameFramework.Base
{
    public enum AccountType
    {
        /// <summary>
        /// 无效的。
        /// </summary>
        Invalid = 0,
        /// <summary>
        /// 苹果Id。
        /// </summary>
        AppleId = 1,
        /// <summary>
        /// 苹果游戏中心。
        /// </summary>
        GameCenter = 2,
        /// <summary>
        /// 谷歌账号。
        /// </summary>
        Google = 3,
        /// <summary>
        /// 三方FB。
        /// </summary>
        Facebook = 4,
        /// <summary>
        /// 邮箱绑定。
        /// </summary>
        Email = 5,
        /// <summary>
        /// Twitter 账号。
        /// </summary>
        Twitter = 6,
    }
}
