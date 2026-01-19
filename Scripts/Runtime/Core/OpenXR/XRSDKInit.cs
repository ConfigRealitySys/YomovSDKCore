using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if YOMOV_OPENXR && YOMOV_XR_HANDS
using UnityEngine.XR.Hands;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using Unity.XR.CoreUtils;
#endif

/// <summary>
/// 初始化XR SDK, 根据不同的头显设备，选择使用不同的SDK组件
/// </summary>
namespace Yomov
{
    public class XRSDKInit : MonoBehaviour
    {
        [SerializeField]
        private Transform vrRig;

        private string vrRigPath = "VRRig";

        public enum HeadsetType
        {
            None,       //未知
            Pico,       //Pico头显
            YVR,        //YVR头显
            VIVE,       //VIVE
            Meta
        }

        public static HeadsetType headsetType { get; private set; } = HeadsetType.None;

#if YOMOV_OPENXR && YOMOV_XR_HANDS
        public XROrigin xrOrigin;

        public void Awake()
        {
            if(vrRig == null)
            {
                GameObject vrRigPrefab = Resources.Load<GameObject>(vrRigPath);
                vrRig = Instantiate(vrRigPrefab, Vector3.zero, Quaternion.identity).transform;
                vrRig.parent = transform;
            }
            vrRig.gameObject.SetActive(false);

              // 检测设备类型
            LoadConfig(SystemInfo.deviceModel);
        }

        public void Start()
        {
            StartCoroutine(InitializeXR());
        }

