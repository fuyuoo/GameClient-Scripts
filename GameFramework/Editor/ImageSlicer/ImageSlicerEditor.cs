using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System;

namespace GameFrameworkEditor
{

    public partial class ImageSlicerEditor : EditorWindow
    {
        private Texture2D sourceTexture;
        private float similarityThreshold = 0.997f;
        private const int segmentWidth = 8;
        private const int segmentHeight = 8;
        private bool isSaveNewTexture = false;
        private bool isTransparentSlicer = false;
        private bool isSaveNewDir = false;
        static string[] allAssetPaths;

        private string filePath = "";

        //private string newDirPath = "";
        private string removeDist = "/Export/uiasset/atlas";
        private string buttonDesc = "";
        private List<string> selectedRemovedFolders = new List<string>();

        private enum TextureFileType
        {
            Dir,
            Texture,
        }

        private TextureFileType textureEnum = TextureFileType.Dir;

        [MenuItem("Tools/Image/图片九宫格裁剪")]
        public static void ShowWindow()
        {
            InitPart();
            GetWindow<ImageSlicerEditor>("图片九宫格裁剪");
        }

        private void OnGUI()
        {
            GUILayout.Label("图片九宫格裁剪", EditorStyles.boldLabel);

            TextureFileType texEnum = (TextureFileType)EditorGUILayout.EnumPopup("选择使用方式:", textureEnum);
            if (texEnum != textureEnum)
            {
                textureEnum = texEnum;
            }

            OnTextureFileTypeChanged(texEnum);

            if (texEnum == TextureFileType.Dir)
            {
                if (GUILayout.Button("添加剔除文件夹"))
                {
                    string path = UnityEditor.EditorUtility.OpenFolderPanel("选择剔除文件夹", Application.dataPath + removeDist, "");
                    if (!string.IsNullOrEmpty(path))
                    {
                        if (!selectedRemovedFolders.Contains(path))
                        {
                            selectedRemovedFolders.Add(path);
                        }
                    }
                }

                GUILayout.Label("已选剔除文件夹：");
                foreach (string folder in selectedRemovedFolders)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(folder);
                    if (GUILayout.Button("X", GUILayout.Width(20)))
                    {
                        selectedRemovedFolders.Remove(folder);
                        GUILayout.EndHorizontal();
                        GUIUtility.ExitGUI();
                        break;
                    }

                    GUILayout.EndHorizontal();
                }
            }

            similarityThreshold = EditorGUILayout.Slider("相似值", similarityThreshold, 0.99f, 1f);
            isTransparentSlicer = EditorGUILayout.Toggle("剔除四周空白像素", isTransparentSlicer);
            isSaveNewTexture = EditorGUILayout.Toggle("生成新图片(单个参考用)", isSaveNewTexture);
            if (texEnum == TextureFileType.Dir)
            {
                isSaveNewDir = EditorGUILayout.Toggle("生成新文件(使用前参考用)", isSaveNewDir);
            }
            else
            {
                isSaveNewDir = false;
            }

            OnGUIPart();
            if (GUILayout.Button(buttonDesc))
            {
                CreateLog();
                ProcessLogic(texEnum);

                if (isSaveNewDir)
                {
                    TraversalCompareOptimizedTextures(filePath);
                }
            }

        }

        public static string FormatPath(string rawPath)
        {
            string path = rawPath.Replace('\\', '/');
            while (path.Contains("//"))
                path = path.Replace("//", "/");
            return path.TrimEnd('/');
        }

