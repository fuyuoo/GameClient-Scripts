#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using GameEditor.Core;
using System;
using System.Collections.Generic;
using System.Text;
using GameFramework.Core;

namespace GameFramework.Logic
{
    public partial class UIBinder
    {
        [Sirenix.OdinInspector.FoldoutGroup("UI控件绑定", true)]
        [Sirenix.OdinInspector.GUIColor(0, 1, 0)]
        [Sirenix.OdinInspector.Button("重新生成控件绑定代码", Sirenix.OdinInspector.ButtonSizes.Medium)]
        public void RebuildBindingScript()
        {
            bool isUICom = false;
            string filePath = CheckAutoGenScriptFile(ref isUICom);
            if (filePath == "") return;
            BuildCode(filePath);
        }

        private void BuildCode(string filePath)
        {
            var strbuilder = new StringBuilder();
            var initBuilder = new StringBuilder();
            var clearBuilder = new StringBuilder();
            int errorCount = 0;

            // 定义所有需要处理的组件列表
            var componentLists = new List<System.Tuple<string, string, string, string, string>>
            {
                Tuple.Create("GameButton", "GameButtonList", "btn", "btnDes", "_btn"),
                Tuple.Create("GameImage", "GameImageList", "image", "iamgeDes", "_img"),
                Tuple.Create("GameToggle", "GameToggleList", "toggle", "toggleDes", "_tgl"),
                Tuple.Create("ToggleGroup", "ToggleGroupList", "togglegroup", "togglegroupDes", "_tglo"),
                Tuple.Create("GameInputField", "GameInputFieldList", "inputFiled", "inputFiledDes", "_inpt"),
                Tuple.Create("GameSlider", "GameSliderList", "slider", "sliderDes", "_sld"),
                Tuple.Create("GameText", "GameTextList", "text", "textDes", "_txt"),
                Tuple.Create("GameUIAnimationElement", "GameUIAnimElementList", "animation", "animationDes", "_anim"),
                Tuple.Create("GridLayoutGroup", "GridLayoutGroupList", "gridLayoutGroup", "gridLayoutGroupDes", "_glg"),
                Tuple.Create("EnhancedScroller", "EnhancedScrollerList", "enhancedScroller", "enhancedScrollerDes", "_es"),
                Tuple.Create("GameObject", "GameObjectList", "obj", "objDes", "_go"),
                Tuple.Create("GameScrollRect", "GameScrollRectList", "gsr", "gsrDes", "_gsr"),
                Tuple.Create("GameProsBar", "GameProsBarList", "prosBar", "prosBarDes", "_gpb"),
            };

            foreach (var (typeName, listName, fieldName, desName, suffix) in componentLists)
            {
                if (!GenerateComponentBinding(typeName, listName, fieldName, desName, suffix, strbuilder, initBuilder, clearBuilder, ref errorCount))
                {
                    return; 
                }
            }
            
            // 14:绑定 IntList 
            if (!GenerateValueTypeBinding("int", "IntList", "intValue", "intDes", strbuilder, initBuilder, clearBuilder, ref errorCount)) return;
            // 15:绑定 FloatList 
            if (!GenerateValueTypeBinding("float", "FloatList", "floatValue", "floatDes", strbuilder, initBuilder, clearBuilder, ref errorCount)) return;
            // 16:绑定 StringList
            if (!GenerateValueTypeBinding("string", "StringList", "stringValue", "stringDes", strbuilder, initBuilder, clearBuilder, ref errorCount)) return;
            
            // 17:绑定 UIComList
            if (!GenerateUIComListBinding(strbuilder, initBuilder, clearBuilder, ref errorCount)) return;

            // 18:绑定 CustomList
            if (!GenerateCustomListBinding(strbuilder, initBuilder, clearBuilder, ref errorCount)) return;

            // 19:绑定 CustomListArray
            if (!GenerateCustomListArrayBinding(strbuilder, initBuilder, clearBuilder, ref errorCount)) return;

            if(!File.Exists(filePath))
            {
                AssetDatabase.Refresh(); // 强制刷新一下
            }
            
            // 读取原始文件并替换
            var fileContent = new StringBuilder();
            using (var sr = new StreamReader(filePath, Encoding.UTF8))
            {
                string line;
                bool inRegion = false;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Contains(UIEditorUtility.AutoGenRegionStart))
                    {
                        inRegion = true;
                        fileContent.AppendLine(line);
                        fileContent.Append(strbuilder.ToString());
                        fileContent.AppendLine("\t\t// 控件初始化接口");
                        fileContent.AppendLine("\t\tprotected sealed override void InitUIComBind()");
                        fileContent.AppendLine("\t\t{");
                        fileContent.Append(initBuilder.ToString());
                        fileContent.AppendLine("\t\t}");
                        fileContent.AppendLine("\t\t// 控件清理接口");
                        fileContent.AppendLine("\t\tprotected sealed override void ClearComBind()");
                        fileContent.AppendLine("\t\t{");
                        fileContent.Append(clearBuilder.ToString());
                        fileContent.AppendLine("\t\t}");
                    }
                    if (line.Contains(UIEditorUtility.AutoGenRegionEnd) && inRegion)
                    {
                        inRegion = false;
                    }
                    if (!inRegion)
                    {
                        fileContent.AppendLine(line);
                    }
                }
            }

