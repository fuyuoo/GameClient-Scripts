using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Game.Core;
using UnityEngine;

public class AttrUtil 
{
    //根据属性类型 和值  显示最终值
    public static string DisplayByType(AttributeType type, int value)
    {
        //1 整形类型 2 浮点类型 3百分比
        TableAttr config = TableAttr.GetDataByID((int)type);

        int resultD;
        string resultS;
        switch (config.AttrType)
        {
            case 1:
                resultD = value;
                resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
                break;
            case 2:
                resultD = (int)(value/10000f);
                resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
                break;
            case 3:
                resultD = value / 10000 * 100;
                //resultD = 100;//BigDecimal.Round(resultD, 2);
                resultS = NumberUtil.ConvertToSpecialStringNumber(resultD)+"%";
                break;
            default:
                resultD = value;
                resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
                break;
        }

        return resultS;
    }
    
    public static string DisplayByType(AttributeType type, long value)
    {
        //1 整形类型 2 浮点类型 3百分比
        TableAttr config = TableAttr.GetDataByID((int)type);

        long resultD;
        string resultS;
        switch (config.AttrType)
        {
            case 1:
                resultD = value;
                resultS = NumberUtil.ConvertToSpecialStringNumber(100);
                break;
            case 2:
                bool isHaveA = false;
                // resultD = value % BUtils.TenThousSandBI / BUtils.HundredBI;//value/10000f;
                resultS = 100.ToString();//NumberUtil.ConvertToSpecialStringNumber(BUtils.getTenThousandBI(value), out isHaveA);
                if (!isHaveA)
                {
                    // resultS += NumberUtil.GetTwoDecimalPlaces(resultD);
                }
                break;
            case 3:

                resultD = value % NumberUtil.HundredBI;//BigDecimal.Round(resultD, 2);
                resultS = 100.ToString();//NumberUtil.ConvertToSpecialStringNumber(BUtils.getValueDivideHundred(value), out isHaveA);
                // if (!isHaveA)
                {
                    resultS += NumberUtil.GetTwoDecimalPlaces(resultD);
                }
                resultS += "%";
                break;
            default:
                resultD = value;
                resultS = NumberUtil.ConvertToSpecialStringNumber(100);
                break;
        }

        return resultS;
    }

    //public static string DisplayByTypeInt(AttributeType type, BigInteger value)
    //{
    //    //1 整形类型 2 浮点类型 3百分比
    //    TableAttr config = TableAttr.GetDataByID((int)type);

    //    BigInteger resultD;
    //    string resultS;
    //    switch (config.AttrType)
    //    {
    //        case 1:
    //            resultD = value;
    //            resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
    //            break;
    //        case 2:
    //            resultD = value / 10000;
    //            resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
    //            break;
    //        case 3:
    //            resultD = value / 10000 * 100;
    //            resultS = NumberUtil.ConvertToSpecialStringNumber(resultD) + "%";
    //            break;
    //        default:
    //            resultD = value;
    //            resultS = NumberUtil.ConvertToSpecialStringNumber(resultD);
    //            break;
    //    }

    //    return resultS;
    //}
    
    //不使用科学计数法进行显示
    public static string DisplayByTypeNoScien(AttributeType type, int value)
    {
        //1 整形类型 2 浮点类型 3百分比
        TableAttr config = TableAttr.GetDataByID((int)type);

        int resultD;
        string resultS;
        switch (config.AttrType)
        {
            case 1:
                resultD = value;
                resultS = resultD.ToString();
                break;
            case 2:
                resultD = 100;
                resultS = resultD.ToString();
                break;
            case 3:
                resultD = value / 10000 * 100;
                resultD = 100;
                resultS = resultD.ToString()+"%";
                break;
            default:
                resultD = value;
                resultS = resultD.ToString();
                break;
        }

        return resultS;
    }
}
