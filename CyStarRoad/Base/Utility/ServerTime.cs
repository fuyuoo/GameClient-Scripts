using System;
using Game.Core;
using GameFramework.Core;
using UnityEngine;

public class ServerTime
{
    /// <summary>
	/// 秒的字典
	/// </summary>
	public static string secondsDic = GameLocalization.GetText(1000042);
    /// <summary>
    /// 分钟的字典
    /// </summary>
    public static string minsDic = GameLocalization.GetText(1000039);
	/// <summary>
	/// 小时的字典
	/// </summary>
	public static string hoursDic = GameLocalization.GetText(1000040);
	/// <summary>
	/// 天数的字典
	/// </summary>
	public static string daysDic = GameLocalization.GetText(1000041);
	/// <summary>
	/// 分的字典
	/// </summary>
	public static string simpleMinsDic = GameLocalization.GetText(1000043);
	/// <summary>
	/// 时的字典
	/// </summary>
	public static string simpleHoursDic = GameLocalization.GetText(1000044);

	/// <summary>
	/// 每天的秒数
	/// </summary>
	public static int SECOND_PER_DAY = 86400;

	/// <summary>
	///  每小时的秒数
	/// </summary>
	public static int SECOND_PER_HOUR = 3600;

	/// <summary>
	/// 每分钟的秒数
	/// </summary>
	public static int SECOND_PER_MINUTE = 60;
	
	/// <summary>
	/// 时间戳的差值
	/// </summary>
	private static long m_nDiffTIme = 0;
	/// <summary>
	/// 和 0时区的差值
	/// </summary>
	private static int ZoneTimeSecond =  8 * SECOND_PER_HOUR;
	/// <summary>
	/// 时区显示的问题
	/// </summary>
	public static string ZoneTimeStr = "+08";

	/// <summary>
	/// 缓存一个固定的时间搓  主要用于计算一些差值方便  防止一些 int数据溢出 取决于服务器的时间  默认值 TimeUtils.getTimeByString("2019-07-01 00:00:00");
	/// </summary>
	/// <returns></returns>
	private static long centuryYearSecond = 1561910400;
	/// <summary>
	/// 服务器时间（秒） 同步过来的时间
	/// </summary>
	private static long m_serverIntTime = 0;
	/// <summary>
	/// 服务器端的时间搓
	/// </summary>
	private static DateTime m_serverDateTime;
	//服务器开服天数
	//private static long m_serverOpenDays = 0;
	/// <summary>
	/// 登陆的时候的客户端时间
	/// </summary>
	private static long m_clientTicks;
	/// <summary>
	///UTC 开始时间
	/// </summary>
	private static DateTime m_utcStartTime = TimeZoneInfo.ConvertTimeToUtc(new DateTime(1970, 1, 1, 0, 0, 0, 0,DateTimeKind.Utc));

    public static void ChangeLanguageTimeDic() 
    {
        secondsDic = GameLocalization.GetText(1000042);
        minsDic = GameLocalization.GetText(1000039);
        hoursDic = GameLocalization.GetText(1000040);
        daysDic = GameLocalization.GetText(1000041);
    }

    /// <summary>
    /// 登陆的时候的 值信息
    /// </summary>
    /// <param name="serverTime"></param>
    [Obsolete]
    public static void SetServerLoginInitTime(int zoneSecond, long serverTimInt, long centuryYearSecondTmp)
	{
		if (serverTimInt > 0)
		{
			ZoneTimeSecond = zoneSecond;
			m_serverIntTime = serverTimInt;
			centuryYearSecond = centuryYearSecondTmp;
			DateTime serverDataTime = DefaultConvertDateTime(serverTimInt / 1000);
			m_nDiffTIme = serverDataTime.Ticks - DateTime.Now.Ticks;
			m_serverDateTime = serverDataTime;
			m_clientTicks = DateTime.Now.Ticks;
			if (ZoneTimeSecond == 0)
			{
				ZoneTimeStr = "UTC ";
			}
			else if (ZoneTimeSecond > 0)
			{
				int a = ZoneTimeSecond / SECOND_PER_HOUR;
				ZoneTimeStr = "UTC+" + a + " ";
			}
			else
			{
				int a = ZoneTimeSecond / SECOND_PER_HOUR;
				ZoneTimeStr = "UTC" + a + " ";
			}

		}
	}
	
