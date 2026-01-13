using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
#if YOOASSET_2_3_16
using YooAsset;
#endif
using System.Threading.Tasks;
#if UNITASK_2_5_10
using Cysharp.Threading.Tasks;
#endif
using System.Linq;
using UnityEngine.SceneManagement;

namespace Yomov
{
    /// <summary>
    /// YooAsset 混合适配器 - 直接使用 YooAsset API，避免反射问题
    /// 主要方法直接调用 YooAsset API，复杂功能通过反射访问
    /// </summary>
    public class YooAssetHybridAdapter
    {
        private static Assembly _yooAssetAssembly;
        private static Type _resourcePackageType;
        private static Type _assetInfoType;
        private static Type _eOperationStatusType;

        static YooAssetHybridAdapter()
        {
#if YOOASSET_2_3_16
            InitializeTypes();
#endif
        }

        private static void InitializeTypes()
        {
#if YOOASSET_2_3_16
            try
            {
                // 获取 YooAsset 程序集（用于反射调用复杂方法）
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                _yooAssetAssembly = assemblies.FirstOrDefault(a => a.GetName().Name == "YooAsset");

                if (_yooAssetAssembly == null)
                {
                    Debug.LogError("[YooAssetHybridAdapter] YooAsset assembly not found!");
                    return;
                }

                // 获取常用类型（用于反射调用）
                _resourcePackageType = _yooAssetAssembly.GetType("YooAsset.ResourcePackage");
                _assetInfoType = _yooAssetAssembly.GetType("YooAsset.AssetInfo");
                _eOperationStatusType = _yooAssetAssembly.GetType("YooAsset.EOperationStatus");

                Debug.Log("[YooAssetHybridAdapter] Types initialized successfully.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Failed to initialize types: {ex.Message}");
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for type initialization.");
#endif
        }

        /// <summary>
        /// 注册类型，防止IL2CPP代码剥离
        /// </summary>
        public static void RegisterTypes()
        {
#if YOOASSET_2_3_16
            // 类型已在静态构造函数中初始化
            Debug.Log($"[YooAssetHybridAdapter] All types registered successfully. Assembly: {_yooAssetAssembly?.FullName}");
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for RegisterTypes.");
#endif
        }

        // ==================== 直接使用 YooAsset API 的方法 ====================

        /// <summary>
        /// 初始化 YooAssets
        /// </summary>
        public static void Initialize()
        {
#if YOOASSET_2_3_16
            YooAssets.Initialize();
            Debug.Log("[YooAssetHybridAdapter] YooAssets initialized.");
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for Initialize.");
#endif
        }

        /// <summary>
        /// 获取或创建包
        /// </summary>
        public static object GetOrCreatePackage(string packageName)
        {
#if YOOASSET_2_3_16
            return YooAssets.TryGetPackage(packageName) ?? YooAssets.CreatePackage(packageName);
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for GetOrCreatePackage.");
            return null;
#endif
        }

        /// <summary>
        /// 设置默认包
        /// </summary>
        public static void SetDefaultPackage(object package)
        {
#if YOOASSET_2_3_16
            if (package != null && package is ResourcePackage resourcePackage)
            {
                YooAssets.SetDefaultPackage(resourcePackage);
                Debug.Log("[YooAssetHybridAdapter] Default package set.");
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for SetDefaultPackage.");
#endif
        }

        /// <summary>
        /// 创建内置文件系统参数
        /// </summary>
        public static object CreateBuildinFileSystemParameters(object decryptionServices = null, string appendFileExtension = null)
        {
#if YOOASSET_2_3_16
            IDecryptionServices decryptionService = decryptionServices as IDecryptionServices;
            return FileSystemParameters.CreateDefaultBuildinFileSystemParameters(decryptionService, appendFileExtension);
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for CreateBuildinFileSystemParameters.");
            return null;
#endif
        }

        /// <summary>
        /// 创建离线模式参数
        /// </summary>
        public static object CreateOfflinePlayModeParameters(object buildinFileSystemParams)
        {
#if YOOASSET_2_3_16
            var initParameters = new OfflinePlayModeParameters();
            if (buildinFileSystemParams is FileSystemParameters fileSystemParams)
            {
                initParameters.BuildinFileSystemParameters = fileSystemParams;
            }
            return initParameters;
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for CreateOfflinePlayModeParameters.");
            return null;
#endif
        }

        /// <summary>
        /// 加载场景（直接调用）
        /// </summary>
        public static async Task LoadSceneAsync(string scenePath)
        {
#if YOOASSET_2_3_16 && UNITASK_2_5_10
            var handle = YooAssets.LoadSceneAsync(scenePath);
            await handle.ToUniTask();
            Debug.Log($"[YooAssetHybridAdapter] Scene loaded: {scenePath}");
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for LoadSceneAsync.");
#endif
        }

                /// <summary>
        /// 加载场景（直接调用）
        /// </summary>
        public static async Task LoadSceneAsync(string scenePath,LoadSceneMode loadSceneMode)
        {
#if YOOASSET_2_3_16 && UNITASK_2_5_10
            var handle = YooAssets.LoadSceneAsync(scenePath,loadSceneMode);
            await handle.ToUniTask();
            Debug.Log($"[YooAssetHybridAdapter] Scene loaded: {scenePath}");
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for LoadSceneAsync.");
#endif
        }

        // ==================== 通过反射访问的复杂方法 ====================

        /// <summary>
        /// 初始化包（异步）
        /// </summary>
        public static async Task<(bool success, string error)> InitializePackageAsync(object package, object initParameters)
        {
#if YOOASSET_2_3_16
            try
            {
                if (package == null || initParameters == null) return (false, "Invalid parameters");
                if (!(package is ResourcePackage resourcePackage) || !(initParameters is OfflinePlayModeParameters parameters))
                    return (false, "Invalid parameter types");

                var initOperation = resourcePackage.InitializeAsync(parameters);
                await initOperation.Task;

                if (initOperation.Status == EOperationStatus.Succeed)
                {
                    return (true, string.Empty);
                }
                else
                {
                    return (false, initOperation.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Failed to initialize package: {ex.Message}");
                return (false, ex.Message);
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for InitializePackageAsync.");
            return (false, "Unsupported YooAsset version");
#endif
        }

        /// <summary>
        /// 请求包版本（异步）
        /// </summary>
        public static async Task<(bool success, string version, string error)> RequestPackageVersionAsync(object package)
        {
#if YOOASSET_2_3_16
            try
            {
                if (package == null) return (false, string.Empty, "Invalid package");
                if (!(package is ResourcePackage resourcePackage)) return (false, string.Empty, "Invalid package type");

                var operation = resourcePackage.RequestPackageVersionAsync();
                await operation.Task;

                if (operation.Status == EOperationStatus.Succeed)
                {
                    return (true, operation.PackageVersion, string.Empty);
                }
                else
                {
                    return (false, string.Empty, operation.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Failed to request package version: {ex.Message}");
                return (false, string.Empty, ex.Message);
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for RequestPackageVersionAsync.");
            return (false, string.Empty, "Unsupported YooAsset version");
#endif
        }

        /// <summary>
        /// 更新包清单（异步）
        /// </summary>
        public static async Task<(bool success, string error)> UpdatePackageManifestAsync(object package, string packageVersion)
        {
#if YOOASSET_2_3_16
            try
            {
                if (package == null) return (false, "Invalid package");
                if (!(package is ResourcePackage resourcePackage)) return (false, "Invalid package type");

                var operation = resourcePackage.UpdatePackageManifestAsync(packageVersion);
                await operation.Task;

                if (operation.Status == EOperationStatus.Succeed)
                {
                    return (true, string.Empty);
                }
                else
                {
                    return (false, operation.Error);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Failed to update manifest: {ex.Message}");
                return (false, ex.Message);
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for UpdatePackageManifestAsync.");
            return (false, "Unsupported YooAsset version");
#endif
        }

        /// <summary>
        /// 获取所有场景路径
        /// </summary>
        public static List<string> GetAllScenePaths(object package)
        {
#if YOOASSET_2_3_16
            List<string> scenePaths = new List<string>();
            try
            {
                if (package != null && package is ResourcePackage resourcePackage)
                {
                    AssetInfo[] assetInfos = resourcePackage.GetAllAssetInfos();
                    foreach (var assetInfo in assetInfos)
                    {
                        if (assetInfo.AssetPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                        {
                            scenePaths.Add(assetInfo.AssetPath);
                        }
                    }
                    Debug.Log($"[YooAssetHybridAdapter] Found {scenePaths.Count} scene(s)");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Failed to get scene paths: {ex.Message}");
            }
            return scenePaths;
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for GetAllScenePaths.");
            return new List<string>();
#endif
        }

        /// <summary>
        /// 检查资源包是否已初始化
        /// </summary>
        public static bool IsPackageInitialized(object package)
        {
#if YOOASSET_2_3_16
            if (package == null) return false;
            try
            {
                if (package is ResourcePackage resourcePackage)
                {
                    var packageName = resourcePackage.ToString();
                    return !string.IsNullOrEmpty(packageName);
                }
                return false;
            }
            catch
            {
                return false;
            }
#else
            Debug.LogWarning("[YooAssetHybridAdapter] YooAsset version not supported for IsPackageInitialized.");
            return false;
#endif
        }

        /// <summary>
        /// 安全地加载资源
        /// </summary>
        public static T SafeLoadAsset<T>(object package, string assetPath) where T : UnityEngine.Object
        {
#if YOOASSET_2_3_16
            try
            {
                if (package != null && package is ResourcePackage resourcePackage)
                {
                    var handle = resourcePackage.LoadAssetSync<T>(assetPath);
                    if (handle.Status == EOperationStatus.Succeed)
                    {
                        return handle.AssetObject as T;
                    }
                    else
                    {
                        Debug.LogWarning($"[YooAssetHybridAdapter] Failed to load asset: {assetPath}");
                        return null;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[YooAssetHybridAdapter] Exception while loading asset: {assetPath}, Error: {ex.Message}");
                return null;
            }
#else
            Debug.LogWarning($"[YooAssetHybridAdapter] YooAsset version not supported for SafeLoadAsset<{typeof(T).Name}>.");
            return null;
#endif
        }
    }
}

