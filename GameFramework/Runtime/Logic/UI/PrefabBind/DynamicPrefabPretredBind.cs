using GameFramework.Logic;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace GameFramework.Logic
{

	public class DynamicPrefabPretredBind : MonoBehaviour
	{
		[FormerlySerializedAs("gameUIParticalLoaders")]
		public GameUIParticalLoader[] gameUIParticleLoaders = new GameUIParticalLoader[0];

		[FormerlySerializedAs("gameUIParticalLoader_v2s")]
		public GameUIParticalLoader_V2[] gameUIParticleLoader_V2s = new GameUIParticalLoader_V2[0];

		public Animation[] animations = new Animation[0];

		public GameObject SpineObj;
		public int CharactorId;

		private void Start()
		{
			// TableCharacterLoadData characterLoadData = TableCharacterLoadData.GetDataByID(CharactorId);
			// if(null != characterLoadData && null != SpineObj)
			// {
			// 	HotfixUtils.Inst.LoadCharacterAsync(SpineObj, characterLoadData, false);
			// }
		}

		#region 设置场景的动画特效SpriteMask信息

		public void SetParticleAndAnimationState(bool showParticle = true, bool showAnimaion = true,
				bool visibleInsideMask = false)
		{
			for (int i = 0; i < gameUIParticleLoaders.Length; i++)
			{
				if (!showParticle)
					gameUIParticleLoaders[i].enabled = false;
				if (showParticle && visibleInsideMask)
					gameUIParticleLoaders[i].gameSortingElement.maskInteraction =
							SpriteMaskInteraction.VisibleInsideMask;
			}

			for (int i = 0; i < gameUIParticleLoader_V2s.Length; i++)
			{
				if (!showParticle)
					gameUIParticleLoader_V2s[i].enabled = false;
				if (showParticle && visibleInsideMask)
					gameUIParticleLoader_V2s[i].maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
			}

			if (!showAnimaion)
			{
				for (int i = 0; i < animations.Length; i++)
				{
					animations[i].enabled = false;
				}
			}
		}

		#endregion

		#region 设置场景的SpriteMask信息

		public void SetParticleSpriteMaskInteraction(bool visibleInsideMask = false)
		{
			for (int i = 0; i < gameUIParticleLoaders.Length; i++)
			{
				gameUIParticleLoaders[i].gameSortingElement.maskInteraction = visibleInsideMask
						? SpriteMaskInteraction.VisibleInsideMask
						: SpriteMaskInteraction.None;
			}

			for (int i = 0; i < gameUIParticleLoader_V2s.Length; i++)
			{
				gameUIParticleLoader_V2s[i].maskInteraction = visibleInsideMask
						? SpriteMaskInteraction.VisibleInsideMask
						: SpriteMaskInteraction.None;
			}
		}

		#endregion

		#region 设置场景的层级sortingOrderStep

		public void SetPartileOrder(int orderStep)
		{
			for (int i = 0; i < gameUIParticleLoaders.Length; i++)
			{
				gameUIParticleLoaders[i].gameSortingElement.sortingOrderStep = orderStep;
			}

			for (int i = 0; i < gameUIParticleLoader_V2s.Length; i++)
			{
				gameUIParticleLoader_V2s[i].sortingOrderStep = orderStep;
			}
		}

		#endregion
	}
}