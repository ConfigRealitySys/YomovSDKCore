using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using System.Runtime.CompilerServices;
using System;

[assembly: InternalsVisibleTo("YooAsset")]
namespace YooAsset
{
    public class YomovCreateBuildinCatalogWindow : EditorWindow
    {
        static YomovCreateBuildinCatalogWindow _thisInstance;
        
        #if YOOASSET_2_3_16
        [MenuItem("YOMOV SDK/AssetBundle/生成工具（Catalog）", false, 101)]
        #endif
        static void ShowWindow()
        {
            if (_thisInstance == null)
            {
                _thisInstance = EditorWindow.GetWindow(typeof(YomovCreateBuildinCatalogWindow), false, "内置清单生成工具", true) as YomovCreateBuildinCatalogWindow;
                _thisInstance.minSize = new Vector2(800, 600);
            }
            _thisInstance.Show();
        }

        private string _directoryRoot = string.Empty;
        private string _packageName = "DefaultPackage";

        private void OnGUI()
        {
            GUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("选择内置资源目录", GUILayout.MaxWidth(150)))
            {
                string resultPath = EditorUtility.OpenFolderPanel("Find", "Assets/", "StreamingAssets");
                if (!string.IsNullOrEmpty(resultPath))
                    _directoryRoot = resultPath;
            }
            EditorGUILayout.LabelField(_directoryRoot);
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Package Name:", GUILayout.MaxWidth(150));
            _packageName = EditorGUILayout.TextField(_packageName);
            EditorGUILayout.EndHorizontal();

            if (string.IsNullOrEmpty(_directoryRoot) == false)
            {
                if (GUILayout.Button("生成Catalog文件", GUILayout.MaxWidth(150)))
                {
                    CreateCatalogFile(_directoryRoot, _packageName);
                }
            }
        }

        private void CreateCatalogFile(string directoryRoot, string packageName)
        {
            // 搜索所有Package目录
            List<string> packageRoots = GetPackageRoots(directoryRoot);
            foreach (var packageRoot in packageRoots)
            {
                try
                {
                    // 使用反射访问 CatalogTools.CreateCatalogFile 方法
                    bool result = CreateCatalogFileByReflection(packageName, packageRoot);
                    if (result == false)
                    {
                        Debug.LogError($"Create package {packageName} catalog file failed ! See the detail error in console !");
                    }
                    else
                    {
                        Debug.Log($"Create package {packageName} catalog file successfully in {packageRoot}");
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"Create package {packageName} catalog file failed ! {ex.Message}");
                }
            }
        }
        private List<string> GetPackageRoots(string rootPath)
        {
            // 检查目录是否存在
            if (Directory.Exists(rootPath) == false)
            {
                throw new DirectoryNotFoundException($"目录不存在: {rootPath}");
            }

            // 搜索所有 .version 文件（包含子目录）
            string[] versionFiles = Directory.GetFiles(
                rootPath,
                "*.version",
                SearchOption.AllDirectories
            );

            // 提取文件所在目录路径并去重
            return versionFiles
                .Select(file => Path.GetDirectoryName(file))
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// 使用反射调用 CatalogTools.CreateCatalogFile 方法
        /// </summary>
        private bool CreateCatalogFileByReflection(string packageName, string packageRoot)
        {
            try
            {
                // 获取 YooAsset 程序集
                var yooAssetAssembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "YooAsset");

                if (yooAssetAssembly == null)
                {
                    Debug.LogError("YooAsset assembly not found!");
                    return false;
                }

                // 获取 CatalogTools 类型
                var catalogToolsType = yooAssetAssembly.GetType("YooAsset.CatalogTools");
                if (catalogToolsType == null)
                {
                    Debug.LogError("CatalogTools type not found! Trying alternative paths...");

                    // 尝试其他可能的路径
                    var possiblePaths = new[]
                    {
                        "YooAsset.CatalogTools",
                        "YooAsset.Editor.CatalogTools",
                        "CatalogTools"
                    };

                    foreach (var path in possiblePaths)
                    {
                        catalogToolsType = yooAssetAssembly.GetType(path);
                        if (catalogToolsType != null)
                        {
                            Debug.Log($"Found CatalogTools at path: {path}");
                            break;
                        }
                    }

                    if (catalogToolsType == null)
                    {
                        Debug.LogError("CatalogTools type not found in any of the expected paths!");
                        return false;
                    }
                }

                // 获取 CreateCatalogFile 方法
                var createCatalogFileMethod = catalogToolsType.GetMethod("CreateCatalogFile",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                if (createCatalogFileMethod == null)
                {
                    Debug.LogError("CreateCatalogFile method not found!");
                    return false;
                }

                // 调用方法
                var result = createCatalogFileMethod.Invoke(null, new object[] { null, packageName, packageRoot });
                return (bool)result;
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Failed to create catalog file using reflection: {ex.Message}");
                return false;
            }
        }
    }
}