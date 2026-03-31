// ========================================================================
// Copyright (c) 2025 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    GameUISystem.cs
// Time:        2025-09-12 11:24:24
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: GameUISystem 游戏内UI管理器，包含UI相机、UI层面缓存管理器和背景音效，以及多语言切换
// ========================================================================
using HotFix_Project;
using GameFramework.Base;
using GameFramework.Core;
using System;
using System.Collections.Generic;
using GameFramework.Logic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static ClassUtiles;

namespace Game.Core
{
    public sealed partial class GameUISystem
    {
        #region ===== 单例 ===================
        public SystemState systemState { get; set; }
        // 单例
        private static GameUISystem m_Inst;
        // private 构造函数, 禁止外部new操作，如果使用单例工厂需要暴露public构造函数，所以不使用单例工厂
        private GameUISystem() { systemState = SystemState.Null; }
        /// <summary>
        /// 单例
        /// </summary>
        public static GameUISystem Inst
        {
            get
            {
                if (m_Inst == null)
                {
                    m_Inst = new GameUISystem();
                }
                return m_Inst;
            }
        }
        #endregion

        #region ===== 属性 字段定义 =============
        // UI主框架用来承载其他UI的Gameobject
        private GameObject m_GameUIObj;
        // UI摄像机
        private Camera m_UICamera;
        // UI摄像机执行CommandBuffer的脚本
        private CameraCommandBufferExecuter m_UICommandBufferExecuter;
        // UI输入事件响应系统
        private EventSystem m_UIEventSystem;
        // UI输入响应模块
        private StandaloneInputModule m_UIInputModule;
        // Canvas层的数量，默认是4个
        private readonly int m_maxCanvasCount = 7; // Canvas0 , Canvas1, Canvas2, Canvas3, Canvas4 Canvas5 Canvas6 Canvas7
                                                   // Canvas层之间的distance距离
        private readonly int spaceOfCanvase = 5;
        // UI的四个主Canvas之间的SortingOrder差值 默认是 1000 ，也就是：Canvas0：0 ，Canvas1：1000，Canvas2：2000，Canvas3：3000；
        private readonly int MainCanvasSortingOrderInterval = 1000;
        // 每个UI加入到主Canvas后的SortingOrder增量 这里默认是40
        // 例如：UI_1作为第一个UI加入Canvas0的话就是0,那么UI_2加入的话SortingOrder就是40,这40个Order给每个UI中的特效或者Sprite使用-10-10这个区间，修改这里的默认值即可！
        private readonly int UICanvaseSortingOrderInterval = 40;
        // UI的Canvas列表：canvas0表示最顶层 ，canvas3表示最底层
        public List<RectTransform> canvasTransList = new List<RectTransform>();
        // UIcanvas的Canvas队列
        private readonly List<Canvas> m_uiCanvasComList = new List<Canvas>();
        // 缓存动态加载的Prefab
        // 已添加的所有UI层的UI实例化对象列表
        private readonly Dictionary<string, BaseUI> m_AllAddedUIDic = new Dictionary<string, BaseUI>(16);
        // UI的初始化数据列表
        private readonly Dictionary<string, BaseUIData> UIInitDataList = new Dictionary<string, BaseUIData>(16);
        //按顺序(打开界面的顺序)缓存当前所有UI
        private readonly List<string> BaseUILayerCountList = new List<string>(16);
        // 弹出界面管理器
        private readonly PopUIManager mPopUIManager = new PopUIManager();
        //背景板模糊的脚本对象
        private UIScreenShotBG UIScreenShotBG;
        //全屏界面的堆栈
        private readonly List<BaseUI> FullUIStack = new List<BaseUI>(16);
        //隐藏界面的同时将界面移动到屏幕外的距离
        private readonly float UnActiveDistance = 10000;
        private GameObject m_RootObj;
        private RectTransform UI_CommonUIMaskRT;
        //关闭界面不需要GC
        private readonly List<string> _closeUiNoGc = new List<string>()
        {
            UIID.UI_Loading,
            UIID.UI_LoginGame,
            UIID.UI_WaitNetWork,
            UIID.UI_GetReward,
            UIID.UI_NoticeTipsUP,
          //  UIID.UI_Fight_PausePop,
          // UIID.UI_Fight_ResultPop,
        };

        //缓存已经打开的几面
        // map
        private readonly Dictionary<string, BaseUI> m_recycleAllBaseUIDic = new Dictionary<string, BaseUI>(8);
        // List
        private readonly List<string> m_recycleAllUIStr = new List<string>(8);

        //不能加入到缓存的界面
        private readonly List<string> m_noRecycleCacheUIList = new List<string>()
        {
            UIID.UI_Loading,
            UIID.UI_LoginGame,
            UIID.UI_WaitNetWork,
            UIID.UI_Main,
            UIID.UI_MainBottom,
            UIID.UI_Disconnect,
            UIID.UI_WeakGuide,
            UIID.UI_ServerSelectPanel,
           // UIID.UI_StandbyMode,
            UIID.UI_GuideView,
          //  UIID.UI_Guide_DragonFactory,
           // UIID.UI_Main_DragonSkillShow,
            UIID.UI_NoticeTipsUP,
          //  UIID.UI_RacingChampionshipBattle,
            UIID.UI_GetReward,
        };

        /// <summary>
        /// 需要单独适配的横版UI（如果本来项目就是横版的，可以注掉m_UILandscapeABMap相关的逻辑）
        /// </summary>
        private readonly Dictionary<string, string> m_UILandscapeABMap = new Dictionary<string, string>()
        {
            { UIID.UI_Loading, "UI_Loading_Landscape"},
            { UIID.UI_Main, "UI_Main_Landscape"},
        };

        //记录当前是否有一个Blur界面
        private bool HasBlurUI { get; set; }
        //是否是主界面
        public bool IsMainUIShow = false;

        #endregion

        #region ===== 对外公共接口  =========================

        #region 初始化数据InitSystem
        /// <summary>
        /// 1: 初始化数据，绑定各个主要组件
        /// </summary>
        public System.Collections.IEnumerator InitSystem()
        {
            // 1:初始化GameUISystem的GameObject
            CreateUIRoot();
            // 2:创建输入事件系统
            CreateUIInputModule();
            // 3:创建UI摄像机
            CreateUICamera();
            // 4:创建Canvas
            for (int canvasIndex = 0; canvasIndex < m_maxCanvasCount; ++canvasIndex)
            {
                CreateUICanvas((UICanvasFlag)canvasIndex
                    , (m_maxCanvasCount - canvasIndex) * spaceOfCanvase
                    , (100) + canvasIndex * MainCanvasSortingOrderInterval);
            }

            UIDelegateDefine.InitDelegateDefine(Inst.RemoveUIPlayOutAnim, Inst.RemoveUIImmediate);
            //GameEvent.AddEventListenerGlobal(CE_RemoveUISetting.ID, RemoveUISettings);
            GameEvent.AddEventListenerGlobal(CE_LanguageChange.ID, OnLanguageChange);
            GameEvent.AddEventListenerGlobal(CE_ChangeScreen.ID, OnScreenChange);
            mPopUIManager.Init();
            yield return null;
        }
        #endregion

        #region 获取某个UI的初始化数据
        /// <summary>
        ///   获取某个UI的初始化数据    字符串的UIID是方便从配置表中配置UI名称。
        /// </summary>
        /// <param name="_uiid">UI的名字</param>
        /// <returns></returns>
        public T GetUIInitData<T>(string _uiid) where T : BaseUIData, new()
        {
            BaseUIData returnValue = null;
            if (UIInitDataList.TryGetValue(_uiid, out returnValue))
            {
                T data = returnValue as T;
                if (data == null)
                {
                    data = new T();
                    UIInitDataList[_uiid] = data;
                    return data;
                }
                else
                    return data;
            }
            else
            {
                T data = new T();
                UIInitDataList.Add(_uiid, data);
                return data;
            }
        }
        #endregion

