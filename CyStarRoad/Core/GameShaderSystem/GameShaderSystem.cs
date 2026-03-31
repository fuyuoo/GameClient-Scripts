using System.Collections;
using System.Collections.Generic;
using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// todo 模块待优化，需要重新封装，这里只是将GameShaderSystem单例统一继承了TSingleton，避免单例混乱
    /// </summary>
    public sealed class GameShaderSystem : TSingleton<GameShaderSystem>
    {
        //Shader
        private AssetBundle m_ShaderAB = null;
        private Dictionary<string, Shader> shaders = new Dictionary<string, Shader>();

        public IEnumerator InitSystem()
        {
            Shader.globalMaximumLOD = GlobalFieldDefine.ShaderLOD;
            if (!Context.IsEditorRes)
            {
                yield return LoadShaders();
            }
            GameUIShaderHelper.Inst.Init();
        }
        private IEnumerator LoadShaders()
        {
            if (m_ShaderAB == null)
            {
                bool isDone = false;
                string realBundleName = ResUtility.GetResName("bundle/shaders");
                GameRes.LoadAssetBundleAsync(realBundleName, (bundleRef) =>
                {
                    m_ShaderAB = bundleRef.Bundle;
                    isDone = true;
                });
                while (!isDone)
                {
                    yield return null;
                }
            }
        }

        // 得到shader
        public Shader GetCustomShader(string shaderName)
        {
            Shader shader = null;
            if (shaders.TryGetValue(shaderName, out shader))
                return shader;
#if UNITY_EDITOR
            // TODO.....
            shader = Shader.Find(shaderName);
            if (null == shader)
            {
				shader = Shader.Find("Custom/" + shaderName);
				if (null == shader)
					GameLog.LogError("EDITOR shaderName is null " + shaderName);
            }
#else
            if (m_ShaderAB != null)
            {
                shader = m_ShaderAB.LoadAsset<Shader>(shaderName);
                if (null == shader)
                {
                    GameLog.LogError("AssetBundle shaderName is null " + shaderName);
                }
            }
#endif
            if (null != shaders)
            {
                shaders.Add(shaderName, shader);
            }
            return shader;
        }
    }
}
