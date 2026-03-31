using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
namespace GameFramework.Logic
{
	public class GameBaseStructGetterSetter : MonoBehaviour
	{
		[SerializeField]
		[ShowInInspector]
		private List<String> AllStrings = new List<String>();

		public String GetString(Int32 index)
		{
			if(AllStrings.Count > index)
			{
				return AllStrings[index];
			}
			return null;
		}
		public void SetString(Int32 index, String str)
		{
			if (index >= 0 && index < AllStrings.Count)
			{
				AllStrings[index] = str ?? string.Empty; // 防止null赋值
			}
			else
			{
				Debug.LogWarning($"Index {index} is out of range for list with count {AllStrings.Count}");
			}
		}
		public Int32 GetStringCount()
		{
			return AllStrings.Count;
		}
	}
}
