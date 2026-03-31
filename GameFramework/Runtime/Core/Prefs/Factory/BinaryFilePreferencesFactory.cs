// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    BinaryFilePreferencesFactory.cs
// Time:        2021-12-27 20:36:32
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: BinaryFilePreferencesFactory
// ========================================================================

namespace GameFramework.Core
{
	public class BinaryFilePreferencesFactory : AbstractFactory
	{
		/// <summary>
		/// 构造函数。
		/// </summary>
		public BinaryFilePreferencesFactory() : base(null, null)
		{
		}

		/// <summary>
		/// 构造函数。
		/// </summary>
		/// <param name="serializer"></param>
		public BinaryFilePreferencesFactory(ISerializer serializer) : base(serializer, null)
		{
		}

		/// <summary>
		/// 构造函数。
		/// </summary>
		/// <param name="serializer"></param>
		/// <param name="encryptor"></param>
		public BinaryFilePreferencesFactory(ISerializer serializer, IEncryptor encryptor) : base(serializer, encryptor)
		{
		}

		/// <summary>
		/// 创建一个二进制引用构造器。
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public override Preferences Create(string name)
		{
			return new BinaryFilePreferences(name, this.Serializer, this.Encryptor);
		}
	}
}