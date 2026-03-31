using System;
using System.Reflection;

namespace HotFix_Project
{
	public abstract class BaseContainer<T> : IBaseContainer where T : new()
	{
		private static T s_Inst;
		
		/// <summary>
		/// 获取该类型的单例对象实例
		/// </summary>
		public static T Inst
		{
			get
			{
				if (null == s_Inst)
				{
					s_Inst = new T();
					GameContainerManager.Push(s_Inst as IBaseContainer);
				}

				return s_Inst;
			}
		}

		public abstract void Init();

		public abstract void Clear();
	}
}