	/// <summary>
	/// 定时更新 的客户端时间
	/// </summary>
	/// <param name="serverTimInt"></param>
    [Obsolete]
	public static void SetServerUpdateInitTime(long serverTimInt)
	{
		if (serverTimInt > 0)
		{
			m_serverIntTime = serverTimInt;
			DateTime serverDataTime = DefaultConvertDateTime(serverTimInt / 1000);
			m_nDiffTIme = serverDataTime.Ticks - DateTime.Now.Ticks;
			m_serverDateTime = serverDataTime;
			m_clientTicks = DateTime.Now.Ticks;
		}
	}
    ////服务器开服天数
    //public static void SetServerOpenDays(long serverOpenDays)
    //{
    //	m_serverOpenDays = serverOpenDays;
    //}
    //public static long GetServerOpenDays()
    //{
    //	return m_serverOpenDays;
    //}
    /// <summary>
    /// 获取当前服务器时间(单位：秒) int  和服务器端的  System.currentTimeMillis() / 1000  相同。 不能直接 转换成 时间和日期（会有时区的问题， 想获取服务器的具体日期和时间 getServerTime）
    /// </summary>
    /// <returns></returns>
    [Obsolete]
    public static int getNowServerTime()
    {
        // return (int)(((DateTime.Now.Ticks - m_clientTicks) / 10000L + m_serverIntTime) / 1000);
        return (int)(DateTimeService.Instance.GetServerTimeUTC().Ticks / 1000);
	}

    /// <summary>
    /// 获取当前服务器时间（单位：毫秒） long  和服务器端的  System.currentTimeMillis() 相同。 不能直接 转换成 时间和日期（会有时区的问题， 想获取服务器的具体日期和时间 getServerTime）
    /// </summary>
    /// <returns></returns>
    [Obsolete]
    public static long getServerTimeLong()
    {
        // return (DateTime.Now.Ticks - m_clientTicks) / 10000L + m_serverIntTime;
        return DateTimeService.Instance.GetServerTimeUTC().Ticks;
	}
	
	/**
	 * 当天的
	 * getNextTime: 获取一个时间搓  传递的是 今天的秒数 比如 10:00:00 这是 36000秒
	 *
	 * @param secondInt
	 * @return int
	 */
	public static long getNowFixedPointSecondTime(int secondInt) {
		return getNowDayZeroSecond() + secondInt;
	}

