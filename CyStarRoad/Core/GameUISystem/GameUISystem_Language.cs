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

using GameFramework.Base;
using GameFramework.Core;
using GameFramework.Logic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Core
{
    //处理多语言
    public sealed partial class GameUISystem
    {
        /// <summary>
        /// 收到语言切换消息，开始替换GameText和GameImage
        /// </summary>
        /// <param name="evt"></param>
        void OnLanguageChange(BaseGameEvent evt)
        {
            ProcessAllGameText();
            ProcessAllGameImage();
        }

        /// <summary>
        /// 替换GameText的字体或者刷新文本内容
        /// </summary>
        void ProcessAllGameText()
        {
            var listTmp = ListPool<GameText>.Get();
            m_GameUIObj.GetComponentsInChildren<GameText>(true, listTmp);


            foreach (var gameText in listTmp)
            {
                if (gameText.languageFontID > 0)
                {
                    GameLocalization.LoadAsset<TMP_FontAsset>(gameText.languageFontID,
                        (newFont) =>
                        {
                            if (newFont != null)
                            {
                                gameText.font = newFont;
                            }
                        });
                }

                if (gameText.languageKeyID > 0)
                {
                    gameText.RefreshLanguageText();
                }
            }

            ListPool<GameText>.Release(listTmp);
        }

        /// <summary>
        /// 替换所有标记了LanguageAssetID的GameIamge的sprite
        /// </summary>
        void ProcessAllGameImage()
        {
            var listTmp = ListPool<GameImage>.Get();
            m_GameUIObj.GetComponentsInChildren<GameImage>(true, listTmp);


            foreach (var gameImg in listTmp)
            {
                if (gameImg.LanguageAssetID > 0)
                {
                    GameLocalization.LoadSprite(gameImg.LanguageAssetID, (newSprite) =>
                    {
                        if (newSprite != null)
                        {
                            gameImg.sprite = newSprite;
                        }
                    });
                }
            }

            ListPool<GameImage>.Release(listTmp);
        }
    }
}