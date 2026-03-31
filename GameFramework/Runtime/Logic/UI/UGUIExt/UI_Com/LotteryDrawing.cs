using DG.Tweening;
using GameFramework.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameFramework.Logic
{
    public class LotteryDrawing : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler
    {
        private GameObject clone;
        private LineRenderer line;

        int i;

        //带有LineRender物体  
        public GameObject target;

        private bool _canDrawing = true;
        private int _sortingOrder;
        private Color _drawColor = new Color(183 / 255f, 126 / 255f, 69 / 255f, 1);

        private Action _complete;

        private bool _inRect = false; //是否在rect内

        private Camera uiCamera;
        public bool panelAnimInComplete; //主面板进入动画播放完毕

        void Start()
        {
            uiCamera = HotfixUtils.Inst.GetUICamera();
            //GameLog.LogError("LotteryDrawing: start");
        }

        // Update is called once per frame  
        void Update()
        {
            if (!panelAnimInComplete)
            {
                //GameLog.LogError("123");
                return;
            }

            //GameLog.LogError("456");
            if (gameObject == null) return;

            if (!_inRect) return;


            if (!_canDrawing) return;

            if (Input.GetMouseButtonDown(0))
            {
                _canDrawing = true;
                //GameLog.LogError("GetMouseButtonDown");
                //实例化对象
                if (target != null)
                {
                    clone = (GameObject)Instantiate(target, target.transform.position, Quaternion.identity,
                            gameObject.transform);

                    //GameAudio.playAudio(11211);
                    // HotfixUtils.Inst.PlayAudio(11211);

                    if (clone != null)
                    {
                        clone.SetActive(true);
                        //获得该物体上的LineRender组件  
                        line = clone.GetComponent<LineRenderer>();

                        if (line != null)
                        {
                            line.useWorldSpace = false; //用局部坐标

                            line.material = new Material(Shader.Find("Sprites/Default"));

                            line.startColor = _drawColor;
                            line.endColor = _drawColor;
                            //设置起始和结束的颜色
                            //line.SetColors(Color.red, Color.yellow);
                            //设置起始和结束的宽度  
                            line.startWidth = 0.015f;
                            line.endWidth = 0.015f;

                            line.sortingOrder = _sortingOrder + 20;
                            //line.SetWidth(0.2f, 0.1f);
                            //计数
                            i = 0;
                        }
                    }

                }
            }

            if (Input.GetMouseButton(0))
            {
                //GameLog.LogError("GetMouseButton");

                RectTransform rect = (gameObject.transform) as RectTransform;
                //GameLog.LogError("宽高: " + rect.sizeDelta);
                //GameLog.LogError("Input.mousePosition: " + Input.mousePosition);

                //Vector2 result = Vector2.zero;
                //if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, Input.mousePosition, GameUISystem.Inst.getUICamera(), out result))
                //{

                //}
                if (rect != null && uiCamera != null && line != null)
                {
                    if (RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, uiCamera))
                    {
                        ////每一帧检测，按下鼠标的时间越长，计数越多  
                        //i++;
                        ////设置顶点数  
                        //line.SetVertexCount(i);
                        ////设置顶点位置(顶点的索引，将鼠标点击的屏幕坐标转换为世界坐标)  

                        //line.SetPosition(i - 1, Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 15)));
                        //GameLog.LogError("存在");

                        //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                        //RaycastHit hitInfo;
                        //if (Physics.Raycast(ray, out hitInfo))
                        //{
                        //    GameLog.LogError("存在: "+i);
                        //    i++;
                        //    //设置顶点数  
                        //    line.SetVertexCount(i);
                        //    line.SetPosition(0, Vector3.forward * hitInfo.distance);//方向*距离，典型的Location坐标系用法
                        //}


                        Vector2 temp = Vector2.zero;
                        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, Input.mousePosition, uiCamera,
                                    out temp))
                        {
                            i++;
                            line.SetVertexCount(i);
                            line.SetPosition(i - 1, temp);

                            //GameLog.LogError("存在");
                        }

                    }
                    else
                    {
                        //GameLog.LogError("不不存在");
                    }
                }
            }

            if (Input.GetMouseButtonUp(0) && line != null)
            {
                _canDrawing = false;

                //GameLog.LogError("鼠标抬起");
                _complete?.Invoke();
                _complete = null;
            }

        }


        public void OnPointerDown(PointerEventData eventData)
        {
            //GameLog.LogError("down");
            _inRect = true;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            //GameLog.LogError("point enter");
            //_inRect = true;
        }

        public void InitSortLayer(int layer, Action complete)
        {
            _sortingOrder = layer;
            //GameLog.LogError("层级：" + layer);

            _complete = complete;
        }
    }
}