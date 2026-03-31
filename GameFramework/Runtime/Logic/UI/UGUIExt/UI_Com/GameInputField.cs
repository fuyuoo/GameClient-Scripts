using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameInputField")]
    public class GameInputField : TMP_InputField
    {
        List<string> patterns = new List<string>();
        /// <summary>
        /// 过滤
        /// </summary>
        List<string> filter = new List<string>();
        #region ======= 编辑器Editor下的脚本 =========
#if UNITY_EDITOR
        protected sealed override void Reset()
        {
            base.Reset();
            if (!Application.isPlaying)
                OnInitOver();
        }

        // 组件初始化完毕的回调，这里处理需要的操作，以及属性设置！
        private void OnInitOver()
        {
            transition = Transition.None;
            Navigation temp = new Navigation();
            temp.mode = Navigation.Mode.None;
            navigation = temp;
        }
#endif
        protected sealed override void Awake()
        {
            string[] regx = GetTableUnicodeRegex().Split("|");
            string[] unregx = GetTableUnicodeUnRegex().Split("|");

            // 1. 定义变量：基础范围（需要保留的Unicode范围）
            string baseRange = @"\u2122-\u32FF"; // 对应[\u2122-\u32FF]

            // 2. 定义变量：需要排除的字符（多个字符用逗号分隔）
            string excludedChars = ""; // 需要排除的特殊字符
            for (int i = 0; i < unregx.Length; i++)
            {
                if (i == unregx.Length - 1)
                {
                    excludedChars = excludedChars + unregx[i] ;
                }
                else 
                {
                    excludedChars = excludedChars + unregx[i] + ",";
                }
            }
            // 3. 动态拼接正则表达式：[base_range-[excluded_chars]]
            // 注意：排除字符需用[]包裹，避免与基础范围的-混淆
            string pattern = $@"[{baseRange}-[{excludedChars}]]";

            string addChars = ""; // 需要增加的特殊字符
            for (int i = 0; i < regx.Length; i++)
            {
                if (i == regx.Length - 1)
                {
                    addChars = addChars + regx[i];
                }
                else
                {
                    addChars = addChars + regx[i] + ",";
                }
            }
            string patternAdd = $@"[{addChars}]";

            patterns.Add(@"\p{Cs}");
            patterns.Add(pattern);
            patterns.Add(patternAdd);

            filter.Add(@"[\u31C0-\u31E3]");//笔画范围
        }
        protected sealed override void Start()
        {
            base.Start();
            this.onEndEdit.AddListener((param) => { OnInputYEmotionChange(param); });
        }
        private void OnInputYEmotionChange(string str)
        {
            //GameLog.LogError("==================2===================     " + str);
            //bool isFilter = false;
            //for (int i = 0; i < filter.Count; i++)
            //{
            //    Match match = Regex.Match(str, filter[i]);
            //    Debug.LogError(match.Value);
            //    if (match.Value != "")
            //    {
            //        isFilter = true;
            //        break;
            //    }
            //}
            //Debug.LogError(isFilter);

            for (int i = 0; i < patterns.Count; i++)
            {
                str = Regex.Replace(str, patterns[i], "");//屏蔽emotion
            }
            //GameLog.LogError("==================3===================     " + str);
            //string result = System.Text.RegularExpressions.Regex.Replace(str, @"\p{Cs}", "");//屏蔽emotion
            this.text = str;
        }

        private string GetTableUnicodeUnRegex() 
        {
            if (!Application.isPlaying)
                return string.Empty;
            string unregx = HotfixUtils.Inst.GetTableUnicodeRegex(100001);
            return unregx;
        }

        private string GetTableUnicodeRegex()
        {
            if (!Application.isPlaying)
                return string.Empty;
            string regx = HotfixUtils.Inst.GetTableUnicodeRegex(100002);
            return regx;
        }



        #region 字符串转为UniCode码字符串
        /// <summary>  
        /// 字符串转为UniCode码字符串  
        /// </summary>  
        /// <param name="s"></param>  
        /// <returns></returns>  
        public static string StringToUnicode(string s)
        {
            char[] charbuffers = s.ToCharArray();
            byte[] buffer;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < charbuffers.Length; i++)
            {
                buffer = System.Text.Encoding.Unicode.GetBytes(charbuffers[i].ToString());
                sb.Append(String.Format("\\u{0:X2}{1:X2}", buffer[1], buffer[0]));
            }
            return sb.ToString();
        }

        /// <summary>  
        /// Unicode字符串转为正常字符串  
        /// </summary>  
        /// <param name="srcText"></param>  
        /// <returns></returns>  
        public static string UnicodeToString(string srcText)
        {
            if (string.IsNullOrEmpty(srcText) || srcText.Length % 6 != 0)
                return srcText;
            
            string dst = "";
            string src = srcText;
            int len = srcText.Length / 6;
            for (int i = 0; i <= len - 1; i++)
            {
                string str = "";
                str = src.Substring(0, 6).Substring(2);
                src = src.Substring(6);
                byte[] bytes = new byte[2];
                bytes[1] = byte.Parse(int.Parse(str.Substring(0, 2), NumberStyles.HexNumber).ToString());
                bytes[0] = byte.Parse(int.Parse(str.Substring(2, 2), NumberStyles.HexNumber).ToString());
                dst += Encoding.Unicode.GetString(bytes);
            }
            return dst;
        }
        #endregion
        #endregion
    }
}
