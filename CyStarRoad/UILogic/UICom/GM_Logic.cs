// using System;
// using System.Collections;
// using UnityEngine;
// using UnityEngine.UI;
// using Game.Core;
// using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
// using System.Collections.Generic;
// using Object = UnityEngine.Object;
// using System.IO;

// namespace HotFix_Project
// {
// 	public class GM_Logic : GameFramework.Core.BaseUILogic
// 	{
// 		#region ===== UI绑定控件的定义, 这里的定义是脚本自动生成的，不要手动修改和添加东西=======
// 		// ============= GameButton 控件==========
// 		/// <summary>
// 		/// In
// 		/// </summary>
// 		public GameButton gmInButton_0_btn;
// 		/// <summary>
// 		/// 执行
// 		/// </summary>
// 		public GameButton btn_runCommand_1_btn;
// 		/// <summary>
// 		/// 关闭
// 		/// </summary>
// 		public GameButton btn_exit_2_btn;
// 		// ============= InputFieldList 控件==========
// 		/// <summary>
// 		/// 指令
// 		/// </summary>
// 		public GameInputField input_gm_0_inpt;
// 		// ============= CustomList 控件==========
// 		/// <summary>
// 		/// leftPanel
// 		/// </summary>
// 		public GameFramework.Core.GameScrollRect_V2 ScrollView_Left_GameScrollRect_V20;
// 		/// <summary>
// 		/// rightPanel
// 		/// </summary>
// 		public GameFramework.Core.GameScrollRect_V2 ScrollView_Right_GameScrollRect_V21;
// 		// 控件初始化接口
// 		protected sealed override void InitUIComBind()
// 		{
// 			gmInButton_0_btn = uiBinder.GameButtonList[0].btn;
// 			btn_runCommand_1_btn = uiBinder.GameButtonList[1].btn;
// 			btn_exit_2_btn = uiBinder.GameButtonList[2].btn;
// 			input_gm_0_inpt = uiBinder.GameInputFieldList[0].inputFiled;
// 			ScrollView_Left_GameScrollRect_V20 = (GameFramework.Core.GameScrollRect_V2)uiBinder.CustomList[0].CustomCom;
// 			ScrollView_Right_GameScrollRect_V21 = (GameFramework.Core.GameScrollRect_V2)uiBinder.CustomList[1].CustomCom;
// 		}
// 		// 控件清理接口
// 		protected sealed override void ClearComBind()
// 		{
// 			gmInButton_0_btn = null;
// 			btn_runCommand_1_btn = null;
// 			btn_exit_2_btn = null;
// 			input_gm_0_inpt = null;
// 			ScrollView_Left_GameScrollRect_V20 = null;
// 			ScrollView_Right_GameScrollRect_V21 = null;
// 		}
//         #endregion

//         #region ===== 属性，字段 定义=======
//         private bool m_isExistGM = false;

// 		public Dictionary<string, List<UICom_GMCommand_Logic.GMCommand>> _commandDict = new Dictionary<string, List<UICom_GMCommand_Logic.GMCommand>>();

// 		private List<UICom_GMType_Logic> _gmTypePool = new List<UICom_GMType_Logic>();
// 		private List<UICom_GMCommand_Logic> _gmCommandPool = new List<UICom_GMCommand_Logic>();

// 		#endregion

// 		#region ===== Public 公共接口=======
// 		// 构造函数
// 		public GM_Logic(BaseUICom uicom)
// 		{
// 			base.InitUILogic(uicom);
// 			uicom.PlayUIInAnim();
//             Button_Register();

// 			transform.Find("Root").gameObject.SetActive(false);

// 			LoadCommandsFromConfig("GMCommands.ini");

// 			ScrollView_Left_GameScrollRect_V20.ClearAllData();
// 			ScrollView_Left_GameScrollRect_V20.InitScrollRect(InitItem_Left, null, null, RecycleDrawData_Left, GetEmptyItem_Left, null);