        private void ProcessLogic(TextureFileType textureType)
        {
            switch (textureType)
            {
                case TextureFileType.Texture:
                    if (sourceTexture != null)
                    {
                        ProcessImage(sourceTexture);
                    }
                    else
                    {
                        Debug.LogError("请选择对应的资源");
                    }

                    break;

                case TextureFileType.Dir:
                    if (IsImageFile(filePath))
                    {
                        filePath = Path.GetDirectoryName(filePath);
                    }

                    string[] imageExtensions = { ".png", ".jpg" };

                    string[] assetPaths = Directory.GetFiles(filePath, "*.*", SearchOption.AllDirectories)
                            .Where(p =>
                            {
                                string fullFilePath = Path.GetFullPath(p);
                                string normalizedFile = FormatPath(fullFilePath);
                                string extension = Path.GetExtension(p).ToLower();

                                return imageExtensions.Contains(extension) &&
                                       !selectedRemovedFolders.Any(excludeDir =>
                                       {
                                           string fullExcludePath = Path.Combine(Application.dataPath, excludeDir);
                                           string normalizedExclude = FormatPath(fullExcludePath);

                                           return normalizedFile.StartsWith(
                                                   normalizedExclude + "/",
                                                   StringComparison.OrdinalIgnoreCase
                                           );
                                       });
                            })
                            .ToArray();

                    Texture2D[] imageAssets = assetPaths.Select(AssetDatabase.LoadAssetAtPath<Texture2D>).ToArray();
                    foreach (Texture2D text in imageAssets)
                    {
                        ProcessImage(text);
                    }

                    break;
            }
        }

        private static bool IsImageFile(string filePath)
        {
            string[] imageExtensions = { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(filePath)?.ToLower();
            return imageExtensions.Contains(extension);
        }

        private void OnTextureFileTypeChanged(TextureFileType textureType)
        {
            switch (textureType)
            {
                case TextureFileType.Texture:
                    sourceTexture =
                            (Texture2D)EditorGUILayout.ObjectField("目标纹理", sourceTexture, typeof(Texture2D), false);
                    buttonDesc = "处理图片";
                    break;

                case TextureFileType.Dir:
                    buttonDesc = "处理文件夹下的所有图片";
                    Rect dragArea = GUILayoutUtility.GetRect(0, 50, GUILayout.ExpandWidth(true));
                    GUI.Box(dragArea, "拖拽文件夹到此区域");
                    HandleDragAndDrop(dragArea);

                    if (!string.IsNullOrEmpty(filePath))
                    {
                        EditorGUILayout.LabelField("文件路径:", filePath);
                    }
                    else
                    {
                        EditorGUILayout.LabelField("文件路径: 无");
                    }

                    break;
            }
        }

        private void HandleDragAndDrop(Rect dragArea)
        {
            Event currentEvent = Event.current;

            switch (currentEvent.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!dragArea.Contains(currentEvent.mousePosition))
                    {
                        break;
                    }

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
                    if (currentEvent.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        if (DragAndDrop.paths != null && DragAndDrop.paths.Length > 0)
                        {
                            filePath = DragAndDrop.paths[0];
                        }
                    }

                    currentEvent.Use();
                    break;
            }
        }

        private string FindParentFolder(string originalPath)
        {
            string[] pathParts = originalPath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            if (pathParts.Length < 2)
                throw new ArgumentException("无法找到父目录");

            int parentDirIndex = pathParts.Length - 2;

            if (!pathParts[parentDirIndex].EndsWith("_" + similarityThreshold.ToString()))
                pathParts[parentDirIndex] += "_" + similarityThreshold.ToString();

            return string.Join("/", pathParts);
        }

        private void ProcessImage(Texture2D tex)
        {
            var isSlice = false;
            string assetPath = AssetDatabase.GetAssetPath(tex);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError("导入失败");
                return;
            }

            var originWidth = tex.width;
            var originHeight = tex.height;
            Texture2D texture = new Texture2D(tex.width, tex.height, tex.format, false);
            Graphics.CopyTexture(tex, texture);

            bool isAlphaScan = false;
            if (isTransparentSlicer) texture = CropTransparent(texture, out isAlphaScan);

            int verticalCropStart = 0;
            int verticalCropWidth = 0;
            texture = SliceTextureVertically(texture, out verticalCropStart, out verticalCropWidth);

            int horizontalCropStart = 0;
            int horizontalCropHeight = 0;
            texture = SliceTextureHorizontally(texture, out horizontalCropStart, out horizontalCropHeight);
            string newAssetPath = assetPath;

            if (verticalCropStart == 0 && horizontalCropStart == 0 && verticalCropWidth == 0 &&
                horizontalCropHeight == 0 && !isAlphaScan)
            {
                Debug.Log($"assetPath: {assetPath} 没有改动");
                return;
            }