	/**
	 * 获取某天开始的时刻
	 */
	public static long getTimesDayBeginSecond(long second) {
		return (centuryYearSecond + ((second - centuryYearSecond) / SECOND_PER_DAY) * SECOND_PER_DAY);
	}
	/**
	 * 获得当前天 零点 的系统秒
	 *
	 * @return
	 */
	public static long getNowDayZeroSecond() {
		return (centuryYearSecond + ((getNowServerTime() - centuryYearSecond) / SECOND_PER_DAY) * SECOND_PER_DAY);
	}
	public static long getNowDayFiveSecond() {
		return (centuryYearSecond + ((getNowServerTime() - centuryYearSecond) / SECOND_PER_DAY) * SECOND_PER_DAY);
	}
    /// <summary>
    /// 获取服务器时间  取时间信息 数据  
    /// </summary>
    /// <returns></returns>
    [Obsolete("Use DateTimeService.Instance.GetServerTime")]
    public static DateTime getServerTime()
    {
        // DateTime dateTime = DateTime.Now;
        // return dateTime.AddTicks(m_nDiffTIme);
        return DateTimeService.Instance.GetServerTime();
	}
	/// 将Unix时间戳转换为DateTime类型时间
	/// </summary>
	/// <param name="d">int 型数字 服务器使用时间</param>
	/// <returns>DateTime</returns>
    [Obsolete("Use DateTimeService.Instance.ConvertToServerDateTime")]
	public static DateTime ConvertIntDateTime(long seconds)
	{
        return DateTimeService.Instance.ConvertToServerDateTime(seconds * DateTimeService.MillisPerSecond);
		// DateTime retData;
		// if (m_serverIntTime <= 0)
		// {
		// 	retData = DefaultConvertDateTime(seconds);
		// }
		// else
		// {
		// 	long defTmp = (seconds + 1) * 1000L - m_serverIntTime;
		// 	retData = m_serverDateTime.AddTicks(defTmp * 10000L);
		// }
		// return retData;
	}
	/// 将Unix时间戳转换为DateTime类型时间  通过 秒。转换出来的严格个 时间
	/// </summary>
	/// <param name="d">int 型数字 服务器使用时间</param>
	/// <returns>DateTime</returns>
    [Obsolete]
	public static DateTime DefaultConvertDateTime(long seconds)
	{
        return DateTimeService.Instance.ConvertToDateTime(seconds * DateTimeService.MillisPerSecond).ToLocalTime();
		// DateTime time = DateTime.MinValue;
		// DateTime startTime = TimeZoneInfo.ConvertTimeToUtc(new DateTime(1970, 1, 1, 0, 0, 0, 0,DateTimeKind.Utc));
		// time = startTime.AddSeconds(seconds + ZoneTimeSecond);
		// return time;
	}
	/**
	 * 返回当前的服务器时间
	  * 根据秒数格式化字符串 00:00:00(时:分:秒)
	  * @return
	  *
	  */
	public static string getServerTimeStr()
	{
		return ConvertIntDateTime(getNowServerTime()).ToLongTimeString();
	}
    	/**
	 * 返回当前的服务器时间
	  * 根据秒数格式化字符串 00:00(24小时制,时:分)
	  * @return
	  *
	  */
	public static string getServerTimeStr2()
	{
		return ConvertIntDateTime(getNowServerTime()).ToString("HH:mm");
	}
    /**
     * 根据秒数格式化字符串 00:00:00(时:分:秒)
     * @param second 秒数
     * @return
     *
     */

    public static string getFormatBySecond1(int seconds,bool showzeroHour=true)
    {
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0) {
            hours = "00";
        } else {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        int min = (int)Mathf.Floor((seconds - hour * 3600) / 60);
        int sec = (int)Mathf.Floor((seconds - hour * 3600) % 60);
        string mins = "";
        string sens = "";
        if (min == 0) {
            mins = "00";
        } else if (min < 10) {
            mins = "0" + min;
        } else {
            mins = "" + min;
        }
        if (sec == 0) {
            sens = "00";
        } else if (sec < 10) {
            sens = "0" + sec;
        } else {
            sens = "" + sec;
        }
        if (hour == 0&& showzeroHour)
        {
            return mins + ":" + sens;
        }
        return hours + ":" + mins + ":" + sens;
    }
    /**
     * 根据秒数格式化字符串 00:00(分：秒)
     * @param second 秒数
     * @return
     *
     */
    public static string getFormatBySecond2(int seconds){
        int hour = (int)Mathf.Floor(seconds / 3600);
        int min = (int)Mathf.Floor((seconds - hour * 3600) / 60);
        int sec = (int)Mathf.Floor((seconds - hour * 3600) % 60);
        string mins = "";
        string sens = "";
        if (min == 0) {
            mins = "00";
        } else if (min < 10) {
            mins = "0" + min;
        } else {
            mins = "" + min;
        }
        if (sec == 0) {
            sens = "00";
        } else if (sec < 10) {
            sens = "0" + sec;
        } else {
            sens = "" + sec;
        }
        return mins + ":" + sens;
    }
    /**
     * 60s 只有秒
     * @param second 秒数
     * @return
     *
     */
    public static string getFormatOnlySecond(int seconds)
    {
        //int hour = (int)Mathf.Floor(seconds / 3600);
        //int min = (int)Mathf.Floor((seconds - hour * 3600) / 60);
        int sec = seconds;
        string sens = "";
        
        if (sec == 0)
        {
            sens = "00";
        }
        else if (sec < 10)
        {
            sens = "0" + sec;
        }
        else
        {
            sens = "" + sec;
        }
        return sens;
    }
    /**
     * 根据秒数格式化字符串 00分:00秒(分：秒)
     * @param second 秒数
     * @return
     *
     */
    public static string getFormatBySecond2_Str(int seconds,bool isFruitMachine=false){
	    int hour = (int)Mathf.Floor(seconds / 3600);
	    int min = (int)Mathf.Floor((seconds - hour * 3600) / 60);
	    int sec = (int)Mathf.Floor((seconds - hour * 3600) % 60);
	    string mins = "";
	    string sens = "";
	    if (min == 0) {
		    mins = "00";
	    } else if (min < 10) {
		    if (isFruitMachine)
		    {
			    mins = "" + min;
		    }
		    else
		    {
			    mins = "0" + min;
		    }
	    } else {
		    mins = "" + min;
	    }
	    if (sec == 0) {
		    sens = "00";
	    } else if (sec < 10) {
		    sens = "0" + sec;
	    } else {
		    sens = "" + sec;
	    }
	    return mins + minsDic + sens + secondsDic;
    }
    /**
     * 根据秒数格式化字符串 00:00(时：分)
     * @param second 秒数
     * @return
     *
     */
    public static string getFormatBySecond3(int seconds, bool showChinese = false, bool isShowEasyChinese = false)
    {
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "00";
        }
        else
        {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        int min = (int)Mathf.Floor((seconds - hour * 3600) / 60);
        string mins = "";
        if (min == 0)
        {
            mins = "00";
        }
        else if (min < 10)
        {
            mins = "0" + min;
        }
        else
        {
            mins = "" + min;
        }
        if (showChinese == true)
        {
            if (isShowEasyChinese)
                return hours + simpleHoursDic + mins + simpleMinsDic;
            else
                return hours + hoursDic+ mins + minsDic;
        }
        else
        {
            return hours + ":" + mins;
        }
    }

