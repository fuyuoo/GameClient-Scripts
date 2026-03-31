using UnityEditor;
using UnityEngine;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace GameFrameworkEditor
{

    [Serializable]
    public class ChatRequest
    {
        public string model;
        public ChatMessage[] messages;
    }

    [Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    public class ChatResponse
    {
        public ChatChoice[] choices;
    }

    [Serializable]
    public class ChatChoice
    {
        public ChatMessage message;
    }

    public class TranslateEditor : EditorWindow
    {
        private const string apiUrl = "http://10.157.254.13:8600/v1/chat/completions";
        private const string apiKey = "sk-sdjlkqweiucxjvoewrmlsoioj";
        private const string model = "gpt-4";
        private string inputText = "你好，世界！";
        private string outputText = "";
        private string[] targetLanguages = new string[] { "英语" };
        private string excelPath = "";
        private bool isBatchStopRequested = false;
        private bool showTargetLanguages = true;
        private bool showSingleTranslate = true;
        private bool showFileTranslate = true;
        private Vector2 scrollPos1 = Vector2.zero;
        private Vector2 scrollPos2 = Vector2.zero;
        private Vector2 languageScrollPos = Vector2.zero;
        private List<(string name, string code)> supportedLanguages = new List<(string, string)>();
        private List<bool> languageToggles = new List<bool>();

        public enum SaveMode
        {
            SingleSheet,
            MultiSheet,
            MultiFile
        }

        private SaveMode saveMode = SaveMode.MultiFile;
        private string configPath = "";
        private string defaultKeysPath = "";
        private string currentKeysPath = "";
        private ConfigData currentConfig;

        [Serializable]
        public struct ConfigData
        {
            public string languageConfigPath;
            public List<string> selectedLanguages;
            public string inputText;
            public string outputText;
            public SaveMode saveMode;
            public string excelPath;
        }

        [MenuItem("Tools/AI/翻译工具")]
        public static void ShowWindow()
        {
            GetWindow<TranslateEditor>("多语言翻译工具");
        }

        private void OnEnable()
        {
            var script = MonoScript.FromScriptableObject(this);
            string scriptPath = AssetDatabase.GetAssetPath(script);
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath.Replace("Assets", ""),
                    Path.GetDirectoryName(scriptPath)));
            configPath = Path.Combine(dir, "TranslateConfig.json");
            defaultKeysPath = Path.Combine(dir, "LocaleKeys.xlsx");
            LoadConfig();
        }

        private void LoadConfig()
        {
            if (File.Exists(configPath))
            {
                string json = File.ReadAllText(configPath);
                currentConfig = JsonUtility.FromJson<ConfigData>(json);

                // 应用配置
                currentKeysPath = currentConfig.languageConfigPath;
                inputText = currentConfig.inputText;
                outputText = currentConfig.outputText;
                saveMode = currentConfig.saveMode;
                excelPath = currentConfig.excelPath;

                // 加载语言配置后恢复选中状态
                if (!string.IsNullOrEmpty(currentKeysPath))
                {
                    LoadLanguageKeys();
                    if (currentConfig.selectedLanguages != null)
                    {
                        for (int i = 0; i < supportedLanguages.Count; i++)
                        {
                            languageToggles[i] = currentConfig.selectedLanguages.Contains(supportedLanguages[i].name);
                        }
                    }
                }

                Repaint();
            }
            else
            {
                if (File.Exists(defaultKeysPath))
                {
                    Debug.LogWarning("配置文件不存在，将使用默认配置");
                    currentKeysPath = defaultKeysPath;
                    LoadLanguageKeys();
                }
                else
                {
                    Debug.LogError("默认配置文件不存在");
                }
            }
        }

        private void SaveConfig()
        {
            currentConfig = new ConfigData
            {
                    languageConfigPath = this.currentKeysPath,
                    selectedLanguages = supportedLanguages
                            .Where((_, idx) => languageToggles[idx])
                            .Select(lang => lang.name)
                            .ToList(),
                    inputText = this.inputText,
                    outputText = this.outputText,
                    saveMode = this.saveMode,
                    excelPath = this.excelPath
            };

            if (File.Exists(configPath))
            {
                File.WriteAllText(configPath, JsonUtility.ToJson(currentConfig, true));
            }
            else
            {
                Debug.LogError("配置文件路径不存在，无法保存");
            }

            AssetDatabase.Refresh();
        }

        private GUIStyle GetWordWrapStyle()
        {
            GUIStyle wordWrapStyle = new GUIStyle(EditorStyles.textArea);
            wordWrapStyle.wordWrap = true;
            return wordWrapStyle;
        }

        private void OnGUI()
        {
            GUILayout.Space(20);
            GUILayout.Label("多语言翻译工具", new GUIStyle(EditorStyles.boldLabel)
            {
                    fontSize = 18,
                    alignment = TextAnchor.MiddleCenter
            });
            GUILayout.Space(20);

            showTargetLanguages =
                    EditorGUILayout.Foldout(showTargetLanguages, "目标语言", true, EditorStyles.foldoutHeader);
            if (showTargetLanguages)
            {
                GUILayout.Space(5);
                GUILayout.Label("语言配置");
                if (GUILayout.Button("选择语言配置文件"))
                {
                    currentKeysPath = UnityEditor.EditorUtility.OpenFilePanel("选择语言配置文件", "", "xlsx");
                    LoadLanguageKeys();
                }

                EditorGUILayout.TextArea(currentKeysPath, GetWordWrapStyle());
                if (supportedLanguages.Count > 0)
                {
                    GUILayout.Space(5);
                    GUILayout.Label("选择语言");

                    // 添加滚动视图
                    languageScrollPos = EditorGUILayout.BeginScrollView(languageScrollPos,
                            GUILayout.Height(Mathf.Min(supportedLanguages.Count * 20 + 20, 215)));

                    GUILayout.BeginHorizontal();

                    // 第一列
                    GUILayout.BeginVertical(GUILayout.Width(position.width * 0.48f));
                    for (int i = 0; i < supportedLanguages.Count / 2; i++)
                    {
                        languageToggles[i] = EditorGUILayout.ToggleLeft(
                                $"{supportedLanguages[i].name}（{supportedLanguages[i].code}）",
                                languageToggles[i]);
                    }

                    GUILayout.EndVertical();

                    // 第二列
                    GUILayout.BeginVertical(GUILayout.Width(position.width * 0.48f));
                    for (int i = supportedLanguages.Count / 2; i < supportedLanguages.Count; i++)
                    {
                        languageToggles[i] = EditorGUILayout.ToggleLeft(
                                $"{supportedLanguages[i].name}（{supportedLanguages[i].code}）",
                                languageToggles[i]);
                    }

                    GUILayout.EndVertical();

                    GUILayout.EndHorizontal();
                    EditorGUILayout.EndScrollView();

                    targetLanguages = supportedLanguages
                            .Where((_, idx) => languageToggles[idx])
                            .Select(lang => lang.name)
                            .ToArray();
                }

                GUILayout.Space(10);
            }

            showSingleTranslate =
                    EditorGUILayout.Foldout(showSingleTranslate, "单句翻译", true, EditorStyles.foldoutHeader);
            if (showSingleTranslate)
            {
                GUILayout.Space(5);
                GUILayout.Label("输入文本");
                scrollPos1 = EditorGUILayout.BeginScrollView(scrollPos1, GUILayout.Height(60));
                inputText = EditorGUILayout.TextArea(inputText, GetWordWrapStyle(), GUILayout.ExpandHeight(true));
                EditorGUILayout.EndScrollView();

                if (GUILayout.Button("翻译"))
                {
                    outputText = "翻译中...";
                    SaveConfig();
                    TranslateTextMulti(inputText, targetLanguages);
                }

                GUILayout.Space(5);
                GUILayout.Label("翻译结果");
                scrollPos2 = EditorGUILayout.BeginScrollView(scrollPos2, GUILayout.Height(120));
                EditorGUILayout.TextArea(outputText, GetWordWrapStyle(), GUILayout.ExpandHeight(true));
                EditorGUILayout.EndScrollView();
                GUILayout.Space(10);
            }

            showFileTranslate = EditorGUILayout.Foldout(showFileTranslate, "文件翻译", true, EditorStyles.foldoutHeader);
            if (showFileTranslate)
            {
                GUILayout.Space(5);
                saveMode = (SaveMode)EditorGUILayout.EnumPopup("保存模式", saveMode);
                GUILayout.Space(5);
                GUILayout.Label("选择文件");
                if (GUILayout.Button("选择Excel文件"))
                {
                    excelPath = UnityEditor.EditorUtility.OpenFilePanel("选择Excel文件", "", "xlsx");
                }

                EditorGUILayout.TextArea(excelPath, GetWordWrapStyle());
                if (GUILayout.Button("翻译并保存文件"))
                {
                    SaveConfig();
                    BatchTranslateExcel();
                }
            }
        }

        private void LoadLanguageKeys()
        {
            try
            {
                using var fs = new FileStream(currentKeysPath, FileMode.Open, FileAccess.Read);
                var workbook = new XSSFWorkbook(fs);
                var sheet = workbook.GetSheetAt(0);

                supportedLanguages.Clear();
                for (int rowIdx = 5; rowIdx <= sheet.LastRowNum; rowIdx++)
                {
                    var row = sheet.GetRow(rowIdx);
                    if (row == null) continue;

                    var nameCell = row.GetCell(1)?.ToString()?.Trim();
                    var codeCell = row.GetCell(2)?.ToString()?.Trim();

                    if (!string.IsNullOrEmpty(nameCell) && !string.IsNullOrEmpty(codeCell))
                    {
                        supportedLanguages.Add((nameCell, codeCell));
                    }
                }

                languageToggles = Enumerable.Repeat(false, supportedLanguages.Count).ToList();
            }
            catch (Exception ex)
            {
                Debug.LogError($"加载语言配置失败: {ex.Message}");
            }
        }

        private async void TranslateTextMulti(string content, string[] langs)
        {
            if (langs == null || langs.Length == 0)
            {
                outputText = "请至少选择一种目标语言。";
                Repaint();
                return;
            }

            StringBuilder sb = new StringBuilder();
            foreach (var lang in langs)
            {
                sb.AppendLine($"【{lang}】:");
                var result = await TranslateOne(lang, content);
                sb.AppendLine(result);
                sb.AppendLine();
            }

            outputText = sb.ToString();
            Repaint();
        }

        private async void BatchTranslateExcel()
        {
            if (string.IsNullOrEmpty(excelPath))
            {
                Debug.LogError("未选择Excel文件。");
                return;
            }

            if (targetLanguages == null || targetLanguages.Length == 0)
            {
                Debug.LogError("请至少选择一种目标语言。");
                return;
            }

            isBatchStopRequested = false;

            string[] languages = targetLanguages;
            for (int i = 0; i < languages.Length; i++) languages[i] = languages[i].Trim();
            string saveFolder = Path.GetDirectoryName(excelPath);

            if (saveMode == SaveMode.SingleSheet)
            {
                XSSFWorkbook workbook;
                using (var fs = new FileStream(excelPath, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(fs);
                }

                var sheet = workbook.GetSheetAt(0);
                int chineseCol = FindChineseColumn(sheet);
                var headerRow = sheet.GetRow(0);

                int[] targetCols = new int[languages.Length];
                for (int l = 0; l < languages.Length; l++)
                {
                    string lang = languages[l];

                    targetCols[l] = -1;
                    for (int i = 0; i < headerRow.LastCellNum; i++)
                    {
                        var cell = headerRow.GetCell(i);
                        if (cell == null) continue;
                        string colName = cell.ToString();
                        if (colName == $"字典内容（{lang}）") targetCols[l] = i;
                    }

                    if (targetCols[l] == -1)
                    {
                        targetCols[l] = headerRow.LastCellNum;
                        headerRow.CreateCell(targetCols[l]).SetCellValue($"字典内容（{lang}）");
                    }
                }

                for (int r = 5; r <= sheet.LastRowNum; r++)
                {
                    var row = sheet.GetRow(r);
                    if (row == null) continue;

                    string src = row.GetCell(chineseCol)?.ToString();
                    if (string.IsNullOrWhiteSpace(src)) continue;

                    for (int l = 0; l < languages.Length; l++)
                    {
                        var tgtCell = row.GetCell(targetCols[l]);
                        if (tgtCell != null && !string.IsNullOrWhiteSpace(tgtCell.ToString())) continue;

                        float progress = (r - 5) * 1f / (sheet.LastRowNum - 5 + 1);
                        bool canceled = UnityEditor.EditorUtility.DisplayCancelableProgressBar(
                                "Excel文件翻译", $"第 {r + 1} 行 → {GetLanguageCodes()}", progress);

                        if (canceled)
                        {
                            isBatchStopRequested = true;
                            break;
                        }

                        string translation = await TranslateOne(languages[l], src);
                        row.CreateCell(targetCols[l]).SetCellValue(translation);
                    }

                    if (isBatchStopRequested) break;
                }

                UnityEditor.EditorUtility.ClearProgressBar();
                if (isBatchStopRequested)
                {
                    Debug.LogWarning("用户已中止翻译，未保存新文件。");
                    return;
                }

                var savePath = Path.Combine(saveFolder,
                        Path.GetFileNameWithoutExtension(excelPath) + "_单表" + $"_{GetLanguageCodes()}.xlsx");
                using (var fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(fs);
                }
            }
            else if (saveMode == SaveMode.MultiSheet)
            {
                XSSFWorkbook workbook;
                using (var fs = new FileStream(excelPath, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(fs);
                }

                var sheet = workbook.GetSheetAt(0);
                int chineseCol = FindChineseColumn(sheet);

                for (int l = 0; l < languages.Length; l++)
                {
                    string lang = languages[l];
                    var langCode = supportedLanguages.FirstOrDefault(x => x.name == lang).code;

                    var newSheet = workbook.CloneSheet(workbook.GetSheetIndex(sheet), lang);
                    var newHeaderRow = newSheet.GetRow(0);

                    int tgtCol = newHeaderRow.LastCellNum;
                    newHeaderRow.CreateCell(tgtCol).SetCellValue($"字典内容（{lang}）");

                    int chineseColInNew = -1;
                    for (int i = 0; i < newHeaderRow.LastCellNum; i++)
                    {
                        var cell = newHeaderRow.GetCell(i);
                        if (cell != null && cell.ToString() == "字典内容（中文）")
                        {
                            chineseColInNew = i;
                            break;
                        }
                    }

                    for (int r = 5; r <= newSheet.LastRowNum; r++)
                    {
                        var row = newSheet.GetRow(r);
                        if (row == null) continue;
                        string src = row.GetCell(chineseColInNew)?.ToString();
                        if (string.IsNullOrWhiteSpace(src)) continue;

                        float progress = (r - 5) * 1f / (newSheet.LastRowNum - 5 + 1);
                        bool canceled = UnityEditor.EditorUtility.DisplayCancelableProgressBar(
                                "Excel文件翻译", $"Sheet:{langCode} 第 {r + 1} 行", progress);

                        if (canceled)
                        {
                            isBatchStopRequested = true;
                            break;
                        }

                        string translation = await TranslateOne(lang, src);
                        row.CreateCell(tgtCol).SetCellValue(translation);
                    }

                    UnityEditor.EditorUtility.ClearProgressBar();
                    if (isBatchStopRequested) break;
                }

                if (isBatchStopRequested)
                {
                    Debug.LogWarning("用户已中止翻译，未保存新文件。");
                    return;
                }

                var savePath = Path.Combine(saveFolder,
                        Path.GetFileNameWithoutExtension(excelPath) + "_多表" + $"_{GetLanguageCodes()}.xlsx");
                using (var fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(fs);
                }
            }
            else
            {
                foreach (var lang in languages)
                {
                    if (isBatchStopRequested) break;

                    // 为每种语言创建新工作簿
                    XSSFWorkbook workbook;
                    using (var fs = new FileStream(excelPath, FileMode.Open, FileAccess.Read))
                    {
                        workbook = new XSSFWorkbook(fs);
                    }

                    var sheet = workbook.GetSheetAt(0);
                    var langCode = supportedLanguages.FirstOrDefault(x => x.name == lang).code;
                    int chineseCol = FindChineseColumn(sheet);

                    // 翻译处理
                    for (int r = 5; r <= sheet.LastRowNum; r++)
                    {
                        var row = sheet.GetRow(r);
                        if (row == null) continue;

                        string src = row.GetCell(chineseCol)?.ToString();
                        if (string.IsNullOrWhiteSpace(src)) continue;

                        // 进度显示
                        float progress = (r - 5) * 1f / (sheet.LastRowNum - 5 + 1);
                        bool canceled = UnityEditor.EditorUtility.DisplayCancelableProgressBar(
                                "Excel文件翻译", $"{lang} 第 {r + 1} 行", progress);

                        if (canceled)
                        {
                            isBatchStopRequested = true;
                            break;
                        }

                        string translation = await TranslateOne(lang, src);
                        row.CreateCell(chineseCol).SetCellValue(translation);
                    }

                    UnityEditor.EditorUtility.ClearProgressBar();
                    if (isBatchStopRequested)
                    {
                        Debug.LogWarning("用户已中止翻译，未保存新文件。");
                        return;
                    }

                    string savePath = Path.Combine(saveFolder,
                            $"{Path.GetFileNameWithoutExtension(excelPath)}{langCode}.xlsx");
                    using (var fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                    {
                        workbook.Write(fs);
                    }
                }
            }

            Debug.Log($"批量翻译完成，已保存至: {saveFolder}");
            UnityEditor.EditorUtility.RevealInFinder(saveFolder);
        }

        private int FindChineseColumn(ISheet sheet)
        {
            var headerRow = sheet.GetRow(0);
            for (int i = 0; i < headerRow.LastCellNum; i++)
            {
                var cell = headerRow.GetCell(i);
                if (cell != null && cell.ToString() == "字典内容（中文）")
                {
                    return i;
                }
            }

            return -1;
        }

        private string GetLanguageCodes()
        {
            return string.Join("_", supportedLanguages
                    .Where((_, idx) => languageToggles[idx])
                    .Select(lang => lang.code));
        }

        private async Task<string> TranslateOne(string lang, string content)
        {
            var requestBody = new ChatRequest
            {
                    model = model,
                    messages = new[]
                    {
                            new ChatMessage
                            {
                                    role = "user",
                                    content = $"目标语言: {lang}\n内容: {content}"
                            }
                    }
            };

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Remove("Authorization");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var json = JsonUtility.ToJson(requestBody);
                var contentData = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.PostAsync(apiUrl, contentData);
                    var result = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        var rsp = JsonUtility.FromJson<ChatResponse>(result);
                        if (rsp != null && rsp.choices != null && rsp.choices.Length > 0
                            && rsp.choices[0].message != null)
                        {
                            return rsp.choices[0].message.content.Trim();
                        }

                        Debug.LogError("解析失败，找不到 message 字段。");
                    }
                    else Debug.LogError($"翻译失败: {response.StatusCode}\n{result}");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"请求异常: {ex.Message}");
                }
            }

            return "";
        }
    }
}