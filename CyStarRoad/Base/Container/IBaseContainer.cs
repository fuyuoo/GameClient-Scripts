using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace HotFix_Project
{
	public interface IBaseContainer
	{
		/// <summary>
		/// 初始化数据
		/// </summary>
		void Init();
		/// <summary>
		/// 数据清空
		/// </summary>
		void Clear();
	}
}
