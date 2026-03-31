// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PublishConfig.cs
// Time:        2023-03-24 15:03:46
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PublishConfig
// ========================================================================

using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameFramework.Base;
using GameFrameworkEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    /// <summary>
    /// 发布配置。
    /// </summary>
    public class PublishConfig
    {
        // 路径Path
        private static readonly string s_ConfigDefaultPath = "Assets/Scripts/GameFramework/Editor/Config/Publish/Config/publish_{0}_config.json";

        // 产品代号名称
        public string ProductCodeName;
        // 产品发布名称
        public string ProductName;
        
        // 主版本号
        public int MajorVersion;
        // 应用版本，每次递增
        public int AppVersion;
        // 次版本号
        public int MinorVersion;
        // 补丁版本号，每次递增
        public int PatchVersion;
        
        // 资源版本类型
        public string ResModeType;
        // CND地址
        public string ResURL;
        // 默认服务器。
        public string DefaultServer;
        
        // 平台列表。
        public readonly List<PlatformVO> Platforms = new List<PlatformVO>();

        /// <summary>
        /// 构建版本包。
        /// </summary>
        [JsonIgnore]
        public string BuildVersion
        {
            get
            {
                return $"{MajorVersion}.{AppVersion}.{MinorVersion}.{PatchVersion}";
            }
        }
        
        /// <summary>
        /// 游戏版本号。
        /// </summary>
        [JsonIgnore]
        public string GameVersion
        {
            get
            {
                return $"{BuildVersion}.{PatchVersion}";
            }
        }
        
        /// <summary>
        /// 根据平台类型获取平台数据。
        /// </summary>
        /// <param name="platformType"></param>
        /// <returns></returns>
        public PlatformVO GetPlatformByType(PlatformType platformType)
        {
            foreach (PlatformVO platformVo in Platforms)
            {
                if (platformType == platformVo.Name.ToEnum<PlatformType>())
                {
                    return platformVo;
                }
            }

            return null;
        }

        /// <summary>
        /// 更具平台类型和渠道类型获取渠道数据。
        /// </summary>
        /// <param name="platformType"></param>
        /// <param name="channelType"></param>
        /// <returns></returns>
        public ChannelVO GetChannelByType(PlatformType platformType, ChannelType channelType)
        {
            PlatformVO platformVo = GetPlatformByType(platformType);
            if (platformVo != null)
            {
                return platformVo.GetChannelByType(channelType);
            }

            return null;
        }

        /// <summary>
        /// 加载配置。
        /// </summary>
        /// <returns></returns>
        public static PublishConfig Load(string configPath = "")
        {
            if (string.IsNullOrEmpty(configPath))
            {
                configPath = string.Format(s_ConfigDefaultPath, "default");
            }

            return JsonConvert.DeserializeObject<PublishConfig>(File.ReadAllText(configPath, Encoding.UTF8));
        }

        /// <summary>
        /// 加载配置。
        /// </summary>
        /// <param name="configureType"></param>
        /// <returns></returns>
        public static PublishConfig LoadByConfigureType(ConfigureType configureType)
        {
            string configPath = GetConfigPath(configureType);
            if (!File.Exists(configPath))
            {
                Debug.LogErrorFormat("[Res] configureType: {0}, config path is invalid.", configureType);
                return null;
            }
            return JsonConvert.DeserializeObject<PublishConfig>(File.ReadAllText(configPath, Encoding.UTF8));
        }

        /// <summary>
        /// 保存配置。
        /// </summary>
        /// <param name="configPath"></param>
        public void Save(string configPath = "")
        {
            if (string.IsNullOrEmpty(configPath))
            {
                configPath = string.Format(s_ConfigDefaultPath, "default");
            }
            File.WriteAllText(configPath, JsonConvert.SerializeObject(this, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }

        /// <summary>
        /// 保存配置。
        /// </summary>
        /// <param name="configureType"></param>
        public void SaveByConfigureType(ConfigureType configureType)
        {
            string configPath = GetConfigPath(configureType);
            if (!File.Exists(configPath))
            {
                Debug.LogWarning($"[Res] configureType: {configureType}, configPath: {configPath} is invalid.");
                return;
            }
            File.WriteAllText(configPath, JsonConvert.SerializeObject(this, Formatting.Indented), EditorUtility.UTF8WithoutBom);
        }
        
        /// <summary>
        /// 转换为json字符串。
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }

        /// <summary>
        /// 获取配置文件路径。
        /// </summary>
        /// <param name="configureType"></param>
        /// <returns></returns>
        private static string GetConfigPath(ConfigureType configureType)
        {
            return string.Format(s_ConfigDefaultPath, configureType.ToString().ToLower().Trim());
        }
    }

    /// <summary>
    /// 平台配置。
    /// </summary>
    public class PlatformVO
    {
        // 平台名称
        public string Name;
        // 平台对应渠道列表
        public readonly List<ChannelVO> Channels = new List<ChannelVO>();

        public ChannelVO GetChannelByType(ChannelType channelType)
        {
            foreach (ChannelVO channelVo in Channels)
            {
                if (channelType == channelVo.Name.ToEnum<ChannelType>())
                {
                    return channelVo;
                }
            }

            return null;
        }
    }

    /// <summary>
    /// 渠道配置。
    /// </summary>
    public class ChannelVO
    {
        // 渠道描述
        public string Desc;
        // 渠道名称
        public string Name;
        // 格外参数
        public string ExtraParam;
        // 是否需要加固
        public bool IsFortify;
        // 渠道BundleId
        public string BundleId;
        // 是否激活
        public bool IsActive;

        /// <summary>
        /// 根据渠道名称获取渠道类型。
        /// </summary>
        /// <returns></returns>
        public ChannelType GetChannelType()
        {
            return Name.ToEnum<ChannelType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetWeiChatAppId()
        {
            if (ExtraParam.IndexOf(".", StringComparison.Ordinal) > 0)
            {
                return ExtraParam.Split(".")[1];    
            }
            return null;
        }

        /// <summary>
        /// 获取微信上传的私钥key。
        /// </summary>
        /// <returns></returns>
        public string GetWeiChatUploadPrivateKey()
        {
            if (ExtraParam.IndexOf(".", StringComparison.Ordinal) > 0)
            {
                return $"{ExtraParam}.key";
            }
            return null;
        }
        
        /// <summary>
        /// 获取微信代码加固私钥。
        /// </summary>
        /// <returns></returns>
        public string GetWeiChatFortifyIdRSA()
        {
            if (ExtraParam.IndexOf(".", StringComparison.Ordinal) > 0)
            {
                string dirPath = ExtraParam.Substring(0, ExtraParam.LastIndexOf('/'));
                return $"{dirPath}/id_rsa.conf";
            }
            return null;
        }
    }
}
