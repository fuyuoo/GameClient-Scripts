/**
 * COPYRIGHT © 2025 CHANGYOU.COM LIMITED. ALL RIGHTS RESERVED.
 *
 * @ AUTHOR: 赵朝凡
 * @ CREATE TIME: 2025年05月15日 15:50:13
 * @ MODIFIED BY: 赵朝凡
 * @ MODIFIED TIME: 2025年07月10日 16:40:33
 * @ DESCRIPTION:
 */

using System;

namespace Game.Core
{
    public static class DateTimeExtension
	{
		public static long TimestampInSeconds(this DateTime dateTime)
		{
			return (long)GetTimeSpanFromOrigin(dateTime).TotalSeconds;
		}

		public static long TimestampInMillis(this DateTime dateTime)
		{
			return (long)GetTimeSpanFromOrigin(dateTime).TotalMilliseconds;
		}

		public static TimeSpan GetTimeSpanFromOrigin(this DateTime dateTime)
		{
			return dateTime - DateTimeService.OriginTime;
		}
	}
}