            if (errorCount > 0) return;

            using (var sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                sw.Write(fileContent.ToString());
            }
            AssetDatabase.Refresh();
            GameLog.Info(name + "  UI控件绑定脚本，生成完毕！Path = " + filePath);
        }

        private bool GenerateComponentBinding(string typeName, string listName, string fieldName, string desName, string suffix, StringBuilder fieldBuilder, StringBuilder initBuilder, StringBuilder clearBuilder, ref int errorCount)
        {
            var list = GetType().GetField(listName).GetValue(this) as Array;
            if (list == null || list.Length == 0) return true;

            fieldBuilder.Append($"\t\t// ============= {typeName} 控件==========\r\n");

            for (int i = 0; i < list.Length; i++)
            {
                object item = list.GetValue(i);
                if (!CheckObjOk($"{typeName}按钮", i, item)) { errorCount++; return false; }

                var fieldValue = item.GetType().GetField(fieldName).GetValue(item);
                // var component = item.GetType().GetField(fieldName).GetValue(item) as Component;
                string name = string.Empty;
                Transform trans = null;
                if (fieldValue is Component component)
                {
                    name = component.name;
                    trans = component.transform;
                }
                else if(fieldValue is GameObject obj)
                {
                    name = obj.name;
                    trans = obj.transform;
                }
                
                var description = item.GetType().GetField(desName).GetValue(item) as string;

                if (!CheckCommentIsOk($"{typeName}按钮", i, item, name, trans)) { errorCount++; }

                if (string.IsNullOrEmpty(description))
                {
                    string str = $"第【{i + 1}】个{description}【{name}】没有写注释！写完注释重新点击生成！";
                    GameEditorUtility.Inst.DialogAndDebug(str);
                    errorCount++;
                    return false;
                }

                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// {description}\r\n\t\t/// </summary>");
                fieldBuilder.AppendLine($"\t\tpublic {typeName} {name}_{i}{suffix};");

                initBuilder.AppendLine($"\t\t\t{name}_{i}{suffix} = uiBinder.{listName}[{i}].{fieldName};");
                clearBuilder.AppendLine($"\t\t\t{name}_{i}{suffix} = null;");
            }
            return true;
        }

        private bool GenerateValueTypeBinding(string typeName, string listName, string valueFieldName, string desFieldName, StringBuilder fieldBuilder, StringBuilder initBuilder, StringBuilder clearBuilder, ref int errorCount)
        {
            var list = GetType().GetField(listName).GetValue(this) as Array;
            if (list == null || list.Length == 0) return true;

            fieldBuilder.Append($"\t\t// ============= {typeName} 控件==========\r\n");

            for (int i = 0; i < list.Length; i++)
            {
                object item = list.GetValue(i);
                if (!CheckObjOk($"{typeName}", i, item)) { errorCount++; return false; }

                var description = item.GetType().GetField(desFieldName).GetValue(item) as string;
                var value = item.GetType().GetField(valueFieldName).GetValue(item);

                if (string.IsNullOrEmpty(description))
                {
                    string str = $"第【{i + 1}】个{typeName}【{value}】没有写注释！写完注释重新点击生成！";
                    GameEditorUtility.Inst.DialogAndDebug(str);
                    errorCount++;
                    return false;
                }

                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// {description}\r\n\t\t/// </summary>");
                fieldBuilder.AppendLine($"\t\tpublic {typeName} {description};");

                initBuilder.AppendLine($"\t\t\t{description} = uiBinder.{listName}[{i}].{valueFieldName};");
                clearBuilder.AppendLine($"\t\t\t{description} = {GetDefaultValue(typeName)};");
            }
            return true;
        }

        private bool GenerateUIComListBinding(StringBuilder fieldBuilder, StringBuilder initBuilder, StringBuilder clearBuilder, ref int errorCount)
        {
            var list = GetType().GetField("UIComList").GetValue(this) as Array;
            if (list == null || list.Length == 0) return true;

            fieldBuilder.Append($"\t\t// ============= UIComList 控件==========\r\n");

            // 用于存储相同 LogicFileName 的 UICom 列表，以便生成数组
            Dictionary<string, List<System.Tuple<string, int>>> groupedUIComs = new Dictionary<string, List<System.Tuple<string, int>>>();

            int uIComListindex = 1;
            Dictionary<string, int> typeCountDic = new Dictionary<string, int>();
            
            for (int i = 0; i < list.Length; i++)
            {
                object item = list.GetValue(i);
                if (!CheckObjOk("UICom 子组件", i, item)) { errorCount++; return false; }

                // 获取BaseUIComData中的字段
                var baseUIComField = item.GetType().GetField("baseUICom");
                if (baseUIComField == null) { errorCount++; return false; }
                
                var baseUICom = baseUIComField.GetValue(item) as BaseUICom;
                if (baseUICom == null) { errorCount++; return false; }
                
                var typeName = baseUICom.LogicFileName;
                var description = item.GetType().GetField("baseUIComDes").GetValue(item) as string;
                var gameObj = baseUICom.gameObject;

                if (!CheckCommentIsOk("UICom 子组件", i, item, gameObj.name, gameObj.transform)) { errorCount++; }

                if (string.IsNullOrEmpty(description))
                {
                    string str = $"第【{i + 1}】个UICom【{gameObj.name}】没有写注释！写完注释重新点击生成！";
                    GameEditorUtility.Inst.DialogAndDebug(str);
                    errorCount++;
                    return false;
                }

                // 生成单个 UICom 字段
                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// {description}\r\n\t\t/// </summary>");
                string fieldName = baseUICom.name + "_" + i + "_com";
                
                if (!typeCountDic.ContainsKey(typeName)) typeCountDic.Add(typeName, 1);
                else typeCountDic[typeName]++;
                fieldBuilder.AppendLine($"\t\tpublic {typeName} {fieldName};");
                
                // 生成初始化代码
                initBuilder.AppendLine($"\t\t\t{fieldName} = new {typeName}(uiBinder.UIComList[{i}].baseUICom);");

                // 生成清理代码
                clearBuilder.AppendLine($"\t\t\t{fieldName}.ClearUILogic();");
                clearBuilder.AppendLine($"\t\t\t{fieldName} = null;");

                // 将 UICom 按 LogicFileName 分组
                if (!string.IsNullOrEmpty(typeName))
                {
                    if (!groupedUIComs.ContainsKey(typeName))
                    {
                        groupedUIComs[typeName] = new List<System.Tuple<string, int>>();
                    }
                    groupedUIComs[typeName].Add(System.Tuple.Create(fieldName, i));
                }
            }

            // 生成 UICom 数组字段和初始化代码
            foreach (var entry in groupedUIComs)
            {
                string typeName = entry.Key;
                List<System.Tuple<string, int>> coms = entry.Value;
                
                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// {typeName}类型的集合\r\n\t\t/// </summary>");

                if (coms.Count > 0) // 只有当有多个相同类型的 UICom 时才生成数组
                {
                    if (coms.Count > 1)
                    {
                        fieldBuilder.Append("\t\tpublic " + typeName + "[]  " + typeName + "_List" + "= new " + typeName + "[" + coms.Count + "];\r\n");
                    }
                    else
                    {
                        fieldBuilder.Append("\t\tpublic " + typeName + "[]  " + typeName + "_List= new " + typeName + "[" + coms.Count + "];\r\n");
                    }
                    
                    for (int j = 0; j < coms.Count; j++)
                    {
                        var fieldName = coms[j].Item1;
                        var index = coms[j].Item2;
                        if(index > 1)
                        {
                            initBuilder.Append("\t\t\t" + typeName + "_List[" + j + "] = " + fieldName + ";\r\n");
                        }
                        else
                        {
                            initBuilder.Append("\t\t\t" + typeName + "_List[" + j + "] = " + fieldName + ";\r\n");
                        }
                    }
                    clearBuilder.AppendLine($"\t\t\t{typeName}_List = null;");
                }
            }
            return true;
        }

        private bool GenerateCustomListBinding(StringBuilder fieldBuilder, StringBuilder initBuilder, StringBuilder clearBuilder, ref int errorCount)
        {
            var list = GetType().GetField("CustomList").GetValue(this) as Array;
            if (list == null || list.Length == 0) return true;

            fieldBuilder.Append($"\t\t// ============= CustomList 控件==========\r\n");

            for (int i = 0; i < list.Length; i++)
            {
                object item = list.GetValue(i);
                if (!CheckObjOk("Custom组件", i, item)) { errorCount++; return false; }

                var customCom = item.GetType().GetField("CustomCom").GetValue(item);
                if (customCom == null) { errorCount++; return false; }

                var description = item.GetType().GetField("customComDes").GetValue(item) as string;
                var gameObj = item.GetType().GetField("obj").GetValue(item) as GameObject;

                if (!CheckCommentIsOk("Custom组件", i, item, gameObj.name, gameObj.transform)) { errorCount++; }

                if (string.IsNullOrEmpty(description))
                {
                    string str = $"第【{i + 1}】个Custom组件【{gameObj.name}】没有写注释！写完注释重新点击生成！";
                    GameEditorUtility.Inst.DialogAndDebug(str);
                    errorCount++;
                    return false;
                }

                string typeName = customCom.GetType().ToString();
                int lastindex = typeName.LastIndexOf('.');
                string shortTypeName = typeName.Remove(0, lastindex + 1);
                string fieldName = gameObj.name;

                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// {description}\r\n\t\t/// </summary>");
                fieldBuilder.AppendLine($"\t\tpublic {typeName} {fieldName}_{shortTypeName}{i};");

                initBuilder.AppendLine($"\t\t\t{fieldName}_{shortTypeName}{i} = uiBinder.CustomList[{i}].CustomCom as {typeName};");
                clearBuilder.AppendLine($"\t\t\t{fieldName}_{shortTypeName}{i} = null;");
            }
            return true;
        }

        private bool GenerateCustomListArrayBinding(StringBuilder fieldBuilder, StringBuilder initBuilder, StringBuilder clearBuilder, ref int errorCount)
        {
            var list = GetType().GetField("CustomListArray").GetValue(this) as Array;
            if (list == null || list.Length == 0) return true;

            fieldBuilder.Append($"\t\t// ============= CustomListArray 控件==========\r\n");

            Dictionary<string, List<int>> typesDic = new Dictionary<string, List<int>>();

            for (int i = 0; i < list.Length; i++)
            {
                object item = list.GetValue(i);
                if (!CheckObjOk("CustomArray组件", i, item)) 
                { 
                    errorCount++;
                    Debug.LogError("CustomArray组件中有元素未赋值！");
                    return false; 
                }

                var customCom = item.GetType().GetField("CustomCom").GetValue(item) as UnityEngine.Object;
                if (customCom == null)
                {
                    errorCount++;
                    Debug.LogError("CustomCom类型未指定！");
                    return false;
                }

                string key = customCom.GetType().ToString();
                if (customCom.GetType() == typeof(BaseUICom))
                {
                    var baseUICom = customCom as BaseUICom;
                    if (!string.IsNullOrEmpty(baseUICom.LogicFileName))
                    {
                        key += ("@" + baseUICom.LogicFileName);
                    }
                }

                if (!typesDic.ContainsKey(key))
                    typesDic.Add(key, new List<int>() { i });
                else
                    typesDic[key].Add(i);
            }

            int index = 0;
            foreach (var entry in typesDic)
            {
                string typeKey = entry.Key;
                List<int> indices = entry.Value;

                fieldBuilder.AppendLine($"\t\t/// <summary>\r\n\t\t/// CustomListArray_{typeKey.Replace(".", "_").Replace("@", "_")} \r\n\t\t/// </summary>");

                string actualTypeName;
                string listFieldName;

                if (typeKey.Contains("@"))
                {
                    string[] parts = typeKey.Split('@');
                    actualTypeName = parts[0];
                    string logicName = parts[1];
                    listFieldName = $"{logicName}_Array{index}";
                    fieldBuilder.AppendLine($"\t\tpublic List<{logicName}> {listFieldName} = new List<{logicName}>();");
                }
                else
                {
                    actualTypeName = typeKey;
                    int lastindex = actualTypeName.LastIndexOf('.');
                    string shortTypeName = actualTypeName.Remove(0, lastindex + 1);
                    listFieldName = $"{shortTypeName}_Array{index}";
                    fieldBuilder.AppendLine($"\t\tpublic List<{actualTypeName}> {listFieldName} = new List<{actualTypeName}>();");
                }

                initBuilder.AppendLine($"\t\t\t{listFieldName}.Clear();");
                
                // 生成for循环检查类型和LogicFileName
                initBuilder.AppendLine($"\t\t\tfor (int i = 0; i < uiBinder.CustomListArray.Length; i++)\r\n\t\t\t{{");
                
                if (typeKey.Contains("@"))
                {
                    string[] parts = typeKey.Split('@');
                    string typeName = parts[0];
                    string logicName = parts[1];
                    
                    initBuilder.AppendLine($"\t\t\t\tif (uiBinder.CustomListArray[i].CustomCom.GetType() == typeof(BaseUICom) && ((BaseUICom)uiBinder.CustomListArray[i].CustomCom).LogicFileName == \"{logicName}\")\r\n\t\t\t\t{{");
                    initBuilder.AppendLine($"\t\t\t\t\t{listFieldName}.Add(new {logicName}((GameFramework.Core.BaseUICom)uiBinder.CustomListArray[i].CustomCom));");
                    initBuilder.AppendLine($"\t\t\t\t}}");
                }
                else
                {
                    initBuilder.AppendLine($"\t\t\t\tif (uiBinder.CustomListArray[i].CustomCom.GetType() == typeof({typeKey}))\r\n\t\t\t\t{{");
                    initBuilder.AppendLine($"\t\t\t\t\t{listFieldName}.Add(uiBinder.CustomListArray[i].CustomCom as {actualTypeName});");
                    initBuilder.AppendLine($"\t\t\t\t}}");
                }
                
                initBuilder.AppendLine($"\t\t\t}}");
                
                clearBuilder.AppendLine($"\t\t\t{listFieldName}.Clear();");
                index++;
            }
            return true;
        }

        private bool CheckObjOk(string errorstr, int index, object obj)
        {
            if (obj == null)
            {
                GameEditorUtility.Inst.DialogAndDebug("发现无效的" + errorstr + "\n索引位置：" + index);
                return false;
            }
            return true;
        }

        private bool CheckCommentIsOk(string errorstr, int index, object obj, string name, Transform trans = null)
        {
            bool hasSpaceOrChinease = GameEditorUtility.Inst.CheckStrHasSpaceOrChinease(name);
            if (hasSpaceOrChinease)
            {
                string path = GameEditorUtility.Inst.GetPathFromParentToSelf("", trans);
                GameEditorUtility.Inst.DialogAndDebug("发现空格或者中文，" + errorstr + "\n 名称：" + name + ", 索引位置：" + index + "\n路径：\n" + path);
                return false;
            }
            return true;
        }

        private string CheckLogicScriptFile(ref bool isUICom)
        {
            string filePath = GetFilePath(ref isUICom, true);
            if (File.Exists(filePath) == false)
            {
                GameLog.Info("isUICom = " + isUICom);
                if (isUICom)
                {
                    bool isCreate = GameEditorUtility.Inst.DialogAndDebug("没有找到UI脚本文件： " + filePath + " ,是否创建？", btn1: "创建", btn2: "不创建");
                    GameLog.Info("iscreate = " + isCreate);
                    if (isCreate)
                    {
                        try
                        {
                            string tmpPath = filePath.Replace(UIEditorUtility.LogicFileEx, ".cs");
                            string className = Path.GetFileNameWithoutExtension(tmpPath);
                            UIEditorUtility.GenerateUILogicScripts(className, isUICom);
                            AssetDatabase.Refresh();
                        }
                        catch (Exception e)
                        {
                            GameEditorUtility.Inst.DialogAndDebug("文件创建失败：\r\n" + e, LogType: 1);
                            if (File.Exists(filePath))
                                File.Delete(filePath);
                        }
                    }
                }
                else
                {
                    string className = this.gameObject.name;
                    UIEditorUtility.GenerateUILogicScripts(className, isUICom);
                }
                return "";
            }
            return filePath;
        }

        private string CheckAutoGenScriptFile(ref bool isUICom)
        {
            string filePath = GetFilePath(ref isUICom, false);
            if (!File.Exists(filePath))
            {
                GameLog.Info("isUICom = " + isUICom);
                string logicFilePath = GetFilePath(ref isUICom, true);
                if (!File.Exists(logicFilePath))
                {
                    string className = this.gameObject.name;
                    UIEditorUtility.GenerateUILogicScripts(className, isUICom);
                    AssetDatabase.Refresh();
                }
                else
                {
                    bool isCreate = GameEditorUtility.Inst.DialogAndDebug("绑定代码和逻辑代码没有分离： " + filePath + " ,是否分离？", btn1: "是", btn2: "否");
                    GameLog.Info("iscreate = " + isCreate);
                    if (isCreate)
                    {
                        try
                        {
                            SplitUILogicAndAutoGen.ProcessSingleLogicFile(logicFilePath);
                            AssetDatabase.Refresh();
                        }
                        catch (Exception e)
                        {
                            GameEditorUtility.Inst.DialogAndDebug("文件分离失败：\r\n" + e, LogType: 1);
                            if (File.Exists(filePath))
                                File.Delete(filePath);
                        }
                    }
                    else
                    {
                        GameEditorUtility.Inst.DialogAndDebug("请先分离逻辑代码和绑定代码，才能生成绑定代码！");
                        return "";
                    }
                }
                
                filePath = GetFilePath(ref isUICom, false);
            }
            return filePath;
        }
        
        private string GetDefaultValue(string typeName)
        {
            switch (typeName)
            {
                case "string":
                    return "string.Empty";
                case "int":
                    return "0";
                case "float":
                    return "0f";
                case "bool":
                    return "false";
                default:
                    return "null";
            }
        }

        private string GetFilePath(ref bool isUICom, bool isLogicFile = true)
        {
            string fileName = LogicFileName + ".cs";
            string filePath = "";
            Type type = GetType();
            if (type == typeof(BaseUI))
            {
                isUICom = false;
                filePath = UIEditorUtility.AllScriptsRootFolder + name + "/" + fileName;

                if(isLogicFile && LogicFileObj != null)
                {
                    filePath = AssetDatabase.GetAssetPath(LogicFileObj);
                }
                else
                {
                    filePath = filePath.Replace(UIEditorUtility.LogicFileEx, UIEditorUtility.AutoGenFileEx);
                }
            }
            else
            {
                isUICom = true;
                filePath = UIEditorUtility.AllScriptsRootFolder + "UICom/" + fileName;
                if(!isLogicFile)
                {
                    filePath = filePath.Replace(UIEditorUtility.LogicFileEx, UIEditorUtility.AutoGenFileEx);
                }
            }
            return filePath;
        }

		[Sirenix.OdinInspector.Button("查看逻辑脚本", Sirenix.OdinInspector.ButtonSizes.Medium)]
        [Sirenix.OdinInspector.PropertyOrder(-1)]
        [Sirenix.OdinInspector.HorizontalGroup("LogicFileBtn")]
        private void OnClickLogicFileName()
        {
            bool isUICom = false;
            string filePath = CheckLogicScriptFile(ref isUICom);
            if (filePath != "")
            {
                Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(filePath);
            }
        }
        [Sirenix.OdinInspector.Button("删除逻辑脚本", Sirenix.OdinInspector.ButtonSizes.Medium)]
        [Sirenix.OdinInspector.PropertyOrder(-1)]
        [Sirenix.OdinInspector.HorizontalGroup("LogicFileBtn")]
        private void OnClickRemoveUICom()
        {
            bool isUICom = false;
            string filePath = GetFilePath(ref isUICom);
            bool isfileExist = File.Exists(filePath);
            if (isfileExist == false)
            {
                GameEditorUtility.Inst.DialogAndDebug("脚本 " + LogicFileName + " 已经被删除了！");
            }
            else
            {
                if (isUICom)
                {
                    bool isRemove = GameEditorUtility.Inst.DialogAndDebug("确定要删除UICom的脚本" + LogicFileName + "：吗？", btn2: "取消");
                    if (isRemove)
                    {
                        AssetDatabase.DeleteAsset(filePath);
                    }
                }
                else
                {
                    GameEditorUtility.Inst.DialogAndDebug("UI根节点的逻辑脚本，无法单独删除！请使用<游戏工具箱=>删除UI>命令进行删除（同时删除Prefab，图片资源等等）");
                }
            }
        }
    }
}
#endif