    /**
    * days + "天" + hours + "时" + mins + "分" + sens + "秒";
    * @param second 秒数
    * @return
    *
    */
    public static string getFormatBySecond4(int seconds, bool showzeroHour = true)
    {
        int day = (int)Mathf.Floor(seconds / 3600/24);
        string days = "";
        if (day == 0)
        {
            days = "00";
        }
        else
        {
            if (day < 10)
                days = "0" + day;
            else
                days = "" + day;
        }
        seconds = seconds - day * 24 * 3600;
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "00";
        }
        else
        {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        seconds = seconds - hour * 3600;
        int min = (int)Mathf.Floor(seconds  / 60);
        seconds = seconds - min * 60;
        int sec = (int)Mathf.Floor(seconds % 60);
        string mins = "";
        string sens = "";
        if (min == 0)
        {
            mins = "00";
        }
        else if (min < 10)
        {
            mins = "0" + min;
        }
        else
        {
            mins = "" + min;
        }
        if (sec == 0)
        {
            sens = "00";
        }
        else if (sec < 10)
        {
            sens = "0" + sec;
        }
        else
        {
            sens = "" + sec;
        }
        if (day==0)
        {
            return hours + simpleHoursDic + mins + simpleMinsDic + sens + secondsDic;
        } else
        {
            return days + daysDic + hours + simpleHoursDic + mins + simpleMinsDic ;
        }

    }

    /**
    * days + "天" + hours + "时" ,
    * @param second 秒数
    * @return
    *
    */
    public static string getFormatBySecond5(int seconds)
    {
        int day = (int)Mathf.Floor(seconds / 3600 / 24);
        string days = "";
        if (day == 0)
        {
            days = "0";
        }
        else
        {
	        days = "" + day;
        }
        seconds = seconds - day * 24 * 3600;
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "1";
        }
        else
        {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        
        if (day == 0)
        {
            return hours + hoursDic;
        }
        else
        {
            return days + daysDic + hours + hoursDic;
        }

    }