        #region 加载主UI(异步)
        /// <summary>
        ///  1：创建一个UI, 默认添加到Canvas1层 如果UI已经创建过则返回值是之前创建的对象，不会重复创建同一个UI
        /// </summary>
        /// <param name="uiid">UI的名字</param>
        /// <param name="callback">UI加载完成的回调</param>
        /// <param name="canvasFlag">画布的图层</param>
        /// <returns></returns>
        public void CreateUIAsync(string uiid, Action<BaseUILogic> callback = null, UICanvasFlag canvasFlag = UICanvasFlag.Empty, bool isRefreshUI = false)
        {
            BaseUIData uiData = GetUIInitData<BaseUIData>(uiid);
            if (canvasFlag != UICanvasFlag.Empty)
                uiData.SetUICanvasFlag(canvasFlag);
            else
                uiData.SetUICanvasFlag((UICanvasFlag)GetUITableData(uiid).canvasIndex);
            CreateUIAsync(uiid, uiData, callback, isRefreshUI);
        }

        [Obsolete("请使用CreateUIAsync")]
        public void CreateUIAsycn(string uiId, Action<BaseUILogic> callBack = null, UICanvasFlag canvasflag = UICanvasFlag.Empty, bool isRefreshUI = false)
        {
            CreateUIAsync(uiId, callBack, canvasflag, isRefreshUI);
        }

        /// <summary>
        ///  2: 创建一个UI，带有一个初始化数据，默认添加到Canvas1层    如果UI已经创建过则返回值是之前创建的对象，不会重复创建同一个UI
        /// </summary>
        /// <param name="uiid">UI的名字</param>
        /// <param name="uiData">UI初始化的基类用来存储加载的数据</param>
        /// <param name="callback">UI加载完成的回调</param>
        /// <param name="canvasFlag">画布的图层</param>
        /// <returns></returns>
        public void CreateUIAsync(string uiid, BaseUIData uiData, Action<BaseUILogic> callback = null, UICanvasFlag canvasFlag = UICanvasFlag.Empty, bool isRefreshUI = false)
        {
            if (canvasFlag != UICanvasFlag.Empty)
                uiData.SetUICanvasFlag(canvasFlag);
            else
                uiData.SetUICanvasFlag((UICanvasFlag)GetUITableData(uiid).canvasIndex);
            CreateUIAsync(uiid, uiData, callback, isRefreshUI);
        }

        [Obsolete("请使用CreateUIAsync")]
        public void CreateUIAsycn(string uiId, BaseUIData uiData, Action<BaseUILogic> callBack = null, UICanvasFlag canvasflag = UICanvasFlag.Empty, bool isRefreshUI = false)
        {
            CreateUIAsync(uiId, uiData, callBack, canvasflag, isRefreshUI);
        }

        /// <summary>
        ///  2: 创建一个UI  如果UI已经创建过则返回值是之前创建的对象，不会重复创建同一个UI
        /// </summary>
        /// <param name="uiId">UI的名字</param>
        /// <param name="uiData">UI初始化的基类用来存储加载的数据</param>
        /// <param name="callBack">UI加载完成的回调</param>
        /// <returns></returns>
        private void CreateUIAsync(string uiId, BaseUIData uiData, Action<BaseUILogic> callBack = null, bool isRefreshUI = false)
        {
            //如果UI已经加入加载队列
            if (BaseUILayerCountList.Contains(uiId))
            {
                if (m_AllAddedUIDic.ContainsKey(uiId))
                {
                    string uiid = BaseUILayerCountList[BaseUILayerCountList.Count - 1];
                    if (!isRefreshUI && uiid == uiId && m_AllAddedUIDic[uiId].UICurLayer == GlobalFieldDefine.UIVisibleLayer)
                    {
                        GameLog.LogWarning("This UI Has be Created And Order Was Max？？？ ===============> CreateUIAsync uiid = " + uiId);
                        return;
                    }
                    BaseUILayerCountList.Remove(uiId);
                    BaseUILayerCountList.Add(uiId);
                }
                else
                {
                    GameLog.LogWarning("This UI Has be Creatting ？？？ " + uiId);
                    return;
                }
            }
            else
            {
                BaseUILayerCountList.Add(uiId);
            }
            // GameLog.Log("_uiid::" + uiId);
            // 将初始化数据保存起来
            BaseUIData tempValue = null;
            if (!UIInitDataList.TryGetValue(uiId, out tempValue))
            {
                UIInitDataList.Add(uiId, uiData);
            }
            else
            {
                // 刷新数据，删掉之前的数据，使用新数据
                UIInitDataList[uiId] = uiData;
            }
            LoadUIAssetAsync(uiId, callBack);
            //UnityEngine.Profiling.Profiler.EndSample();
        }
        #endregion

        #region 加载动态纹理(异步)
        /// <summary>
        ///  加载动态纹理，返回值是bool，参数内带有一个Img对象
        /// </summary>
        /// <param name="assetId">从公共图片中加载的图片名字</param>
        /// <param name="distImg">用来接收加载资源的Img</param>
        /// <returns></returns>
        public void LoadImgFromDynamicImg(int assetId, GameImage distImg, Action loadCallBack = null)
        {
            TableAsset imgAsset = TableAsset.GetDataByID(assetId);
            if (imgAsset == null)
            {
                GameLog.LogError($"TableAsset id=[{assetId}] not found.");
                return;
            }
            string imgAssetPath = imgAsset.AssetPath;
            if (string.IsNullOrEmpty(imgAssetPath))
            {
                GameLog.LogError("LoadImgFromDynamicImg Error " + distImg.gameObject.name + " == " + assetId);
                return;
            }
            GameRes.LoadAssetAsync<Sprite>(imgAssetPath, (result) =>
            {
                distImg.sprite = result.sprite;
                loadCallBack?.Invoke();
            });
        }

