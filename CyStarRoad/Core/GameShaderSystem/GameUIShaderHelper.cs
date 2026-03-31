using System.Collections.Generic;
using GameFramework.Core;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// UI上支持的所有Shader类型
    /// </summary>
    public enum UIShaderType
    {
        /// <summary>
        /// 模糊 效果, 不支持mask遮罩
        /// </summary>
        Blur,
        /// <summary>
        /// 模糊 效果, 支持mask遮罩
        /// </summary>
        Blur_Mask,
        /// <summary>
        /// 灰度 效果 ,  不支持Mask遮罩
        /// </summary>
        GrayScale,
        /// <summary>
        /// 灰度 效果 ,  支持Mask遮罩
        /// </summary>
        GrayScale_Mask,
        /// <summary>
        /// 光线 效果
        /// </summary>
        LightingEffect,
        /// <summary>
        /// 亮度 饱和度 对比度 效果
        /// </summary>
        ColorAdjustEffect,
        /// <summary>
        /// 背景板模糊
        /// </summary>
        ScreenShotBGBlur,
		/// <summary>
		/// 涟漪
		/// </summary>
		Rippling,
		MaxFlat, // 最大值标记位
    }

    public class GameUIShaderHelper
    {
        private static GameUIShaderHelper _inst;
        public static GameUIShaderHelper Inst
        {
            get
            {
                if (_inst == null)
                    _inst = new GameUIShaderHelper();
                return _inst;
            }
        }


        private Shader m_Blur = null;
        private Shader m_Blur_Mask = null;
        private Shader m_GrayScale = null;
        private Shader m_GrayScale_Mask = null;
        private Shader m_LightingEffect = null;
        private Shader m_ColorAdjustEffect = null;

        private Dictionary<int, Shader> UIShaderDic = new Dictionary<int, Shader>((int)UIShaderType.MaxFlat);
        private Dictionary<int, Material> UIMaterialList = new Dictionary<int, Material>((int)UIShaderType.MaxFlat);

        public void Init()
        {
            Shader Blur = GameShaderSystem.Inst.GetCustomShader("UI-Blur");
            Shader Blur_Mask = GameShaderSystem.Inst.GetCustomShader("UI-Blur_Mask");
            Shader GrayScale = GameShaderSystem.Inst.GetCustomShader("UI-GrayScale");
            Shader GrayScale_Mask = GameShaderSystem.Inst.GetCustomShader("UI-GrayScale_Mask");
            Shader LightingEffect = GameShaderSystem.Inst.GetCustomShader("UI-2dxFX_Shiny_Reflect");
            Shader ColorAdjustEffect = GameShaderSystem.Inst.GetCustomShader("UI-ColorAdjustEffect");
            Shader ScreenShotBGBlur = GameShaderSystem.Inst.GetCustomShader("UI-BGGaussianBlur");
			Shader Rippling = GameShaderSystem.Inst.GetCustomShader("UI-Rippling");

			UIShaderDic.Add((int)UIShaderType.Blur, Blur);
            UIShaderDic.Add((int)UIShaderType.Blur_Mask, Blur_Mask);
            UIShaderDic.Add((int)UIShaderType.GrayScale, GrayScale);
            UIShaderDic.Add((int)UIShaderType.GrayScale_Mask, GrayScale_Mask);
            UIShaderDic.Add((int)UIShaderType.LightingEffect, LightingEffect);
            UIShaderDic.Add((int)UIShaderType.ColorAdjustEffect, ColorAdjustEffect);
			UIShaderDic.Add((int)UIShaderType.ScreenShotBGBlur, ScreenShotBGBlur);
			UIShaderDic.Add((int)UIShaderType.Rippling, Rippling);
			for (int i = 0; i < (int)UIShaderType.MaxFlat; i++)
            {
                UIMaterialList.Add(i, new Material(UIShaderDic[i]));
            }
        }


        public Material GetUIMaterial(UIShaderType type)
        {
            int intType = (int)type;
            Material tempMaterial = null;
            if (UIMaterialList.TryGetValue(intType, out tempMaterial))
            {
                // 编辑器下运行，停止后会丢失运行时创建的材质，需要重新创建，编辑器下创建的材质同样在运行时会丢失，所以，只要丢失就创建！
                if (tempMaterial == null)
                {
                    tempMaterial = new Material(UIShaderDic[intType]);
                }
                return tempMaterial;
            }
            else
            {
                GameLog.LogError("无法找到对应的UIShader【{0}】", type);
                return null;
            }
        }

        public Material GetUIMaterialByType(int type)
        {
            int intType = type;
            Material tempMaterial = null;
            if (UIMaterialList.TryGetValue(intType, out tempMaterial))
            {
                // 编辑器下运行，停止后会丢失运行时创建的材质，需要重新创建，编辑器下创建的材质同样在运行时会丢失，所以，只要丢失就创建！
                if (tempMaterial == null)
                {
                    tempMaterial = new Material(UIShaderDic[intType]);
                }
                return tempMaterial;
            }
            else
            {
                GameLog.LogError("无法找到对应的UIShader【{0}】", type);
                return null;
            }
        }

        //// Init初始化接口
        //public void Init()
        //{
        //    // 简单粗暴的方式，全部预加载
        //    //Shader.WarmupAllShaders();
        //    // 下面这种方式单独控制需要的shader进行WarmUp预加载操作！
        //    //ShaderVariantCollection shaderList = new ShaderVariantCollection();
        //    //shaderList.Add(new ShaderVariantCollection.ShaderVariant());
        //    //shaderList.WarmUp();
        //    //shaderList.Remove();
        //}

    }
}