    /**
    * 大于1天只显示天 大于1小时只显示小时 大于1分钟只显示分钟
    * @param second 秒数
    * @return
    *
    */
    public static string getFormatBySecond6(int seconds)
    {
        int day = (int)Mathf.Floor(seconds / 3600 / 24);
        if (day >= 1)
        {
            return day + daysDic;
        }
        else
        {
            int hour = (int)Mathf.Floor(seconds / 3600);
            if(hour >= 1)
            {
                return hour + hoursDic;
            }
            else
            {
                int mins = (int)Mathf.Floor(seconds / 60);
                if(mins >= 1)
                    return mins + minsDic;
                else
                    return "1"+ minsDic;
            }
        }
    }

    /// <summary>
    /// 获取格式化字符串 {0}天{1}时{2}分
    /// </summary>
    /// <param name="seconds"></param>
    /// <returns></returns>
    public static string GetSecondsFormatDayHourSeconds(int seconds)
    {
	    var day = (int)Mathf.Floor(seconds / SECOND_PER_DAY);
	    var dayStr = day.ToString("00");
	    seconds -= day * SECOND_PER_DAY;
	    var hour = (int)Mathf.Floor(seconds / SECOND_PER_HOUR);
	    var hourStr = hour.ToString("00");
	    seconds -= hour * SECOND_PER_HOUR;
	    var min = (int)Mathf.Floor(seconds / SECOND_PER_MINUTE);
	    var minStr = min.ToString("00");
	    if (day == 0)
	    {
		    // {0}时{1}分
		    return GameLocalization.GetText(8000001, hourStr, minStr);
	    }
	    else
	    {
		    // {0}天{1}时{2}分
		    return GameLocalization.GetText(8000002, dayStr, hourStr, minStr);
	    }
    }

    /**
    * days + "天" + hours + "时" ;
    * 00:00:00
    * @param second 秒数
    * @return
    *
    */
    public static string getFormatBySecond8(int seconds, bool showzeroHour = true)
    {
        int day = (int)Mathf.Floor(seconds / 3600 / 24);
        string days = "";
        if (day == 0)
        {
            days = "00";
        }
        else
        {
            if (day < 10)
                days = "0" + day;
            else
                days = "" + day;
        }
        seconds = seconds - day * 24 * 3600;
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "00";
        }
        else
        {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        seconds = seconds - hour * 3600;
        int min = (int)Mathf.Floor(seconds / 60);
        seconds = seconds - min * 60;
        int sec = (int)Mathf.Floor(seconds % 60);
        string mins = "";
        string sens = "";
        if (min == 0)
        {
            mins = "00";
        }
        else if (min < 10)
        {
            mins = "0" + min;
        }
        else
        {
            mins = "" + min;
        }
        if (sec == 0)
        {
            sens = "00";
        }
        else if (sec < 10)
        {
            sens = "0" + sec;
        }
        else
        {
            sens = "" + sec;
        }
        if (day == 0)
        {
            return hours + ":" + mins + ":" + sens;
        }
        else
        {
            //return  string.Format("{0}天{1}时", days, hours);//days + "天" + hours + "时";
            return GameLocalization.GetText(8000003,  days, hours );
        }

    }
    /**
	* days + "天" + hours + "时" + mins + "分"
	* 有天不显示分钟，不足一分钟显示一分钟
	* 策划让的 活动统一用这个（J）
	* @param second 秒数
	* @return
	*
	*/
    public static string getFormatBySecond9(int seconds)
    {
        int day = (int)Mathf.Floor(seconds / 3600 / 24);
        string days = "";
        if (day == 0)
        {
            days = "0";
        }
        else
        {
	        days = "" + day;
        }
        seconds = seconds - day * 24 * 3600;
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "0";
        }
        else
        {
	        hours = "" + hour;
        }
        seconds = seconds - hour * 3600;
        int min = (int)Mathf.Floor(seconds / 60);
        seconds = seconds - min * 60;
        int sec = (int)Mathf.Floor(seconds % 60);
        string mins = "";
        string sens = "";
        if (min == 0)
        {
            mins = "0";
        }
        // else if (min < 10)
        // {
        //     mins = "0" + min;
        // }
        else
        {
            mins = "" + min;
        }

