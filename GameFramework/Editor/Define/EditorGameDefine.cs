using System;

namespace GameFrameworkEditor
{
	public static class EditorGameDefine
	{
		/// <summary>
		/// 构建工作空间, 当前区分不同平台。
		/// </summary>
#if UNITY_EDITOR_WIN
		public static readonly string BuildWorkPath = "D:/publish/web/work/";
#else
        public static readonly string BuildWorkPath = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/publish/web/work/";
#endif
	}
}