// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    PlayerPrefsPreferencesFactory.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: PlayerPrefsPreferencesFactory
// ========================================================================

namespace GameFramework.Core
{
	public class PlayerPrefsPreferencesFactory : AbstractFactory
	{
		/// <summary>
		/// 构造函数。
		/// </summary>
		public PlayerPrefsPreferencesFactory() : this(null, null)
		{
		}

		/// <summary>
		/// 构造函数。
		/// </summary>
		/// <param name="serializer"></param>
		public PlayerPrefsPreferencesFactory(ISerializer serializer) : this(serializer, null)
		{
		}

		/// <summary>
		/// 构造函数。
		/// </summary>
		/// <param name="serializer"></param>
		/// <param name="encryptor"></param>
		public PlayerPrefsPreferencesFactory(ISerializer serializer, IEncryptor encryptor) : base(serializer, encryptor)
		{
		}

		/// <summary>
		/// 创建缓存存储对象。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public override Preferences Create(string name)
		{
			return new PlayerPrefsPreferences(name, this.Serializer, this.Encryptor);
		}
	}
}