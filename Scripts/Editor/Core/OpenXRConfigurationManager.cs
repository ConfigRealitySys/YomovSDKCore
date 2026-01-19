using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
#if YOMOV_OPENXR
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
#endif
#if UNITY_XR_MANAGEMENT
using UnityEngine.XR.Management;
#endif

namespace Yomov
{
    /// <summary>
    /// OpenXR配置管理器
    /// 负责OpenXR相关配置的检查和设置
    /// </summary>
    public class OpenXRConfigurationManager
    {
        #region 常量定义

        private const string PICO_ASSEMBLY_NAME = "Unity.XR.OpenXRPico";
        private const string VIVE_ASSEMBLY_NAME = "VIVE.OpenXR";
        private const string PICO_SUPPORT_FEATURE_GROUP = "PICOSupport";

        private const string LOG_PREFIX = "[OpenXR Config]";

        // 需要启用的Interaction Profiles列表
        private static readonly string[] REQUIRED_INTERACTION_PROFILES = new[]
        {
            // PICO相关
            "PICO4UltraControllerProfile",
            "PICO4ControllerProfile",
            "PICONeo3ControllerProfile",
            "PICOFeature",

            // VIVE相关
            "VIVEFocus3Profile",
            "VIVEFocus3Feature",

            // Oculus/Meta相关
            "MetaQuestTouchPlusControllerProfile",
            "MetaQuestTouchProControllerProfile",
            "MetaQuestFeature",

            // 手部追踪相关
            "HandInteractionProfile",
            "HandTracking"
        };

        #endregion
        #region 程序集检查

