using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;
using Sirenix.OdinInspector;
namespace GameFramework.Logic
{
	/// <summary>
	/// 游戏UI动画播放器
	/// </summary>
	public partial class GameUIAnimPlayer : MonoBehaviour
	{
		/// <summary>
		/// 播放动画类型
		/// </summary>
		public enum PlayAnimationType
		{
			None,
			In,
			Loop,
			Out,
		}
		private class GameUIAnimPlayerTimeActionDataTime : GameUIAnimPlayerTimeActionDataBase
		{
			public Single TimeLeft;
			public override void Update(Single deltaTime)
			{
				TimeLeft -= deltaTime;
			}
			public override Boolean IsCompleted()
			{
				return TimeLeft <= 0;
			}
		}
		private class GameUIAnimPlayerTimeActionDataCondition : GameUIAnimPlayerTimeActionDataBase
		{
			public Func<Boolean> ConditionFunc;
			public override Boolean IsCompleted()
			{
				return ConditionFunc.Invoke();
			}
		}
		private class GameUIAnimPlayerTimeActionDataBase
		{
			public Action Callback;
			public virtual void Update(Single deltaTime)
			{
			}
			public virtual Boolean IsCompleted()
			{
				return true;
			}
			public virtual void Invoke()
			{
				if (Callback != null)
				{
					Callback.Invoke();
				}
			}
		}
		#region 序列化数据
		[SerializeField]
		[HideInInspector]
		private Boolean NoAutoPopulateToGameUIAnimPlayer = true;
		[SerializeField]
		[LabelText("OnEnable时是否自动播放某动画")]
		[PropertyOrder(30)]
		[LabelWidth(300)]
		[ShowInInspector]
		private PlayAnimationType AutoPlayTypeOnEnable = PlayAnimationType.None;
		[SerializeField]
		[LabelText("OnDisable时是否停掉所有为完成动画与未完成的回调")]
		[PropertyOrder(60)]
		[LabelWidth(300)]
		[ShowInInspector]
		private Boolean AutoStopAndClearAllOnDisable = true;
		[SerializeField]
		[LabelText("启用进入动画")]
		[PropertyOrder(100)]
		[ShowInInspector]
		private Boolean EnableAnimation_In = false;
		[SerializeField]
		[LabelText("启用退出动画")]
		[PropertyOrder(200)]
		[ShowInInspector]
		private Boolean EnableAnimation_Out = false;
		[SerializeField]
		[LabelText("启用循环动画")]
		[PropertyOrder(300)]
		[ShowInInspector]
		private Boolean EnableAnimation_Loop = false;
		[SerializeField]
		[LabelText("进入动画后是否自动转入循环动画")]
		[Indent(1)]
		[PropertyOrder(305)]
		[ShowInInspector]
		[ShowIf("EnableAnimation_Loop")]
		[ShowIf("EnableAnimation_In")]
		private Boolean AutoIn2Loop = false;
		[SerializeField]
		[LabelText("是否手动强制指定进入动画时间")]
		[LabelWidth(200)]
		[Indent(1)]
		[PropertyOrder(105)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private Boolean ManualAnimationTime_In = false;
		[LabelWidth(230)]
		[SerializeField]
		[LabelText("进入动画时间(无视真正时间,以此为准)")]
		[Indent(2)]
		[PropertyOrder(110)]
		[ShowIf("EnableAnimation_In")]
		[ShowIf("ManualAnimationTime_In")]
		[ShowInInspector]
		private Single AnimationTime_In = 0f;
		[SerializeField]
		[LabelText("是否手动强制指定退出动画时间")]
		[LabelWidth(200)]
		[Indent(1)]
		[PropertyOrder(205)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private Boolean ManualAnimationTime_Out = false;
		[SerializeField]
		[LabelText("退出动画时间(无视真正时间,以此为准)")]
		[LabelWidth(230)]
		[ShowIf("ManualAnimationTime_Out")]
		[Indent(2)]
		[PropertyOrder(210)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private Single AnimationTime_Out = 0f;

		#region GameUIAnimationElement
		[SerializeField]
		[LabelText("GameUIAnimationElements进入动画")]
		[Indent(1)]
		[PropertyOrder(115)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private List<GameUIAnimationElement> GameUIAnimationElements_In = new List<GameUIAnimationElement>();
		[SerializeField]
		[LabelText("GameUIAnimationElements退出动画")]
		[Indent(1)]
		[PropertyOrder(215)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private List<GameUIAnimationElement> GameUIAnimationElements_Out = new List<GameUIAnimationElement>();
		[SerializeField]
		[LabelText("GameUIAnimationElements循环动画")]
		[Indent(1)]
		[PropertyOrder(305)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		private List<GameUIAnimationElement> GameUIAnimationElements_Loop = new List<GameUIAnimationElement>();
		#endregion

		#region GameUIAnimPlayer
		[SerializeField]
		[LabelText("GameUIAnimPlayers(自身类型)进入动画")]
		[Indent(1)]
		[PropertyOrder(118)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private List<GameUIAnimPlayer> GameUIAnimPlayers_In = new List<GameUIAnimPlayer>();
		[SerializeField]
		[LabelText("GameUIAnimPlayers(自身类型)退出动画")]
		[Indent(1)]
		[PropertyOrder(218)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private List<GameUIAnimPlayer> GameUIAnimPlayers_Out = new List<GameUIAnimPlayer>();
		[SerializeField]
		[LabelText("GameUIAnimPlayers(自身类型)循环动画")]
		[Indent(1)]
		[PropertyOrder(308)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		private List<GameUIAnimPlayer> GameUIAnimPlayers_Loop = new List<GameUIAnimPlayer>();
		#endregion

		#region Animation
		[SerializeField]
		[LabelText("Unity Animations In(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(120)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private List<Animation> UnityAnimations_In = new List<Animation>();
		[SerializeField]
		[LabelText("Unity Animations Out(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(220)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private List<Animation> UnityAnimations_Out = new List<Animation>();
		[SerializeField]
		[LabelText("Unity Animations Loop(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(310)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		private List<Animation> UnityAnimations_Loop = new List<Animation>();
		#endregion

		#region GameUIParticalLoader
		[SerializeField]
		[LabelText("GameUIParticalLoader In(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(125)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private List<GameUIParticalLoader> GameUIParticalLoaders_In = new List<GameUIParticalLoader>();
		[SerializeField]
		[LabelText("GameUIParticalLoader Out(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(225)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private List<GameUIParticalLoader> GameUIParticalLoaders_Out = new List<GameUIParticalLoader>();
		[SerializeField]
		[LabelText("GameUIParticalLoader Loop(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(325)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		private List<GameUIParticalLoader> GameUIParticalLoaders_Loop = new List<GameUIParticalLoader>();
		#endregion

		#region GameUIParticalLoader_V2
		[SerializeField]
		[LabelText("GameUIParticalLoader_V2 In(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(130)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		private List<GameUIParticalLoader_V2> GameUIParticalLoader_V2s_In = new List<GameUIParticalLoader_V2>();
		[SerializeField]
		[LabelText("GameUIParticalLoader_V2 Out(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(230)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		private List<GameUIParticalLoader_V2> GameUIParticalLoader_V2s_Out = new List<GameUIParticalLoader_V2>();
		[SerializeField]
		[LabelText("GameUIParticalLoader_V2 Loop(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(330)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		private List<GameUIParticalLoader_V2> GameUIParticalLoader_V2s_Loop = new List<GameUIParticalLoader_V2>();
		#endregion

		#region ParticleSystem
		[SerializeField]
		[LabelText("ParticleSyStem In(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(130)]
		[ShowIf("EnableAnimation_In")]
		[ShowInInspector]
		[GUIColor(0.8f, 0.8f, 0.8f)]
		private List<ParticleSystem> ParticleSystems_In = new List<ParticleSystem>();
		[SerializeField]
		[LabelText("ParticleSyStem Loop(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(330)]
		[ShowIf("EnableAnimation_Loop")]
		[ShowInInspector]
		[GUIColor(0.8f, 0.8f, 0.8f)]
		private List<ParticleSystem> ParticleSystems_Loop = new List<ParticleSystem>();
		[SerializeField]
		[LabelText("ParticleSyStem Out(不可编辑器模式下自动填充)")]
		[Indent(1)]
		[PropertyOrder(230)]
		[ShowIf("EnableAnimation_Out")]
		[ShowInInspector]
		[GUIColor(0.8f, 0.8f, 0.8f)]
		private List<ParticleSystem> ParticleSystems_Out = new List<ParticleSystem>();
		#endregion
		#endregion
		#region 运行时数据
		[NonSerialized]
		private Boolean IsAwake = false;
		[NonSerialized]
		private List<GameUIAnimPlayerTimeActionDataBase> WaitCallbackActionDatas = new List<GameUIAnimPlayerTimeActionDataBase>();
		#endregion
		private void Awake()
		{
#if UNITY_EDITOR
			CheckListNullElement(GameUIAnimationElements_In, "GameUIAnimationElements_In");
			CheckListNullElement(GameUIAnimationElements_Out, "GameUIAnimationElements_Out");
			CheckListNullElement(GameUIAnimationElements_Loop, "GameUIAnimationElements_Loop");

			CheckListNullElement(GameUIAnimPlayers_In, "GameUIAnimPlayers_In");
			CheckListNullElement(GameUIAnimPlayers_Out, "GameUIAnimPlayers_Out");
			CheckListNullElement(GameUIAnimPlayers_Loop, "GameUIAnimPlayers_Loop");

			CheckListNullElement(UnityAnimations_In, "UnityAnimations_In");
			CheckListNullElement(UnityAnimations_Out, "UnityAnimations_Out");
			CheckListNullElement(UnityAnimations_Loop, "UnityAnimations_Loop");

			CheckListNullElement(GameUIParticalLoaders_In, "GameUIParticalLoaders_In");
			CheckListNullElement(GameUIParticalLoaders_Out, "GameUIParticalLoaders_Out");
			CheckListNullElement(GameUIParticalLoaders_Loop, "GameUIParticalLoaders_Loop");

			CheckListNullElement(GameUIParticalLoader_V2s_In, "GameUIParticalLoader_V2s_In");
			CheckListNullElement(GameUIParticalLoader_V2s_Out, "GameUIParticalLoader_V2s_Out");
			CheckListNullElement(GameUIParticalLoader_V2s_Loop, "GameUIParticalLoader_V2s_Loop");

			CheckListNullElement(ParticleSystems_In, "ParticleSystems_In");
			CheckListNullElement(ParticleSystems_Out, "ParticleSystems_Out");
			CheckListNullElement(ParticleSystems_Loop, "ParticleSystems_Loop");
#endif
			CheckSelfReference(GameUIAnimPlayers_In, "In");
			CheckSelfReference(GameUIAnimPlayers_Out, "Out");
			CheckSelfReference(GameUIAnimPlayers_Loop, "Loop");
			
			foreach (var gae in GameUIAnimationElements_In)
			{
				if (gae == null)
				{
					continue;
				}
				gae.InitUIAnim();
			}
			foreach (var gae in GameUIAnimationElements_Out)
			{
				if (gae == null)
				{
					continue;
				}
				gae.InitUIAnim();
			}
			foreach (var gae in GameUIAnimationElements_Loop)
			{
				if (gae == null)
				{
					continue;
				}
				gae.InitUIAnim();
			}
			IsAwake = true;
#if UNITY_EDITOR
			//ForbidINAndLoopOnSameGAE();
#endif
		}
		
		private void CheckSelfReference(List<GameUIAnimPlayer> players, string type)
		{
			foreach (var p in players)
			{
				if (p == this)
				{
#if UNITY_EDITOR
					UnityEditor.EditorUtility.DisplayDialog("对GameUIAnimPlayer自身引用",
						$"{type} 动画 发现对自身的引用({this.gameObject.name}),,这是不被允许的，详情请看日志",
						"确定");
#endif
					GameLog.LogError("GameUIAnimPlayer references to itself.Type: {type}--->" + this.gameObject.name, gameObject);
					throw new Exception("GameUIAnimPlayer references to itself.Type: {type}--->" + this.gameObject.name);
				}
			}
		}
		
		private void OnEnable()
		{
			switch (AutoPlayTypeOnEnable)
			{
				case PlayAnimationType.None:
					break;
				default:
					PlayAnimation(AutoPlayTypeOnEnable);
					break;
			}
		}
		private void OnDisable()
		{
			if(AutoStopAndClearAllOnDisable)
			{
				StopAllAnimationAndAction();
			}
		}
		private void Update()
		{
			var deltaTime = Time.deltaTime;
			GameUIAnimPlayerTimeActionDataBase tmp = null;
			for (var i = 0; i < WaitCallbackActionDatas.Count;)
			{
				tmp = WaitCallbackActionDatas[i];
				tmp.Update(deltaTime);
				if (tmp.IsCompleted())
				{
					WaitCallbackActionDatas.RemoveAt(i);
					tmp.Invoke();
				}
				else
				{
					i++;
				}
			}
		}
// 		private void ResetOtherGameUIAnimationElement(PlayAnimationType type)
// 		{
// 			List<GameUIAnimationElement> resetList1 = null;
// 			List<GameUIAnimationElement> resetList2 = null;
// 			
// 			switch (type)
// 			{
// 				case PlayAnimationType.In:
// 					resetList1 = GameUIAnimationElements_Out;
// 					resetList2 = GameUIAnimationElements_Loop;
// 					break;
// 				case PlayAnimationType.Out:
// 					resetList1 = GameUIAnimationElements_In;
// 					resetList2 = GameUIAnimationElements_Loop;
// 					break;
// 				case PlayAnimationType.Loop:
// 					resetList1 = GameUIAnimationElements_Out;
// 					resetList2 = GameUIAnimationElements_In;
// 					break;
// 				default:
// 					return;
// 			}
// 			foreach (var gae in resetList1)
// 			{
// 				gae.StopAndResetAllUIAnim();
// 			}
// 			foreach (var gae in resetList2)
// 			{
// 				gae.StopAndResetAllUIAnim();
// 			}
// 		}
		private void PlayAnimationsIn(Action callback = null, String unityAnimationName = null)
		{
			if(!EnableAnimation_In)
			{
				if(callback != null)
				{
					callback.Invoke();
				}
				return;
			}
			//reset other animations
			//ResetOtherGameUIAnimationElement(PlayAnimationType.In);
			var playTime_In = ManualAnimationTime_In ? AnimationTime_In : 0;
			foreach(var gae in GameUIAnimationElements_In)
			{
				if (gae == null)
				{
					continue;
				}
				{
					{
						gae.StopAndResetAllUIAnim(); // 停止掉所有动画
													 // 播放动画
						gae.SetInPosition(0f);
						gae.DoMoveIn();
						gae.DoRotationIn();
						gae.DoScaleIn();
						gae.DoFadeIn();
						gae.DoMusicIn();
					}
					if (!ManualAnimationTime_In)
					{
						if (gae.moveIn.enabled) playTime_In = Mathf.Max(gae.moveIn.time + gae.moveIn.delay, playTime_In);
						if (gae.rotationIn.enabled) playTime_In = Mathf.Max(gae.rotationIn.time + gae.rotationIn.delay, playTime_In);
						if (gae.scaleIn.enabled) playTime_In = Mathf.Max(gae.scaleIn.time + gae.scaleIn.delay, playTime_In);
						if (gae.fadeIn.enabled) playTime_In = Mathf.Max(gae.fadeIn.time + gae.fadeIn.delay, playTime_In);
					}
				}
			}
			foreach (var guap in GameUIAnimPlayers_In)
			{
				if (guap == null)
				{
					continue;
				}
				{
					{
						guap.PlayAnimation(PlayAnimationType.In);
					}
					playTime_In = Mathf.Max(guap.GetAnimationTime(PlayAnimationType.In), playTime_In);
				}
			}
			AnimationClip aniClip = null;
			foreach (var ani in UnityAnimations_In)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
				if (!String.IsNullOrEmpty(unityAnimationName))
				{
					ani.Play(unityAnimationName);
				}
					else
				{
					ani.Play();
				}
				if (!ManualAnimationTime_In)
				{
					if (!String.IsNullOrEmpty(unityAnimationName))
					{
						aniClip = ani.GetClip(unityAnimationName);
					}
					if (aniClip == null)
					{
						aniClip = ani.clip;
					}
					if (aniClip != null)
					{
						playTime_In = Mathf.Max(aniClip.length, playTime_In);
					}
				}
			}
			PlayAllGameUIParticalLoader_V2(PlayAnimationType.In);
			PlayAllGameUIParticalLoader(PlayAnimationType.In);
			PlayParticleSystem(PlayAnimationType.In);
			var data = new GameUIAnimPlayerTimeActionDataTime()
			{
				Callback = () =>
				{
					AnimationEnd_In(callback);
				},
				TimeLeft = playTime_In,
			};
			//GameLog.LogError("In time:" + playTime_In + ", time:" + Time.time);
			PushTimeActionData(data);
		}
		private void PauseAnimationsIn()
		{
			if (!EnableAnimation_In)
			{
				return;
			}
			foreach (var gae in GameUIAnimationElements_In)
			{
				if (gae == null)
				{
					continue;
				}
				{
					gae.StopAndResetAllUIAnim(false); // 暂停所有动画
				}
			}
			foreach (var guap in GameUIAnimPlayers_In)
			{
				if (guap == null)
				{
					continue;
				}
				{
					{
						guap.PauseAnimation(PlayAnimationType.In);
					}
				}
			}
			foreach (var ani in UnityAnimations_In)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
			}
			StopAllGameUIParticalLoader_V2();
			StopAllGameUIParticalLoader();
			PauseParticleSystem(PlayAnimationType.In);
		}
		private void PlayParticleSystem(PlayAnimationType type)
		{
			List<ParticleSystem> play = null;
			//List<ParticleSystem> stop1 = null;
			//List<ParticleSystem> stop2 = null;
			switch (type)
			{
				case PlayAnimationType.In:
					play = ParticleSystems_In;
					//stop1 = ParticleSystems_Out;
					//stop2 = ParticleSystems_Loop;
					break;
				case PlayAnimationType.Loop:
					play = ParticleSystems_Loop;
					//stop1 = ParticleSystems_Out;
					//stop2 = ParticleSystems_In;
					break;
				case PlayAnimationType.Out:
					play = ParticleSystems_Out;
					//stop1 = ParticleSystems_In;
					//stop2 = ParticleSystems_Loop;
					break;
				default:
					return;
			}
// 			foreach (var ps in stop1)
// 			{
// 				ps.Stop(true);
// 			}
// 			foreach (var ps in stop2)
// 			{
// 				ps.Stop(true);
// 			}
			foreach (var ps in play)
			{
				if (ps == null)
				{
					continue;
				}
				{
					ps.Stop(true);
					ps.Play(true);
				}
			}
		}
		private void PauseParticleSystem(PlayAnimationType type)
		{
			List<ParticleSystem> play = null;
			//List<ParticleSystem> stop1 = null;
			//List<ParticleSystem> stop2 = null;
			switch (type)
			{
				case PlayAnimationType.In:
					play = ParticleSystems_In;
					//stop1 = ParticleSystems_Out;
					//stop2 = ParticleSystems_Loop;
					break;
				case PlayAnimationType.Loop:
					play = ParticleSystems_Loop;
					//stop1 = ParticleSystems_Out;
					//stop2 = ParticleSystems_In;
					break;
				case PlayAnimationType.Out:
					play = ParticleSystems_Out;
					//stop1 = ParticleSystems_In;
					//stop2 = ParticleSystems_Loop;
					break;
				default:
					return;
			}

			foreach (var ps in play)
			{
				if (ps == null)
				{
					continue;
				}
				{
					ps.Pause(true);
				}
			}
		}
		private void PlayAnimationsLoop(String unityAnimationName = null)
		{
			if (!EnableAnimation_Loop)
			{
				return;
			}
			//ResetOtherGameUIAnimationElement(PlayAnimationType.Loop);
			foreach (var gae in GameUIAnimationElements_Loop)
			{
				if (gae == null)
				{
					continue;
				}
				gae.PlayUILoopAnim();
				gae.PlayUILoopAnim();//LOOP这个东西如果不设置moveLoop.autoStart，它要等第2次调用这个的时候才播放，所以调用两次
			}
			foreach (var guap in GameUIAnimPlayers_Loop)
			{
				if (guap == null)
				{
					continue;
				}
				{
					guap.PlayAnimation(PlayAnimationType.Loop);
				}
			}
			foreach (var ani in UnityAnimations_Loop)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
				if (!String.IsNullOrEmpty(unityAnimationName))
				{
					ani.Play(unityAnimationName);
				}
				else
				{
					ani.Play();
				}
			}
			PlayAllGameUIParticalLoader_V2(PlayAnimationType.Loop);
			PlayAllGameUIParticalLoader(PlayAnimationType.Loop);
			PlayParticleSystem(PlayAnimationType.Loop);

			//GameLog.LogError("Loop :" + Time.time);
		}
		private void PauseAnimationsLoop()
		{
			if (!EnableAnimation_Loop)
			{
				return;
			}
			//ResetOtherGameUIAnimationElement(PlayAnimationType.Loop);
			foreach (var gae in GameUIAnimationElements_Loop)
			{
				if (gae == null)
				{
					continue;
				}
				gae.StopAndResetAllUIAnim(false);
			}
			foreach (var guap in GameUIAnimPlayers_Loop)
			{
				if (guap == null)
				{
					continue;
				}
				{
					guap.PauseAnimation(PlayAnimationType.Loop);
				}
			}
			foreach (var ani in UnityAnimations_Loop)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
			}
			StopAllGameUIParticalLoader_V2();
			StopAllGameUIParticalLoader();
			PauseParticleSystem(PlayAnimationType.Loop);
		}
		private void PlayAnimationsOut(Action callback = null, String unityAnimationName = null)
		{
			if (!EnableAnimation_Out)
			{
				if (callback != null)
				{
					callback.Invoke();
				}
				return;
			}
			//ResetOtherGameUIAnimationElement(PlayAnimationType.Out);
			var playTime_Out = ManualAnimationTime_Out ? AnimationTime_Out : 0;
			foreach (var gae in GameUIAnimationElements_Out)
			{
				if (gae == null)
				{
					continue;
				}
				gae.PlayUIOutAnim();
				if (!ManualAnimationTime_Out)
				{
					if (gae.moveOut.enabled) playTime_Out = Mathf.Max(gae.moveOut.time + gae.moveOut.delay, playTime_Out);
					if (gae.rotationOut.enabled) playTime_Out = Mathf.Max(gae.rotationOut.time + gae.rotationOut.delay, playTime_Out);
					if (gae.scaleOut.enabled) playTime_Out = Mathf.Max(gae.scaleOut.time + gae.scaleOut.delay, playTime_Out);
					if (gae.fadeOut.enabled) playTime_Out = Mathf.Max(gae.fadeOut.time + gae.fadeOut.delay, playTime_Out);
				}
			}
			foreach (var guap in GameUIAnimPlayers_Out)
			{
				if (guap == null)
				{
					continue;
				}
				{
					guap.PlayAnimation(PlayAnimationType.Out);
				}
				playTime_Out = Mathf.Max(guap.GetAnimationTime(PlayAnimationType.Out), playTime_Out);
			}

			AnimationClip aniClip = null;
			foreach (var ani in UnityAnimations_Out)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
				if (!String.IsNullOrEmpty(unityAnimationName))
				{
					ani.Play(unityAnimationName);
				}
				else
				{
					ani.Play();
				}
				if (!ManualAnimationTime_Out)
				{
					if (!String.IsNullOrEmpty(unityAnimationName))
					{
						aniClip = ani.GetClip(unityAnimationName);
					}
					if (aniClip == null)
					{
						aniClip = ani.clip;
					}
					if (aniClip != null)
					{
						playTime_Out = Mathf.Max(aniClip.length, playTime_Out);
					}
				}
			}
			PlayAllGameUIParticalLoader_V2(PlayAnimationType.Out);
			PlayAllGameUIParticalLoader(PlayAnimationType.Out);
			PlayParticleSystem(PlayAnimationType.Out);
			var data = new GameUIAnimPlayerTimeActionDataTime()
			{
				Callback = () =>
				{
					AnimationEnd_Out(callback);
				},
				TimeLeft = playTime_Out,
			};
			PushTimeActionData(data);
		}
		private void PauseAnimationsOut()
		{
			if (!EnableAnimation_Out)
			{
				return;
			}
			//ResetOtherGameUIAnimationElement(PlayAnimationType.Out);
			foreach (var gae in GameUIAnimationElements_Out)
			{
				if (gae == null)
				{
					continue;
				}
				gae.StopAndResetAllUIAnim(false);
				
			}
			foreach (var guap in GameUIAnimPlayers_Out)
			{
				if (guap == null)
				{
					continue;
				}
				guap.PauseAnimation(PlayAnimationType.Out);
			}
			foreach (var ani in UnityAnimations_Out)
			{
				if (ani == null)
				{
					continue;
				}
				ani.Stop();
			}
			StopAllGameUIParticalLoader_V2();
			StopAllGameUIParticalLoader();
			PauseParticleSystem(PlayAnimationType.Out);
		}
		public void PlayAnimation(PlayAnimationType type, Action callback = null, String unityAnimationName = null)
		{
			if(!enabled || !IsAwake)
			{
				if(callback != null)
				{
					callback.Invoke();
				}
				return;
			}
			//播放任何一个动画，之前的动画和action全部停掉
			StopAllAnimationAndAction();
#if UNITY_EDITOR
			try
#endif
			{
				switch (type)
				{
					case PlayAnimationType.In:
						PlayAnimationsIn(callback, unityAnimationName);
						break;
					case PlayAnimationType.Out:
						PlayAnimationsOut(callback, unityAnimationName);
						break;
					case PlayAnimationType.Loop:
						PlayAnimationsLoop(unityAnimationName);
						break;
					default:
						break;
				}
			}
#if UNITY_EDITOR
			catch (Exception e)
			{
    			GameLog.LogError("type:" + type + "," + e.Message, gameObject);
				GameLog.LogError("type:" + type + "," + e.StackTrace, gameObject);
				throw e;
			}
#endif
		}
		public void PauseAnimation(PlayAnimationType type)
		{
			if (!enabled || !IsAwake)
			{
				return;
			}

#if UNITY_EDITOR
			try
#endif
			{
				switch (type)
				{
					case PlayAnimationType.In:
						PauseAnimationsIn();
						break;
					case PlayAnimationType.Out:
						PauseAnimationsOut();
						break;
					case PlayAnimationType.Loop:
						PauseAnimationsLoop();
						break;
					default:
						break;
				}
			}
#if UNITY_EDITOR
			catch (Exception e)
			{
    			GameLog.LogError("type:" + type + "," + e.Message, gameObject);
				GameLog.LogError("type:" + type + "," + e.StackTrace, gameObject);
				throw e;
			}
#endif
		}
		private void PushTimeActionData(GameUIAnimPlayerTimeActionDataBase data)
		{
			WaitCallbackActionDatas.Add(data);
		}
		private void AnimationEnd_In(Action callback)
		{
			if(callback != null)
			{
				callback.Invoke();
			}
			if(AutoIn2Loop && EnableAnimation_Loop)
			{
				PlayAnimation(PlayAnimationType.Loop);
			}
		}
		private void AnimationEnd_Out(Action callback)
		{
			if (callback != null)
			{
				callback.Invoke();
			}
		}
		public void StopAllAnimationAndAction()
		{
			if (!IsAwake)
			{
				return;
			}
			foreach(var ani in GameUIAnimationElements_In)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.StopAllUIAnim();
				}
			}
			foreach (var ani in GameUIAnimationElements_Out)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.StopAllUIAnim();
				}
			}
			foreach (var ani in GameUIAnimationElements_Loop)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.StopAllUIAnim();
				}
			}

			foreach (var ani in UnityAnimations_In)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.Stop();
				}
			}
			foreach (var ani in UnityAnimations_Out)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.Stop();
				}
			}
			foreach (var ani in UnityAnimations_Loop)
			{
				if (ani == null)
				{
					continue;
				}
				{
					ani.Stop();
				}
			}
			foreach(var ps in ParticleSystems_In)
			{
				if (ps == null)
				{
					continue;
				}
				{
					ps.Stop(true);
				}
			}
			foreach (var ps in ParticleSystems_Out)
			{
				if (ps == null)
				{
					continue;
				}
				{
					ps.Stop(true);
				}
			}
			foreach (var ps in ParticleSystems_Loop)
			{
				if (ps == null)
				{
					continue;
				}
				{
					ps.Stop(true);
				}
			}
			StopAllGameUIParticalLoader_V2();
			StopAllGameUIParticalLoader();
			WaitCallbackActionDatas.Clear();
		}
		private void PlayAllGameUIParticalLoader_V2(PlayAnimationType type)
		{
			List<GameUIParticalLoader_V2> play = null;
			switch (type)
			{
				case PlayAnimationType.In:
					play = GameUIParticalLoader_V2s_In;
					break;
				case PlayAnimationType.Out:
					play = GameUIParticalLoader_V2s_Out;
					break;
				case PlayAnimationType.Loop:
					play = GameUIParticalLoader_V2s_Loop;
					break;
				default:
					return;
			}
			foreach (var gpl in play)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(true);
				if (gpl.EffectGObj == null)
				{
					var tmpGPL = gpl;
					var data = new GameUIAnimPlayerTimeActionDataCondition()
					{
						Callback = () =>
						{
							PlayPSComponent(tmpGPL.EffectGObj);
						},
						ConditionFunc = () => tmpGPL.EffectGObj != null,
					};
					PushTimeActionData(data);
				}
				else
				{
					PlayPSComponent(gpl.EffectGObj);
				}
			}
		}
		private void PlayAllGameUIParticalLoader(PlayAnimationType type)
		{
			List<GameUIParticalLoader> play = null;
			//List<GameUIParticalLoader> stop1 = null;
			//List<GameUIParticalLoader> stop2 = null;
			switch (type)
			{
				case PlayAnimationType.In:
					play = GameUIParticalLoaders_In;
					//stop1 = GameUIParticalLoaders_Out;
					//stop2 = GameUIParticalLoaders_Loop;
					break;
				case PlayAnimationType.Out:
					//stop1 = GameUIParticalLoaders_In;
					play = GameUIParticalLoaders_Out;
					//stop2 = GameUIParticalLoaders_Loop;
					break;
				case PlayAnimationType.Loop:
					//stop2 = GameUIParticalLoaders_In;
					//stop1 = GameUIParticalLoaders_Out;
					play = GameUIParticalLoaders_Loop;
					break;
				default:
					return;
			}
// 			foreach (var gpl in stop1)
// 			{
// 				gpl.gameObject.SetActive(false);
// 			}
// 			foreach (var gpl in stop2)
// 			{
// 				gpl.gameObject.SetActive(false);
// 			}
			foreach (var gpl in play)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(true);
				if(gpl.EffectGObj == null)
				{
					var tmpGPL = gpl;
					var data = new GameUIAnimPlayerTimeActionDataCondition()
					{
						Callback = ()=>
						{
							PlayPSComponent(tmpGPL.EffectGObj);
						},
						ConditionFunc = () => tmpGPL.EffectGObj != null,
					};
					PushTimeActionData(data);
				}
				else
				{
					PlayPSComponent(gpl.EffectGObj);
				}
			}
			
		}
		private void StopAllGameUIParticalLoader_V2()
		{
			foreach (var gpl in GameUIParticalLoader_V2s_In)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
			foreach (var gpl in GameUIParticalLoader_V2s_Out)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
			foreach (var gpl in GameUIParticalLoader_V2s_Loop)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
		}
		private void StopAllGameUIParticalLoader()
		{
			foreach (var gpl in GameUIParticalLoaders_In)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
			foreach (var gpl in GameUIParticalLoaders_Out)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
			foreach (var gpl in GameUIParticalLoaders_Loop)
			{
				if (gpl == null)
				{
					continue;
				}
				gpl.gameObject.SetActive(false);
			}
		}
		private static void PlayPSComponent(GameObject obj)
		{
			//var psList = ListPool<ParticleSystem>.Get();
			var ps = obj.GetComponent<ParticleSystem>();
			if(ps != null)
			{
				ps.Stop(true);
				ps.Play(true);
			}
// 			foreach (var ps in psList)
// 			{
// 				ps.Stop(false);
// 				ps.Play(false);
// 			}
// 			ListPool<ParticleSystem>.PushBack(psList);
		}
		private static Single GetAnimationTime(GameUIAnimationElement gae, PlayAnimationType type = PlayAnimationType.In)
		{
			var time = 0f;
			if (gae == null)
			{
				return 0f;
			}
			switch (type)
			{
				case PlayAnimationType.In:
					{
						if (gae.moveIn.enabled) time = Mathf.Max(gae.moveIn.time + gae.moveIn.delay, time);
						if (gae.rotationIn.enabled) time = Mathf.Max(gae.rotationIn.time + gae.rotationIn.delay, time);
						if (gae.scaleIn.enabled) time = Mathf.Max(gae.scaleIn.time + gae.scaleIn.delay, time);
						if (gae.fadeIn.enabled) time = Mathf.Max(gae.fadeIn.time + gae.fadeIn.delay, time);
					}
					break;
				case PlayAnimationType.Out:
					{
						if (gae.moveOut.enabled) time = Mathf.Max(gae.moveOut.time + gae.moveOut.delay, time);
						if (gae.rotationOut.enabled) time = Mathf.Max(gae.rotationOut.time + gae.rotationOut.delay, time);
						if (gae.scaleOut.enabled) time = Mathf.Max(gae.scaleOut.time + gae.scaleOut.delay, time);
						if (gae.fadeOut.enabled) time = Mathf.Max(gae.fadeOut.time + gae.fadeOut.delay, time);
					}
					break;
				case PlayAnimationType.Loop:
					{
						if (gae.moveLoop.enabled) time = Mathf.Max(gae.moveLoop.time + gae.moveLoop.delay, time);
						if (gae.rotationLoop.enabled) time = Mathf.Max(gae.rotationLoop.time + gae.rotationLoop.delay, time);
						if (gae.scaleLoop.enabled) time = Mathf.Max(gae.scaleLoop.time + gae.scaleLoop.delay, time);
						if (gae.fadeLoop.enabled) time = Mathf.Max(gae.fadeLoop.time + gae.fadeLoop.delay, time);
					}
					break;
			}
			return time;
		}
		private static Single GetAnimationTime(Animation ani, String unityAnimationName = null)
		{
			AnimationClip aniClip = null;
			var time = 0f;
			{
				if (!String.IsNullOrEmpty(unityAnimationName))
				{
					aniClip = ani.GetClip(unityAnimationName);
				}
				if (aniClip == null)
				{
					aniClip = ani.clip;
				}
				if (aniClip != null)
				{
					time = Mathf.Max(aniClip.length, time);
				}
			}
			return time;
		}
		public Single GetAnimationTime(PlayAnimationType type, String unityAnimationName = null)
		{
			var time = 0f;
			if (!enabled || !IsAwake)
			{
				return time;
			}
			switch (type)
			{
				case PlayAnimationType.In:
					if(EnableAnimation_In)
					{
						if (ManualAnimationTime_In)
						{
							return AnimationTime_In;
						}
						time = 0f;
						foreach (var gae in GameUIAnimationElements_In)
						{
							time = Mathf.Max(GetAnimationTime(gae), time);
						}
						foreach (var ani in UnityAnimations_In)
						{
							time = Mathf.Max(GetAnimationTime(ani, unityAnimationName), time);
						}
					}
					break;
				case PlayAnimationType.Out:
					if (EnableAnimation_Out)
					{
						if (ManualAnimationTime_Out)
						{
							return AnimationTime_Out;
						}
						time = 0f;
						foreach (var gae in GameUIAnimationElements_Out)
						{
							time = Mathf.Max(GetAnimationTime(gae, PlayAnimationType.Out), time);
						}
						foreach (var ani in UnityAnimations_Out)
						{
							time = Mathf.Max(GetAnimationTime(ani, unityAnimationName), time);
						}
					}
					break;
				case PlayAnimationType.Loop:
					if (EnableAnimation_Loop)
					{
						time = 0f;
						foreach (var gae in GameUIAnimationElements_Loop)
						{
							time = Mathf.Max(GetAnimationTime(gae, PlayAnimationType.Loop), time);
						}
						foreach (var ani in UnityAnimations_Loop)
						{
							time = Mathf.Max(GetAnimationTime(ani, unityAnimationName), time);
						}
					}
					break;
			}
			return time;
		}
#if UNITY_EDITOR
		private static String GetHierarchy(Transform transform)
		{
			var ret = transform.name;
			var tmp = transform;
			while(tmp.parent != null)
			{
				tmp = tmp.parent;
				ret = tmp.name + "/" + ret;
			}
			return ret;
		}
#endif
		private void CheckListNullElement<T>(List<T> list, String markStr) where T : new()
		{
#if UNITY_EDITOR
			foreach (var t in list)
			{
				if (t == null)
				{
					//这是一个编辑器下的日志,不要改成GameLog了，需要使用Object context参数
					GameLog.LogError(markStr +": Null Element :<color=#FFFF00>这是一个编辑器下的日志，有动画丢了</color> :" + GetHierarchy(transform), gameObject);
				}
			}
#endif
		}
	}
}
