// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    VerConfig.cs
// Tag:         应用配置
// Time:        2025-04-21 11:31:07
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: VerConfig 版本配置文件，仅仅在前端控制热更新时才有用。
// ========================================================================

using LitJson;
using System;

namespace GameFramework.Base
{
	public class VerConfig
	{
		/// <summary>
		/// 主版本号。
		/// </summary>
		public int MajorVersion { get; set; }

		/// <summary>
		/// 应用版本号，递增。
		/// </summary>
		public int AppVersion { get; set; }

		/// <summary>
		/// 次版本号。
		/// </summary>
		public int MinorVersion { get; set; }

		/// <summary>
		/// 补丁版本号。
		/// </summary>
		public int PatchVersion { get; set; }
		
		/// <summary>
		/// 重写父类 ToString() 方法，返回 Json 字符串。
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
            try
            {
                return JsonMapper.ToJson(this);
            }
            catch (Exception ex)
            {
                // 记录日志或返回默认值
                return $"{{\"error\": \"Failed to serialize VerConfig: {{ex.Message}}\"}}";
            }
		}
	}
}