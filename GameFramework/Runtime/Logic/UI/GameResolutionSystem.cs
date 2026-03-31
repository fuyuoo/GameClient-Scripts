using System;
using System.Collections;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.SDK;
using UnityEngine;

namespace GameFramework.Logic
{
    public sealed partial class GameResolutionSystem
    {
        #region ===== 单例 ===================

        public SystemState systemState { get; set; }

        // 单例
        private static GameResolutionSystem m_Inst;

        // private 构造函数, 禁止外部new操作，如果使用单例工厂需要暴露public构造函数，所以不使用单例工厂
        private GameResolutionSystem()
        {
            systemState = SystemState.Null;
        }

        /// <summary>
        /// 单例
        /// </summary>
        public static GameResolutionSystem Inst
        {
            get
            {
                if (m_Inst == null)
                {
                    m_Inst = new GameResolutionSystem();
                    m_Inst.CheckPortrait();
                }

                return m_Inst;
            }
        }

        #endregion

        #region ===== 属性 字段定义 =============

        public bool IsPortrait { get; private set; }

        public bool IsLandscape
        {
            get { return !IsPortrait; }
        }

        //标准最大分辨率 如果超了就按这个尺寸计算
        private Vector2Int highResolutionSize = new Vector2Int(1080, 1920);

        public Vector2Int HighResolutionSize
        {
            get { return highResolutionSize; }
        }

        //小场景和小模型的rt分辨率
        private Vector2Int lowResolutionSize = new Vector2Int(384, 684);

        public Vector2Int LowResolutionSize
        {
            get { return lowResolutionSize; }
        }

        //标准分辨率
        private Vector2Int standardResolutionSize = new Vector2Int(1080, 1920);

        public Vector2Int StandardResolutionSize
        {
            get { return IsPortrait ? new Vector2Int(1080, 1920) : new Vector2Int(1920, 1080); }
        }

        //当前设定分辨率
        private Vector2Int screenResolutionSize = new Vector2Int(1080, 1920);

        public Vector2Int ScreenResolutionSize
        {
            get { return screenResolutionSize; }
        }

        //标准分辨率 高/宽比例
        private float standardResolutionRatio = 1.777778f;

        public float StandardResolutionRatio
        {
            get { return IsPortrait ? standardResolutionRatio : (1.0f / standardResolutionRatio); }
        }

        //标准最大分辨率 高/宽比例
        private float maxResolutionRatio = 1.33333f;

        public float MaxResolutionRatio
        {
            get { return IsPortrait ? maxResolutionRatio : (1.0f / maxResolutionRatio); }
        }

        public Vector2Int UICanvasSize
        {
            get { return CalUICanvasSize(); }
        }

        #endregion

        //横竖屏检测
        private void CheckPortrait()
        {
            IsPortrait = Screen.height > Screen.width;
        }

        /// <summary>
        /// 切换横竖屏
        /// </summary>
        /// <param name="portrait"></param>
        /// <param name="OnChangeFinished"></param>
        public void ChangeScreen(bool portrait, Action OnChangeFinished)
        {
            if (IsPortrait == portrait)
            {
                OnChangeFinished?.Invoke();
                return;
            }

            var targetOrientation = portrait ? ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft;
            Screen.orientation = targetOrientation;

            int frame = 0;
            long timer = 0;
            timer = GameTimer.AddTimeUpdateListenerGlobal(0.1f, -1, TimeType.unScaledTime, (evt) =>
            {
                GameLog.Info($"====>> ChangeScreen, portrait:{portrait}, curr orientation:{Screen.orientation}");
                CheckPortrait();

                bool ignore = false;
#if UNITY_EDITOR
                ignore = true;
#endif
                if (IsPortrait == portrait || ignore)
                {
                    if (frame == 0)
                    {
                        PlatformMgr.Inst.CheckNotchInScreen((hasNotch, isSphere, notchHeight) =>
                        {
                            ScreenFitUtil.Inst.SetNotchInfo(hasNotch, isSphere, notchHeight);
                        });
                    }

                    if (frame > 1)
                    {
                        ScreenFitUtil.Inst.CalculateScaler();
                        GameTimer.RemoveUpdateListener(timer);
                        GameEvent.DispatchEvent(CE_ChangeScreen.ID);
                        OnChangeFinished?.Invoke();
                    }

                    frame++;
                }
            });
        }

        /// <summary>
        /// 重设分辨率
        /// </summary>
        /// <param name="sizeHigh"></param>
        /// <param name="sizeLow"></param>
        public void SetResolutionSize(Vector2Int sizeHigh, Vector2Int sizeLow)
        {
            CheckPortrait();

            highResolutionSize.x = IsPortrait ? sizeHigh.x : sizeHigh.y;
            highResolutionSize.y = IsPortrait ? sizeHigh.y : sizeHigh.x;

            lowResolutionSize.x = IsPortrait ? sizeLow.x : sizeLow.y;
            lowResolutionSize.y = IsPortrait ? sizeLow.y : sizeLow.x;

            standardResolutionSize.x = IsPortrait ? 1080 : 1920;
            standardResolutionSize.y = IsPortrait ? 1920 : 1080;

            var size = new Vector2Int(Screen.width, Screen.height);
            GameLog.Info($"ScreenSize:{size}, high:{highResolutionSize}, low:{lowResolutionSize}");
        }

        /// <summary>
        /// 计算分辨率引起的缩放
        /// </summary>
        /// <returns></returns>
        private Vector2Int CalUICanvasSize()
        {
            var canvasSize = StandardResolutionSize;
            float currentRatio = (float)Screen.height / (float)Screen.width;
            if (IsPortrait)
            {
                //超高屏
                //如果当前设备宽高比大于标准设备宽高比采用以宽适配模式，否则采用以高适配模式
                if (currentRatio >= StandardResolutionRatio)
                {
                    canvasSize.y =
                        (int)((float)canvasSize.x / (float)Screen.width * (float)Screen.height); //宽度保持1080，高度变大
                }
                else
                {
                    canvasSize.x =
                        (int)((float)canvasSize.y / (float)Screen.height * (float)Screen.width); //高度保持1920，宽度变大
                }
            }
            else
            {
                //超宽屏
                //如果当前设备宽高比小于标准设备宽高比采用以高适配模式，否则采用以宽适配模式
                if (currentRatio <= StandardResolutionRatio)
                {
                    canvasSize.x =
                        (int)((float)canvasSize.y / (float)Screen.height * (float)Screen.width); //高度保持1080，宽度变大
                }
                else
                {
                    canvasSize.y =
                        (int)((float)canvasSize.x / (float)Screen.width * (float)Screen.height); //宽度保持1920，高度变大
                }
            }


            return canvasSize;
        }
    }
}