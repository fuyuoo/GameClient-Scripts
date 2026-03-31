using UnityEngine;
using Game.Core;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using System;
using UnityEngine.Networking;
using System.Text;
using System.IO;
using GameFramework.Logic;

/// <summary>
/// 注意：1：本脚本在创建UI时由编辑器自动创建
/// 注意：2：本脚本只作为UI界面的逻辑书写。
/// </summary>
namespace HotFix_Project
{
    public partial class UI_Test_Logic : GameFramework.Logic.BaseUILogic
    {
        #region ===== 字段，属性 定义 ==================================
        private List<string> _data = new List<string>();
        public static string finalFPS = "0.0";
        public float updateInterval = 0.5F;
        private bool isGuideOpen = false;
        private bool isGMOpen = true;

        public static List<string> sysInfoStr = new List<string>();
        private string openGuideTxt = "引导开";
        private string closeGuideTxt = "引导关";

        private bool m_isExistGM = false;

        //public Dictionary<string, List<UICom_GMCommand_Logic.GMCommand>> _commandDict = new Dictionary<string, List<UICom_GMCommand_Logic.GMCommand>>();

        private List<UICom_GMType_Logic> _gmTypePool = new List<UICom_GMType_Logic>();
        private List<UICom_GMCommand_Logic> _gmCommandPool = new List<UICom_GMCommand_Logic>();

        private string _curGmType;
        private string _curGmCommand;
        #endregion

        #region ===== Monobehavior默认函数，暂时只支持 Awake，Start，Update，OnDestroy。
        public void Awake(BaseUI ui)
        {
            base.InitUILogic(ui);
            ui.PlayUIInAnim();

            ShowInsp_1_btn.onClick = () =>
            {
                ShowInspector();
            };

            ShowEdog_3_btn.onClick = () =>
            {
#if !UNITY_WEBGL
                EdogController.Instance.OpenWindow();
#endif
            };

            CloseInsp_2_btn.onClick = () =>
            {
                CloseInspector();
            };

            // 点击GM工具操作
            gmInButton_4_btn.onClick = () =>
            {
                if (!m_isExistGM)
                {
                    m_isExistGM = true;

                    GM_1_go.SetActive(true);
                    gmInButton_4_btn.gameObject.SetActive(false);
                }
            };

            btn_exit_5_btn.onClick = () =>
            {
                GM_1_go.SetActive(false);
                m_isExistGM = false;
                gmInButton_4_btn.gameObject.SetActive(true);
            };


            btn_runCommand_6_btn.onClick = () =>
            {
                if (!string.IsNullOrEmpty(input_gm_0_inpt.text))
                {
                    _curGmCommand = input_gm_0_inpt.text;
                    OnSubmit(input_gm_0_inpt.text);
                }
            };

            //LoadCommandsFromConfig("GMCommands.ini");

            ScrollView_Left_GameScrollRect_V20.ClearAllData();
            ScrollView_Left_GameScrollRect_V20.InitScrollRect(InitItem_Left, null, null, RecycleDrawData_Left, GetEmptyItem_Left, null);

            ScrollView_Right_GameScrollRect_V21.ClearAllData();
            ScrollView_Right_GameScrollRect_V21.InitScrollRect(InitItem_Right, null, null, RecycleDrawData_Right, GetEmptyItem_Right, null);


            ScrollView_Left_GameScrollRect_V20.ClearAllData();
            foreach (var cmds in _commandDict)
            {
                ScrollView_Left_GameScrollRect_V20.AddData(cmds.Key);
            }
        }

        public void Start()
        {
            Slider_LogTransparent_1_sld.gameObject.SetActive(false);
            ShowInsp_1_btn.gameObject.SetActive(false);
            ShowEdog_3_btn.gameObject.SetActive(false);

            isGuideOpen = Context.IsOpenGuide;
            if (isGuideOpen)
            {
                guide_txt_1_txt.text = openGuideTxt;
                Context.IsOpenGuide = true;
            }
            else
            {
                guide_txt_1_txt.text = closeGuideTxt;
                Context.IsOpenGuide = false;
            }
            GM_1_go.SetActive(false);
        }

        public void OnDestroy()
        {
            ClearUILogic();
        }

        #endregion

        #region ===== 公有方法 ================================================
        // TODO.....
        public override void OnAsyncCompleted(string abName, System.Object param)
        {

        }

        public sealed override int GetNumberOfCells(EnhancedScroller scroller)
        {
            return _data.Count;
        }
        #endregion

        #region ===== 私有方法 ================================================

