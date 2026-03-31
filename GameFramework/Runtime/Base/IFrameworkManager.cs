namespace GameFramework.Base
{
	public interface IFrameworkManager
	{
		/// <summary>
		/// 系统状态。
		/// </summary>
		SystemState State
		{
			get;
			set;
		}

		/// <summary>
		/// 初始化。
		/// </summary>
		void Init();

		/// <summary>
		/// 更新。
		/// </summary>
		/// <param name="deltaTime"></param>
		/// <param name="unscaledDeltaTime"></param>
		void Update(float deltaTime, float unscaledDeltaTime);

		/// <summary>
		/// 清理。
		/// </summary>
		void Clear();
	}
}
