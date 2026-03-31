// ========================================================================
// Copyright (c) 2023 ChangYou, All rights reserved.
// http://www.changyou.com/
// 
// Filename:    ExportLocalizationTextTableEditor.cs
// Tag:         工具，多语言本地化导表
// Time:        2023-02-02 10:01:33
// Author:      admin
// Email:       admin@cyou-inc.com
// Version:     v1.0.0
// Description: ExportLocalizationTextTableEditor
// ========================================================================
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GameFrameworkEditor
{
    public class ExportLocalizationTextTableEditor : Editor
    {
        public static string ZHCNLanguageTablePath = "../../Public/Tables/Public/Language/Language.xlsx";
        public static string ENLanguageTablePath = "../../Public/Tables/Public/Language/LanguageEN.xlsx";

        public static string LanguageTableOutPath = "../../Public/Database/localization/language/list.xlsx";

        public static string AudioSourceTablePath = "../../Public/Tables/Client/SoundVoice.xlsx";
        public static string AudioTableOutPath = "../../Public/Database/localization/sound/list.xlsx";
        public static string AudioResourcePath = "Assets/GameResource/Sound/VOICE/LocaleLanguage/CN";
        public static string AudioDestinationPath = "../../Public/Database/localization/sound/ZHCN";

        public static string AssetSourceTablePath = "../../Public/Tables/Client/Asset.xlsx";
        public static string AssetTableOutPath = "../../Public/Database/localization/asset/list.xlsx";
        public static string AssetResourcePath = "Assets/GameResource/LocaleLanguage/ZHCN";
        public static string AssetDestinationPath = "../../Public/Database/localization/asset/ZHCN";

        [MenuItem("游戏工具箱/12：其他工具/8：本地化文档资源生成/1：文字表格导出（中->英）", false, 12)]
        public static void ExportTextTable()
        {
            string filePath = Path.GetFullPath(ZHCNLanguageTablePath);
            int[] ZHCNColumns = new int[2];
            ZHCNColumns[0] = 0;
            ZHCNColumns[1] = 3;
            int[] ENColumns = new int[1];
            ENColumns[0] = 2;

            string[] LanguageColumns = new string[3];
            LanguageColumns[0] = "ID";
            LanguageColumns[1] = "ZHCN";
            LanguageColumns[2] = "EN";

            MergeColumns(ZHCNLanguageTablePath, ZHCNColumns, ENLanguageTablePath, ENColumns, LanguageTableOutPath, LanguageColumns);
        }

        [MenuItem("游戏工具箱/12：其他工具/8：本地化文档资源生成/2：音频表格资源导出（中->英）", false, 12)]
        public static void ExportAudioTextTable()
        {
            string[] SoundTableColumns = new string[6];
            SoundTableColumns[0] = "ID";
            SoundTableColumns[1] = "Character";
            SoundTableColumns[2] = "FileName";
            SoundTableColumns[3] = "LanguageTableID";
            SoundTableColumns[4] = "ZHCN";
            SoundTableColumns[5] = "EN";

            FilterAndExport(AudioSourceTablePath, AudioTableOutPath, 8, "1", 3, 2, 4, 5, SoundTableColumns, "Audio");
        }

        [MenuItem("游戏工具箱/12：其他工具/8：本地化文档资源生成/3：Asset表格资源导出（中->英）", false, 12)]
        public static void ExportAssetsTextTable()
        {
            string[] AssetsTableColumns = new string[5];
            AssetsTableColumns[0] = "ID";
            AssetsTableColumns[1] = "AssetPath";
            AssetsTableColumns[2] = "LanguageTableID";
            AssetsTableColumns[3] = "ZHCN";
            AssetsTableColumns[4] = "EN";
            //CopyFile(AudioFilePath, AudioDestinationPath);
            FilterAndExport(AssetSourceTablePath, AssetTableOutPath, 3, "1", 4, 2, 3, 4, AssetsTableColumns, "Assets");
            Debug.LogError(Path.GetFullPath(AudioResourcePath));
            Debug.LogError("Export Audio Text Table");
        }

        public static void FilterAndExport(string inputPath, string outputPath,
        int columnIndex, string filterValue, int languageIDColumn, int filePathColumnIndex, 
        int ZHCNTextColumnIndex, int ForiegnTextColumnIndex, string[] tableHead, string processType)
        {
            using (var fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                var filteredRows = new List<IRow>();

                FilterTableWithLocalOption(ref filteredRows, fs, columnIndex, filterValue);

                GetAssetTextFromLanguageTable(ref filteredRows, languageIDColumn, filePathColumnIndex, ZHCNTextColumnIndex, ForiegnTextColumnIndex, processType);

                SaveToExcelFile(tableHead, filteredRows, outputPath);
            }
        }

        private static void CopyFile(string sourcePath, string destDir, string fileDir)
        {
            if (string.IsNullOrEmpty(sourcePath)) 
                return;
            if (string.IsNullOrEmpty(destDir)) 
                return;

            string fileName = Path.GetFileName(sourcePath);
            if(!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }
            int lastSlashIndex = destDir.LastIndexOf('/');
            string foriegnDir = destDir.Substring(0, lastSlashIndex);
            lastSlashIndex = fileDir.LastIndexOf('/');
            string sourceDir;
            if (lastSlashIndex != -1)
            {
                sourceDir = fileDir.Substring(0, lastSlashIndex);
            }
            else
            {
                sourceDir = "";
            }
            foriegnDir = foriegnDir + "/EN/" + sourceDir;
            if(!Directory.Exists(foriegnDir))
            {
                Directory.CreateDirectory(foriegnDir);
            }
            Debug.LogError(fileName);
            Debug.LogError(foriegnDir);
            string destPath = Path.Combine(destDir, sourceDir).Replace("\\", "/");
            if(!Directory.Exists(destPath))
            {
                Directory.CreateDirectory(destPath);
            }
            try
            {
                if (!File.Exists(sourcePath))
                {
                    UnityEditor.EditorUtility.DisplayDialog("错误", $"文件 {sourcePath} 不存在！", "确定");
                    throw new FileNotFoundException($"文件不存在于路径: {sourcePath}");
                }
                File.Copy(sourcePath, destPath + "/" + fileName, true);
            }
            catch (Exception e)
            {
                Debug.LogError($"Copy File Failed -> {e.Message}");
            }
        }

        private static void SaveToExcelFile(string[] tableHead, List<IRow> filteredRows, string outputPath)
        {
            var newWorkbook = new XSSFWorkbook();
            var newSheet = newWorkbook.CreateSheet("FilteredData");

            var headerRow = newSheet.GetRow(0) ?? newSheet.CreateRow(0);

            for (int i = 0; i < tableHead.Length; i++)
            {
                var cell = headerRow.GetCell(i) ?? headerRow.CreateCell(i);
                cell.SetCellValue(tableHead[i]);
            }

            // 写入匹配数据
            for (int i = 1; i < filteredRows.Count + 1; i++)
            {
                var newRow = newSheet.CreateRow(i);
                var sourceRow = filteredRows[i - 1];

                for (int j = 0; j < tableHead.Length; j++)
                {
                    var newCell = newRow.CreateCell(j);
                    var sourceCell = sourceRow.GetCell(j);
                    if (sourceCell != null)
                    {
                        switch (sourceCell.CellType)
                        {
                            case CellType.String:
                                newCell.SetCellValue(sourceCell.StringCellValue);
                                break;
                            case CellType.Numeric:
                                newCell.SetCellValue(sourceCell.NumericCellValue);
                                break;
                            case CellType.Boolean:
                                newCell.SetCellValue(sourceCell.BooleanCellValue);
                                break;
                            default:
                                newCell.SetCellValue(sourceCell.ToString());
                                break;
                        }
                    }
                }
            }

            // 保存结果
            using (var newFs = new FileStream(outputPath, FileMode.Create))
            {
                newWorkbook.Write(newFs);
            }
        }

        private static void GetAssetTextFromLanguageTable(ref List<IRow> filteredRows, int LanguageIDColumnIndex, int FilePathColumnIndex, int ZHCNTextColumnIndex, int ForiegnTextColumnIndex, string processType)
        {
            using (var ZHCNLanguageTable = new FileStream(ZHCNLanguageTablePath, FileMode.Open, FileAccess.Read))
            {
                using (var ENLanguageTable = new FileStream(ENLanguageTablePath, FileMode.Open, FileAccess.Read))
                {
                    var ZHCNWorkBook = new XSSFWorkbook(ZHCNLanguageTable);
                    var ENWorkBook = new XSSFWorkbook(ENLanguageTable);
                    var ZHCNLanguageSheet = ZHCNWorkBook.GetSheetAt(0);
                    var ENLanguageSheet = ENWorkBook.GetSheetAt(0);

                    for (int i = 0; i < filteredRows.Count; i++)
                    {
                        var row = filteredRows[i];
                        if (row == null)
                            continue;
                        var cell = row.GetCell(LanguageIDColumnIndex);
                        if (cell == null)
                        {
                            UnityEditor.EditorUtility.DisplayDialog("错误", "资源表中编号为(" + row.GetCell(0) + ")的语言表编号列为空","确定");
                        }
                        var SearchID = cell.ToString();

                        var fileName = cell.Row.GetCell(FilePathColumnIndex).ToString();
                        Debug.LogError(fileName.ToString());

                        for (int j = 0; j <= ZHCNLanguageSheet.LastRowNum; j++)
                        {
                            var ZHCNRow = ZHCNLanguageSheet.GetRow(j);
                            if (ZHCNRow == null)
                                continue;
                            var ZHCNCell = ZHCNRow.GetCell(0);
                            if (ZHCNCell == null)
                                continue;
                            if (ZHCNCell != null && ZHCNCell.ToString().Contains(SearchID))
                            {
                                row.CreateCell(ZHCNTextColumnIndex - 2).SetCellValue(fileName);
                                row.CreateCell(ZHCNTextColumnIndex - 1).SetCellValue(SearchID);
                                row.CreateCell(ZHCNTextColumnIndex).SetCellValue(ZHCNRow.GetCell(3).ToString());
                                var ENRow = ENLanguageSheet.GetRow(j);
                                if (ENRow == null)
                                    continue;
                                row.CreateCell(ForiegnTextColumnIndex).SetCellValue(ENRow.GetCell(2).ToString());

                                if (processType == "Audio")
                                {
                                    CopyFile(AudioResourcePath + "/" + fileName + ".wav", AudioDestinationPath, fileName);
                                }

                                if(processType == "Assets")
                                {
                                    CopyFile(AssetResourcePath + "/" + fileName, AssetDestinationPath, fileName);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void FilterTableWithLocalOption(ref List<IRow> filteredRows, FileStream fs, int filterColumnIndex, string filterValue)
        {
            var workbook = new XSSFWorkbook(fs);
            var sheet = workbook.GetSheetAt(0);

            // 收集匹配行
            for (int i = 0; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                if (row == null)
                    continue;

                var cell = row.GetCell(filterColumnIndex);
                if (cell != null && cell.ToString().Contains(filterValue))
                {
                    filteredRows.Add(row);
                }
            }
        }

        public static void MergeColumns(string file1, int[] cols1,
                                  string file2, int[] cols2,
                                  string outputPath, string[] tableHeader)
        {
            // 加载两个工作簿
            var wb1 = new XSSFWorkbook(File.OpenRead(file1));
            var wb2 = new XSSFWorkbook(File.OpenRead(file2));

            // 创建新工作簿
            var mergedWb = new XSSFWorkbook();
            var sheet = mergedWb.CreateSheet("MergedData");

            var rowsToRemove = new List<int>();
            
            // 提取第一个文件的列
            var srcSheet1 = wb1.GetSheetAt(0);
            for (int r = 0; r <= srcSheet1.LastRowNum; r++)
            {
                var row = sheet.GetRow(r) ?? sheet.CreateRow(r);

                int i;
                for (i = 0; i < cols1.Length; i++)
                {
                    row.CreateCell(i).SetCellValue(
                        srcSheet1.GetRow(r)?.GetCell(cols1[i])?.ToString() ?? "");
                }

                string cellValue = row.GetCell(0).ToString();
                if(cellValue.StartsWith("#"))
                {
                    rowsToRemove.Add(r);
                }
            }

            // 横向追加第二个文件的列
            var srcSheet2 = wb2.GetSheetAt(0);
            int colOffset = cols1.Length;
            for (int r = 0; r <= srcSheet2.LastRowNum; r++)
            {
                var row = sheet.GetRow(r) ?? sheet.CreateRow(r);
                for (int i = 0; i < cols2.Length; i++)
                {
                    row.CreateCell(colOffset + i).SetCellValue(
                        srcSheet2.GetRow(r)?.GetCell(cols2[i])?.ToString() ?? "");
                }
            }

            // 从后往前删除行（避免索引错乱）
            for (int i = rowsToRemove.Count - 1; i >= 0; i--)
            {
                var row = sheet.GetRow(rowsToRemove[i]);
                sheet.RemoveRow(row);

                // 移动后续行填补空缺
                if (rowsToRemove[i] < sheet.LastRowNum)
                {
                    sheet.ShiftRows(rowsToRemove[i] + 1, sheet.LastRowNum, -1);
                }
            }

            var headerRow = sheet.GetRow(0) ?? sheet.CreateRow(0);

            for (int i = 0; i < tableHeader.Length; i++)
            {
                var cell = headerRow.GetCell(i) ?? headerRow.CreateCell(i);
                cell.SetCellValue(tableHeader[i]);
            }

            // 保存结果
            using (var fs = new FileStream(outputPath, FileMode.Create))
            {
                mergedWb.Write(fs);
            }
        }

        private static List<List<object>> ExtractColumns(string filePath, int[] columnIndices)
        {
            var columnData = new List<List<object>>();
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                XSSFWorkbook workbook = new XSSFWorkbook(fs);
                ISheet sheet = workbook.GetSheetAt(0); // 获取第一个工作表

                // 初始化列容器
                for (int i = 0; i < columnIndices.Length; i++)
                {
                    columnData.Add(new List<object>());
                }

                // 逐行提取数据
                for (int rowIdx = 0; rowIdx <= sheet.LastRowNum; rowIdx++)
                {
                    IRow row = sheet.GetRow(rowIdx);
                    if (row == null) continue;

                    for (int colIdx = 0; colIdx < columnIndices.Length; colIdx++)
                    {
                        ICell cell = row.GetCell(columnIndices[colIdx]);
                        columnData[colIdx].Add(GetCellValue(cell));
                    }
                }
            }
            return columnData;
        }

        private static object GetCellValue(ICell cell)
        {
            if (cell == null) return "";
            switch (cell.CellType)
            {
                case CellType.String:
                    return cell.StringCellValue;
                case CellType.Numeric:
                    return cell.NumericCellValue;
                case CellType.Boolean:
                    return cell.BooleanCellValue;
                default:
                    return cell.ToString();
            }
        }

        private static void WriteToSheet(ISheet sheet, ref int startRow, List<List<object>> data)
        {
            for (int rowIdx = 0; rowIdx < data[0].Count; rowIdx++)
            {
                IRow newRow = sheet.CreateRow(startRow++);
                for (int colIdx = 0; colIdx < data.Count; colIdx++)
                {
                    ICell cell = newRow.CreateCell(colIdx);
                    SetCellValue(cell, data[colIdx][rowIdx]); // 设置单元格值
                }
            }
        }

        private static void SetCellValue(ICell cell, object value)
        {
            if (value is double dVal) cell.SetCellValue(dVal);
            else if (value is bool bVal) cell.SetCellValue(bVal);
            else cell.SetCellValue(value.ToString());
        }
    }
}
