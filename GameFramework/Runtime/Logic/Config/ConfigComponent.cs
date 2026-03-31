// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ConfigBehaviour.cs
// Time:        2022-05-19 17:01:04
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     V1.0.0
// Description: ConfigBehaviour
// ========================================================================

using GameFramework.Base;
using LitJson;
using UnityEngine;

namespace GameFramework.Logic
{
    public class ConfigComponent : MonoSingleton<ConfigComponent>
    {
        [SerializeField]
        private TextAsset m_DefaultConfig;
        [SerializeField]
        private TextAsset m_LocalConfig;

        public TextAsset DefaultConfig => m_DefaultConfig;
        public TextAsset LocalConfig => m_LocalConfig;

        protected override void OnInit()
        {
            base.OnInit();
            if (m_LocalConfig != null)
            {
                InitLocal(m_LocalConfig);
            }
        }
        
        /// <summary>
        /// 初始化内置国际化。
        /// </summary>
        /// <param name="textAsset"></param>
        private void InitLocal(TextAsset textAsset)
        {
            if (!textAsset)
            {
                return;
            }
            string jsonStr = textAsset.text;
            JsonData jsonData = JsonMapper.ToObject(jsonStr);
            string systemKey = SystemLanguage.Chinese.ToString();
            if (!jsonData.ContainsKey(systemKey))
            {
                systemKey = SystemLanguage.ChineseSimplified.ToString();
            }
            JsonData langJsonDataArr = jsonData[systemKey];
            foreach (JsonData langJsonData in langJsonDataArr)
            {
                int key = (int)langJsonData["Key"];
                string val = (string)langJsonData["Val"];
                ConfigLocalDefault.LangDict[key] = val;
            }
        }
    }
}


