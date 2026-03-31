using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Base62Cy
{
    private const int DigitNum = 62;

    private static char[] BASE62_CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();

    public static string encode(long num)
    {
        StringBuilder sb = new StringBuilder();
        do
        {
            sb.Append(BASE62_CHARS[(int)(num % DigitNum)]);
            num /= DigitNum;
        } while (num > 0);

        string reData = sb.ToString();
        char[] charTmp = reData.ToCharArray();
        Array.Reverse(charTmp);
        return new string(charTmp);
    }

    public static long decode(string str)
    {
        long num = 0;
        if (!string.IsNullOrEmpty(str))
        {
            char[] charTmp = str.ToCharArray();
            for (int i = 0; i < charTmp.Length; i++)
            {
                num = num * DigitNum + indexOf(BASE62_CHARS, charTmp[i]);
            }
        }
        return num;
    }

    private static int indexOf(char[] arr, char c)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == c)
            {
                return i;
            }
        }
        return -1;
    }
}
