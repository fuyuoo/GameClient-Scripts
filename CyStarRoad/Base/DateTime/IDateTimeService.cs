/**
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ CREATE TIME: 2025年05月15日 18:31:01
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年07月10日 16:40:30
 * @ DESCRIPTION:
 */

using System;

namespace Game.Core
{
    public interface IDateTimeService
    {
        /// <summary>
        /// 更新服务器时间戳
        /// </summary>
        /// <param name="timestamp">时间戳13位</param>
        void UpdateServerTime(long timestamp);
        /// <summary>
        /// 获取本地时间（UTC）
        /// </summary>
        /// <returns></returns>
        DateTime GetLocalTimeUTC();
        /// <summary>
        /// 获取本地时间
        /// </summary>
        /// <returns></returns>
        DateTime GetLocalTime();
        /// <summary>
        /// 获取服务器时间（UTC）
        /// </summary>
        /// <returns></returns>
        DateTime GetServerTimeUTC();
        /// <summary>
        /// 获取服务器时间
        /// </summary>
        /// <returns></returns>
        DateTime GetServerTime();

        /// <summary>
        /// 时间戳转换为DateTime
        /// </summary>
        /// <param name="timestamp">时间戳13位</param>
        /// <returns></returns>
        DateTime ConvertToDateTime(long timestamp);
        /// <summary>
        /// 时间戳转换为服务器时间
        /// </summary>
        /// <param name="timestamp">时间戳13位</param>
        /// <returns></returns>
        DateTime ConvertToServerDateTime(long timestamp);
    }
}