// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    AppBuilderResult.cs
// Time:        2022-03-01 13:14:25
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v1.0.0
// Description: AppBuilderResult 构建结果
// ========================================================================

using UnityEditor.Build.Reporting;

namespace GameFrameworkEditor
{
	public class AppBuilderResult
	{
		private readonly bool m_IsSuccess;
		private readonly string m_Message;
		private readonly object m_Report;
		
		public bool IsSuccess => m_IsSuccess;
		public string Message => m_Message;
		public BuildReport Report => (BuildReport)m_Report;

		public AppBuilderResult(bool isSuccess)
		{
			m_IsSuccess = isSuccess;
		}
		
		public AppBuilderResult(bool isSuccess, string message)
		{
			m_IsSuccess = isSuccess;
			m_Message = message;
		}
        
		public AppBuilderResult(bool isSuccess, string message, object report)
		{
			m_IsSuccess = isSuccess;
			m_Message = message;
			m_Report = report;
		}
	}
}