            if (isSaveNewDir)
            {
                newAssetPath = FindParentFolder(assetPath);
                string parentFolderPath = Path.GetDirectoryName(newAssetPath);
                //newDirPath = parentFolderPath.Replace(Path.DirectorySeparatorChar, '/');
                if (!AssetDatabase.IsValidFolder(parentFolderPath))
                {
                    Directory.CreateDirectory(Path.GetFullPath(parentFolderPath));
                    AssetDatabase.Refresh();
                }

                File.WriteAllBytes(newAssetPath, texture.EncodeToPNG());
                AssetDatabase.ImportAsset(newAssetPath);
            }
            else if (isSaveNewTexture)
            {
                newAssetPath = Path.Combine(Path.GetDirectoryName(assetPath),
                        Path.GetFileNameWithoutExtension(assetPath) + "_slice.png");
                File.WriteAllBytes(newAssetPath, texture.EncodeToPNG());
                AssetDatabase.ImportAsset(newAssetPath);
            }
            else
            {
                var originalSize = CalculateTexMemory(tex);
                byte[] pngData = texture.EncodeToPNG();
                File.WriteAllBytes(newAssetPath, pngData);
                var optimizedSize = CalculateTexMemory(texture);

                var log = $"assetPath:<color=yellow>{assetPath}发生变化,优化效果：" +
                          $"\n原始内存: {(float)originalSize / 1024:F1}KB" +
                          $"\n优化后内存: {(float)optimizedSize / 1024:F1}KB" +
                          $"\n减少比例: {((originalSize - optimizedSize) / (float)originalSize * 100):F1}%</color>";
                Debug.Log(log);
                HandleLog(log);
            }

            TextureImporter newImporter = AssetImporter.GetAtPath(newAssetPath) as TextureImporter;
            if (newImporter != null)
            {
                newImporter.textureType = TextureImporterType.Sprite;
                if (verticalCropStart != 0 || horizontalCropStart != 0 || verticalCropWidth != 0 ||
                    horizontalCropHeight != 0)
                {
                    newImporter.spriteBorder = new Vector4(
                            verticalCropStart, // Left
                            horizontalCropStart, // Bottom
                            originWidth - (verticalCropStart + verticalCropWidth) - 2, // Right
                            originHeight - (horizontalCropStart + horizontalCropHeight) - 2 // Top
                    );
                }

                AssetDatabase.WriteImportSettingsIfDirty(newAssetPath);
                isSlice = (newImporter.spriteBorder != Vector4.zero) ? true : false;
            }

            AssetDatabase.Refresh();

