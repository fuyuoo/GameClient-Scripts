using System.Collections.Generic;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine.UI;
using UnityEngine;

namespace GameFramework.Logic
{
    // 添加到AddCompentMenu中
    [AddComponentMenu("游戏UI/GameImage")]
    public class GameImage : Image
    {
        #region  ======================= 编辑器下 使用的脚本内容 =======================
#if UNITY_EDITOR
        #region 属性定义
        // todo...
        #endregion

        #region 属性变化，和属性检查
        // 控件被重置回默认值后的回调！在这里处理初始化操作！
        protected  sealed override  void Reset()
        {
            base.Reset();
            if (!Application.isPlaying)
                OnInitOver();
        }
        // 属性发生变化后的回调，用来处理纹理是否正确，各项配置是否合理，例如: ImageType这个选项不可以选择Tiled
        protected  sealed override  void OnValidate()
        {
            base.OnValidate();
            if (!Application.isPlaying)
                OnUpdatedValue();
            maskable = IsMaskAble;
        }

        // 删除GameImage的时候回调
        protected sealed override void OnDestroy()
        {
            base.OnDestroy();

            if (!Application.isPlaying)
                DoDestroy();
        }
        #endregion

        #region 私有接口 
        // 组件初始化完毕的回调，这里处理需要的操作，以及属性设置！
        private void OnInitOver()
        {
            GameButton btn = gameObject.GetComponent<GameButton>();
            if (btn == null)
            {
                raycastTarget = false;
            }
        }

        // 属性发生变化,进行必要的检查 
        private void OnUpdatedValue()
        {
            // 检查Type属性设置
            CheckImageType();
            // 检查raycastTarget属性设置
            CheckRayCastTarget();
           
        }

        // 销毁时回调
        private void DoDestroy()
        {
            // TODO....
        }

        // 检查Type属性设置
        private void CheckImageType()
        {
            return;
//             if (type == Type.Tiled)
//             {
//                 string strText = "出于性能考虑，GameImage的Type不可以使用Tiled值！Tiled会产生大量的网格，导致性能消耗过大！";
//                 GameEditor.Core.GameEditorUtility.Inst.DialogAndDebug(strText, "提示");
//                 GameLog.Info(strText);
//                 type = Type.Simple;
//             }
        }

        // 检查raycastTarget属性设置
        private void CheckRayCastTarget()
        {
            GameButton btn = gameObject.GetComponent<GameButton>();
            if (raycastTarget == true)
            {
                // 暂时不跟btn绑定，可以手动关闭。
                //if (btn == null)
                //{
                //    string path = GameEditor.Core.GameEditorUtility.Inst.GetPathFromParentToSelf(null, transform);
                //    //GameEditor.Core.GameEditorUtility.Inst.DialogAndDebug(path + "\n出于性能考虑，GameImage的raycastTarget不可以在没有GameButton的时候单独开启，为了降低点击操作造成的cpu消耗！", "提示");
                //    GameLog.Info("出于性能考虑，" + path + "的GameImage的raycastTarget不可以在没有GameButton的时候单独开启，为了降低点击操作造成的cpu消耗！");
                //    raycastTarget = false;
                //}
            }
            else
            {
                if (btn != null)
                {
                    string path = GameEditor.Core.GameEditorUtility.Inst.GetPathFromParentToSelf(null, transform);
                    GameEditor.Core.GameEditorUtility.Inst.DialogAndDebug(path + "\n无法关闭raycastTarget，因为组件GameButton需要依赖于这个属性才能响应点击操作！", "提示");
                    //GameLog.Info("无法关闭raycastTarget，因为组件GameButton需要依赖于这个属性才能响应点击操作！");
                    raycastTarget = true;
                }
            }
        }
        #endregion


#endif
        #endregion

        #region  ======================== 运行时扩展代码 =========================
        /// <summary>
        /// GameImage动画的更新类型，GlobalUpdate：使用全局更新 , 更新频率固定   SelfUpdate:使用自定义的更新, 更新频率可自定义
        /// </summary>
        public enum ImageAnimUpdateType
        {
            /// <summary>
            /// 使用全局更新, 更新频率固定
            /// </summary>
            GlobalUpdate,
            /// <summary>
            /// 使用自定义的更新, 更新频率可自定义
            /// </summary>
            SelfUpdate,
        }

        /// <summary>
        /// 是否支持不规则点击
        /// </summary>
        public bool usedCollider2DForHitTest = false;
        /// <summary>
        /// 开启不规则点击后的碰撞盒
        /// </summary>
        public PolygonCollider2D polygon = null;
        /// <summary>
        /// 是否开启序列帧动画功能
        /// </summary>
        public bool IsUseAnimImage = false;
        /// <summary>
        /// 动画更新类型，使用全局更新 还是自定义更新！
        /// </summary>
        public ImageAnimUpdateType animUpdateType = ImageAnimUpdateType.GlobalUpdate;
        /// <summary>
        /// 更新频率
        /// </summary>
        public float updateRate = 0.1f;
        /// <summary>
        ///  执行更新的次数，-1表示无限循环，其他数字表示循环播放序列帧的次数，整个循环播放完为1次
        /// </summary>
        public int loopCount = -1;
        /// <summary>
        /// 动画的所有序列帧对象数组
        /// </summary>
        [SerializeField]
        public List<FrameSprite> frameSpriteList;
        //是否支持Mask，默认false
        [SerializeField]
        public bool IsMaskAble = false;// 默认情况下 GameImage不支持遮罩 
        // 序列帧动画当前的播放位置
        private int imageAnimIndex = -1;