        public void LoadImgFromDynamicImg(string assetPath, GameImage distImg, Action loadCallBack = null)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                GameLog.LogError("LoadImgFromDynamicImg Error " + distImg.gameObject.name + " == " + assetPath);
                return;
            }
            GameRes.LoadAssetAsync<Sprite>(assetPath, (result) =>
            {
                distImg.sprite = result.GetAsset<Sprite>();
                loadCallBack?.Invoke();
            });
        }

        #endregion

        #region 动态从自己的Assetbundle中加载Prefab(异步)
        /// <summary>
        ///  动态从自己的Assetbundle中加载Prefab
        /// </summary>
        /// <param name="assetID">assetbundleName</param>
        /// <param name="parent">parent</param>
        /// <param name="callback">parent</param>
        /// <returns></returns>
        public void LoadPrefabFromABAsync(int assetID, Transform parent, System.Action<GameObject> callback = null)
        {
            if (null == parent)
            {
                GameLog.LogError("异步动态加载父节点不可为null " + assetID);
                return;
            }
            // 使用编辑器资源目录中的资源
            TableAsset asset = TableAsset.GetDataByID(assetID);
            if (asset == null)
            {
                GameLog.LogError($"TableAsset id=[{assetID}] not found.");
                return;
            }
            string assetPath = asset.AssetPath;
            GameRes.LoadAssetAsync<GameObject>(assetPath, (result) =>
            {
                if (!result.isDone)
                {
                    GameLog.LogError("sorcePrefab没有找到，路径：" + assetPath);
                }
                else
                {
                    DynamicAsyncLoadParam dynamicAsyncLoad = new DynamicAsyncLoadParam(GameAssetType.UI, assetPath, parent, callback);
                    OnDynamicLoadFinished(result.asset, assetPath, dynamicAsyncLoad);
                }
            });
        }

        private void OnDynamicLoadFinished(UnityEngine.Object obj, string assetPath, System.Object param)
        {
            if (null == obj)
            {
                GameLog.LogError("obj is null ==> " + assetPath);
                return;
            }
            DynamicAsyncLoadParam dynamicAsyncLoad = param as DynamicAsyncLoadParam;
            if (null == dynamicAsyncLoad)
            {
                GameLog.LogError("param is null ==> " + assetPath);
                return;
            }
            GameObject lifeGameObj = null;
            if (null != dynamicAsyncLoad.Parent)
            {
                lifeGameObj = GameObject.Instantiate(obj, dynamicAsyncLoad.Parent) as GameObject;
                lifeGameObj.transform.localScale = Vector3.one;
                lifeGameObj.transform.localRotation = Quaternion.identity;
                dynamicAsyncLoad.Callback?.Invoke(lifeGameObj);
            }
        }
        #endregion

        #region 尝试获取一个UI的实例化对象
        /// <summary>
        /// 尝试获取一个UI的实例化对象。
        /// </summary>
        /// <param name="uiid"></param>
        /// <returns></returns>
        public BaseUI TryGetUI(string uiid)
        {
            if (HasUI(uiid))
                return m_AllAddedUIDic[uiid];
            else
                return null;
        }
        #endregion

        #region 尝试获取UI的逻辑对象
        /// <summary>
        /// 尝试获取UI的逻辑对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="uiid"></param>
        /// <returns></returns>
        public T TryGetUI<T>(string uiid) where T : GameFramework.Logic.BaseUILogic
        {
            BaseUI baseUI = TryGetUI(uiid);
            if (baseUI != null)
            {
                return (T)baseUI.UILogicInst;
            }
            return null;
        }
        #endregion

        #region 弹窗界面处理
        /// <summary>
        ///   压入一个弹窗界面
        ///   initCall：各弹出界面的初始化回调
        ///   allFinishCall：如果有需要在所有弹窗都结束后再执行的代码写在allFinishCall中
        /// </summary>
        public void PushPopUI(PopUIPriority emPriorityUI, System.Action showCall, System.Action allFinishCall = null)
        {
            mPopUIManager.PushShowUI(emPriorityUI, showCall, allFinishCall);
        }

        // 满足需要在收到弹窗消息，但想在登录后弹出的需求
        public void PushDelayShowPopUI(PopUIPriority emPriorityUI, System.Action showCall)
        {
            mPopUIManager.PushDelayShowUI(emPriorityUI, showCall);
        }

        // 满足需要在收到弹窗消息，但想在登录后弹出的需求
        public void CheckDelayShowUI()
        {
            mPopUIManager.CheckDelayShowUI();
        }

        /// <summary>
        ///   弹窗界面当前栈的大小
        /// </summary>
        public int GetPushPopUIQueneSize()
        {
            return mPopUIManager.TotalShowUICount;
        }
        /// <summary>
        ///   请清空 弹窗界面当前栈
        /// </summary>
        public void ClearPushPopUI()
        {
            mPopUIManager.ClearAll();
        }

        // popupUI队列中是否存在是定类型UI
        public bool IsHasPopUI(PopUIPriority priorityUI)
        {
            return mPopUIManager.IsHasPopUI(priorityUI);
        }

        //弹窗队列清空标记
        public void SetIsClearPopFlag(bool clearFlag)
        {
            mPopUIManager.m_IsClearPopList = clearFlag;
        }
        #endregion

        #region 先尝试播放退出动画然后在删除UI
        /// <summary>
        ///  先尝试播放退出动画然后在删除UI（如果没有退出动画则直接删除），必须等到UI进入动画播放完毕后才会执行退出动画操作！如果想立刻删除UI，请使用RemoveUIImmediate
        ///  <para>字符串的UIID是方便从配置表中配置UI名称。</para>
        /// </summary>
        /// <param name="_uiid"></param>
        public void RemoveUIPlayOutAnim(string _uiid, System.Action callback = null)
        {
            // 1:删除显示对象
            BaseUI tempValue;
            if (m_AllAddedUIDic.TryGetValue(_uiid, out tempValue))
            {
                // 播放退出动画然后再删除UI，如果想立刻删除UI，请使用RemoveUIImmediate
                //tempValue.PlayUIOutAnimAndRemoveUI();

                //播放退出动画 ，关闭页面 lijinglin
                var gameUIAnimPlayer = tempValue.GetComponent<GameUIAnimPlayer>();

                if (gameUIAnimPlayer == null)
                {
                    if (callback != null)
                    {
                        callback.Invoke();
                    }
                    RemoveUIImmediate(_uiid);
                }
                else
                {
                    gameUIAnimPlayer.PlayAnimation(GameUIAnimPlayer.PlayAnimationType.Out, () => {
                        if (callback != null)
                        {
                            callback.Invoke();
                        }
                        RemoveUIImmediate(_uiid);
                    });
                }


                tempValue.HideParticles();
                //带退出动画的界面 关闭的时候优先显示上个界面 不然穿帮
                if (1 == GetUITableData(_uiid).HasOutAnimation && (int)UITYPE.NOFULL != GetUITableData(_uiid).UIType)
                {
                    tempValue.IsOpenOrRemoveing = true;
                    ShowBeforeUI();
                }
            }
            else if (BaseUILayerCountList.Contains(_uiid))
            {
                RemoveUIImmediate(_uiid);
            }
        }




        /// <summary>
        ///  先尝试播放退出动画然后在删除UI（如果没有退出动画则直接删除），必须等到UI进入动画播放完毕后才会执行退出动画操作！如果想立刻删除UI，请使用RemoveUIImmediate
        /// </summary>
        /// <param name="baseUILogic">BaseUILogic</param>
        public void RemoveUIPlayOutAnim(BaseUILogic baseUILogic, System.Action callback = null)
        {
            if (null == baseUILogic) return;
            RemoveUIPlayOutAnim(baseUILogic.uiBinder.UIName, callback);
        }
        #endregion

        #region 立刻删除一个UI
        /// <summary>
        ///  3: 立刻删除一个UI 字符串的UIID是方便从配置表中配置UI名称。
        /// </summary>
        /// <param name="uiid">UI的名字</param>
        public void RemoveUIImmediate(string uiid)
        {
            List<string> closeUIList = GetUICloseList(uiid);
            closeUIList.Add(uiid);
            bool removeSuccess = false;
            for (int i = 0; i < closeUIList.Count; i++)
            {
                string _uiid = closeUIList[i];
                if (BaseUILayerCountList.Contains(_uiid))
                    BaseUILayerCountList.Remove(_uiid);
                //UICanvasFlag tempFlage = UICanvasFlag.Empty;
                // 1:删除显示对象
                BaseUI baseUI;
                if (m_AllAddedUIDic.TryGetValue(_uiid, out baseUI))
                {
                    removeSuccess = true;
                    if (null != baseUI)
                    {
                        baseUI.IsOpenOrRemoveing = false;
                        // 需要先把ui从list中清楚出去，避免 TryToInvokeCompleteCallBack 又触发removeUI操作，造成死循环！
                        RemoveUIInLayerBuffer(_uiid);
                        // 触发所有UI退出动画的监听器,之后删除UI
                        baseUI.InvokeOutAnimCompleteCallBackImmediate();
                        var uiData = GetUIInitData<BaseUIData>(_uiid);
                        if (uiData != null)
                        {
                            string needHideUI = uiData.GetAsyncFinishedHideUI();
                            if (!string.IsNullOrEmpty(needHideUI))
                            {
                                BaseUI needBaseUI = this.TryGetUI(needHideUI);
                                this.SetUIState(needBaseUI, true);
                            }
                            uiData.Clear();
                        }
                        //qyk  关闭的时候不刷新上层音效  界面规则也不允许配置 BGM类型 的音乐  界面只有在开界面是播放音效
                        // RefreshUIMusic(uiid);
                        if (null != baseUI.gameObject)
                        {
                            bool IsPrefab2Cache = GetUITableData(_uiid).IsPrefab2Cache == 1;
                            if (!IsPrefab2Cache || m_noRecycleCacheUIList.Contains(baseUI.UIName))
                            {
                                BaseUILogic baseUILogic = (baseUI.UILogicInst as BaseUILogic);
                                if (null != baseUILogic)
                                {
                                    baseUILogic.OnRemoveUIReSetData();
                                }
                                GameObject.DestroyImmediate(baseUI.gameObject);
                            }
                            else if (!m_recycleAllBaseUIDic.ContainsKey(baseUI.UIName))
                            {
                                if (m_recycleAllUIStr.Count >= GlobalFieldDefine.CacheUISize)
                                {
                                    string needRemoveName = m_recycleAllUIStr[0];
                                    m_recycleAllUIStr.RemoveAt(0);
                                    BaseUI baseUIOld = m_recycleAllBaseUIDic[needRemoveName];
                                    m_recycleAllBaseUIDic.Remove(needRemoveName);
                                    GameObject.DestroyImmediate(baseUIOld.gameObject);
                                }
                                m_recycleAllBaseUIDic.Add(baseUI.UIName, baseUI);
                                m_recycleAllUIStr.Add(baseUI.UIName);
                                // baseUI.transform.localPosition += Vector3.right * UnActiveDistance;
                                BaseUILogic baseUILogic = (baseUI.UILogicInst as BaseUILogic);
                                if (null != baseUILogic)
                                {
                                    baseUILogic.OnRemoveUIReSetData();
                                }
                                baseUI.gameObject.SetActive(false);
                            }
                            else
                            {
                                BaseUILogic baseUILogic = (baseUI.UILogicInst as BaseUILogic);
                                if (null != baseUILogic)
                                {
                                    baseUILogic.OnRemoveUIReSetData();
                                }
                                GameLog.LogError("缓存策略有问题  不应该走这个位置才对 怎么同时出现了两个界面");
                                GameObject.DestroyImmediate(baseUI.gameObject);
                            }

                            //关闭界面后 手动停掉依赖此界面（包括此界面的子界面）的协同
                            GameCoroutine.ClearCoroutine();
                        }
                        PopUIManagerReset(_uiid);
                    }
                    else
                    {
                        GameLog.LogError("What?? baseUI is null " + _uiid);
                    }
                }
                else
                {
                    GameLog.LogWarning(_uiid + "还没有加载，无法删除UI");
                }
            }

            if (!_closeUiNoGc.Contains(uiid))
            {
                // GCSystem.Ins.GCCollect();
            }

            if (removeSuccess)
            {
                RefreseMainCamera();
                RefresAudioEffect();
            }
        }

        /// <summary>
        ///  3: 立刻删除一个UI
        /// </summary>
        /// <param name="_uiid">BaseUILogic</param>
        public void RemoveUIImmediate(BaseUILogic baseUILogic)
        {
            if (null == baseUILogic) return;
            RemoveUIImmediate(baseUILogic.uiBinder.UIName);
        }
        #endregion

        #region 除了忽略列表中的UI，删除其他所有UI
        /// <summary>
        /// 5：除了忽略列表中的UI，删除其他所有UI
        /// </summary>
        /// <param name="ignorList"></param>
        public void RemoveAllUIWithIgnoreList(List<string> ignorList, bool isGuide = false)
        {
            HashSet<string> layerUINameList = new HashSet<string>();
            foreach (var item in m_AllAddedUIDic)
            {
                if (!ignorList.Contains(item.Key))
                    layerUINameList.Add(item.Key);
            }
            foreach (var item in layerUINameList)
            {
                RemoveUIImmediate(item);
                if (isGuide) {
                    GameLog.Log("<color=#CF59EF>GuideLog  移除UI:  " + item + "</color>");
                }
            }
        }
        #endregion

        #region 设置主界面 主场景界面的显示状态
        /// <summary>
        /// 设置主界面 主场景界面的可见性
        /// </summary>
        /// <param name="show"></param>
        public void ShowUIMainOnly(bool show)
        {
            int setUILayer = 0;
            if (!show)
            {
                setUILayer = GlobalFieldDefine.UIUnVisibleLayer;
            }
            else
            {
                setUILayer = GlobalFieldDefine.UIVisibleLayer;
            }
            for (int i = 0; i < 2; i++)
            {
                BaseUI tempBaseUI = null;
                BaseUILogic baseUILogic = null;
                if (i == 0)
                {
                    m_AllAddedUIDic.TryGetValue(UIID.UI_Main, out tempBaseUI);
                    baseUILogic = TryGetUI<BaseUILogic>(UIID.UI_Main);
                }
                // else
                // {
                //     m_AllAddedUIDic.TryGetValue(UIID.UI_MainBG, out tempBaseUI);
                //     baseUILogic = TryGetUI<BaseUILogic>(UIID.UI_MainBG);
                // }

                if (null != tempBaseUI && null != baseUILogic)
                {
                    if (tempBaseUI.UICurLayer == setUILayer) continue;
                    if (i == 0 && show) GameEvent.DispatchEvent(CE_UIMAINANIMAION_EVENT.ID);
                    tempBaseUI.UICurLayer = setUILayer;
                    if (setUILayer == GlobalFieldDefine.UIVisibleLayer)
                    {
                        if (tempBaseUI.transform.localPosition.x >= UnActiveDistance)
                            tempBaseUI.transform.localPosition -= Vector3.right * UnActiveDistance;
                        baseUILogic.OpenUIByLayerCallBack();
                    }
                    else
                    {
                        if (tempBaseUI.transform.localPosition.x < UnActiveDistance)
                            tempBaseUI.transform.localPosition += Vector3.right * UnActiveDistance;
                        baseUILogic.HideUIByLayerCallBack();
                    }
                }
            }
        }
        #endregion

        #region 返回到主界面
        private readonly List<string> ignorUIIDList = new List<string>(8) { UIID.UI_Test
            ,UIID.UI_NoticeTipsUP
            ,UIID.UI_Main
        };
        /// <summary>
        /// 直接返回到主界面
        /// </summary>
        public void GoToMainUI(BaseUI baseUI)
        {
            if (null != baseUI)
            {
                ignorUIIDList.Add(baseUI.UIName);
            }
            this.RemoveAllUIWithIgnoreList(ignorUIIDList);
            if (null != baseUI)
            {
                RemoveUIPlayOutAnim(baseUI.UIName);
                ignorUIIDList.Remove(baseUI.UIName);
            }
        }
        #endregion

        #region 获取最上面的UI页面  
        private readonly List<string> ignorUIIDList_GoToTopUI = new List<string>(8) { UIID.UI_Test
            ,UIID.UI_NoticeTipsUP
        };
        /// <summary>
        /// 获取最上面的UI 引导使用
        /// </summary>
        public BaseUI GoToTopUI(string ignorUIID = null)
        {
            // 检查 BaseUILayerCountList 是否为空，避免 InvalidOperationException
            if (BaseUILayerCountList == null || BaseUILayerCountList.Count == 0)
            {
                return null; // 如果集合为空，直接返回 null
            }

            // 使用 HashSet 提高查找效率
            HashSet<string> ignoreSet = new HashSet<string>(ignorUIIDList_GoToTopUI);

            // 如果传入的 ignorUIID 不为 null 或空，则添加到忽略集合中
            if (!string.IsNullOrEmpty(ignorUIID))
            {
                ignoreSet.Add(ignorUIID);
            }

            // 从最后一个 UI 开始向前遍历
            for (int i = BaseUILayerCountList.Count - 1; i >= 0; i--)
            {
                string uiid = BaseUILayerCountList[i];

                // 如果当前 uiid 不在忽略列表中，则尝试获取对应的 BaseUI
                if (!ignoreSet.Contains(uiid))
                {
                    if (m_AllAddedUIDic != null && m_AllAddedUIDic.TryGetValue(uiid, out var baseUI))
                    {
                        return baseUI; // 如果找到匹配项，返回对应的 BaseUI
                    }
                }
            }
            // 如果未找到匹配项，返回 null
            return null;
        }
        #endregion

        #region 获取屏蔽层

        public GameObject GetTouchBlok()
        {
            GameObject blockImg = null;
            try
            {
                blockImg = m_RootObj?.transform.Find("UI_TouchBlock/BlockImg")?.gameObject;
            }
            catch (System.Exception e)
            {
                GameLog.Log("未获取到屏蔽层");
            }
            return blockImg;
        }

        #endregion

        #region 设置UI的显示状态
        /// <summary>
        /// 设置UI的显示状态
        /// </summary>
        /// <param name="baseUI">baseUI</param>
        /// <param name="show">true or false</param>
        public void SetUIState(BaseUI baseUI, bool show = false)
        {
            if (null == baseUI)
            {
                GameLog.LogError("SetUIState ====> BaseUI is Null");
                return;
            }
            int setUILayer = show ? GlobalFieldDefine.UIVisibleLayer : GlobalFieldDefine.UIUnVisibleLayer;
            if (baseUI.UICurLayer != setUILayer)
            {
                baseUI.UICurLayer = setUILayer;
                BaseUILogic baseUILogic = TryGetUI<BaseUILogic>(baseUI.UIName);
                if (null != baseUILogic)
                {
                    if (show)
                    {
                        if (baseUI.transform.localPosition.x >= UnActiveDistance)
                            baseUI.transform.localPosition -= Vector3.right * UnActiveDistance;
                        baseUILogic.OpenUIByLayerCallBack();
                    }
                    else
                    {
                        if (baseUI.transform.localPosition.x < UnActiveDistance)
                            baseUI.transform.localPosition += Vector3.right * UnActiveDistance;
                        baseUILogic.HideUIByLayerCallBack();
                    }
                    if (null != baseUI && null != UIScreenShotBG)
                        UIScreenShotBG.SetShotState(baseUI, show);
                }
            }
        }
        #endregion

        #region 获取UISystem组件相关信息
        /// <summary>
        ///  6: 获取UI摄像机
        /// </summary>
        /// <returns></returns>
        public Camera getUICamera()
        {
            return m_UICamera;
        }
        /// <summary>
        ///  8: 获取某个UI是否已经加载了
        /// </summary>
        /// <param name="uiid">UI的名字</param>
        /// <returns></returns>
        public bool HasUI(string uiid)
        {
            //GameLog.Log("hasui :" + uiid + " : " + m_AllAddedUIList.ContainsKey(uiid));
            return m_AllAddedUIDic.ContainsKey(uiid);
        }
        /// <summary>
        /// 主界面是否在视野内
        /// </summary>
        /// <returns></returns>
        public bool UIMainIsInView()
        {
            BaseUI tempBaseUI;
            BaseUILogic baseUILogic;
            m_AllAddedUIDic.TryGetValue(UIID.UI_Main, out tempBaseUI);
            baseUILogic = TryGetUI<BaseUILogic>(UIID.UI_Main);
            if (null != tempBaseUI && null != baseUILogic)
            {
                if (tempBaseUI.UICurLayer == GlobalFieldDefine.UIVisibleLayer)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 用来获取游戏UI当前实际的分辨率大小,注意第一帧因为摄像机没有初始化渲染的关系，获取的尺寸是设计尺寸而非真正运行尺寸，UI摄像机开始渲染后才能得到正确的结果!
        /// </summary>
        /// <returns></returns>
        public Vector2 GetUIRootCanvasSize()
        {
            if (canvasTransList.Count == 0)
                return GameResolutionSystem.Inst.StandardResolutionSize;
            return canvasTransList[1].sizeDelta;
        }

        /// <summary>
        /// 用来获取游戏UI当前画布的实际缩放比例
        /// </summary>
        /// <returns></returns>
        public Vector3 GetUIRootCanvasScale()
        {
            if (m_uiCanvasComList.Count == 0)
            {
                return new Vector3(1.0f, 1.0f, 1.0f);
            }
            return m_uiCanvasComList[1].transform.localScale;
        }

        /// <summary>
        /// 用来获取游戏UI当前画布的实际缩放比例
        /// </summary>
        /// <returns></returns>
        public Canvas GetUIRootCanva(int index)
        {
            if (m_uiCanvasComList.Count == 0)
            {
                return null;
            }
            return m_uiCanvasComList[index];
        }

        //获取Canvas层之间的distance距离
        public int GetSpaceOfCanvase()
        {
            return spaceOfCanvase;
        }

        //获得UI的四个主Canvas之间的SortingOrder差值
        public int GetMainCanvasSortingOrderInterval()
        {
            return MainCanvasSortingOrderInterval;
        }

        //获得UI的Canvas总层数
        public int GetMaxCanvasCount()
        {
            return m_maxCanvasCount;
        }

        public int[] GetCanvasInfo()
        {
            int[] info = { m_maxCanvasCount, MainCanvasSortingOrderInterval, spaceOfCanvase };
            return info;
        }

        public int GetUICanvaseSortingOrderInterval()
        {
            return UICanvaseSortingOrderInterval;
        }
        #endregion

        #region 通过UIID获取UI所在数据表中的数据内容
        /// <summary>
        /// 通过UIID获取UI所在数据表中的数据内容（UILogicManager表中的数据 )
        /// </summary>
        /// <param name="uiid"></param>
        /// <returns></returns>
        public TableUILogicManager GetUITableData(string uiid)
        {
            TableUILogicManager uiTableData = TableUILogicManager.GetDataByUIName(uiid);//GameDBSystem.Inst.ExcuteCommand<UILogicManager>(TableID.UILogicManager, sqlStr);
            return uiTableData;
        }
        #endregion

        #region Clear函数用于重新返回登陆时调用
        /// <summary>
        /// Clear函数用于重新返回登陆时调用
        /// </summary>
        public void Clear()
        {
            //如果涟漪时开的话关闭它
            if (null != m_RipplingShader || null != m_GaussianBlurFilterObj)
            {
                GameObject.Destroy(m_GaussianBlurFilterObj);
                m_RipplingShader = null;
            }
            //如果有背景虚化界面的话关闭它
            if (null != UIScreenShotBG)
            {
                HasBlurUI = false;
                if (m_UICamera != null)
                {
                    m_UICamera.backgroundColor = Color.black;
                }
                GameObject.Destroy(UIScreenShotBG.gameObject);
                UIScreenShotBG = null;
            }

        }
        #endregion


        #region 字体颜色

        public string GetFontColor(int id)
        {
            var colorCfg = TableUIFontColor.GetDataByID(id);
            if (colorCfg != null)
            {
                var result = "";
                if (colorCfg.ColorVal != "")
                {
                    result = colorCfg.ColorVal;
                }
                else
                {
                    result = colorCfg.GardendUpHexVal + "|" + colorCfg.GradientDownHexVal;
                }

                return result;
            }
            else
            {
                GameLog.LogError($"TableUIFontColor cannot find {id}");
                return "ffffff";
            }
        }
        
        #endregion
        #endregion =======  公共接口定义 结束  ==================

        #region ===== 私有接口 =============================
        
        private string GetUIPrefabPath(string uiId)
        {
            return $"UIResource/UIPrefab/{uiId}/Prefab/{uiId}.prefab";
        }

        #region UI退出动画播放完毕后的回调
        // UI退出动画播放完毕后的回调
        //private void OnUIOutAnimComplete(string uiName)
        //{
        //    RemoveUIImmediate(uiName);
        //}
        #endregion

        #region 初始化UI所搭载的GameObject
        /// <summary>
        ///  2: 初始化UI所搭载的GameObject
        /// </summary>
        private void CreateUIRoot()
        {
            m_GameUIObj = GameObject.Find("GameEntry/Builtin/UI");
            if (m_GameUIObj == null)
            {
                GameLog.LogError("Not found GameEntry/Builtin/UI transform.");
                return;
            }
            m_RootObj = m_GameUIObj.transform.Find("UI_Root").gameObject;

            var mask = m_RootObj.transform.Find("UI_CommonUIMask");
            if (mask != null)
            {
                UI_CommonUIMaskRT = mask.GetComponent<RectTransform>();

                var marginSize = ScreenFitUtil.MarginSize;
                if (!GameResolutionSystem.Inst.IsPortrait)
                {
                    marginSize = new Vector2Int(marginSize.y, marginSize.x);
                }
                UI_CommonUIMaskRT.sizeDelta = marginSize;
            }

            CanvasScaler canvasScaler = m_RootObj.GetComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = GameResolutionSystem.Inst.StandardResolutionSize;
            canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            // canvasScaler.matchWidthOrHeight = ScreenFitUtil.Inst.UIMatchMode;
            canvasScaler.referencePixelsPerUnit = 100.0f;
        }
        #endregion

        #region 创建UI输入事件系统
        /// <summary>
        ///  3: 创建UI输入事件系统
        /// </summary>
        private void CreateUIInputModule()
        {
            // 从 Update场景跳转// 从 Update场景跳转到Init场景 EventSystem 会有冲突，这里添加判断！
            GameObject eventSystemObj = GameObject.Find("GameEntry/Misc/EventSystem");
            if (eventSystemObj == null)
            {
                GameLog.LogError("Not found GameEntry/Misc/EventSystem transform.");
                return;
            }
            m_UIEventSystem = eventSystemObj.GetOrAddComponent<EventSystem>();
            m_UIEventSystem.sendNavigationEvents = false;
        }
        #endregion

        #region 创建UI摄像机
        /// <summary>
        ///  4:创建UI摄像机
        /// </summary>
        private void CreateUICamera()
        {
            GameObject ui_camera = GameObject.Find("UICamera");
            m_UICamera = ui_camera.GetComponent<Camera>();
        }
        #endregion

        #region 创建UI的Canvas
        // 5: 创建UI的Canvas
        private void CreateUICanvas(UICanvasFlag flag, float distance, int sortingOrder)
        {
            var trans = m_RootObj.transform.Find(flag.ToString());
            if (trans == null)
            {
                var obj = new GameObject(flag.ToString(), typeof(RectTransform), typeof(Canvas));
                obj.layer = 5;
                obj.transform.SetParent(m_RootObj.transform, false);
                trans = obj.transform;
            }

            GameObject canvasObj = trans.gameObject;
            RectTransform rtrans = canvasObj.GetComponent<RectTransform>();
            Canvas canvas = canvasObj.GetComponent<Canvas>();

            canvasTransList.Add(rtrans);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.pixelPerfect = false;// 如果启用了TextMeshPro的话这里必须使用flase！否则影响文字滚动效果的渲染效率！需要测试！
            canvas.worldCamera = m_UICamera;
            canvas.planeDistance = distance;
            canvas.sortingLayerName = SortingLayers.Defult.ToString();
            canvas.sortingOrder = sortingOrder;
            m_uiCanvasComList.Add(canvas);

            // todo 界面适配
            ScreenFitUtil.Inst.AdjustSuperHeightCanvas(rtrans);
        }
        #endregion

        #region 执行添加UI的操作
        // 6：执行添加UI的操作
        private BaseUI DoCreateUIGameObj(string uiid, GameObject asset)
        {
            GameObject uiasset = asset;
            if (uiasset == null)
            {
                GameLog.LogError("UI的asset{" + uiid + "}资源没有在Ab中找到：" + uiid);
                RemoveUIImmediate(uiid);
                //UnityEngine.Profiling.Profiler.EndSample();
                return null;
            }
            BaseUI ui = DocreateUI(uiid, uiasset);
            return ui;
        }
        #endregion

        #region 实例化UI
        private BaseUI DocreateUI(string uiid, GameObject uiasset)
        {
            BaseUI baseUI = null;
            UICanvasFlag uiFlag = UIInitDataList[uiid].GetUICanvasFlag();
            int canvasIndex = (int)uiFlag;
            if (m_AllAddedUIDic.ContainsKey(uiid))
            {
                GameLog.Log("界面层级发生变化 ================================> " + uiid + "-" + Time.time);
                baseUI = m_AllAddedUIDic[uiid];
            }
            else
            {
                GameObject ui = null;
                if (m_recycleAllBaseUIDic.ContainsKey(uiid))
                {
                    baseUI = m_recycleAllBaseUIDic[uiid];
                    ui = baseUI.gameObject;
                    m_recycleAllBaseUIDic.Remove(uiid);
                    m_recycleAllUIStr.Remove(uiid);
                    // 2: 将UI添加到缓存队列
                    m_AllAddedUIDic.Add(uiid, baseUI);
                    // ui.transform.localPosition -= Vector3.right * UnActiveDistance;
                    // var gameUIAnimPlayer = ui.GetComponentInChildren<GameUIAnimPlayer>();
                    // if (gameUIAnimPlayer != null)
                    // {
                    //     gameUIAnimPlayer.PlayAnimation(GameUIAnimPlayer.PlayAnimationType.In);
                    // }
                    ui.gameObject.SetActive(true);
                    BaseUILogic baseUILogic = (baseUI.UILogicInst as BaseUILogic);
                    if (null != baseUILogic)
                    {
                        baseUILogic.OnOpenUIInitData();
                    }
                }
                else
                {
                    ui = GameObject.Instantiate(uiasset, canvasTransList[canvasIndex]);
                    ui.transform.localScale = Vector3.one;
                    ui.transform.localRotation = Quaternion.identity;
                    if (ui.activeSelf == false)
                    {
                        GameLog.LogWarning("UI错误：" + uiid + " 处于未激活状态，activeSelf == false ，请修改UI的Prefab然后重新打包UI资源的AB");
                        ui.SetActive(true);
                    }
                    // res todo 1
                    // PushUIPrefabToCachePool(GameAssetType.UI, uiid, ui);
                    GameLog.Log("OpenUI ================================> " + uiid + "-" + Time.time);
                    // 设置基类的初始化数据
                    baseUI = ui.GetComponent<BaseUI>();
                    if (baseUI != null)
                    {
                        baseUI.UIName = uiid;
                        baseUI.canvasFlag = uiFlag;
                    }
                    else
                    {
                        GameLog.LogError(uiid + " 没有继承自 " + typeof(BaseUI).FullName);
                    }
                    // 设置名称,图层，位置
                    ui.name = uiid;
                    ui.layer = canvasTransList[canvasIndex].gameObject.layer; // UI初始化的时候的layer要跟UICanvasLayer的layer一致，有可能是隐藏的，所以初始化时也要隐藏
                    // 2: 将UI添加到缓存队列
                    m_AllAddedUIDic.Add(uiid, baseUI);
                }
            }
            RefreshUICanvas(canvasIndex);
            InitUIMusic(uiid);
            RefreshUIMusic(uiid);
            InitUICamera(uiid);
            InitUIAudioEffect(uiid);
            UIBeforeProcessing(uiid, baseUI);
            return baseUI;
        }

        #endregion
        /// <summary>
        /// 初始化相机 主要参数
        /// </summary>
        /// <param name="uiid"></param>
        private void InitUICamera(string uiid)
        {
            retSetIsMainShow();
        }

        /// <summary>
        /// 相机状态
        /// </summary>
        private void RefreseMainCamera()
        {
            retSetIsMainShow();
        }

        private void retSetIsMainShow()
        {
            int recordNum = 0;
            if (HasUI(UIID.UI_Main))
            {
                recordNum++;
                if (HasUI(UIID.UI_MainBottom)) {
                    recordNum++;
                }
                if (HasUI(UIID.UI_Test)) {
                    recordNum++;
                }
                if (HasUI(UIID.UI_GuideView)) {
                    recordNum++;
                }
                if (HasUI(UIID.UI_WeakGuide)) {
                    recordNum++;
                }
                if (HasUI(UIID.UI_NoticeTipsUP)) {
                    recordNum++;
                }
                // if (HasUI(UIID.UI_DropAnimation)) {
                //  recordNum++;
                //  }
                // if (HasUI(UIID.UI_ChatView)) {
                //  recordNum++;
                //   }
                if (m_AllAddedUIDic.Count > recordNum)
                {
                    IsMainUIShow = false;
                }
                else
                {
                    IsMainUIShow = true;
                }
            }
            else
            {
                IsMainUIShow = false;
            }
        }


        /// <summary>
        /// 初始化相机 主要参数
        /// </summary>
        /// <param name="uiid"></param>
        private void InitUIAudioEffect(string uiid)
        {
            var uidata = GetUIInitData<BaseUIData>(uiid);
            if (uidata == null)
            {
                return;
            }
            uidata.AudioEffect = 0;
            var tUILM = GetUITableData(uiid);
            if (tUILM == null)
            {
                return;
            }
            uidata.AudioEffect = tUILM.AudioEffect;
            if (uidata.AudioEffect > 0)
            {
                //GameAudio.SetSceneBgSceneEffect(true);
            }
        }

        /// <summary>
        ///  音效的状态
        /// </summary>
        private void RefresAudioEffect()
        {
            BaseUIData uiData = null;
            bool isState = false;
            bool isHaveBgMusic = false;
            TableSoundSFX tableSoundSFX = null;
            foreach (var item in m_AllAddedUIDic)
            {
                uiData = GetUIInitData<BaseUIData>(item.Key);
                if (uiData == null)
                {
                    continue;
                }
                if (uiData.AudioEffect > 0)
                {
                    isState = true;
                }

                if (uiData.UIBGMAudioId > 0)
                {
                    if (GameAudio.Service.IsBelongMusic(uiData.UIBGMAudioId))
                    {
                        isHaveBgMusic = true;
                    }
                    // tableSoundSFX = TableAudio.GetDataByID(uiData.UIBGMAudioId);
                    // if (tableSoundSFX != null)
                    // {
                    //     if (tableSoundSFX.Type == (int) AudioSystem.GameAudioType.BgMusicType)
                    //     {
                    //         isHaveBgMusic = true;
                    //     }
                    // }
                }
            }
            if (!isState)
            {
                //GameAudio.SetSceneBgSceneEffect(false);
            }

            if (!isHaveBgMusic)
            {
                GameAudio.ReStartMusicBg();
            }
        }


        #region 执行UI打开后需要执行的操作

        private List<string> GetUICloseList(string uiid)
        {
            BaseUIData baseUIData = GetUIInitData<BaseUIData>(uiid);
            //关闭前面一些界面
            List<string> closeUIList = new List<string>();
            List<string> asyncFinishedCloseUI = baseUIData.GetAsyncFinishedCloseUI();
            for (int i = 0; i < asyncFinishedCloseUI.Count; i++)
            {
                if (closeUIList.Contains(asyncFinishedCloseUI[i])) continue;
                closeUIList.Add(asyncFinishedCloseUI[i]);
            }
            //关闭配置表中配置的一些界面
            TableUILogicManager uiTableData = GetUITableData(uiid);
            if (null != uiTableData)
            {
                for (int i = 0; i < uiTableData.open_close_List.Length; i++)
                {
                    var tempUIID = uiTableData.open_close_List[i];
                    if (string.IsNullOrEmpty(tempUIID)) continue;
                    if (closeUIList.Contains(tempUIID)) continue;
                    closeUIList.Add(tempUIID);
                }
            }
            return closeUIList;
        }
        /// <summary>
        /// 执行UI打开后需要执行的操作（通过在数据表UILogicManager中进行配置）
        /// </summary>
        /// <param name="uiid"></param>
        private void DoOnUIOpenAction(string uiid, bool show)
        {
            if (!show)
            {
                //关闭前面一些界面
                List<string> closeUIList = GetUICloseList(uiid);
                for (int i = 0; i < closeUIList.Count; i++)
                {
                    if (!string.IsNullOrEmpty(closeUIList[i]))
                        RemoveUIImmediate(closeUIList[i]);
                }
            }
            //隱藏上一个界面（一般非全屏才需要這麽做）
            BaseUIData baseUIData = GetUIInitData<BaseUIData>(uiid);
            string needHideUI = baseUIData.GetAsyncFinishedHideUI();
            if (!string.IsNullOrEmpty(needHideUI))
            {
                BaseUI needBaseUI = this.TryGetUI(needHideUI);
                this.SetUIState(needBaseUI, show);
            }
        }
        #endregion

        #region 异步加载UI的Asset资源
        // 7：同步加载UI资源
        private void LoadUIAssetAsync(string uiid, Action<BaseUILogic> callBack = null)
        {
            var uiAsset = uiid;
            string uiAssetPath = GetUIPrefabPath(uiAsset);
            if (GameResolutionSystem.Inst.IsLandscape)
            {
                //如果有横版的UI，使用横版
                if (m_UILandscapeABMap.TryGetValue(uiid, out var hAssetName))
                {
                    uiAssetPath = GetUIPrefabPath(hAssetName);
                }
            }

            if (m_AllAddedUIDic.ContainsKey(uiid))
            {
                BaseUI baseUI = m_AllAddedUIDic[uiid];
                if (baseUI != null)
                {
                    AsyncFinished(baseUI.gameObject, uiAsset, UIInitDataList[uiid], callBack);
                    return;
                }
            }

            // 使用编辑器资源目录中的资源
            // string uiAssetPath = AssetUtility.GetUIPrefabPath(uiAsset);
            GameRes.LoadAssetAsync<GameObject>(uiAssetPath, (result) =>
            {
                if (!result.isDone)
                {
                    GameLog.LogError("UIprefab没有找到，路径：" + uiAssetPath);
                }
                else
                {
                    AsyncFinished(result.asset, uiAsset, UIInitDataList[uiid], callBack);
                }
            });
        }
        #endregion

        #region 修改UI层级
        private void RefreshUICanvas(int canvasIndex)
        {
            int index = 0;
            bool isRefreshOrder = false;
            int len = BaseUILayerCountList.Count;
            for (int i = 0; i < len; i++)
            {
                if (m_AllAddedUIDic.ContainsKey(BaseUILayerCountList[i]))
                {
                    BaseUI ui = m_AllAddedUIDic[BaseUILayerCountList[i]];
                    if ((int)ui.canvasFlag == canvasIndex)
                    {
                        int order = canvasIndex * MainCanvasSortingOrderInterval + (++index) * UICanvaseSortingOrderInterval;
                        if (order != ui.UICanvas.sortingOrder)
                        {
                            //GameLog.LogError("11111111 ==>>>>>>>>>>>>>>>>>>>>>>>>>>> " + ui.UICanvas.sortingOrder +" === " + order + " ==== " + canvasIndex + " == " + BaseUILayerCountList[i] + " == " + index);
                            if (!ui.UICanvas.overrideSorting)
                                ui.UICanvas.overrideSorting = true;
                            ui.UICanvas.sortingOrder = order;
                            isRefreshOrder = true;
                            ui.GameUIParticalLoaders_V2RefreshSortingOrder();
                            ui.UpdateGameSortingElement_Canvas();
                        }
                        ui.InvokeCanvasRefreshAction();
                    }
                }
            }

            //如果有UI层级发生变化派发事件
            if (isRefreshOrder)
                GameEvent.DispatchEvent(CE_UI_DEPTHCHANGED.ID);
        }
        #endregion

        #region 对新打开的界面进行一个前置处理
        private void UIBeforeProcessing(string uiid, BaseUI baseUI)
        {
            var uidata = GetUIInitData<BaseUIData>(uiid);
            int uiType = GetUITableData(uiid).UIType;
            bool forceVisible = uidata.GetForceVisible();
            if (!forceVisible)
            {
                if (uiType == (int)UITYPE.FULL)
                {
                    int uiHasInAniamion = GetUITableData(uiid).HasInAnimation;
                    if (1 == uiHasInAniamion)
                    {
                        baseUI.IsOpenOrRemoveing = true;
                        baseUI.AddInAnimCompleteListener(FullUIAfterProcessing);
                    }
                    else
                        FullUIAfterProcessing(uiid);
                }
                else if (uiType == (int)UITYPE.BLUR || uiType == (int)UITYPE.BLURNORMAL)
                {
                    //暂时屏蔽背景虚化UI
                    //同时只能存在一个BlurUI
                    //if (!HasBlurUI)
                    //{
                    //    UIScreenShot(baseUI, true, uiType == (int)UITYPE.BLUR);
                    //    FullUIAfterProcessing(uiid);
                    //}
                    //else
                    //{
                    DoOnUIOpenAction(uiid, false);
                        SetUIState(baseUI, true);
                    //}
                }
            }
            if (uiType == (int)UITYPE.NOFULL)
            {
                DoOnUIOpenAction(uiid, false);
                //当一个非全屏界面被某个上层逻辑隐藏（某些非界面是额外手动控制隐藏的） 那么再次打开它的话 也能够显示它
                if (baseUI.UICurLayer == GlobalFieldDefine.UIUnVisibleLayer)
                {
                    SetUIState(baseUI, true);
                }
            }
        }
        #endregion

        #region 当前界面加载完成且动画播完之后的一些后处理逻辑
        private void FullUIAfterProcessing(string uiid)
        {
            //全屏界面加入FullUIStack队列
            if (!FullUIStack.Contains(m_AllAddedUIDic[uiid]))
                FullUIStack.Add(m_AllAddedUIDic[uiid]);
            m_AllAddedUIDic[uiid].IsOpenOrRemoveing = false;
            SetFullUIVisible(uiid, false);

            //打开当前界面并且动画播放完后需要关闭或这隐藏一些别动界面，在这里处理
            DoOnUIOpenAction(uiid, false);
        }
        #endregion

        #region RemoveUIInLayerBuffer
        private void RemoveUIInLayerBuffer(string uiid)
        {
            BaseUI baseUI = m_AllAddedUIDic[uiid];
            int uiType = GetUITableData(uiid).UIType;
            if (uiType != (int)UITYPE.NOFULL)
            {
                if (FullUIStack.Contains(baseUI))
                    FullUIStack.Remove(baseUI);
                if (uiType == (int)UITYPE.BLUR || uiType == (int)UITYPE.BLURNORMAL)
                    UIScreenShot(baseUI, false);
                m_AllAddedUIDic.Remove(uiid);
                SetFullUIVisible(uiid, true);
            }
            else
                m_AllAddedUIDic.Remove(uiid);
            GameLog.Log("RemoveUI ================================> " + uiid + "-" + Time.time);
        }
        #endregion

        #region 当打开一个全屏ui设置其它界面的可见性
        private void SetFullUIVisible(string uiid, bool state)
        {
            if (state && FullUIStack.Count == 0)
            {
                ShowUIMainOnly(true);
                return;
            }

            int maxOrderIndex = 0;
            int maxOrder = 0;
            for (int i = 0; i < FullUIStack.Count; i++)
            {
                if (FullUIStack[i].IsOpenOrRemoveing) continue;
                if (maxOrder < FullUIStack[i].UICanvas.sortingOrder)
                {
                    maxOrder = FullUIStack[i].UICanvas.sortingOrder;
                    maxOrderIndex = i;
                }
                if (!state)
                {
                    if (FullUIStack[i].UIName != uiid)
                    {
                        if (GlobalFieldDefine.UIVisibleLayer == FullUIStack[i].UICurLayer)
                        {
                            SetUIState(FullUIStack[i], false);
                        }
                    }
                }
            }
            if ((FullUIStack[maxOrderIndex].UICurLayer ^ GlobalFieldDefine.UIVisibleLayer) != FullUIStack[maxOrderIndex].UICurLayer)
                SetUIState(FullUIStack[maxOrderIndex], true);
            ShowUIMainOnly(false);
        }
        #endregion

        #region 打开非全屏界面屏幕截图
        private void CreateUIScreenShotBG()
        {
            // GameObject uiScreenShotBG = LoadPublicPrefabFromAB("UIScreenShotBG", m_GameUISystemObj.transform);
            // UIScreenShotBG = uiScreenShotBG.GetComponent<UIScreenShotBG>();
        }

        //这里是截屏是给背景虚化用的，因为资源加载问题，暂时先屏蔽掉
        private void UIScreenShot(BaseUI baseUI, bool screenShot, bool isBlur = false)
        {
            //if (screenShot)
            //{
            //    if (null == baseUI) return;
            //    if (ignorUIIDList.Contains(baseUI.UIName))
            //    {
            //        GameLog.LogError("常驻UI为何要配成带截屏的界面类型 " + baseUI.UIName);
            //        return;
            //    }
            //    HasBlurUI = true;

            //    if (m_UICamera != null)
            //    {
            //        //m_UICamera.backgroundColor = Color.white;
            //    }
            //    if (null == UIScreenShotBG)
            //        CreateUIScreenShotBG();
            //    SetUIState(baseUI, false);
            //    UIScreenShotBG.ScreenShot(baseUI, isBlur);
            //    SetUIState(baseUI, true);
            //}
            //else
            //{
            //    if (null != UIScreenShotBG && baseUI == UIScreenShotBG.GetBaseUI())
            //    {
            //        HasBlurUI = false;

            //        if (m_UICamera != null)
            //        {
            //            m_UICamera.backgroundColor = Color.black;
            //        }
            //        GameObject.Destroy(UIScreenShotBG.gameObject);
            //        UIScreenShotBG = null;
            //    }
            //}
        }
        #endregion

        #region UI异步加载完成的回掉
        private void AsyncFinished(UnityEngine.Object obj, string uiId, System.Object param, Action<BaseUILogic> callBack = null)
        {
            if (null == obj)
            {
                GameLog.LogError($"ui异步加载出错: assetName {uiId} ");
                return;
            }
            if (!BaseUILayerCountList.Contains(uiId))
            {
                GameLog.LogWarning("ui异步加载还未完成，但是界面已经被关闭因此界面加载完成后，直接跳过 " + uiId);
                // res todo 1
                // AssetBundlePoolSystem.Inst.UnLoadAssetByBundleName(GameAssetType.UI, abName);
                return;
            }
            BaseUI ui = DoCreateUIGameObj(uiId, obj as GameObject);
            if (null == ui)
            {
                GameLog.LogError("BaseUI " + uiId + " is null");
                return;
            }
            if (null != ui.UILogicInst)
            {
                BaseUILogic baseUILogic = (ui.UILogicInst as BaseUILogic);
                if (null != baseUILogic)
                {
                    baseUILogic.OnAsyncCompleted(uiId, param);
                    callBack?.Invoke(baseUILogic);
                }
            }
        }
        #endregion

        #region 如果属于规则触发，则需要弹出下个规则弹框
        private void PopUIManagerReset(string _uiid)
        {
            if (mPopUIManager.IsPopType(_uiid))
            {
                mPopUIManager.RemovePopUI(_uiid);
                mPopUIManager.PopPopUI();
            }
        }
        #endregion

        #region 带退出动画的界面 关闭的时候优先显示上个界面 不然穿帮
        private void ShowBeforeUI()
        {
            if (FullUIStack.Count >= 2)
            {
                int maxOrderIndex = 0;
                int maxOrder = 0;
                for (int i = 0; i < FullUIStack.Count; i++)
                {
                    if (FullUIStack[i].IsOpenOrRemoveing) continue;
                    if (maxOrder < FullUIStack[i].UICanvas.sortingOrder)
                    {
                        maxOrder = FullUIStack[i].UICanvas.sortingOrder;
                        maxOrderIndex = i;
                    }
                }
                //GameLog.LogError(FullUIStack[maxOrderIndex].UIName +" uiid " + _uiid);
                SetUIState(m_AllAddedUIDic[FullUIStack[maxOrderIndex].UIName], true);
            }
            else
                ShowUIMainOnly(true);
        }
        #endregion
        #endregion

        #region ===== 外部功能调用或其它 ===========================

        private void OnScreenChange(BaseGameEvent obj)
        {
            CanvasScaler canvasScaler = m_RootObj.GetComponent<CanvasScaler>();
            canvasScaler.referenceResolution = GameResolutionSystem.Inst.StandardResolutionSize;

            foreach (var canvasRT in canvasTransList)
            {
                ScreenFitUtil.Inst.AdjustSuperHeightCanvas(canvasRT);
            }

            if (UI_CommonUIMaskRT != null)
            {
                var marginSize = ScreenFitUtil.MarginSize;
                if (!GameResolutionSystem.Inst.IsPortrait)
                {
                    marginSize = new Vector2Int(marginSize.y, marginSize.x);
                }
                UI_CommonUIMaskRT.sizeDelta = marginSize;
            }
        }

        #region 涟漪
        private RipplingShader m_RipplingShader;
        private GameObject m_GaussianBlurFilterObj;
  
        #endregion

        #region CommandBuffer
        /// <summary>
        /// 向UI摄像机增加一个commandbuffer
        /// type为Update的时候dependedGO不可为空
        /// </summary>
        /// <param name="type"></param>
        /// <param name="cbFunc"></param>
        /// <param name="dependedGO"></param>
        public void PushCommandBufferFunc(System.Func<UnityEngine.Rendering.CommandBuffer, UnityEngine.Rendering.CameraEvent> cbFunc,
                                                    CameraCommandBufferExecuter.CBType type = CameraCommandBufferExecuter.CBType.Once)
        {
            if (m_UICommandBufferExecuter != null)
            {
                m_UICommandBufferExecuter.PushCBFunc(type, cbFunc);
            }
        }
        /// <summary>
        /// 开启全屏泛光Bloom
        /// </summary>
        /// <param name="tarBloomParam"></param>
        public void EnableBloom(PostProcessingBloomParam tarBloomParam = null)
        {
            if (m_UICommandBufferExecuter != null)
            {
                m_UICommandBufferExecuter.EnableBloom(tarBloomParam);
            }

        }
        /// <summary>
        /// 关闭全屏泛光
        /// </summary>
        public void DisableBloom()
        {
            if (m_UICommandBufferExecuter != null)
            {
                m_UICommandBufferExecuter.DisableBloom();
            }

        }
        #endregion

        /// <summary>
        /// 截屏的时候隐藏点击特效 tips 跑马灯
        /// </summary>
        /// <param name="show">true 显示 false 隐藏</param>
        public void UIScreenShotBeforLogic(bool show)
        {
            //处理点击特效
            if (null != InputManager.onClickParticle)
                InputManager.onClickParticle.gameObject.SetActive(show);
            //处理tips和跑马灯 后续继续加……
            BaseUI baseUI_tips = TryGetUI(UIID.UI_NoticeTipsUP);
            //BaseUI baseUI_broadCast = TryGetUI(UIID.UI_Broadcast);
            if (null != baseUI_tips)
                SetUIState(baseUI_tips, show);
            //if (null != baseUI_broadCast)
            //    SetUIState(baseUI_broadCast, show);
        }

        #endregion
        public void ClearRecycleUIAll()
        {
            foreach (var VARIABLE in m_recycleAllUIStr)
            {
                BaseUI baseUIOld = m_recycleAllBaseUIDic[VARIABLE];
                GameObject.DestroyImmediate(baseUIOld.gameObject);
            }
            m_recycleAllBaseUIDic.Clear();
            m_recycleAllUIStr.Clear();
        }

        #region ===== 下面全部是Editor代码=========================

        #endregion
    }
}
