using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace GameFrameworkEditor
{
    public partial class ImageSlicerEditor : EditorWindow
    {
        private string FindSimilarityFolder(string originalPath)
        {
            var similarityPath = originalPath + "_" + similarityThreshold.ToString();
            if (AssetDatabase.IsValidFolder(similarityPath))
            {
                return similarityPath;
            }

            return "";
        }

        public void TraversalCompareOptimizedTextures(string originalFolder)
        {
            var newAssetPath = FindSimilarityFolder(originalFolder);

            string[] allFolders = Directory.GetDirectories(originalFolder, "*", SearchOption.AllDirectories);
            foreach (string fold in allFolders)
            {
                var foldStr = fold.Replace(Path.DirectorySeparatorChar, '/');
                var similarityPath = FindSimilarityFolder(foldStr);

                if (similarityPath != "")
                {
                    Debug.Log($"<color=yellow> 当前子文件夹:{foldStr}, 导出子文件夹:{similarityPath}</color>");
                    CompareOptimizedTextures(foldStr, similarityPath);
                }
            }

            if (newAssetPath != "")
            {
                Debug.Log($"<color=yellow> 当前文件夹:{originalFolder}, 导出文件夹:{newAssetPath}</color>");
                CompareOptimizedTextures(originalFolder, newAssetPath);
            }
        }

        public void CompareOptimizedTextures(string originalFolder, string optimizedFolder)
        {
            var regex = new Regex(@"\.(png|jpg|jpeg)$", RegexOptions.IgnoreCase);
            var originalFiles = Directory.GetFiles(originalFolder, "*.*")
                    .Where(f => regex.IsMatch(f))
                    .Select(p => Path.GetFileName(p)).ToHashSet();

            var optimizedFiles = Directory.GetFiles(optimizedFolder, "*.*")
                    .Where(f => regex.IsMatch(f))
                    .Select(p => Path.GetFileName(p)).ToHashSet();


            var commonFiles = originalFiles.Intersect(optimizedFiles).ToList();
            if (commonFiles.Count == 0)
            {
                Debug.LogError($"未找到同名图片资源, originalFolder:{originalFolder}, optimizedFolder:{optimizedFolder}");
                return;
            }

            long totalOriginal = 0, totalOptimized = 0;
            foreach (var fileName in commonFiles)
            {
                string originalPath = Path.Combine(originalFolder, fileName);
                string optimizedPath = Path.Combine(optimizedFolder, fileName);

                try
                {
                    long originalSize = CalculateTextureMemory(originalPath);
                    long optimizedSize = CalculateTextureMemory(optimizedPath);

                    Debug.Log($"<color=yellow>{fileName}优化效果：" +
                              $"\n原始内存: {((float)originalSize / 1024):F1}KB" +
                              $"\n优化后内存: {((float)optimizedSize / 1024):F1}KB" +
                              $"\n减少比例: {((originalSize - optimizedSize) / (float)originalSize * 100):F1}%</color>");

                    totalOriginal += originalSize;
                    totalOptimized += optimizedSize;
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"计算{fileName}时出错: {e.Message}");
                }
            }

            float totalReduction = (totalOriginal - totalOptimized) / (float)totalOriginal * 100;
            Debug.Log($"同名资源总优化比例: <color=green>{totalReduction:F1}%</color>，" +
                      $"修改资源原始内存为：{totalOriginal / 1024:F1}KB，优化后内存为：{totalOptimized / 1024:F1}KB，总修改资源数：{optimizedFiles.ToList().Count}");
        }

        private long CalculateTextureMemory(string assetPath)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            long size = CalculateTexMemory(texture);

            if (importer.mipmapEnabled) size = (long)(size * 1.33f);
            return size;
        }

        private long CalculateTexMemory(Texture2D texture)
        {
            TextureFormat format = TextureFormat.RGBA32;

            float bpp = GetBytesPerPixel(format);
            long size = (long)(texture.width * texture.height * bpp);

            return size;
        }

        private float GetBytesPerPixel(TextureFormat format)
        {
            switch (format)
            {
                case TextureFormat.RGBA32: return 4; // 未压缩格式
                case TextureFormat.ETC2_RGBA8: return 1; // 
                case TextureFormat.PVRTC_RGBA4: return 0.5f; //
                case TextureFormat.ASTC_6x6: return 0.89f; // ASTC压缩
                default: return 4;
            }
        }
    }
}