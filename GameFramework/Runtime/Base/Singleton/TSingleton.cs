namespace GameFramework.Base
{
	public abstract class TSingleton<T> where T : TSingleton<T>, new()
	{
		private static T s_Inst;

		/// <summary>
		/// 是否存在单例实例
		/// </summary>
		public static bool HaveInst => Inst != null;

		/// <summary>
		/// 获取该类型的单例对象实例
		/// </summary>
		public static T Inst
		{
			get
			{
				if (s_Inst == null)
				{
					s_Inst = new T();
				}
				return s_Inst;
			}
			// TODO set to null
		}
		
		public virtual void Init()
		{
		}

		public virtual void Clear()
		{
		}
	}
}