// 			ScrollView_Right_GameScrollRect_V21.ClearAllData();
// 			ScrollView_Right_GameScrollRect_V21.InitScrollRect(InitItem_Right, null, null, RecycleDrawData_Right, GetEmptyItem_Right, null);

			
// 			ScrollView_Left_GameScrollRect_V20.ClearAllData();
// 			foreach (var cmds in _commandDict)
// 			{
// 				ScrollView_Left_GameScrollRect_V20.AddData(cmds.Key);
// 			}
// 		}
//         #endregion

//         #region ===== Private 私有接口=======
//         private void Button_Register()
//         {
//             // 点击GM工具操作
//             gmInButton_0_btn.onClick = () =>
//             {
//                 if (!m_isExistGM)
//                 {
//                     m_isExistGM = true;

// 					transform.Find("Root").gameObject.SetActive(true);
// 					gmInButton_0_btn.gameObject.SetActive(false);
// 				}
//             };

// 			btn_exit_2_btn.onClick = () =>
// 			{
// 				transform.Find("Root").gameObject.SetActive(false);
// 				m_isExistGM = false;
// 				gmInButton_0_btn.gameObject.SetActive(true);
// 			};


// 			btn_runCommand_1_btn.onClick = () =>
// 			{
// 				if(!string.IsNullOrEmpty(input_gm_0_inpt.text))
//                 {
// 					_curGmCommand = input_gm_0_inpt.text;
// 					OnSubmit(input_gm_0_inpt.text);
//                 }
// 			};
// 		}

// 		public void showOpenBtn(bool isShow)
//         {
			
// 			gmInButton_0_btn.gameObject.SetActive(isShow);

// 			transform.Find("Root").gameObject.SetActive(!isShow);
// 			m_isExistGM = !isShow;
// 		}



// 		private string _curGmType;
// 		private string _curGmCommand;
		
//         void OnSubmit(string text)
// 		{
// 			string[] str = text.Split(' ');

// 			if (text == "ShowInsp")
// 			{
				
// 			}

// 			if (text == "guanggaotest")
// 			{
// 				// if (IronSourceManager.Inst != null)
// 				// {
// 				// 	IronSourceManager.Inst.OpenAdvertisementByAddr(IronSourceADype.OffLine);
// 				// }
// 				return;
// 			}

// 			if (text == "superman")
// 			{
// 				this.WaitTimeCallback(2f, () =>
// 				{
//                      JumpUtils.ClosePopPanel();
//                      GameUISystem.Inst.ClearPushPopUI();
// 				});

// 			}
			
//             if (str.Length >= 2&& str[0] == "hxjsspeed")
//             {
//                 Time.timeScale =(float) (str[1].ToInt32() > 5 ? 5 : str[1].ToInt32());
// 				input_gm_0_inpt.text = "";
//                 return;
//             }

//             if (str[0] == "close")
//             {
// 				input_gm_0_inpt.text = "";
//                 return;
//             }
            
//             if (str[0] == "cake")
//             {
// 				input_gm_0_inpt.text = "";
// 	            return;
//             }

//             if (str[0] == "cscr")
//             {
// 				var portrait = GameResolutionSystem.Inst.IsPortrait;
//                 GameResolutionSystem.Inst.ChangeScreen(!portrait, () =>
// 				{
// 					GameLog.Log("Screen Change Finished");
// 				});

// 				input_gm_0_inpt.text = "";
//                 return;
//             }

//             if (str[0] == "trec")
//             {
// 				ClientNetworkManager.Inst.SetDisconnectReason(ClientNetworkManager.DisconnectReason.LostConnection);
//                 GameNetWorkSystem.Inst.CloseMicroService();
//                 GameNetWorkSystem.Inst.CloseSocketAll();
//                 return;
//             }

//             if (str[0] == "voice")
//             {
// 	            MicrophoneSystem.Inst.m_VoiceValue = Int32.Parse(str[1]);
// 				input_gm_0_inpt.text = "";
// 	            return;
//             }
//             if (str[0] == "jump")
//             {
// 	            JumpUtils.JumpToPanel(Int32.Parse(str[1]));
// 	            return;
//             }
//             if (str[0] == "showskin")
//             {
// 	            int skinID = Int32.Parse(str[1]);
// 	            if (skinID <= 4)
// 	            {//按品质
// 	            }
// 	            else
// 	            {
// 	            }
//             }
            
