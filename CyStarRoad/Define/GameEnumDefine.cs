/// <summary>
/// GameEnumDefine.cs  之前在框架中定义的，现在移动到HotFix_Project中，因为HotFix_Project是热更的，GameEnumDefine是静态的，所以GameEnumDefine中定义的枚举不能再HotFix_
/// </summary>

namespace HotFix_Project
{
	//与服务器WebDisConnectCode保持一致
     public enum LoginWebRetResult
     {
         //成功，如果没有特殊成功标记用此代码
         SUCCESS = 0,
         //鉴权失败
         Web_AuthFailed_0006 = 6,
         //版本号不一致
         Web_VersionNotMatch_0012 = 12,
         //特殊的消息信息
         Web_AuthFailed_0015 = 15,
     }
     
	/// <summary>
    /// UI类型  0 1 2 3
    /// </summary>
    public enum UITYPE
    {
		NOFULL = 0,				//非全屏
        FULL = 1,				//全屏
        BLUR = 2,                //带背景虚化(全屏)，功能不可用，暂时屏蔽
		BLURNORMAL = 3,          //不带背景虚化(全屏)
	}
	
	public enum VideoSkipType
	{
		NONE = 0,//不显示跳过按钮
		CLICK,//点击屏幕任意位置之后再显示跳过按钮
		TIMECUTDOWN,//倒计时5s之后再显示跳过按钮
		IMMEDIATELY//直接显示跳过按钮
	}

	// SortingLayers
	public enum SortingLayers
	{
		Defult = 0,
		SortLayer1 = 1,
		SortLayer2 = 2,
		SortLayer3 = 3,
		SortLayer4 = 4
	}
	
	// 游戏资源类型
	public enum GameAssetType
	{
		UI,               // UI资源
		Scene,         // 场景资源
		Effect,         // 特效资源
		SingleSpriteImage, // Image图片资源 ,包括人物头像，怪物头像，物品图标，技能图标，半身像等等任何需要动态加载的图片资源！
		Character,  // 角色资源
		Audio,		// 音频资源
		GameLogicRes,      // 游戏逻辑资源
		Shader,             //Shader资源
		UI_DynamicRes,      //需要动态加载的子界面
		LanguageAssets,      //需要动态加载的语言资源
		Character_VioceMouthData, //角色的声音嘴型相关资源
		UI_Public,      //UI公共资源路径
		HeadFrame,      //HeadFrame资源
		Drawing,        //立绘的Prefab资源路径
		HeadTitle,      //称号的资源
		Tables,        //立绘的Prefab资源路径
		Video,			//视频
		AniPop,
		ScrewJam3D,
		MergeEpoch,
		RLGame,
		Max,
	}
	
	/// <summary>
	/// 赠送体力的状态
	/// </summary>
	public enum GiftPowerType
	{
		/// <summary>
		/// 已送
		/// </summary>
		None=0,
		/// <summary>
		/// 可送
		/// </summary>
		Send=1,
		/// <summary>
		/// 可领取
		/// </summary>
		Receive=2,

	}
	/// <summary>
	/// 人物关系类型
	/// </summary>
	public enum PersonType
	{
		/// <summary>
		/// 陌生人
		/// </summary>

		Stranger,
		/// <summary>
		/// 朋友
		/// </summary>
		Friend,
		/// <summary>
		/// 黑名单
		/// </summary>
		Black,
		/// <summary>
		/// 向我发送好友申请的玩家
		/// </summary>
		RequestFriend,
		/// <summary>
		/// 玩家自己
		/// </summary>
		YouSelf,
		/// <summary>
		/// 跨服玩家
		/// </summary>
		OtherServer
	}
    
	/// <summary>
	/// 红包类型 对应RedEnvelope表的Type字段
	/// </summary>
	public enum RedPacketType
	{
		/// <summary>
		/// 积分红包
		/// </summary>
		Points=0,
		/// <summary>
		/// 公会红包
		/// </summary>
		Union=1,
		/// <summary>
		/// 其他
		/// </summary>
		Other=2,
	}
	/// <summary>
	/// 发送类型 PBRedEnvelopeGrabInfo里的sendType
	/// </summary>
	public enum RedPacketSendType
	{
		/// <summary>
		/// 世界红包
		/// </summary>
		World=1,
		/// <summary>
		/// 公会红包
		/// </summary>
		Union=2,
	}
	
	/// <summary>
	/// MessageBox的弹框类型
	/// </summary>
     public enum BoxType
     {
         BOX_TYPE_TEXT = 0,      //纯文本 两个按钮（确定和取消）
         BOX_TYPE_TEXT_ONE_BTN = 1, //纯文本提示 只有一个按钮
         BOX_TYPE_LIMITNUM = 2,  //有限制数量条件类型
         BOX_TYPE_TextWithChoiceType = 3,  //带有确认的提示
         BOX_TYPE_TITLE_TEXT_ONE_BTN = 4, //带标题的纯文本提示 只有一个按钮，防沉迷弹窗使用
         BOX_TYPE_TEXT_WITH_LINK = 5,    //带超链接的文本提示，用来显示玩家协议
         BOX_TYPE_ADFREE_OR_BUY = 6,    //消耗货币获取和看广告免费获取类
     }
	
	/// <summary>
	/// 服务器状态。
	/// </summary>
	public enum ServerStatus
	{
		Fluent = 1,    // 流畅
		Crowded = 2,   // 拥挤
		Full = 3,      // 爆满
		Offline = 4,   // 未上线
		Maintenance = 5 // 维护
	}
}