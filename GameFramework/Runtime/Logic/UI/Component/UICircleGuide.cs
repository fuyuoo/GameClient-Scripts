using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    public class UICircleGuide : MonoBehaviour
    {
        private float r; // 镂空区域圆形的半径
        private float scaleR; //变化之前的半径大小
        private float timer; //计时器
        private float time; // 时间
        private bool isScaling; // 是否正在变化
        protected Material material; // 材质
        protected Vector3 center; // 镂空区域的中心
        Canvas canvas;
        protected RectTransform target; // 要显示的目标,通过目标计算镂空区域的中心，宽高
        protected Vector3[] targetCorners = new Vector3[4]; //存储要镂空组件的四个角的数组
        [SerializeField] private Material rectMat;

        [SerializeField] private Material circleMat;

        //需要image,
        private Image mask;

        private void Awake()
        {
            canvas = transform.parent.GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogWarning("Failed to get Canvas component in parent hierarchy.");
            }
        }

        protected void Start()
        {
            // 获取材质
            material = transform.GetComponent<GameImage>().material;
            //如果没有获取到材质，就抛出异常
            if (material == null)
            {
                throw new System.Exception("为获取到材质");
            }
        }

        public void Guide(RectTransform rectTransform, float r)
        {
            if (rectTransform == null)
            {
                Debug.LogError("rectTransform is null");
                return;
            }

            transform.GetComponent<GameImage>().material = circleMat;
            material = transform.GetComponent<GameImage>().material;
            this.target = rectTransform; // 将传进来的目标组件赋值给target

            // 获取中心点
            // GetWorldCorners:在世界空间中得到计算的矩形的角。参数角的数组
            target.GetWorldCorners(targetCorners);

            // 讲四个角的世界坐标转为局部坐标坐标
            for (int i = 0; i < targetCorners.Length; i++)
            {
                targetCorners[i] = WorldToScreenPoint(canvas, targetCorners[i]);
            }

            //计算中心点
            center.x = targetCorners[0].x + (targetCorners[3].x - targetCorners[0].x) / 2;
            center.y = targetCorners[0].y + (targetCorners[1].y - targetCorners[0].y) / 2;
            //设置材质的中心点
            material.SetVector("_Center", center);
            float width = (targetCorners[3].x - targetCorners[0].x) / 2;
            float height = (targetCorners[1].y - targetCorners[0].y) / 2;
            //计算半径,宽/2的平方 + 高/2的平方，之后开方
            r = Mathf.Sqrt(width * width + height * height);
            // 赋值给材质
            material.SetFloat("_Slider", r);
        }

        public void Guide(RectTransform rectTransform, float w, float h)
        {
            transform.GetComponent<GameImage>().material = rectMat;
            material = transform.GetComponent<GameImage>().material;
            this.target = rectTransform; // 将传进来的目标组件赋值给target

            // 获取中心点
            // GetWorldCorners:在世界空间中得到计算的矩形的角。参数角的数组
            target.GetWorldCorners(targetCorners);

            // 讲四个角的世界坐标转为局部坐标坐标
            for (int i = 0; i < targetCorners.Length; i++)
            {
                targetCorners[i] = WorldToScreenPoint(canvas, targetCorners[i]);
            }


            //计算中心点
            center.x = targetCorners[0].x + (targetCorners[3].x - targetCorners[0].x) / 2;
            center.y = targetCorners[0].y + (targetCorners[1].y - targetCorners[0].y) / 2;
            //设置材质的中心点
            material.SetVector("_Center", center);
            //方形
            //设置材质的宽高
            material.SetFloat("_SliderX", w);
            material.SetFloat("_SliderY", h);
        }

        public void ResetGuide()
        {
            transform.GetComponent<GameImage>().material = null;
            // material = transform.GetComponent<GameImage>().material;
            // //设置材质的中心点
            // material.SetVector("_Center", center);
            // //方形
            // //设置材质的宽高
            // material.SetFloat("_SliderX", 0);
            // material.SetFloat("_SliderY", 0);
        }

        // 功能性的方法，不需要重写，所以不需要创建成虚方法
        public Vector2 WorldToScreenPoint(Canvas canvas, Vector3 world)
        {
            //把世界坐标转化为屏幕坐标
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, world);

            // 屏幕坐标转换为局部坐标
            //out的是vector2类型，事先声明
            Vector2 localPoint;
            RectTransform targetRect = canvas.transform.parent.GetComponent<RectTransform>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRect, screenPoint, canvas.worldCamera,
                    out localPoint);
            return localPoint;
        }

        private void Update()
        {
            if (isScaling)
            {
                // 每秒变化1/time,时间越短变化的就得越快
                //deltaTime时间增量，保证不同帧率移动的是一样的
                timer += Time.deltaTime * 1 / time;
                this.material.SetFloat("_Slider", Mathf.Lerp(scaleR, r, timer));
                if (timer >= 1)
                {
                    timer = 0;
                    isScaling = false;
                }
            }
        }
    }
}