using System.Collections.Generic;

namespace GameFramework.Base
{
	/// <summary>
	/// 资源补丁文件信息。
	/// </summary>
	public class ResFileInfo
	{
		public string Path;
		public long Length;
		public string Md5;

		public string GetRealPath()
		{
			return $"{Path}_{Md5}{GDef.BundleSuffix}";
		}
	}
	
	/// <summary>
	/// 资源信息文件配置。
	/// </summary>
	public class ResInfoConfig
	{
		/// <summary>
		/// 资源版本号。
		/// </summary>
		public int ResVersion
		{
			get;
			set;
		}

		/// <summary>
		/// 应用版本号。
		/// </summary>
		public int AppVersion
		{
			get;
			set;
		}

		/// <summary>
		/// 资源补丁列表。
		/// </summary>
		public readonly List<ResFileInfo> ResInfoList = new List<ResFileInfo>();
		
		/// <summary>
		/// 获取资源补丁数量。
		/// </summary>
		/// <returns></returns>
		public int GetCount()
		{
			return ResInfoList.Count;
		}
	}
}