        void OnSubmit(string text)
        {
            string[] str = text.Split(' ');

            if (text == "ShowInsp")
            {
                ShowInspector();
            }
            else if (text == "ShowEdog")
            {
#if !UNITY_WEBGL
                EdogController.Instance.OpenWindow();
#endif
            }
            else if (text == "GuideOpen")
            {
                SetGuide(true);
            }
            else if (text == "GuideClose")
            {
                SetGuide(false);
            }
            else if (text == "guanggaotest")
            {
                // if (IronSourceManager.Inst != null)
                // {
                // 	IronSourceManager.Inst.OpenAdvertisementByAddr(IronSourceADype.OffLine);
                // }
            }
            else if (text == "superman")
            {
                this.WaitTimeCallback(2f, () =>
                {
                    JumpUtils.ClosePopPanel();
                    GameUISystem.Inst.ClearPushPopUI();
                });
            }
            else if (str.Length >= 2 && str[0] == "hxjsspeed")
            {
                Time.timeScale = (float)(str[1].ToInt32() > 5 ? 5 : str[1].ToInt32());
            }
            else if (str[0] == "cscr")
            {
                var portrait = GameResolutionSystem.Inst.IsPortrait;
                GameResolutionSystem.Inst.ChangeScreen(!portrait, () =>
                {
                    GameLog.Log("Screen Change Finished");
                });
            }
            else if (str[0] == "trec")
            {
                ClientNetworkManager.Inst.SetDisconnectReason(ClientNetworkManager.DisconnectReason.LostConnection);
                GameNetWorkSystem.Inst.CloseMicroService();
                GameNetWorkSystem.Inst.CloseSocketAll();
            }
            else if (str[0] == "jump")
            {
                JumpUtils.JumpToPanel(Int32.Parse(str[1]));
            }
            else if (str[0] == "barrage")
            {
                int actorID = Int32.Parse(str[1]);
                int contentID = Int32.Parse(str[2]);
            }
            else if (str[0] == "quality")
            {
                if (int.TryParse(str[1], out var qualityLevel))
                {
                    if (qualityLevel >= 0 && qualityLevel <= 5 && QualitySettings.GetQualityLevel() != qualityLevel)
                    {
                        GameLog.Log($"GetQualityLevel = {QualitySettings.GetQualityLevel()} - SetQualityLevel = {qualityLevel}");
                        QualitySettings.SetQualityLevel(qualityLevel);
                    }
                }
            }
            else if (str[0] == "frame")
            {
                if (int.TryParse(str[1], out var targetFrameRate))
                {
                    if (targetFrameRate >= 10 && targetFrameRate <= 100 && Application.targetFrameRate != targetFrameRate)
                    {
                        Application.targetFrameRate = targetFrameRate;
                    }
                }
            }
            else if (str[0] == "timescale") //
            {
                Time.timeScale = int.Parse(str[1]);
            }
            else if (str[0] == "closeallui")
            {
                GameUISystem.Inst.getUICamera().gameObject.SetActive(false);
            }
            else if (str[0] == "testdrop")
            {
                LCDropItemListRes msg = new LCDropItemListRes();
                msg.DropType = 4;
                msg.ItemInfo = new List<PBDropItemDataInfo>();

                int dropCount = 4;
                for (int i = 0; i < dropCount; i++)
                {
                    PBDropItemDataInfo dropItemDataInfo = new PBDropItemDataInfo();
                    dropItemDataInfo.ItemId = 1000000 + i;
                    dropItemDataInfo.ItemCount = i + 1;
                    dropItemDataInfo.ItemType = AwardItemType.Item;
                    dropItemDataInfo.HighEffect = false;
                    msg.ItemInfo.Add(dropItemDataInfo);
                }

                GameNetWorkSystem.Inst.Execute(msg, 2008);
            }
            else
            {
                CLGmReq dataReq = new CLGmReq();
                dataReq.Content = input_gm_0_inpt.text;
                GameNetWorkSystem.Inst.SendPacketToServerEx(dataReq.ID, dataReq);
            }
            
            //input_gm_0_inpt.text = "";
        }

        void LoadCommandsFromConfig(string configPath)
        {
            string fullPath = Path.Combine(Application.streamingAssetsPath, configPath);
            if (!File.Exists(fullPath)) return;

            string[] lines = File.ReadAllLines(fullPath);
            string currentSection = string.Empty;

            List<UICom_GMCommand_Logic.GMCommand> sectionData = new List<UICom_GMCommand_Logic.GMCommand>();
            foreach (string temp in lines)
            {
                string line = temp.Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                    continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    sectionData = new List<UICom_GMCommand_Logic.GMCommand>();
                    _commandDict.Add(currentSection, sectionData);
                }
                else if (line.Contains("="))
                {
                    string[] parts = line.Split('=');
                    if (parts.Length == 2)
                    {

                        UICom_GMCommand_Logic.GMCommand cmd = new UICom_GMCommand_Logic.GMCommand();
                        cmd.key = parts[0].Trim();
                        cmd.value = parts[1].Trim();

                        sectionData.Add(cmd);
                    }
                }
            }

        }

