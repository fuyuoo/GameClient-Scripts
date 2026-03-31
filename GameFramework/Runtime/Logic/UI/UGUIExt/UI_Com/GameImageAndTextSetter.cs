using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
namespace GameFramework.Logic
{
	public class GameImageAndTextSetter : MonoBehaviour
	{
		[SerializeField]
		[ShowInInspector]
		private List<GameImage> AllGIs = new List<GameImage>();
		[SerializeField]
		[ShowInInspector]
		private List<GameText> AllGTs = new List<GameText>();

		public void SetImages(Func<String,GameImage,Boolean> imageSetFunc, params String[] imageNames)
		{
			if (imageNames == null || imageSetFunc == null)
			{
				return;
			}
			var minLength = Mathf.Min(AllGIs.Count, imageNames.Length);
			if (minLength <= 0)
			{
				return;
			}
			for (var i = 0; i < minLength; i++)
			{
				imageSetFunc.Invoke(imageNames[i], AllGIs[i]);
			}
		}
		public void SetTexts(params String[] textContents)
		{
			if (textContents == null)
			{
				return;
			}
			var minLength = Mathf.Min(AllGTs.Count, textContents.Length);
			if (minLength <= 0)
			{
				return;
			}
			for (var i = 0; i < minLength; i++)
			{
				AllGTs[i].text = textContents[i];
			}
		}
	}
}