        /// <summary>
        /// 检查指定的程序集是否存在
        /// </summary>
        private static bool CheckAssemblyExists(string assemblyName)
        {
            try
            {
                var assembly = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(asm => asm.GetName().Name == assemblyName);
                return assembly != null;
            }
            catch (Exception ex)
            {
                LogWarning($"Failed to check assembly '{assemblyName}': {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 检查PICO程序集是否存在
        /// </summary>
        private static bool CheckPicoAssemblyExists() => CheckAssemblyExists(PICO_ASSEMBLY_NAME);

        /// <summary>
        /// 检查VIVE程序集是否存在
        /// </summary>
        private static bool CheckViveOpenxrAssemblyExists() => CheckAssemblyExists(VIVE_ASSEMBLY_NAME);

        #endregion

        #region 统一日志方法

        private static void LogInfo(string message) => Debug.Log($"{LOG_PREFIX} {message}");
        private static void LogWarning(string message) => Debug.LogWarning($"{LOG_PREFIX} {message}");
        private static void LogError(string message) => Debug.LogError($"{LOG_PREFIX} {message}");

        #endregion

        #region 恢复配置

        /// <summary>
        /// 恢复配置
        /// </summary>
        public static void RestoreConfiguration()
        {
            ConfigureInteractionProfiles();
        }

        
        /// <summary>
        /// 配置OpenXR Interaction Profiles
        /// </summary>
        public static bool ConfigureInteractionProfiles()
        {
            bool hasChanges = false;
            
            // 配置 XR Plug-in Management：启用 OpenXR，禁用其他插件
            #if UNITY_EDITOR && UNITY_XR_MANAGEMENT
            hasChanges |= ConfigureXRPluginManagement();
            #endif
            
            #if YOMOV_OPENXR
            // 获取OpenXR设置
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);

            // Interaction Profiles设置
            foreach (string profileName in REQUIRED_INTERACTION_PROFILES)
            {
                if (EnableInteractionProfileIfNeededByName(settings, profileName, true))
                {
                    hasChanges = true;
                }
            }

            // 如果有配置变化，返回true
            if (hasChanges)
            {
                LogInfo("OpenXR Interaction Profiles configured successfully!");
                return true;
            }
            else
            {
                LogInfo("All required OpenXR Interaction Profiles are already enabled.");
                return false;
            }
            #else
            return hasChanges;
            #endif
        }
        
        #if UNITY_EDITOR && UNITY_XR_MANAGEMENT
        /// <summary>
        /// 配置 XR Plug-in Management：启用 OpenXR，禁用其他插件
        /// </summary>
        public static bool ConfigureXRPluginManagement()
        {
            try
            {
                Debug.Log("ConfigureXRPluginManagement");
                // 获取当前选中的 BuildTargetGroup
                BuildTargetGroup buildTargetGroup = EditorUserBuildSettings.selectedBuildTargetGroup;
                
                // 获取 XR General Settings（在 Editor 中需要通过 EditorBuildSettings 获取）
                XRGeneralSettings xrGeneralSettings = null;
                
                // 尝试通过 EditorBuildSettings 获取 XRGeneralSettingsPerBuildTarget
                if (EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out UnityEngine.Object settingsObj))
                {
                    // 使用反射调用 XRGeneralSettingsForBuildTarget 静态方法
                    var settingsPerBuildTargetType = settingsObj.GetType();
                    var method = settingsPerBuildTargetType.GetMethod("XRGeneralSettingsForBuildTarget", 
                        BindingFlags.Public | BindingFlags.Static);
                    
                    if (method != null)
                    {
                        xrGeneralSettings = method.Invoke(null, new object[] { buildTargetGroup }) as XRGeneralSettings;
                    }
                    else
                    {
                        // 如果找不到静态方法，尝试实例方法
                        method = settingsPerBuildTargetType.GetMethod("XRGeneralSettingsForBuildTarget", 
                            BindingFlags.Public | BindingFlags.Instance);
                        if (method != null)
                        {
                            xrGeneralSettings = method.Invoke(settingsObj, new object[] { buildTargetGroup }) as XRGeneralSettings;
                        }
                    }
                }
                
                if (xrGeneralSettings == null)
                {
                    LogWarning($"XR General Settings not found for build target group: {buildTargetGroup}. Please configure XR Plug-in Management in Project Settings.");
                    return false;
                }
                
                bool hasChanges = false;
                
                // 设置 Initialize XR on Startup 为 false
                var serializedGeneralSettings = new SerializedObject(xrGeneralSettings);
                var initManagerOnStartProperty = serializedGeneralSettings.FindProperty("m_InitManagerOnStart");
                if (initManagerOnStartProperty != null)
                {
                    if (initManagerOnStartProperty.boolValue == true)
                    {
                        initManagerOnStartProperty.boolValue = false;
                        serializedGeneralSettings.ApplyModifiedProperties();
                        hasChanges = true;
                        LogInfo("Initialize XR on Startup has been set to false");
                    }
                }
                else
                {
                    // 如果序列化属性找不到，尝试使用反射
                    var initManagerOnStartField = xrGeneralSettings.GetType().GetField("m_InitManagerOnStart", 
                        BindingFlags.NonPublic | BindingFlags.Instance);
                    if (initManagerOnStartField != null)
                    {
                        var currentValue = (bool)initManagerOnStartField.GetValue(xrGeneralSettings);
                        if (currentValue == true)
                        {
                            initManagerOnStartField.SetValue(xrGeneralSettings, false);
                            EditorUtility.SetDirty(xrGeneralSettings);
                            hasChanges = true;
                            LogInfo("Initialize XR on Startup has been set to false (via reflection)");
                        }
                    }
                }
                
                // 获取 XR Manager Settings
                var xrManagerSettings = xrGeneralSettings.Manager;
                if (xrManagerSettings == null)
                {
                    LogWarning("XR Manager Settings not found");
                    return false;
                }
                
                // 获取所有可用的 Loader（通过反射访问 loaders 属性）
                List<UnityEngine.XR.Management.XRLoader> allLoaders = null;
                
                // 尝试通过反射访问 loaders 属性
                var loadersProperty = xrManagerSettings.GetType().GetProperty("loaders", 
                    BindingFlags.Public | BindingFlags.Instance);
                if (loadersProperty != null)
                {
                    var loadersValue = loadersProperty.GetValue(xrManagerSettings);
                    if (loadersValue is System.Collections.IList loadersList)
                    {
                        allLoaders = new List<UnityEngine.XR.Management.XRLoader>();
                        foreach (var item in loadersList)
                        {
                            if (item is UnityEngine.XR.Management.XRLoader loader)
                            {
                                allLoaders.Add(loader);
                            }
                        }
                    }
                }
                
                // 如果反射获取失败，尝试使用序列化属性
                if (allLoaders == null || allLoaders.Count == 0)
                {
                    var serializedObject = new SerializedObject(xrManagerSettings);
                    var loadersProp = serializedObject.FindProperty("m_Loaders");
                    if (loadersProp != null && loadersProp.isArray && loadersProp.arraySize > 0)
                    {
                        allLoaders = new List<UnityEngine.XR.Management.XRLoader>();
                        for (int i = 0; i < loadersProp.arraySize; i++)
                        {
                            var loaderProperty = loadersProp.GetArrayElementAtIndex(i);
                            var loader = loaderProperty.objectReferenceValue as UnityEngine.XR.Management.XRLoader;
                            if (loader != null)
                            {
                                allLoaders.Add(loader);
                            }
                        }
                    }
                }
                
                UnityEngine.XR.Management.XRLoader openXRLoader = null;
                
                // 如果 loaders 列表为空，尝试使用 XRPackageMetadataStore 添加 OpenXR Loader
                if (allLoaders == null || allLoaders.Count == 0)
                {
                    // 尝试使用反射调用 XRPackageMetadataStore.AssignLoader
                    var metadataStoreType = System.Type.GetType("UnityEditor.XR.Management.Metadata.XRPackageMetadataStore, Unity.XR.Management.Editor");
                    if (metadataStoreType != null)
                    {
                        var assignLoaderMethod = metadataStoreType.GetMethod("AssignLoader", 
                            BindingFlags.Public | BindingFlags.Static);
                        if (assignLoaderMethod != null)
                        {
                            var result = assignLoaderMethod.Invoke(null, new object[] { xrManagerSettings, "OpenXRLoader", buildTargetGroup });
                            if (result != null && (bool)result)
                            {
                                LogInfo("OpenXR Loader has been added using XRPackageMetadataStore");
                                hasChanges = true;
                                // 重新获取 loaders 列表
                                var loadersProp = xrManagerSettings.GetType().GetProperty("loaders", 
                                    BindingFlags.Public | BindingFlags.Instance);
                                if (loadersProp != null)
                                {
                                    var loadersValue = loadersProp.GetValue(xrManagerSettings);
                                    if (loadersValue is System.Collections.IList loadersList)
                                    {
                                        allLoaders = new List<UnityEngine.XR.Management.XRLoader>();
                                        foreach (var item in loadersList)
                                        {
                                            if (item is UnityEngine.XR.Management.XRLoader loader)
                                            {
                                                allLoaders.Add(loader);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                
                // 如果仍然为空，返回错误
                if (allLoaders == null || allLoaders.Count == 0)
                {
                    LogWarning("No XR Loaders found. Loaders list is empty. You may need to add XR Loaders in Project Settings > XR Plug-in Management.");
                    return false;
                }
                
                // 查找 OpenXR Loader
                foreach (var loader in allLoaders)
                {
                    if (loader != null && loader.GetType().Name.Contains("OpenXRLoader"))
                    {
                        openXRLoader = loader;
                        break;
                    }
                }
                
                if (openXRLoader == null)
                {
                    LogWarning("OpenXR Loader not found in available loaders");
                    return false;
                }
                
                // 获取当前活跃的 Loader 列表
                var activeLoaders = xrManagerSettings.activeLoaders;
                bool isOpenXRActive = activeLoaders != null && activeLoaders.Contains(openXRLoader);
                
                // 启用 OpenXR Loader（如果未启用）
                if (!isOpenXRActive)
                {
                    xrManagerSettings.TryAddLoader(openXRLoader);
                    hasChanges = true;
                    LogInfo("OpenXR Loader has been enabled");
                    // 重新获取活跃 Loader 列表（因为刚添加了 OpenXR Loader）
                    activeLoaders = xrManagerSettings.activeLoaders;
                }
                
                // 禁用其他所有 Loader
                if (activeLoaders != null)
                {
                    // 创建副本以避免在迭代时修改集合
                    var loadersToRemove = new List<UnityEngine.XR.Management.XRLoader>();
                    foreach (var loader in activeLoaders)
                    {
                        if (loader != null && loader != openXRLoader)
                        {
                            loadersToRemove.Add(loader);
                        }
                    }
                    
                    foreach (var loader in loadersToRemove)
                    {
                        xrManagerSettings.TryRemoveLoader(loader);
                        hasChanges = true;
                        LogInfo($"{loader.GetType().Name} has been disabled");
                    }
                }
                
                // 保存更改
                if (hasChanges)
                {
                    EditorUtility.SetDirty(xrManagerSettings);
                    EditorUtility.SetDirty(xrGeneralSettings);
                    AssetDatabase.SaveAssets();
                    LogInfo("XR Plug-in Management configuration updated successfully");
                }
                
                return hasChanges;
            }
            catch (Exception ex)
            {
                LogError($"Failed to configure XR Plug-in Management: {ex.Message}");
                return false;
            }
        }
        #endif

        #if YOMOV_OPENXR
        /// <summary>
        /// 通过类型名称检查并启用指定的Interaction Profile（如果需要）- 用于PICO等可选程序集
        /// </summary>
        /// <returns>true如果有配置变化，false如果已经是所需状态</returns>
        private static bool EnableInteractionProfileIfNeededByName(OpenXRSettings settings, string typeName, bool enable)
        {
            try
            {
                // 通过反射获取所有features
                var features = settings.GetFeatures();
                foreach (var feature in features)
                {
                    if (feature != null && feature.GetType().Name == typeName)
                    {
                        if (feature.enabled != enable)
                        {
                            feature.enabled = enable;
                            LogInfo($"Set {typeName} to {enable}");
                            return true; // 有变化
                        }
                        return false; // 无变化
                    }
                }
                LogWarning($"Interaction Profile {typeName} not found");
                return false;
            }
            catch (System.Exception ex)
            {
                LogWarning($"Failed to enable interaction profile by name '{typeName}': {ex.Message}");
                return false;
            }
        }
        #endif

        #endregion

    }
}