         /// <summary>
        /// 检测头显设备类型
        /// </summary>
        /// <param name="deviceModel">设备模型名称</param>
        private void LoadConfig(string deviceModel)
        {
            if (deviceModel.Contains("Pico", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.Pico;
                Debug.Log($"<color=red>Sora - </color>检测到Pico设备");
            }
            else if (deviceModel.Contains("YVR", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("Play For Dream", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.YVR;
                Debug.Log($"<color=red>Sora - </color>检测到YVR设备");
            }
            else if (deviceModel.Contains("HTC", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("VIVE", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.VIVE;
                Debug.Log($"<color=red>Sora - </color>检测到VIVE设备");
            }
            else if (deviceModel.Contains("Meta", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("Quest", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.Meta;
                Debug.Log($"<color=red>Sora - </color>检测到Meta设备");
            }
            else
            {
                headsetType = HeadsetType.None;
#if !UNITY_EDITOR
                Debug.LogError($"<color=red>Sora - </color> 检测到设备名称：{deviceModel}，无法识别设备类型");
#endif
            }
        }

        private IEnumerator InitializeXR()
        {
            if (!Application.isEditor && HeadsetType.None != headsetType)
            {
                Debug.Log("[XRInit] 开始初始化 OpenXR...");
                ListAllFeatures();
                yield return EnsureXRStarted();
                Debug.Log("[XRInit] OpenXR 初始化完成");
            }
            
            // 激活VR装备
            vrRig.gameObject.SetActive(true);

            // 等待一帧确保 VRRig 完全激活
            yield return null;
            
            // 验证 XRComponentManager 是否正确初始化
            if (XRComponentManager.Instance != null)
            {
                Debug.Log("[XRInit] XRComponentManager 已成功初始化");
            }
            else
            {
                Debug.LogError("[XRInit] XRComponentManager 未找到！请确保 VRRig 或场景中包含 XRComponentManager 组件");
            }

            StartCoroutine(changeTrackingOriginMode());
        }


        private IEnumerator EnsureXRStarted()
        {
            Debug.Log("[XRInit] 确保XR系统已启动...");
            if (XRGeneralSettings.Instance == null)
            {
                Debug.LogError("[XRInit] XRGeneralSettings.Instance 为空");
                yield break;
            }
            var xrManager = XRGeneralSettings.Instance.Manager;
            if (xrManager == null)
            {
                Debug.LogError("[XRInit] XRManager 为空");
                yield break;
            }

            if (xrManager.activeLoader == null)
            {
                Debug.Log("[XRInit] 初始化XR Loader...");
                yield return xrManager.InitializeLoader();
                if (xrManager.activeLoader == null)
                {
                    Debug.LogError("[XRInit] XR Loader 初始化失败");
                    yield break;
                }
            }
            Debug.Log($"检测Loader : {xrManager.activeLoader}");
            if (xrManager.isInitializationComplete)
            {
                xrManager.StartSubsystems();
                if (!xrManager.isInitializationComplete)
                {
                    Debug.LogError("[XRInit] XR系统启动失败");
                    yield break;
                }
            }
            Debug.Log("[XRInit] 启动XR子系统...");
            yield return StartCoroutine(InitializeHandTracking());
            Debug.Log("[XRInit] XR系统启动成功");
        }

        private void ListAllFeatures()
        {
            var settings = OpenXRSettings.Instance;
            if (settings != null)
            {
                var allFeatures = settings.GetFeatures<OpenXRFeature>();
                Debug.Log($"[XRInit] 找到 {allFeatures.Length} 个 OpenXR Features:");

                foreach (var feature in allFeatures)
                {
                    if (feature != null)
                    {
                        string featureType = "Unknown";
                        if (IsPicoFeature(feature))
                        {
                            featureType = "PICO";
                            if (!IsHeadsetType(HeadsetType.Pico))
                            {
                                feature.enabled = false;
                            }
                        }
                        else if (IsViveFeature(feature))
                        {
                            featureType = "VIVE";
                            if (!IsHeadsetType(HeadsetType.VIVE))
                            {
                                feature.enabled = false;
                            }
                        }
                        else if (IsMetaFeature(feature))
                        {
                            featureType = "META";
                            if (!IsHeadsetType(HeadsetType.Meta))
                            {
                                feature.enabled = false;
                            }
                        }
                        Debug.Log($"[XRInit] Feature: {feature.GetType().Name} ({featureType}) - Enabled: {feature.enabled}");
                    }
                }
            }
        }

        private IEnumerator InitializeHandTracking()
        {
            yield return null;
            // 获取并启动手势子系统
            List<XRHandSubsystem> handSubsystems = new List<XRHandSubsystem>();
            SubsystemManager.GetSubsystems(handSubsystems);
            foreach (var handSubsystem in handSubsystems)
            {
                if (!handSubsystem.running)
                {
                    Debug.Log($"启动手势子系统: {handSubsystem.GetType().Name}");
                    handSubsystem.Start();
                }
            }

            if (handSubsystems.Count > 0)
            {
                Debug.Log($"手势追踪初始化成功，共 {handSubsystems.Count} 个手势子系统");
            }
            else
            {
                Debug.LogWarning("未找到手势追踪子系统");
            }
        }

        private bool IsPicoFeature(OpenXRFeature feature)
        {
            if (feature == null) return false;

            string typeName = feature.GetType().FullName?.ToLower() ?? "";
            return typeName.Contains("pico") ||
                typeName.Contains("picosupport") ||
                typeName.Contains("px") ||
                typeName.Contains("pd");
        }

        private bool IsViveFeature(OpenXRFeature feature)
        {
            if (feature == null) return false;

            string typeName = feature.GetType().FullName?.ToLower() ?? "";
            return typeName.Contains("vive") ||
                   typeName.Contains("htc") ||
                   typeName.Contains("wave") ||
                   typeName.Contains("focus");
        }

        private bool IsMetaFeature(OpenXRFeature feature)
        {
            if (feature == null) return false;

            string typeName = feature.GetType().FullName?.ToLower() ?? "";
            return typeName.Contains("meta") ||
                   typeName.Contains("oculus") ||
                   typeName.Contains("quest") ||
                   typeName.Contains("oculussupport");
        }

        private IEnumerator changeTrackingOriginMode()
        {
            xrOrigin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;
            yield return new WaitForEndOfFrame();
            xrOrigin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
        }

        public void SetXROrginBind(Transform _XROrginTransform)
        {
            xrOrigin = _XROrginTransform.GetComponent<XROrigin>();
        }
#else
        // XR 包未安装时的简化实现
        public void Awake()
        {
            if(vrRig == null)
            {
                GameObject vrRigPrefab = Resources.Load<GameObject>(vrRigPath);
                if (vrRigPrefab != null)
                {
                    vrRig = Instantiate(vrRigPrefab, Vector3.zero, Quaternion.identity).transform;
                    vrRig.parent = transform;
                }
            }
            
            if (vrRig != null)
            {
                vrRig.gameObject.SetActive(false);
            }

            // 检测设备类型（无 XR 功能）
            LoadConfig(SystemInfo.deviceModel);
        }

        public void Start()
        {
            StartCoroutine(InitializeWithoutXR());
        }

        private void LoadConfig(string deviceModel)
        {
            // 仅检测设备类型，不启用 XR 功能
            if (deviceModel.Contains("Pico", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.Pico;
                Debug.LogWarning($"检测到Pico设备，但 XR 包未安装");
            }
            else if (deviceModel.Contains("YVR", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("Play For Dream", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.YVR;
                Debug.LogWarning($"检测到YVR设备，但 XR 包未安装");
            }
            else if (deviceModel.Contains("HTC", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("VIVE", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.VIVE;
                Debug.LogWarning($"检测到VIVE设备，但 XR 包未安装");
            }
            else if (deviceModel.Contains("Meta", System.StringComparison.OrdinalIgnoreCase) || deviceModel.Contains("Quest", System.StringComparison.OrdinalIgnoreCase))
            {
                headsetType = HeadsetType.Meta;
                Debug.LogWarning($"检测到Meta设备，但 XR 包未安装");
            }
            else
            {
                headsetType = HeadsetType.None;
            }
        }

        private IEnumerator InitializeWithoutXR()
        {
            Debug.LogWarning("[XRInit] XR 包未安装，跳过 OpenXR 初始化");
            
            // 激活 VRRig（如果存在）
            if (vrRig != null)
            {
                vrRig.gameObject.SetActive(true);
            }
            
            yield return null;
        }

        public void SetXROrginBind(Transform _XROrginTransform)
        {
            
        }
#endif

        /// <summary>
        /// 检查是否为指定的头显类型
        /// </summary>
        /// <param name="type">要检查的头显类型</param>
        /// <returns>是否匹配</returns>
        public static bool IsHeadsetType(HeadsetType type)
        {
            return headsetType == type;
        }
    } 
}