        if (day == 0)
        {
            if (hour == 0 && min == 0)
            {
                return "1" + minsDic;
            }
            else if (hour == 0)
            {
	            return mins + minsDic;
            }
            else
            {
                return hours + hoursDic + mins + minsDic;
            }
        }
        else
        {
            return days + daysDic + hours + hoursDic;
        }
    }
        /**
* days + "天" + hours + "：" + mins + "："+sens
* @param second 秒数
* @return
*/
    public static string getFormatBySecond10(int seconds, bool showzeroHour = true)
    {
        int day = (int)Mathf.Floor(seconds / 3600 / 24);
        string days = "";
        if (day == 0)
        {
            days = "0";
        }
        else
        {
            if (day < 10)
                days =  day.ToString();
            else
                days = "" + day;
        }
        seconds = seconds - day * 24 * 3600;
        int hour = (int)Mathf.Floor(seconds / 3600);
        string hours = "";
        if (hour == 0)
        {
            hours = "00";
        }
        else
        {
            if (hour < 10)
                hours = "0" + hour;
            else
                hours = "" + hour;
        }
        seconds = seconds - hour * 3600;
        int min = (int)Mathf.Floor(seconds / 60);
        seconds = seconds - min * 60;
        int sec = (int)Mathf.Floor(seconds % 60);
        string mins = "";
        string sens = "";
        if (min == 0)
        {
            mins = "00";
        }
        else if (min < 10)
        {
            mins = "0" + min;
        }
        else
        {
            mins = "" + min;
        }
        if (sec == 0)
        {
            sens = "00";
        }
        else if (sec < 10)
        {
            sens = "0" + sec;
        }
        else
        {
            sens = "" + sec;
        }
            return days + daysDic + hours + ":" + mins + ":"+sens;
    }
        /**
         * 大于24小时 显示天
         * 
         * 不足一分钟显示一分钟
         */
        public static string getFormatBySecond11(int seconds)
        {
	        int day = (int)Mathf.Floor(seconds / 3600 / 24);
	        string days = "";
	        if (day > 0)
	        {
		        if (day < 10)
			        days = "0" + day;
		        else
			        days = "" + day;

		        return days + daysDic;
	        }
	        
	        seconds = seconds - day * 24 * 3600;
	        int hour = (int)Mathf.Floor(seconds / 3600);
	        string hours = "";
	        if (hour > 0)
	        {
		        if (hour < 10)
			        hours = "0" + hour;
		        else
			        hours = "" + hour;

		        return hours + hoursDic;
	        }
	        seconds = seconds - hour * 3600;
	        int min = (int)Mathf.Floor(seconds / 60);
	        seconds = seconds - min * 60;
	        int sec = (int)Mathf.Floor(seconds % 60);
	        string mins = "";
	        string sens = "";
	        if (min > 0)
	        {
		        if (min < 10)
		        {
			        mins = "0" + min;
		        }
		        else
		        {
			        mins = "" + min;
		        }
		        return mins + minsDic;
	        }

	        return "01" + minsDic;
        }

    /// <summary>
    /// 将Unix时间戳转换为时间字符串，解决依赖于服务器时间 差一秒的问题
    /// </summary>
    /// <param name="seconds"></param>
    /// <returns></returns>
    public static String ConvertDateTime(long seconds)
    {
	    DateTime time = DefaultConvertDateTime(seconds);
	    return time.ToString("yyyy-MM-dd HH:mm:ss");
    }

    //将Unix时间戳转换为时间字符串，显示精确的时间（年月日时分秒）
    public static String ConvertDateTime1(long seconds)
    {
	    DateTime time = ConvertIntDateTime(seconds);
	    return time.ToString("yyyy/MM/dd HH:mm:ss");
    }
    
    //将Unix时间戳转换为时间字符串，只显示（月日）
    public static String ConvertDateTime2(long seconds)
    {
	    DateTime time = ConvertIntDateTime(seconds);
	    if (time.Year == DateTime.Now.Year && time.Month == DateTime.Now.Month && time.Day == DateTime.Now.Day)
	    {
		    return GameLocalization.GetText(1002024);
	    }else
	    {
		    return time.ToString("MM-dd");
	    }
    }

    //将Unix时间戳转化为时间字符串，只显示月日，如果时间为今天，不显示今天
    public static String ConvertDateTimer2(long seconds)
    {
        DateTime time = ConvertIntDateTime(seconds);
        return time.ToString("MM-dd");
    }
    public static String ConvertDateTim3(long seconds)
    {
        DateTime time = DefaultConvertDateTime(seconds);
        return time.ToString("yyyy-MM-dd");
    }
    //将Unix时间戳转换为时间字符串，多余一天返回天数，不足一天返回倒计时时间
    public static long[] ConvertDateTime3(long secondStart, long secondEnd)
    {
	    long[] resultArr = {0, 0 };
	    DateTime time1 = ConvertIntDateTime(secondStart);
	    DateTime time2 = ConvertIntDateTime(secondEnd);
	    //return time.ToString("MM-dd");
	    if (!time1.ToString("yyyy-MM-dd").Equals(time2.ToString("yyyy-MM-dd")))
	    {
		    resultArr[0] = 0;
		    resultArr[1] = (time2 - time1).Days;
	    }
	    else
	    {
		    resultArr[0] = 1;
		    resultArr[1] = secondEnd - secondStart;
	    }
	    return resultArr;
    }
    //将Unix时间戳转换为时间字符串，返回倒计时时间
    public static long[] ConvertDateTime4(long secondStart, long secondEnd)
    {
        long[] resultArr = { 0, 0 };
        DateTime time1 = ConvertIntDateTime(secondStart);
        DateTime time2 = ConvertIntDateTime(secondEnd);
        resultArr[0] = (time2 - time1).Days;
        resultArr[1] = (time2 - time1).Hours;

        return resultArr;
    }
    //获取周名字
    public static string GetWeekName(int num)
    {
	    string week = "";
	    switch (num) {
		    case 1:
			    week = GameLocalization.GetText(1000222);
			    break;
		    case 2:
			    week = GameLocalization.GetText(1000223);
			    break;
		    case 3:
			    week = GameLocalization.GetText(1000224);
			    break;
		    case 4:
			    week = GameLocalization.GetText(1000225);
			    break;
		    case 5:
			    week = GameLocalization.GetText(1000226);
			    break;
		    case 6:
			    week = GameLocalization.GetText(1000227);
			    break;
		    case 0:
			    week = GameLocalization.GetText(1000228);
			    break;
	    }
	    return week;
    }
    //将Unix时间戳转换为时间字符串，只显示（月.日）
    public static String ConvertDateTime5(long seconds)
    {
	    DateTime time = ConvertIntDateTime(seconds);
	    if (time.Year == DateTime.Now.Year && time.Month == DateTime.Now.Month && time.Day == DateTime.Now.Day)
	    {
		    return GameLocalization.GetText(1002024);
	    }else
	    {
		    return time.Month + "." + time.Day;
	    }
    }
    //将Unix时间戳转换为时间字符串，只显示（时.分）
    public  static String ConvertDateTime6(long seconds)
    {
	    return ConvertIntDateTime(seconds).ToString("HH:mm");
    }
	/**
	 * 获取剩余的天数
	 */
    public static int getDayNum(long endTime)
	{
		long recordTime = endTime - getNowServerTime();
	    long retData = recordTime / SECOND_PER_DAY;
	    if (recordTime % SECOND_PER_DAY > 0)
	    {
		    retData = retData + 1;
	    }
	    if (retData <= 0)
	    {
		    retData = 1;
	    }
	    return (int)retData;
    }
	
	/**
	 * 获取剩余的小时数
	 */
	public static int getHourNum(long endTime)
	{
		long recordTime = endTime - getNowServerTime();
		long retData = recordTime / SECOND_PER_HOUR;
		if (recordTime % SECOND_PER_HOUR > 0)
		{
			retData = retData + 1;
		}
		if (retData <= 0)
		{
			retData = 1;
		}
		return (int)retData;
	}
	
	/**
	 * 返回剩余的小时数，如果当前小时不足一小时返回分钟数
	 */
	public static int getHourOrMinsNum(long endTime)
	{
		long recordTime = endTime - getNowServerTime();
		long retDataHour = recordTime / SECOND_PER_HOUR;
		long retDataMins = recordTime / SECOND_PER_MINUTE;
		//大于等于1小时
		if (recordTime >= SECOND_PER_HOUR)
		{
			if (recordTime % SECOND_PER_HOUR > 0)
			{
				retDataHour = retDataHour + 1;
			}
			if (retDataHour <= 0)
			{
				retDataHour = 1;
			}
			return (int)retDataHour * 3600;
		}
		else
		{
			if (recordTime % SECOND_PER_MINUTE > 0)
			{
				retDataMins = retDataMins + 1;
			}
			if (retDataMins <= 0)
			{
				retDataMins = 1;
			}
			return (int)retDataMins * 60;
		}
	}
	
	/**
	 * 根据传进来的分钟数如果能转换为小时返回小时
	 * 如果不能返回分钟
	 */
	public static string convertMinsToHour(long min)
	{
		if (min >= 60)
		{
			return min/60 + hoursDic;
		}
		else
		{
			return min + minsDic;
		}
	}
	/// <summary>
	/// 获取距离下一天凌晨五点的时间戳
	/// 如果当前是0-5点 获取的是今日五点的时间戳
	/// </summary>
	/// <returns></returns>
	public static int getNextFiveSeconds()
	{
		DateTime now = getServerTime();
		DateTime tomorrow = now.AddDays(1).Date;
		DateTime targetTime = getServerTime();
		if (now.Hour>=5)
		{
			 targetTime = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, 5, 0, 0);

		}
		else
		{
			 targetTime = new DateTime(now.Year, now.Month, now.Day, 5, 0, 0);

		}
		TimeSpan timeLeft = targetTime - now;
		int totalSeconds = (int)timeLeft.TotalSeconds;
		return totalSeconds;
	}
	public static int getNextFiveHour()
	{
		DateTime now = getServerTime();
		DateTime tomorrow = now.AddDays(1).Date;
		DateTime targetTime = getServerTime();
		if (now.Hour>=5)
		{
			targetTime = new DateTime(tomorrow.Year, tomorrow.Month, tomorrow.Day, 5, 0, 0);

		}
		else
		{
			targetTime = new DateTime(now.Year, now.Month, now.Day, 5, 0, 0);

		}
		TimeSpan timeLeft = targetTime - now;
		int totalSeconds = (int)timeLeft.Hours;
		return totalSeconds;
	}
	/// <summary>
	/// 获取距离周一凌晨五点的时间戳
	/// 若今天是周一且是0~5点之间 获取当日五点的时间戳
	/// </summary>
	/// <returns></returns>
	public static int getMondayFiveSeconds()
	{
		DateTime now = getServerTime();
		DateTime targetTime = now;
		
		if (now.DayOfWeek == DayOfWeek.Monday && (now.Hour > 0 && now.Hour < 5))
		{
			targetTime = now.Date.AddHours(5);
		}
		else
		{
			if (now.DayOfWeek == DayOfWeek.Sunday)
			{
				targetTime = now.AddDays(1).Date.AddHours(5);
			}
			else
			{
				targetTime = now.AddDays(8 - (int)now.DayOfWeek).Date.AddHours(5);
			}
		}
		TimeSpan timeLeft = targetTime - now;
		int totalSeconds = (int)timeLeft.TotalSeconds;
		return totalSeconds;
    }

    //获取当前本地时间 yyyyMMdd 20240401
    public static string GetLocalTimeNow() 
    {
        return DateTime.Now.ToString("yyyyMMdd");
    }
    /// <summary>
    /// 获取日期对应的秒数
    /// </summary>
    /// <param name="timeStr"> 2024-07-01 04:59:59</param>
    /// <returns></returns>
    public static long getSecondTime(string timeStr)
    {
	    DateTime time = DateTime.Parse(timeStr);
	    return  (long)((time.ToUniversalTime().Ticks - m_utcStartTime.Ticks) / 10000000L - ZoneTimeSecond);
    }
}
