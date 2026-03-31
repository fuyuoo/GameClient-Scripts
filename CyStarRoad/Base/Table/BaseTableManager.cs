using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameFramework.Core;
using GameFramework.Logic;
using UnityEngine;

namespace Game.Core
{
    public partial class TableManager
    {
        /// <summary>
        /// 拷贝并解压table.zip
        /// </summary>
        /// <param name="callBack"></param>
        /// <returns></returns>
        public static IEnumerator CopyTableZip(IEnumerator callBack)
        {
            if (!Context.IsEditorRes)
            {
                PreloadAssetInfo assetInfo = PreloadController.Inst.Bundle.GetAssetBundle("bundle/tables");
                if (assetInfo.Obj == null)
                {
                    GameLog.LogError("[Table] not fount tables assetBundle.");
                    yield break;
                }
                GameUtil.SetTableAssetBundle(assetInfo.Obj as AssetBundle);
            }
            yield return InitTable(callBack);
        }

        private static int threadCount = 3;

        private static Exception LoadTablePart1Exp = null;
        private static Exception LoadTablePart2Exp = null;
        private static Exception LoadTablePart3Exp = null;
        /// <summary>
        /// 游戏一启动 需要初始化的Table
        /// </summary>
        private static IEnumerator InitTable(IEnumerator callBack)
        {
#if UNITY_EDITOR || UNITY_WEBGL
            LoadTablePart1();
	        yield return null;
            LoadTablePart2();
            yield return null;
            LoadTablePart3();
#else
            LoadTablePart1();
            LoadTablePart2();
            LoadTablePart3();
#endif
            if (LoadTablePart1Exp != null)
            {
                TableExceptionHandle(LoadTablePart1Exp);
                yield return new WaitUntil(() => { return false; });
            }
            else if (LoadTablePart2Exp != null)
            {
                TableExceptionHandle(LoadTablePart2Exp);
                yield return new WaitUntil(() => { return false; });
            }
            else if (LoadTablePart3Exp != null)
            {
                TableExceptionHandle(LoadTablePart3Exp);
                yield return new WaitUntil(() => { return false; });
            }
            //GC一下子
            GC.Collect();
            GC.Collect(1);
            yield return callBack;
        }
        /// <summary>
        /// 配置表异常处理。此处默认本地table文件遭到破坏或丢失 。清空本地缓存后强制客户端关闭，提示重启后可以自动修复
        /// </summary>
        /// <param name="e"></param>
        private static void TableExceptionHandle(Exception e)
        {
            GameLog.LogError("zmyMark!!!Error:TableExceptionHandle ~~~ ExceptionStackTrace: \n" + e.StackTrace);

            if (File.Exists(ResUpdateHelper.ResCachePath + ResUpdateHelper.resVersionFile))
                ResUpdateHelper.DeleteFolder(ResUpdateHelper.ResCachePath);

            throw e;
        }
        private static void LoadTablePart1()
        {
            try
            {
                TableManagerEx.GetGameConfig();
                GetSoundLocale();
                GetSoundMedia();
                GetSoundMusic();
                GetSoundVoice();
                GetSoundSFX();
            }
            catch (Exception e)
            {
                LoadTablePart1Exp = e;
            }
            finally
            {
                threadCount--;
            }
        }

        private static void LoadTablePart2()
        {
            try
            {
                GetUILogicManager();
                GetServerList();
            }
            catch (Exception e)
            {
                LoadTablePart1Exp = e;
            }
            finally
            {
                threadCount--;
            }
        }

        private static void LoadTablePart3()
        {
            try
            {
	            GetEffectRes();
                GetPopUIPriority();
            }
            catch (Exception e)
            {
                LoadTablePart1Exp = e;
            }
            finally
            {
                threadCount--;
            }
        }
    }
}
