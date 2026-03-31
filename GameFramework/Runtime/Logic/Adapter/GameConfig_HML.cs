namespace GameFramework.Logic
{
	/// <summary>
	/// 游戏配置结构体，包含高中低三种配置的参数
	/// </summary>
	public struct GameConfig_HML
	{
		/// <summary>
		/// 每帧最多Instantaite几个Prefab
		/// </summary>
		public int InstantaiteCountPerFrame;

		/// <summary>
		/// 异步每帧加载的最大数量
		/// </summary>
		public int AsyncLoadMax;

		/// <summary>
		/// UI destroy之后间隔多久去卸载
		/// </summary>
		public int UI_UnloadTime;

		/// <summary>
		/// 角色destroy之后间隔多久去卸载
		/// </summary>
		public int Character_UnloadTime;

		/// <summary>
		/// Dress destroy之后间隔多久去卸载
		/// </summary>
		public int Dress_UnloadTime;

		/// <summary>
		/// 动态纹理destroy之后间隔多久去卸载
		/// </summary>
		public int SingleSpriteImage_UnloadTime;

		/// <summary>
		/// 动态纹理destroy之后间隔多久去卸载
		/// </summary>
		public int Effect_UnloadTime;

		/// <summary>
		/// 场景destroy之后间隔多久去卸载
		/// </summary>
		public int Scene_UnloadTime;

		/// <summary>
		/// 角色的口型资源destroy之后间隔多久去卸载
		/// </summary>
		public int CharacterVoiceMouth_UnloadTime;

		/// <summary>
		/// 头像资源destroy之后间隔多久去卸载
		/// </summary>
		public int HeadFrame_UnloadTime;

		/// <summary>
		/// 音频资源卸载间隔
		/// </summary>
		public int AudioUnloadTime;

		/// <summary>
		/// 其他資源destroy之后间隔多久去卸载
		/// </summary>
		public int Other_UnloadTime;

		/// <summary>
		/// Character资源卸载队列最大数量(超过后强制卸载) 场景 1 宠物 3 龙14 场景里面的怪的种类 10 角色 1 武器
		/// </summary>
		public int CharacterUnloadListMax;

		/// <summary>
		/// Scene资源卸载队列最大数量(超过后强制卸载)
		/// </summary>
		public int SceneUnloadListMax;

		/// <summary>
		/// 立绘资源卸载队列最大数量(超过后强制卸载)
		/// </summary>
		public int DrawUnloadListMax;

		/// <summary>
		/// 最大分辨率X
		/// </summary>
		public int MaxResolutionSize_X;

		/// <summary>
		/// 最大分辨率Y
		/// </summary>
		public int MaxResolutionSize_Y;

		/// <summary>
		/// 低分辨率X
		/// </summary>
		public int LowResolutionSize_X;

		/// <summary>
		/// 低分辨率Y
		/// </summary>
		public int LowResolutionSize_Y;

		/// <summary>
		/// UI缓存大小
		/// </summary>
		public int CacheUISize;

		/// <summary>
		/// 每帧创建掉落数量
		/// </summary>
		public int FreamCreateDropNum;
	}
}