using UnityEngine;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine.Pool;

namespace GameFramework.Logic
{
#if UNITY_EDITOR
	public partial class GameUIAnimPlayer : MonoBehaviour
	{
		[PropertyOrder(-20)]
		[ButtonGroup("FirstLine")]
		[HideInEditorMode]
		[ShowIf("EnableAnimation_In")]
		[Button("播放进入动画", ButtonSizes.Medium)]
		private void EditorPlayAnimationsIn()
		{
			//GameLog.LogError("播放进入动画");
			ForbidINAndLoopOnSameGAE();
			PlayAnimation(PlayAnimationType.In);
		}
		[PropertyOrder(-15)]
		[ButtonGroup("FirstLine")]
		[HideInEditorMode]
		[ShowIf("EnableAnimation_Out")]
		[Button("播放退出动画", ButtonSizes.Medium)]
		private void EditorPlayAnimationsOut()
		{
			//GameLog.LogError("播放退出动画");
			ForbidINAndLoopOnSameGAE();
			PlayAnimation(PlayAnimationType.Out);
		}
		[PropertyOrder(-10)]
		[ButtonGroup("SecondLine")]
		[HideInEditorMode]
		[ShowIf("EnableAnimation_Loop")]
		[Button("播放循环动画", ButtonSizes.Medium)]
		private void EditorPlayAnimationsLoop()
		{
			//GameLog.LogError("播放循环动画");
			ForbidINAndLoopOnSameGAE();
			PlayAnimation(PlayAnimationType.Loop);
		}
		[PropertyOrder(-5)]
		[ButtonGroup("ThirdLine")]
		[HideInEditorMode]
		[Button("停止动画", ButtonSizes.Medium)]
		private void EditorPlayAnimationsStop()
		{
			//GameLog.LogError("停止动画");
			StopAllAnimationAndAction();
		}
		[PropertyOrder(-4)]
		[ButtonGroup("ThirdLine")]
		[HideInEditorMode]
		[Button("暂停动画", ButtonSizes.Medium)]
		private void EditorPauseAnimationsStop()
		{
			//GameLog.LogError("停止动画");
			PauseAnimationsIn();
			PauseAnimationsLoop();
			PauseAnimationsOut();
		}
		[PropertyOrder(0)]
		//[ButtonGroup("")]
		[HideInPlayMode]
		[ShowIf("NoAutoPopulateToGameUIAnimPlayer", false)]
		[Button("现在*不会*被上级GameUIAnimPlayer自动填充", ButtonSizes.Large)]
		private void AutoPopulateValue1()
		{
			FlipAutoPopulateValue();
		}
		[PropertyOrder(1)]
		//[ButtonGroup("")]
		[HideInPlayMode]
		[HideIf("NoAutoPopulateToGameUIAnimPlayer", false)]
		[Button("现在*会*被上级GameUIAnimPlayer自动填充", ButtonSizes.Large)]
		private void AutoPopulateValue2()
		{
			FlipAutoPopulateValue();
		}
		private void FlipAutoPopulateValue()
		{
			NoAutoPopulateToGameUIAnimPlayer = !NoAutoPopulateToGameUIAnimPlayer;
		}
		[PropertyOrder(1000)]
		[ButtonGroup]
		[HideInPlayMode]
		[DisableInPlayMode]
		[Button("编辑器模式下自动填充动画数据(GameUIAnimationElement)", ButtonSizes.Large)]
		private void EditorFillAnimationInfos()
		{
			GameLog.Info("<color=#0000FFFF>编辑器模式下自动填充动画数据开始</color>");
			Boolean hasAnimationIn = false;
			Boolean hasAnimationOut = false;
			Boolean hasAnimationLoop = false;
			{
// 				if(gameObject.GetComponent<GameUIAnimationElement>() != null)
// 				{
// 					GameLog.LogError("This GameObject cannot Add Component <GameUIAnimationElement>", gameObject);
// 				}
				GameUIAnimationElements_In.Clear();
				GameUIAnimationElements_Out.Clear();
				GameUIAnimationElements_Loop.Clear();
				var list = ListPool<GameUIAnimationElement>.Get();
				FillSelfAnims(list);
				foreach (var e in list)
				{
					var bFound = false;
					if(e.AreInAnimationsEnabled)
					{
						GameUIAnimationElements_In.Add(e);
						bFound = true;
					}
					if (e.AreOutAnimationsEnabled)
					{
						GameUIAnimationElements_Out.Add(e);
						bFound = true;
					}
					if (e.AreLoopAnimationsEnabled)
					{
						GameUIAnimationElements_Loop.Add(e);
						bFound = true;
					}

					if (bFound)
					{
						GameLog.LogWarning("Found <color=#FF0000FF>GameUIAnimationElement</color>:" + e.gameObject.name, e.gameObject);
					}
					else
					{
						GameLog.LogError("Found <color=#FF0000FF>GameUIAnimationElement</color> But <color=#FF0000FF>no Animation Enable:</color>" + e.gameObject.name, e.gameObject);
					}
				}
				ListPool<GameUIAnimationElement>.Release(list);
				
			}
			{
				GameUIAnimPlayers_In.Clear();
				GameUIAnimPlayers_Out.Clear();
				GameUIAnimPlayers_Loop.Clear();
				var list = ListPool<GameUIAnimPlayer>.Get();
				FillChildrenGUAPAnims(list);
				foreach (var e in list)
				{
					var bFound = false;
					if (e.EnableAnimation_In)
					{
						GameUIAnimPlayers_In.Add(e);
						bFound = true;
					}
					if (e.EnableAnimation_Out)
					{
						GameUIAnimPlayers_Out.Add(e);
						bFound = true;
					}
					if (e.EnableAnimation_Loop)
					{
						GameUIAnimPlayers_Loop.Add(e);
						bFound = true;
					}
					if (bFound)
					{
						GameLog.LogWarning("Found <color=#FF0000FF>GameUIAnimPlayer</color>:" + e.gameObject.name, e.gameObject);
					}
					else
					{
						GameLog.LogError("Found <color=#FF0000FF>GameUIAnimPlayer</color> But <color=#FF0000FF>no Animation Enable</color>:" + e.gameObject.name, e.gameObject);
					}
				}
				ListPool<GameUIAnimPlayer>.Release(list);
			}
			{
// 				if (gameObject.GetComponent<Animation>() != null)
// 				{
// 					GameLog.LogError("This GameObject cannot Add Component <Animation>", gameObject);
// 				}
				var list = ListPool<Animation>.Get();
				FillSelfAnims(list);
				foreach (var e in list)
				{
					GameLog.LogWarning("Found <color=#FF0000FF>Animation</color>:" + e.gameObject.name);
				}
				ListPool<Animation>.Release(list);
			}

			{
// 				if (gameObject.GetComponent<GameUIParticalLoader>() != null)
// 				{
// 					GameLog.LogError("This GameObject cannot Add Component <GameUIParticalLoader>", gameObject);
// 				}
				var list = ListPool<GameUIParticalLoader>.Get();
				FillSelfAnims(list);
				foreach (var e in list)
				{
					GameLog.LogWarning("Found <color=#FF0000FF>GameUIParticalLoader</color>:" + e.gameObject.name, e.gameObject);
				}
				ListPool<GameUIParticalLoader>.Release(list);
			}
			{
				var list = ListPool<GameUIParticalLoader_V2>.Get();
				FillSelfAnims(list);
				foreach (var e in list)
				{
					GameLog.LogWarning("Found <color=#FF0000FF>GameUIParticalLoader_V2</color>:" + e.gameObject.name, e.gameObject);
				}
				ListPool<GameUIParticalLoader_V2>.Release(list);
			}
			{
// 				if (gameObject.GetComponent<ParticleSystem>() != null)
// 				{
// 					GameLog.LogError("This GameObject cannot Add Component <ParticleSystem>", gameObject);
// 				}
				var list = ListPool<ParticleSystem>.Get();
				FillSelfAnims(list);
				foreach (var e in list)
				{
					GameLog.LogWarning("Found <color=#FF0000FF>ParticleSystem</color>:" + e.gameObject.name, e.gameObject);
				}
				ListPool<ParticleSystem>.Release(list);
			}

			Int32 inCount = 0,outCount = 0,loopCount = 0;

			inCount += GameUIAnimationElements_In.Count;
			outCount += GameUIAnimationElements_Out.Count;
			loopCount += GameUIAnimationElements_Loop.Count;
			//hasAnimationIn |= GameUIAnimationElements_In.Count > 0;
			//hasAnimationOut |= GameUIAnimationElements_Out.Count > 0;
			//hasAnimationLoop |= GameUIAnimationElements_Loop.Count > 0;

			inCount += GameUIAnimPlayers_In.Count;
			outCount += GameUIAnimPlayers_Out.Count;
			loopCount += GameUIAnimPlayers_Loop.Count;
			//hasAnimationIn |= GameUIAnimPlayers_In.Count > 0;
			//hasAnimationOut |= GameUIAnimPlayers_Out.Count > 0;
			//hasAnimationLoop |= GameUIAnimPlayers_Loop.Count > 0;

			inCount += UnityAnimations_In.Count;
			outCount += UnityAnimations_Out.Count;
			loopCount += UnityAnimations_Loop.Count;
			//hasAnimationIn |= UnityAnimations_In.Count > 0;
			//hasAnimationOut |= UnityAnimations_Out.Count > 0;
			//hasAnimationLoop |= UnityAnimations_Loop.Count > 0;

			inCount += GameUIParticalLoaders_In.Count;
			outCount += GameUIParticalLoaders_Out.Count;
			loopCount += GameUIParticalLoaders_Loop.Count;
			//hasAnimationIn |= GameUIParticalLoaders_In.Count > 0;
			//hasAnimationOut |= GameUIParticalLoaders_Out.Count > 0;
			//hasAnimationLoop |= GameUIParticalLoaders_Loop.Count > 0;


			inCount += GameUIParticalLoader_V2s_In.Count;
			outCount += GameUIParticalLoader_V2s_Out.Count;
			loopCount += GameUIParticalLoader_V2s_Loop.Count;

			inCount += ParticleSystems_In.Count;
			outCount += ParticleSystems_Out.Count;
			loopCount += ParticleSystems_Loop.Count;
			//hasAnimationIn |= ParticleSystems_In.Count > 0;
			//hasAnimationOut |= ParticleSystems_Out.Count > 0;
			//hasAnimationLoop |= ParticleSystems_Loop.Count > 0;

			hasAnimationIn = inCount > 0;
			hasAnimationOut = outCount > 0;
			hasAnimationLoop = loopCount > 0;

			if (EnableAnimation_In ^ hasAnimationIn)
			{
				GameLog.LogError("动画启动状态与 <color=red>进入</color> 动画列表的数量不一致");
			}
			if (EnableAnimation_Out ^ hasAnimationOut)
			{
				GameLog.LogError("动画启动状态与 <color=red>退出</color> 动画列表的数量不一致");
			}
			if (EnableAnimation_Loop ^ hasAnimationLoop)
			{
				GameLog.LogError("动画启动状态与 <color=red>循环</color> 动画列表的数量不一致");
			}

    		GameLog.Info("自动填充完成！！！" +
					"	进入动画数量:<color=red>" + inCount + "</color>"+
					"	退出动画数量:<color=red>" + outCount + "</color>" +
					"	循环动画数量:<color=red>" + loopCount + "</color>"
    					);
			GameLog.Info("<color=#0000FFFF>编辑器模式下自动填充动画数据结束</color>");
		}

