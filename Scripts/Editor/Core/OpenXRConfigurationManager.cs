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
            #if YOMOV_OPENXR
            // 获取OpenXR设置
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);

            bool hasChanges = false;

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
				return false;
            #endif
        }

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