        [SerializeField]
        private int languageAssetID = 0;
        public int LanguageAssetID { get { return languageAssetID; } }

        #region 颜色置灰
        private bool colorGray;
		public bool ColorGray
		{
			get
			{
				return colorGray;
			}
			set
			{
				if (colorGray == value) return;
				colorGray = value;
				ImageColorGray(colorGray);
			}
		}
		#endregion
		//初始化
		protected sealed override  void Awake()
        {
            base.Awake();
            maskable = IsMaskAble;  // 运行时要单独设置是否开启状态，这个状态是个属性不是字段，只能运行时初始化！

            if (languageAssetID > 0)
            {
                GameLocalization.LoadSprite(languageAssetID, (sp) =>
                {
                    if (sp != null)
                    {
                        sprite = sp;
                    }
                });
            }

            InitImageAnim();
        }

        // 开始初始化 Image动画相关功能
        private void InitImageAnim()
        {
            // 开始初始化 Image动画相关功能
            bool isAnimDataOk = CheckImageAnimDataIsOK();
            if (isAnimDataOk)
            {
                if (animUpdateType == ImageAnimUpdateType.GlobalUpdate)
                {
                    GameTimer.AddTimeUpdateListenerDepend(0.1f, -1, TimeType.scaledTime, gameObject, (timeCallBackEvent) =>
                    {
                        float index = Time.timeSinceLevelLoad * 10;  // 因为上面0.1f的更新频率 所以这里需要*10
                        SetNextSprite((int)index);
                    });
                }
                else if (animUpdateType == ImageAnimUpdateType.SelfUpdate)
                {
                    int allLoopCount = loopCount * frameSpriteList.Count;
                    GameTimer.AddTimeUpdateListenerDepend(updateRate, allLoopCount, TimeType.scaledTime, gameObject, (timeCallBackEvent) =>
                    {
                        SetNextSprite();
                    });
                }
            }
        }

        /// <summary>
        /// 重载此方法，跳过不必要的base.GetModifiedMaterial操作，这个很消耗性能！
        /// </summary>
        /// <param name="baseMaterial"></param>
        /// <returns></returns>
        public  sealed override  Material GetModifiedMaterial(Material baseMaterial)
        {
            if (maskable)
                return base.GetModifiedMaterial(baseMaterial);
            else
                return baseMaterial;
        }
        
        /// <summary>
        /// 修改： 这个接口重写了，默认使用的方式需要开启read操作
        /// </summary>
        /// <param name="screenPoint"></param>
        /// <param name="eventCamera"></param>
        /// <returns></returns>
        public  sealed override  bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (usedCollider2DForHitTest)
            {
                //开启不规则点击功能呢
                if (polygon == null)
                {
                    GameLog.LogError(name + "开启了不规则点击功能，但是没有Collider2D组件！");
                    return false;
                }
                else if(eventCamera!=null)
                {
                    int[] canvaseInfo = HotfixUtils.Inst.GetCanvasInfo();
                    int maxCanvase = canvaseInfo[0];
                    int mainCanvasSortingOrderInterval = canvaseInfo[1];
                    int spaceOfCanvase = canvaseInfo[2];
                    int canvasIndex = this.canvas.sortingOrder / mainCanvasSortingOrderInterval;
                    float pointZ = spaceOfCanvase * (maxCanvase - canvasIndex);
                    Vector3 worldPos = eventCamera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, pointZ));
                    bool flag = polygon.OverlapPoint(worldPos);
                    return flag;

                }
                else
                {
                    return base.IsRaycastLocationValid(screenPoint, eventCamera);
  
                }

            }
            else
            {
                // 没开启不规则点击则使用默认的点击
                return base.IsRaycastLocationValid(screenPoint, eventCamera);
            }
        }


        /// <summary>
        /// 获取下一个可用的sprite , 仅限imageAnim序列帧动画功能使用
        /// </summary>
        /// <returns></returns>
        public void SetNextSprite(int animindex = -1)
        {
            if (!IsUseAnimImage) return;
            if (animindex < 0)
                imageAnimIndex++;
            else
                imageAnimIndex = animindex;
            int index = imageAnimIndex % frameSpriteList.Count;           
            sprite = frameSpriteList[index].m_sprite;
            gameObject.transform.localEulerAngles = new Vector3(0, 0, frameSpriteList[index].m_offset);
        }


        // 检查是否Ok
        private bool CheckImageAnimDataIsOK()
        {
            if (!IsUseAnimImage) return false; // 没开启直接跳过
            if (frameSpriteList.Count <= 0) return false;// 动画列表为空也直接跳过
            return true;
        }
		private void ImageColorGray(bool gray = true)
		{
			if (gray)
				material =  HotfixUtils.Inst.GetUIMaterialByType(3);
			else
				material = null;
		}
		#endregion
	}

    /// <summary>
    /// 序列帧图片
    /// </summary>
    [System.Serializable]
    public class FrameSprite {
        [SerializeField]
        public Sprite m_sprite;
        [SerializeField]
        public int m_offset = 0;
    }
}