		private void FillChildrenGUAPAnims(List<GameUIAnimPlayer> list)
		{
			gameObject.GetComponentsInChildren(true, list);
			list.Remove(this);
			//把GameUIAnimPlayer类型的子节点的节点排除掉
			if (list.Count > 0)
			{
				var listChild = ListPool<GameUIAnimPlayer>.Get();
				gameObject.GetComponentsInChildren(true, listChild);
				listChild.Remove(this);
				foreach (var child in listChild)
				{
					var listChildCom = ListPool<GameUIAnimPlayer>.Get();
					child.GetComponentsInChildren(true, listChildCom);
					if(!child.NoAutoPopulateToGameUIAnimPlayer)
					{
						listChildCom.Remove(child);
					}
					foreach (var com in listChildCom)
					{
						if (list.Contains(com))
						{
							list.Remove(com);
						}
					}
					ListPool<GameUIAnimPlayer>.Release(listChildCom);
				}
				ListPool<GameUIAnimPlayer>.Release(listChild);
			}
		}
		private void FillSelfAnims<T>(List<T> list) where T : Component
		{
			if(typeof(T) == typeof(GameUIAnimPlayer))
			{
				GameLog.LogError("Do not use this method, use [FillChildrenGUAPAnims]");
				return;
			}
			gameObject.GetComponentsInChildren(true, list);
			//把GameUIAnimPlayer类型的子节点的节点排除掉
			if (list.Count > 0)
			{
				var listChild = ListPool<GameUIAnimPlayer>.Get();
				gameObject.GetComponentsInChildren(true, listChild);
				listChild.Remove(this);
				foreach (var child in listChild)
				{
					var listChildCom = ListPool<T>.Get();
					child.GetComponentsInChildren(true, listChildCom);
					foreach (var com in listChildCom)
					{
						if (list.Contains(com))
						{
							list.Remove(com);
						}
					}
					ListPool<T>.Release(listChildCom);
				}
				ListPool<GameUIAnimPlayer>.Release(listChild);
			}
		}


