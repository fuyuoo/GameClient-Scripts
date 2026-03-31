using System;
using System.Numerics;

public static class NumberUtil
{
    /*
    private static readonly char[] charUnits = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
                     'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
                     'U', 'V', 'W', 'X', 'Y', 'Z' };
    */
    /*
     * 26 * 3 * 5 = 390位
     */
    private static readonly string[] charUnits = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J",
                                                   "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
                                                   "U", "V", "W", "X", "Y", "Z",
                                                   "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ",
                                                   "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT",
                                                   "AU", "AV", "AW", "AX", "AY", "AZ",
                                                   "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH", "BI", "BJ",
                                                   "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR", "BS", "BT",
                                                   "BU", "BV", "BW", "BX", "BY", "BZ",
                                                   "CA", "CB", "CC", "CD", "CE", "CF", "CG", "CH", "CI", "CJ",
                                                   "CK", "CL", "CM", "CN", "CO", "CP", "CQ", "CR", "CS", "CT",
                                                   "CU", "CV", "CW", "CX", "CY", "CZ",
                                                   "DA", "DB", "DC", "DD", "DE", "DF", "DG", "DH", "DI", "DJ",
                                                   "DK", "DL", "DM", "DN", "DO", "DP", "DQ", "DR", "DS", "DT",
                                                   "DU", "DV", "DW", "DX", "DY", "DZ"

    };
    // /// <summary>
    // /// 存储边界值用于 比较，例：10000000
    // /// </summary>
    // private static readonly BigDecimal[] bd = null;
    //
    // private static readonly BigInteger[] bi = null;

    /// <summary>
    /// 静态初始化
    /// </summary>
    static NumberUtil()
    {
        // bd = new BigDecimal[charUnits.Length];
        // bi = new BigInteger[charUnits.Length];
        // //string s0 = "0.0001";//1/A
        // string s1 = "1000";//1A
        //                     //bd0[0] = BigDecimal.Parse(s0);
        // bd[0] = BigDecimal.Parse(s1);//1A
        // bi[0] = BigInteger.Parse(s1);
        // for (int i = 1; i < charUnits.Length; i++)
        // {
        //     //s0 = s0.Substring(0, s0.IndexOf('1')) + "0001";
        //     s1 += "000";
        //     //bd0[i] = BigDecimal.Parse(s0);
        //     bd[i] = BigDecimal.Parse(s1);
        //     bi[i] = BigInteger.Parse(s1);
        // }
    }

    /// <summary>
    /// 传入一个大数值的字符串表示，返回一个业务特殊表示 例：
    /// 万位数变为A，比如1000=1A，11000=10.1A，11500=10.15A，11530=10.15A，11580=10.16A，最多精确到小数后2位，四舍五入，81840 349.21
    /// 1B=1000A，1C=1000B，1D=1000C，1E=1000D，依次类推，上限是Z
    /// </summary>
    /// <param name="longNumStr"></param>
    /// <returns></returns>
    // public static string ConvertToSpecialStringNumber(long longNumStr)
    // {
    //     return ConvertToSpecialStringNumber(longNumStr);
    // }

    public static string ConvertToSpecialStringNumber(long longNum)
    {
        string pre = "";
        // if (longNum < 0)
        // {
        //     pre = "-";
        //     longNum = BigDecimal.Abs(longNum);
        // }
        //
        // if (longNum >= 0 && longNum < bd[0])
        // {
        //     return pre + longNum.ToString();
        // }
        // int index = -1;
        // for (int i = 0; i < charUnits.Length - 1; i++)
        // {
        //     if (longNum >= bd[i] && longNum < bd[i + 1])
        //     {
        //         index = i;
        //         break;
        //     }
        // }
        // if (index == -1)
        // {
        //     index = charUnits.Length - 1; //Z
        // }
        // BigDecimal div = longNum / bd[index];
        // return String.Format("{0}{1}{2}", pre, BigDecimal.Round(div, 2).ToString(), charUnits[index]);
        return longNum.ToString();
    }

    public static long tenBigInteger = 10;
    
    public static string ConvertToSpecialStringNumber(int longNum)
    {
        return longNum.ToString();
        // string pre = "";
        // if (longNum < 0)
        // {
        //     pre = "-";
        //     longNum = BigInteger.Abs(longNum);
        // }
        //
        // if (longNum >= 0 && longNum < bi[0])
        // {
        //     return pre + longNum.ToString();
        // }
        // int index = -1;
        // for (int i = 0; i < charUnits.Length - 1; i++)
        // {
        //     if (longNum >= bi[i] && longNum < bi[i + 1])
        //     {
        //         index = i;
        //         break;
        //     }
        // }
        // if (index == -1)
        // {
        //     index = charUnits.Length - 1; //Z
        // }
        // BigInteger div = longNum / bi[index];
        // BigInteger divq = 0;
        //
        // if (index >= 1)
        // {
        //     divq = longNum % bi[index] / bi[index - 1] / tenBigInteger;
        // }
        // else
        // {
        //     //index == 0
        //     divq = longNum % bi[index] / tenBigInteger;
        // }
        // string divqStr = divq.ToString();
        //
        // if (divqStr.Length <= 1)
        // {
        //     divqStr = "0" + divqStr;
        // }
        // if (divqStr == "00")
        // {
        //     return pre + div.ToString() + charUnits[index];
        // }
        // return pre + div.ToString() + "." + divqStr + charUnits[index];
    }
    public static string ConvertToSpecialStringNumberDiamond(int longNum)
    {
        // string pre = "";
        // if (longNum < 0)
        // {
        //     pre = "-";
        //     longNum = BigInteger.Abs(longNum);
        // }
        //
        // BigInteger criticalValue = new BigInteger(10000);
        // //钻石四位以上才显示A,B
        // if (longNum >= 0 && longNum < criticalValue)
        // {
        //     return pre + longNum.ToString();
        // }
        // int index = -1;
        // for (int i = 0; i < charUnits.Length - 1; i++)
        // {
        //     if (longNum >= bi[i] && longNum < bi[i + 1])
        //     {
        //         index = i;
        //         break;
        //     }
        // }
        // if (index == -1)
        // {
        //     index = charUnits.Length - 1; //Z
        // }
        //
        // // index++;
        // BigInteger div = longNum / bi[index];
        // BigInteger divq = 0;
        //
        // if (index >= 1)
        // {
        //     divq = longNum % bi[index] / bi[index - 1] / tenBigInteger;
        // }
        // else
        // {
        //     //index == 0
        //     divq = longNum % bi[index] / tenBigInteger;
        // }
        // string divqStr = divq.ToString();
        //
        // if (divqStr.Length <= 1)
        // {
        //     divqStr = "0" + divqStr;
        // }
        // if (divqStr == "00")
        // {
        //     return pre + div.ToString() + charUnits[index];
        // }
        // return pre + div.ToString() + "." + divqStr + charUnits[index];
        return longNum.ToString();
    }

    public static int HundredBI = 100;
    public static string GetTwoDecimalPlaces(long bigInteger)
    {
        long divq = bigInteger % HundredBI;
        string divqStr = divq.ToString();
        if (divq == 0)
        {
            return "";
        }
        if (divqStr.Length <= 1)
        {
            divqStr = "0" + divqStr;
        }
        return "." + divqStr;
    }
    
    public static string ConvertToSpecialStringNumber(int longNum, out bool isHaveAbc)
    {
        isHaveAbc = true;
        // if (longNum < bi[0])
        // {
        //     isHaveAbc = false;
        // }
        return ConvertToSpecialStringNumber(longNum);
    }

    //-----------------------------------------------导航栏货币特殊显示-----------------------------------------
    /// <summary>
    /// 导航栏货币显示：10000以下直接显示数值，达到10000显示10A
    /// </summary>
    /// <param name="longNum"></param>
    /// <returns></returns>
    // public static string ConvertToSpecialStringNumberNavBar(int longNumStr)
    // {
    //     return ConvertToSpecialStringNumberNavBar(longNumStr);
    // }

    public static string ConvertToSpecialStringNumberNavBar(int longNum)
    {
        //货币本身不允许出现负数，不再修改

        if (longNum < 10000)
        {
            return longNum.ToString();
        }
        // int index = -1;
        // for (int i = 0; i < charUnits.Length - 1; i++)
        // {
        //     if (longNum >= bd[i] && longNum < bd[i + 1])
        //     {
        //         index = i;
        //         break;
        //     }
        // }
        // if (index == -1)
        // {
        //     index = charUnits.Length - 1; //Z
        // }
        // BigDecimal div = longNum / bd[index];
        // return String.Format("{0}{1}", BigDecimal.Round(div, 2).ToString(), charUnits[index]);
        return longNum.ToString();
    }

    //-----------------------------------------------幂次计算特殊处理-----------------------------------------
    public static readonly long INT_SCALE = 1000000;
    // public static readonly BigDecimal INT_SCALE_D = new BigDecimal(1000000);

    /// <summary>
    /// 得到是放大1000000倍后的值，后面计算完成后，需要使用BigDecimal进行除法，并向下取整。
    /// </summary>
    /// <param name="a"></param>
    /// <param name="n"></param>
    /// <returns></returns>
    public static long powScaleUp(long a, int n)
    {
        if (n < 1)
        {
            return INT_SCALE;//由于是放大1000000倍，所以返回它
        }
        if (n < 2)
        {
            return a;
        }
        long aa = a;
        //连乘
        //1.00610333000001
        for (int i = 2; i <= n; i++)
        {
            a = a * aa / INT_SCALE;
        }
        return a;
    }

    /// <summary>
    /// 使用BigDecimal进行除法缩小，并向下取整。
    /// </summary>
    /// <param name="a">a 放大INT_SCALE后的值</param>
    /// <returns></returns>
    public static long scaleDown(long a)
    {
        return (long)(a / 1000);
    }
}