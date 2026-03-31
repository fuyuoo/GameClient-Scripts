using System.Collections;
using System.Collections.Generic;
//using GameFramework.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Numerics;
using Vector2 = UnityEngine.Vector2;


namespace GameFramework.Logic {

    /// <summary>
    /// 拖拽脚本
    /// </summary>
    public class DragScript : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private GameImage m_TargetImage;//当前拖拽的按钮上的图片

        private GameImage m_MoveImage;//跟随鼠标移动的图片
        private RectTransform m_MoveLayer;//移动层

        private Camera m_Camera;//ui相机

        private Action m_BeginCallBack;//拖拽开始回调
        private Action m_DragCallBack;//拖拽过程回调
        private Action m_EndDragCallBack;//拖拽抬起回调
        private bool m_InitOver;//初始化完毕
        private bool m_CanDrag;//根据条件 是否可以拖拽
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
        //设置当前拖拽的按钮上的图片 也可以getcomponent
        public void Init(GameImage targetImg, GameImage moveImage, RectTransform layer, Camera camera,Action beginCallBack,Action dragCallBack,Action endDragCallBack)
        {
            m_TargetImage = targetImg;
            m_MoveImage = moveImage;
            m_MoveLayer = layer;
            m_Camera = camera;

            m_BeginCallBack = beginCallBack;
            m_DragCallBack = dragCallBack;
            m_EndDragCallBack = endDragCallBack;

            if (m_TargetImage == null || m_MoveImage == null || m_MoveLayer == null || m_Camera == null)
            {
                m_InitOver = false;
            }
            else {
                m_InitOver = true;
            }

            m_CanDrag = true;
        }
        //通过物品数量 设置是否可以拖拽
        public void SetCanDragByItemNum(int num)
        {
            m_CanDrag = num > 0;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            //GameLog.LogError("OnBeginDrag:");
            if (!m_InitOver) return;
            if (!m_CanDrag) return;

            m_MoveImage.gameObject.SetActive(true);
            m_MoveImage.sprite = m_TargetImage.sprite;

            m_BeginCallBack?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            //GameLog.LogError("OnDrag:");
            if (!m_InitOver) return;
            if (!m_CanDrag) return;

            Vector2 pos;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(m_MoveLayer, Input.mousePosition, m_Camera, out pos)) {
                m_MoveImage.transform.localPosition= pos;
            }

            m_DragCallBack?.Invoke();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            //GameLog.LogError("OnEndDrag:");
            if (!m_InitOver) return;
            if (!m_CanDrag) return;

            m_MoveImage.gameObject.SetActive(false);

            m_EndDragCallBack?.Invoke();
        }


    }
}