            ProcessDependencies(newAssetPath, isSlice);
        }

        public Texture2D CropTransparent(Texture2D sourceTex, out bool isAlphaScan)
        {
            int width = sourceTex.width, height = sourceTex.height;
            Color[] pixels = sourceTex.GetPixels();

            int left = ScanAlpha(pixels, width, height, direction: 1, isVertical: false);
            int right = ScanAlpha(pixels, width, height, direction: -1, isVertical: false);
            int bottom = ScanAlpha(pixels, width, height, direction: 1, isVertical: true);
            int top = ScanAlpha(pixels, width, height, direction: -1, isVertical: true);

            bool isAlreadyCropped = (left == 0 && right == width - 1 && bottom == 0 && top == height - 1);
            if (isAlreadyCropped || left > right || bottom > top)
            {
                isAlphaScan = false;
                return sourceTex;
            }

            int newWidth = right - left + 1, newHeight = top - bottom + 1;
            Texture2D croppedTex = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
            croppedTex.SetPixels(sourceTex.GetPixels(left, bottom, newWidth, newHeight));
            croppedTex.Apply();

            isAlphaScan = true;
            return croppedTex;
        }

        private int ScanAlpha(Color[] pixels, int width, int height, int direction = 1, bool isVertical = false)
        {
            int start = (direction > 0) ? 0 : (isVertical ? height - 1 : width - 1);
            int end = (isVertical ? height : width) * (direction > 0 ? 1 : -1);

            for (int primary = start; primary != end; primary += direction)
            {
                for (int secondary = 0; secondary < (isVertical ? width : height); secondary++)
                {
                    int x = isVertical ? secondary : primary;
                    int y = isVertical ? primary : secondary;
                    if (pixels[y * width + x].a > 0.01f) return primary;
                }
            }

            return end;
        }

        private Texture2D SliceTextureVertically(Texture2D texture, out int cropStart, out int cropWidth)
        {
            int width = texture.width;
            int height = texture.height;
            int segments = width / segmentWidth;

            List<int> similarSegments = new List<int>();

            for (int i = 0; i < segments - 1; i++)
            {
                float similarity = CalculateVerticalSimilarity(texture, i, i + 1);
                if (similarity >= similarityThreshold)
                {
                    similarSegments.Add(i);
                }
            }

            if (similarSegments.Count == 0)
            {
                cropStart = 0;
                cropWidth = 0;
                return texture;
            }

            int startSegment = similarSegments[0];
            int endSegment = similarSegments[0];

            for (int i = 1; i < similarSegments.Count; i++)
            {
                if (similarSegments[i] == endSegment + 1)
                {
                    endSegment = similarSegments[i];
                }
                else
                {
                    break;
                }
            }

            cropStart = startSegment * segmentWidth;
            cropWidth = (endSegment - startSegment + 1) * segmentWidth;
            int newWidth = width - cropWidth;

            Texture2D newTexture = new Texture2D(newWidth, height);
            for (int x = 0; x < cropStart; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    newTexture.SetPixel(x, y, texture.GetPixel(x, y));
                }
            }

            for (int x = cropStart; x < newWidth; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    newTexture.SetPixel(x, y, texture.GetPixel(x + cropWidth, y));
                }
            }

            newTexture.Apply();

            return newTexture;
        }

        private Texture2D SliceTextureHorizontally(Texture2D texture, out int cropStart, out int cropHeight)
        {
            int width = texture.width;
            int height = texture.height;
            int segments = height / segmentHeight;

            List<int> similarSegments = new List<int>();

            for (int i = 0; i < segments - 1; i++)
            {
                float similarity = CalculateHorizontalSimilarity(texture, i, i + 1);
                if (similarity >= similarityThreshold)
                {
                    similarSegments.Add(i);
                }
            }

            if (similarSegments.Count == 0)
            {
                cropStart = 0;
                cropHeight = 0;
                return texture;
            }

            int startSegment = similarSegments[0];
            int endSegment = similarSegments[0];

            for (int i = 1; i < similarSegments.Count; i++)
            {
                if (similarSegments[i] == endSegment + 1)
                {
                    endSegment = similarSegments[i];
                }
                else
                {
                    break;
                }
            }

            cropStart = startSegment * segmentHeight;
            cropHeight = (endSegment - startSegment + 1) * segmentHeight;
            int newHeight = height - cropHeight;

            Texture2D newTexture = new Texture2D(width, newHeight);
            for (int y = 0; y < cropStart; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, texture.GetPixel(x, y));
                }
            }

            for (int y = cropStart; y < newHeight; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, texture.GetPixel(x, y + cropHeight));
                }
            }

            newTexture.Apply();

            return newTexture;
        }

        private float CalculateVerticalSimilarity(Texture2D texture, int segment1, int segment2)
        {
            int height = texture.height;
            int width = segmentWidth;
            float diff = 0;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Color color1 = texture.GetPixel(segment1 * segmentWidth + x, y);
                    Color color2 = texture.GetPixel(segment2 * segmentWidth + x, y);
                    diff += Mathf.Abs(color1.r - color2.r) + Mathf.Abs(color1.g - color2.g) +
                            Mathf.Abs(color1.b - color2.b) + Mathf.Abs(color1.a - color2.a);
                }
            }

            float maxDiff = width * height * 4;
            return 1f - (diff / maxDiff);
        }

        private float CalculateHorizontalSimilarity(Texture2D texture, int segment1, int segment2)
        {
            int width = texture.width;
            int height = segmentHeight;
            float diff = 0;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color color1 = texture.GetPixel(x, segment1 * segmentHeight + y);
                    Color color2 = texture.GetPixel(x, segment2 * segmentHeight + y);
                    diff += Mathf.Abs(color1.r - color2.r) + Mathf.Abs(color1.g - color2.g) +
                            Mathf.Abs(color1.b - color2.b) + Mathf.Abs(color1.a - color2.a);
                }
            }

            float maxDiff = width * height * 4;
            return 1f - (diff / maxDiff);
        }
    }
}