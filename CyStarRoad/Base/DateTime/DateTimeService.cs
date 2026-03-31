/**
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ CREATE TIME: 2025年05月15日 18:27:09
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年07月10日 16:50:42
 * @ DESCRIPTION:
 */

using System;
using System.Globalization;

namespace Game.Core
{
    public class DateTimeService : IDateTimeService
    {
        // Number of milliseconds per time unit
        public const int MillisPerSecond = 1000;
        public const int MillisPerMinute = MillisPerSecond * 60;
        public const int MillisPerHour = MillisPerMinute * 60;
        public const int MillisPerDay = MillisPerHour * 24;

        // Number of days in a non-leap year
        public const int DaysPerYear = 365;

        // Number of days in 4 years
        public const int DaysPer4Years = DaysPerYear * 4 + 1;

        // Number of days in 100 years
        public const int DaysPer100Years = DaysPer4Years * 25 - 1;

        // Number of days in 400 years
        public const int DaysPer400Years = DaysPer100Years * 4 + 1;

        private static DateTimeService _instance;
        private readonly static object _lock = new object();

        private static readonly Lazy<DateTimeService> _lazyInstance = new Lazy<DateTimeService>(() => new DateTimeService());

        public static DateTimeService Instance => _lazyInstance.Value;

        /// <summary>
        /// 1970年1月1日（UTC/GMT的午夜）
        /// </summary>
        public static DateTime OriginTime = new DateTime(1970, 1, 1);

        private TimeSpan serverDiffTime; // 服务器时间与本地时间的差值

        private DateTimeService() { }

        public void UpdateServerTime(long timeStamp)
        {
            try
            {
                DateTime dateTime = ConvertToDateTime(timeStamp);
                serverDiffTime = dateTime - DateTime.UtcNow;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                // 记录日志或抛出自定义异常
                throw new ArgumentException("Invalid timestamp provided.", ex);
            }
        }

        public DateTime GetLocalTimeUTC()
        {
            return DateTime.UtcNow;
        }

        public DateTime GetLocalTime()
        {
            return DateTime.Now;
        }

        public DateTime GetServerTimeUTC()
        {
            return GetLocalTimeUTC() + serverDiffTime;
        }

        public DateTime GetServerTime()
        {
            return GetLocalTime() + serverDiffTime;
        }

        public DateTime ConvertToDateTime(long timeStamp)
        {
            return OriginTime.AddMilliseconds(timeStamp);
        }

        public DateTime ConvertToServerDateTime(long timeStamp)
        {
            return ConvertToDateTime(timeStamp) + serverDiffTime;
        }

        /// <summary>
        /// 字符串转换为DateTime
        /// </summary>
        /// <param name="timeString"></param>
        /// <param name="provider"></param>
        /// <returns></returns>
        public DateTime ConvertToDateTime(string timeStr, IFormatProvider provider = null)
        {
            if (string.IsNullOrEmpty(timeStr))
                throw new ArgumentException("Time string cannot be null or empty.");

            try
            {
                if (provider == null)
                    provider = System.Globalization.DateTimeFormatInfo.CurrentInfo;

                return Convert.ToDateTime(timeStr, provider);
            }
            catch (FormatException)
            {
                // 返回默认时间或其他容错处理
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// 判断是否为同一周。 DateTime没有同周的判断引入CultureInfo
        /// </summary>
        /// <param name="timestamp1"></param>
        /// <param name="timestamp2"></param>
        /// <returns></returns>
        public bool IsSameWeek(long timestamp1, long timestamp2)
        {
            var culture = CultureInfo.CurrentCulture;
            var calendar = culture.Calendar;

            DateTimeOffset date1 = DateTimeOffset.FromUnixTimeSeconds(timestamp1);
            DateTimeOffset date2 = DateTimeOffset.FromUnixTimeSeconds(timestamp2);

            // 使用ISO 8601周规则
            var week1 = calendar.GetWeekOfYear(date1.DateTime,
                CalendarWeekRule.FirstFourDayWeek,
                DayOfWeek.Monday);

            var week2 = calendar.GetWeekOfYear(date2.DateTime,
                CalendarWeekRule.FirstFourDayWeek,
                DayOfWeek.Monday);

            return week1 == week2
                && date1.Year == date2.Year;
        }

        public long GetServerTimeUnixTimeSeconds()
        {
            var target = GetServerTimeUTC();
            return new DateTimeOffset(target).ToUnixTimeSeconds();   // 秒戳
        }
    }
}