//             if (str[0] == "barrage")
//             {
// 	            int actorID = Int32.Parse(str[1]);
// 	            int contentID = Int32.Parse(str[2]);
// 				input_gm_0_inpt.text = "";
// 	            return;
//             }

//             // set QualitySettings.SetQualityLevel
//             if (str[0] == "quality")
//             {
// 	            if (int.TryParse(str[1], out var qualityLevel))
// 	            {
// 		            if (qualityLevel >= 0 && qualityLevel <= 5 && QualitySettings.GetQualityLevel() != qualityLevel)
// 		            {
// 			            GameLog.Log($"GetQualityLevel = {QualitySettings.GetQualityLevel()} - SetQualityLevel = {qualityLevel}");
// 			            QualitySettings.SetQualityLevel(qualityLevel);
// 		            }
// 	            }

// 	            return;
//             }

//             // set Application.targetFrameRate
//             if (str[0] == "frame")
//             {
// 	            if (int.TryParse(str[1], out var targetFrameRate))
// 	            {
// 		            if (targetFrameRate >= 10 && targetFrameRate <= 100 && Application.targetFrameRate != targetFrameRate)
// 		            {
// 			            Application.targetFrameRate = targetFrameRate;
// 		            }
// 	            }

// 	            return;
//             }

//             if (str[0] == "addvc")
//             {
//                 if (str.Length < 2)
//                 {
// 					input_gm_0_inpt.text = "";
//                     return;
//                 }
//             }
            
//             if (str[0] == "timescale") //
//             {
// 	            if (str.Length < 2)
// 	            {
// 					input_gm_0_inpt.text = "";
// 		            return;
// 	            }
// 	            Time.timeScale = int.Parse(str[1]);
// 				input_gm_0_inpt.text = "";
//             }
//             if (str[0] == "closeallui")
//             {
// 	            GameUISystem.Inst.getUICamera().gameObject.SetActive(false);

//             }

//             if (str[0] == "testdrop")
//             {
// 	            LCDropItemListRes msg = new LCDropItemListRes();
// 	            msg.DropType = 4;
// 	            msg.ItemInfo = new List<PBDropItemDataInfo>();

// 	            int dropCount = 4;
// 	            for (int i = 0; i < dropCount; i++)
// 	            {
// 		            PBDropItemDataInfo dropItemDataInfo = new PBDropItemDataInfo();
// 		            dropItemDataInfo.ItemId = 1000000 + i;
// 		            dropItemDataInfo.ItemCount = i + 1;
// 		            dropItemDataInfo.ItemType = AwardItemType.Item;
// 		            dropItemDataInfo.HighEffect = false;
// 		            msg.ItemInfo.Add(dropItemDataInfo);
// 	            }
	            
// 	            GameNetWorkSystem.Inst.Execute(msg, 2008);
// 	            return;
//             }
//             CLGmReq dataReq = new CLGmReq();
//             dataReq.Content = input_gm_0_inpt.text;
//             GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);
// 			input_gm_0_inpt.text = "";
//         }
// 		#endregion

		
// 		void LoadCommandsFromConfig(string configPath)
// 		{
// 			string fullPath = Path.Combine(Application.streamingAssetsPath, configPath);
// 			if (!File.Exists(fullPath)) return;

// 			string[] lines = File.ReadAllLines(fullPath);
// 			string currentSection = string.Empty;
			
// 			List <UICom_GMCommand_Logic.GMCommand> sectionData = new List<UICom_GMCommand_Logic.GMCommand>();
// 			foreach (string temp in lines)
// 			{
// 				string line = temp.Trim();
				
// 				if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
// 					continue;