        #region ScrollView
        private void InitItem_Left(GameObject obj, System.Object data)
        {

            var introData = data as string;
            obj.SetActive(true);
            var baseUICom = obj.GetComponent<BaseUICom>();
            var logic = baseUICom.GetUILogic<UICom_GMType_Logic>();
            logic.InitData(introData, (item) =>
            {

                _curGmType = item;
                var cmds = _commandDict[_curGmType];
                if (cmds != null)
                {
                    ScrollView_Right_GameScrollRect_V21.ClearAllData();
                    foreach (var cmd in cmds)
                    {
                        ScrollView_Right_GameScrollRect_V21.AddData(cmd);
                    }
                }

            });

        }

        private void RecycleDrawData_Left(GameObject obj, System.Object data)
        {

            obj.transform.SetParent(ScrollView_Left_GameScrollRect_V20.EmptyRoot.transform);
            var baseUICom = obj.GetComponent<BaseUICom>();
            var item = baseUICom.GetUILogic<UICom_GMType_Logic>();
            _gmTypePool.Add(item);

        }

        private GameObject GetEmptyItem_Left(System.Object data)
        {

            GameObject ret = null;

            if (_gmTypePool.Count > 0)
            {
                ret = _gmTypePool[0].gameObject;
                _gmTypePool.RemoveAt(0);
                return ret;
            }
            else
            {
                ret = GameObject.Instantiate(ScrollView_Left_GameScrollRect_V20.ChildItem.gameObject);
                var baseUICom = ret.GetComponent<BaseUICom>();
                var logic = new UICom_GMType_Logic(baseUICom);
            }

            return ret;
        }

        private void InitItem_Right(GameObject obj, System.Object data)
        {

            var introData = data as UICom_GMCommand_Logic.GMCommand;
            obj.SetActive(true);
            var baseUICom = obj.GetComponent<BaseUICom>();
            var logic = baseUICom.GetUILogic<UICom_GMCommand_Logic>();
            logic.InitData(introData, (item) =>
            {
                _curGmCommand = item.value;
                input_gm_0_inpt.text = _curGmCommand;
                OnSubmit(input_gm_0_inpt.text);
            });

        }

        private void RecycleDrawData_Right(GameObject obj, System.Object data)
        {

            obj.transform.SetParent(ScrollView_Right_GameScrollRect_V21.EmptyRoot.transform);
            var baseUICom = obj.GetComponent<BaseUICom>();
            var item = baseUICom.GetUILogic<UICom_GMCommand_Logic>();
            _gmCommandPool.Add(item);

        }

        private GameObject GetEmptyItem_Right(System.Object data)
        {

            GameObject ret = null;

            if (_gmCommandPool.Count > 0)
            {
                ret = _gmCommandPool[0].gameObject;
                _gmCommandPool.RemoveAt(0);
                return ret;
            }
            else
            {
                ret = GameObject.Instantiate(ScrollView_Right_GameScrollRect_V21.ChildItem.gameObject);
                var baseUICom = ret.GetComponent<BaseUICom>();
                var logic = new UICom_GMCommand_Logic(baseUICom);
            }

            return ret;
        }
        #endregion

        void SetGuide(bool value)
        {
            isGuideOpen = value;
            Debug.Log("引导已" + (isGuideOpen ? "开启" : "关闭"));
            if (isGuideOpen)
            {
                guide_txt_1_txt.text = openGuideTxt;
            }
            else
            {
                guide_txt_1_txt.text = closeGuideTxt;
            }
        }

        #region Inspector
        Transform GetInspectorRoot()
        {
            Transform runtimeInspector = null;
            foreach (Transform child in transform)
            {
                if (child.name == "RuntimeInspectorUI")
                {
                    runtimeInspector = child;
                    break;
                }
            }

            return runtimeInspector;
        }

        private void ShowInspector()
        {
            Transform runtimeInspector = GetInspectorRoot();

            if (runtimeInspector == null)
                return;

            runtimeInspector.gameObject.SetActive(true);

            Transform selfSlider = runtimeInspector.Find("Slider_RuntimeInspector");
            selfSlider.GetComponent<GameSlider>().value = 1;
        }

        void CloseInspector()
        {
            Transform runtimeInspector = GetInspectorRoot();

            if (runtimeInspector == null)
                return;

            runtimeInspector.gameObject.SetActive(false);
        }

        public void OnInspectorSliderValueChanded(float value)
        {
            Transform inspectorUI = GetInspectorRoot();

            Transform inspector = inspectorUI.Find("RuntimeInspector");
            Transform hierarchy = inspectorUI.Find("RuntimeHierarchy");
            Transform selfSlider = inspectorUI.Find("Slider_RuntimeInspector");

            var group = inspector.GetComponent<CanvasGroup>();
            group.alpha = value;
            group = hierarchy.GetComponent<CanvasGroup>();
            group.alpha = value;
            group = selfSlider.GetComponent<CanvasGroup>();
            group.alpha = value;
        }
        #endregion

        #endregion

    }
}

