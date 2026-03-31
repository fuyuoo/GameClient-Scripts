using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

public class ColorUtil
{

    private static Color color1 = new Color(227 / 255f, 227 / 255f, 227 / 255f, 1);//品质白
    private static Color color2 = new Color(123 / 255f, 210 / 255f, 93 / 255f, 1);//品质绿
    private static Color color3 = new Color(60/255f, 152/255f, 218/255f, 1);
    private static Color color4 = new Color(160 / 255f, 96 / 255f, 237 / 255f, 1);
    private static Color color5 = new Color(254 / 255f, 206 / 255f, 83 / 255f, 1);
    private static Color color6 = new Color(253/ 255f, 118 / 255f, 121 / 255f, 1);
    private static Color color7 = new Color(230 / 255f, 192 / 255f, 254/ 255f, 1);

    public static Color color8 = new Color(255 / 255f, 255 / 255f, 255 / 255f, 1); //文字白
    public static Color color9 = new Color(127 / 255f, 206 / 255f, 66/ 255f, 1); //文字绿
    public static Color color10 = new Color(255 / 255f, 61/ 255f, 61 / 255f, 1); //文字红
    public static Color color11 = new Color(128/ 255f, 128/ 255f, 128 / 255f, 1); //灰

    private static string colorStr1 = "FFFFFF";//文字白
    private static string colorStr2 = "7FCE42";//文字绿
    private static string colorStr3 = "FF3D3D";//文字红
    public static Color GetColorByQuality(int qua) {
        Color color= Color.white;
        switch (qua) {
            case 0:
                color = color1;
                break;
            case 1:
                color = color2;
                break;
            case 2:
                color = color3;
                break;
            case 3:
                color = color4;
                break;
            case 4:
                color = color5;
                break;
            case 5:
                color = color6;
                break;
            case 6:
                color = color7;
                break;
        }
        return color;

    }

    public static Color GetTextRedColor()
    {
        return GetColorHex(colorStr3);
    }

    /// <summary>
    ///  设置文本颜色
    /// </summary>
    /// <param name="text"></param>
    /// <param name="str1"></param>
    /// <param name="str2"></param>
    /// <param name="type">1(红/白)   2全白</param>
    public static void SetTextColor(GameText text, string str1, string str2, int type) {
        if (type == 1)
        {
            text.text = "<color=#"+ colorStr3 + ">" + str1 + "</color>" + "<color=#"+ colorStr1 + ">" + "/" + str2 + "</color>";
        }
        else if (type == 2)
        {
            text.text = "<color=#"+ colorStr1 + ">" + str1 + "/" + str2 + "</color>";
        }
    }

    /// <summary>
    ///  设置文本颜色 最后传美术需要的参数
    /// </summary>
    /// <param name="text"></param>
    /// <param name="str1"></param>
    /// <param name="str2"></param>
    /// <param name="type">1(红/白)   2全</param>
    public static void SetTextColor(GameText text, string str1, string str2, int type,string colorStr) {
        if (type == 1)
        {
            text.text = "<color=#"+ colorStr3 + ">" + str1 + "</color>" + "<color=#"+ colorStr + ">" + "/" + str2 + "</color>";
        }
        else if (type == 2)
        {
            text.text = "<color=#"+ colorStr + ">" + str1 + "/" + str2 + "</color>";
        }
    }

    /// <summary>
    /// 获取16进制颜色
    /// </summary>
    /// <param name="hexColor"></param>
    /// <returns></returns>
    public static Color GetColorHex(string hexColor)
    {
        if (string.IsNullOrEmpty(hexColor)) return Color.white;

        Color nowColor;
        ColorUtility.TryParseHtmlString("#" + hexColor, out nowColor);
        return nowColor;
    }
}