// 				if (line.StartsWith("[") && line.EndsWith("]"))
// 				{
// 					currentSection = line.Substring(1, line.Length - 2).Trim();
// 					sectionData = new List<UICom_GMCommand_Logic.GMCommand>();
// 					_commandDict.Add(currentSection, sectionData);
// 				}
// 				else if (line.Contains("="))
// 				{
// 					string[] parts = line.Split('=');
// 					if (parts.Length == 2)
// 					{

// 						UICom_GMCommand_Logic.GMCommand cmd = new UICom_GMCommand_Logic.GMCommand();
// 						cmd.key = parts[0].Trim();
// 						cmd.value = parts[1].Trim();

// 						sectionData.Add(cmd);
// 					}
// 				}
// 			}

// 		}


// 		private void InitItem_Left(GameObject obj, System.Object data)
// 		{

// 			var introData = data as string;
// 			obj.SetActive(true);
// 			var baseUICom = obj.GetComponent<BaseUICom>();
// 			var logic = baseUICom.GetUILogic<UICom_GMType_Logic>();
// 			logic.InitData(introData, (item) =>
// 			{
				
// 				_curGmType = item;
// 				var cmds = _commandDict[_curGmType];
// 				if (cmds != null)
// 				{
// 					ScrollView_Right_GameScrollRect_V21.ClearAllData();
// 					foreach (var cmd in cmds)
// 					{
// 						ScrollView_Right_GameScrollRect_V21.AddData(cmd);
// 					}
// 				}

// 			});

// 		}

// 		private void RecycleDrawData_Left(GameObject obj, System.Object data)
// 		{

// 			obj.transform.SetParent(ScrollView_Left_GameScrollRect_V20.EmptyRoot.transform);
// 			var baseUICom = obj.GetComponent<BaseUICom>();
// 			var item = baseUICom.GetUILogic<UICom_GMType_Logic>();
// 			_gmTypePool.Add(item);

// 		}

// 		private GameObject GetEmptyItem_Left(System.Object data)
// 		{

// 			GameObject ret = null;

// 			if (_gmTypePool.Count > 0)
// 			{
// 				ret = _gmTypePool[0].gameObject;
// 				_gmTypePool.RemoveAt(0);
// 				return ret;
// 			}
// 			else
// 			{
// 				ret = GameObject.Instantiate(ScrollView_Left_GameScrollRect_V20.ChildItem.gameObject);
// 				var baseUICom = ret.GetComponent<BaseUICom>();
// 				var logic = new UICom_GMType_Logic(baseUICom);
// 			}

// 			return ret;
// 		}
		
// 		private void InitItem_Right(GameObject obj, System.Object data)
// 		{

// 			var introData = data as UICom_GMCommand_Logic.GMCommand;
// 			obj.SetActive(true);
// 			var baseUICom = obj.GetComponent<BaseUICom>();
// 			var logic = baseUICom.GetUILogic<UICom_GMCommand_Logic>();
// 			logic.InitData(introData, (item) =>
// 			{
				
// 				_curGmCommand = item.value;
				
// 				input_gm_0_inpt.text = _curGmCommand;
// 			});

// 		}

// 		private void RecycleDrawData_Right(GameObject obj, System.Object data)
// 		{

// 			obj.transform.SetParent(ScrollView_Right_GameScrollRect_V21.EmptyRoot.transform);
// 			var baseUICom = obj.GetComponent<BaseUICom>();
// 			var item = baseUICom.GetUILogic<UICom_GMCommand_Logic>();
// 			_gmCommandPool.Add(item);

// 		}

// 		private GameObject GetEmptyItem_Right(System.Object data)
// 		{

// 			GameObject ret = null;

// 			if (_gmCommandPool.Count > 0)
// 			{
// 				ret = _gmCommandPool[0].gameObject;
// 				_gmCommandPool.RemoveAt(0);
// 				return ret;
// 			}
// 			else
// 			{
// 				ret = GameObject.Instantiate(ScrollView_Right_GameScrollRect_V21.ChildItem.gameObject);
// 				var baseUICom = ret.GetComponent<BaseUICom>();
// 				var logic = new UICom_GMCommand_Logic(baseUICom);
// 			}

// 			return ret;
// 		}

// 	}
// }