		/// <summary>
		/// GameUIAnimationElement同时有In和Loop动画的时候问题太多了，不想改了，所以不允许这俩同时存在
		/// </summary>
		public void ForbidINAndLoopOnSameGAE()
		{
			if(!EnableAnimation_In || !EnableAnimation_Loop || 
				GameUIAnimationElements_In.Count <= 0 ||
				GameUIAnimationElements_Loop.Count <= 0)
			{
				return;
			}
			var list = new List<GameObject>();
			foreach(var gae in GameUIAnimationElements_In)
			{
				if(gae != null && gae.gameObject != null)
				{
					if(!list.Contains(gae.gameObject))
					{
						list.Add(gae.gameObject);
					}
				}
			}
			var bFind = false;
			foreach (var gae in GameUIAnimationElements_Loop)
			{
				if (gae != null && gae.gameObject != null)
				{
					if (list.Contains(gae.gameObject))
					{
						bFind = true;
						UnityEditor.EditorUtility.DisplayDialog("发现GameUIAnimationElement同时存在In与Loop动画",
							"由于本逻辑脚本<GameUIAnimPlayer>不允许同时存在In与Loop动画，所以弹出本对话框\n" +
							"请删对应GameObject下的In或者Loop动画\n" +
							"更详细信息请看错误日志\n" +
							gae.gameObject.name + ",Hash:" + gae.gameObject.GetHashCode(),
							"确定");
						GameLog.LogError(gae.gameObject.name + " 不允许同时存在In与Loop动画 ", gae.gameObject);
					}
				}
			}
			if (bFind)
			{
				throw new System.Exception("ForbidImAndLoopOnSameGAE: forbid 'In' and 'Loop' Animation in same GameUIAnimationElement");
			}
		}
	}
#endif
}
