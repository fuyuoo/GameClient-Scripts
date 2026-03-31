using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameFramework.Logic
{
    /// <summary>
    /// 这个类用来处理游戏UI系统的扩展功能
    /// </summary>
    public static class GameUIEx
    {
        #region ==== UI 上 组件的 显示 操作，扩展方法
        /// <summary>
        /// 显示此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void ShowOnUI(this UIBehaviour go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 0;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 显示此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void ShowOnUI(this GameObject go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 0;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 显示此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void ShowOnUI(this RectTransform go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 0;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 显示此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void ShowOnUI(this Transform go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 0;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 透明
        /// </summary>
        /// <param name="text"></param>
        public static void SetLucency(this GameText text)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, 100.0f / 255);
        }
        /// <summary>
        /// 正常
        /// </summary>
        public static void SetNormal(this GameText text)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, 255f / 255);
        }
        /// <summary>
        /// 透明
        /// </summary>
        public static void SetLucency(this GameImage img)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, 100.0f / 255);
        }
        /// <summary>
        /// 正常
        /// </summary>
        public static void SetNormal(this GameImage img)
        {
            img.color = new Color(img.color.r, img.color.g, img.color.b, 255f / 255);
        }

        public static void SetActive(this GameButton btn, bool b)
        {
            btn.gameObject.SetActive(b);
        }
        #endregion

        #region ==== UI 上 组件的 隐藏 操作，扩展方法
        /// <summary>
        /// 隐藏此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void HidOnUI(this UIBehaviour go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 90;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 隐藏此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void HidOnUI(this GameObject go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 90;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }

        /// <summary>
        /// 隐藏此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void HidOnUI(this RectTransform go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 90;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }


        /// <summary>
        /// 隐藏此UI对象
        /// <para>注意：此接口通过旋转目标对象的Y值到90度从而达到在UI上隐藏的效果，如果此方式不能满足你的隐藏需求或者有冲突，则应该使用SetActive来进行 隐藏/显示 操作</para>
        /// </summary>
        /// <param name="go"></param>
        public static void HidOnUI(this Transform go)
        {
            var rotation = go.transform.localRotation.eulerAngles;
            rotation.y = 90;
            go.transform.localRotation = Quaternion.Euler(rotation);
        }
        #endregion

    }
}
