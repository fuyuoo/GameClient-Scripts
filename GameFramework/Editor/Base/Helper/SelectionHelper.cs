// ========================================================================
// Copyright (c) 2022 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    SelectionHelper.cs
// Time:        2023-07-07 09:54:49
// Author:      xiangjinbao
// Email:       xiangjinbao@cyou-inc.com
// Version:     v2023.0.1
// Description: SelectionHelper
// ========================================================================

using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;

namespace GameFrameworkEditor
{
    public class SelectionHelper
    {
        /// <summary>
        /// 获取当前选中所有指定后缀的文件以及当前选中所有文件夹中指定后缀的文件，不传后缀默认返回所有文件
        /// </summary>
        /// <param name="suffix">指定后缀名字符串数组</param>
        /// <returns></returns>
        public static List<string> SelectionFiles(string[] suffix = null)
        {
            List<string> files = new List<string>();
            
            string[] guids = Selection.assetGUIDs;
            string[] selectedFiles = new string[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                
                selectedFiles[i] = path;
            }

            for (int i = 0; i < selectedFiles.Length; i++)
            {
                if (AssetDatabase.IsValidFolder(selectedFiles[i]))
                {
                    if (suffix != null && suffix.Length > 0)
                    {
                        for (int j = 0; j < suffix.Length; j++)
                        {
                            string pattern = "*" + suffix[j];
                            string[] pngFiles = Directory.GetFiles(selectedFiles[i], pattern, SearchOption.AllDirectories);
                            files.AddRange(pngFiles);
                        }
                    }
                    else
                    {
                        files.AddRange(Directory.GetFiles(selectedFiles[i]));
                    }
                }
                else
                {
                    if (suffix != null && suffix.Length > 0)
                    {
                        string ext = Path.GetExtension(selectedFiles[i]);

                        if (suffix.Contains(ext))
                        {
                            files.Add(selectedFiles[i]);
                        }
                    }
                    else
                    {
                        files.Add(selectedFiles[i]); 
                    }
                }
            }

            return files;
        }
    }
}