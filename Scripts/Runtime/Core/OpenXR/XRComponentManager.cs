#if YOMOV_XR_HANDS && YOMOV_XR_TOOLKIT
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit;

namespace Yomov
{
    /// <summary>
    /// XR 组件管理器
    /// 统一管理所有 XR 相关组件，为 YomovScripts 提供封装的 API
    /// 使 YomovScripts 完全解耦于 UnityEngine.XR
    /// </summary>
    public class XRComponentManager : MonoBehaviour
    {
        #region Singleton

        private static XRComponentManager instance;

        public static XRComponentManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<XRComponentManager>();
                    if (instance == null)
                    {
                        Debug.LogError("[XRComponentManager] Instance not found in scene!");
                    }
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            InitializeComponents();
        }

        #endregion

        #region Private Fields - XR Components

        private XRHandTrackingEvents leftHandTracking;
        private XRHandTrackingEvents rightHandTracking;
        private XRHandSkeletonDriver leftHandSkeletonDriver;
        private XRHandSkeletonDriver rightHandSkeletonDriver;
        private XRInputModalityManager inputModalityManager;
        private XROrigin xrOrigin;
        private XRRayInteractor teleportRayInteractor;

        #endregion

        #region Public Properties - Component Access

        /// <summary>
        /// 输入模态管理器
        /// </summary>
        public XRInputModalityManager InputModalityManager => inputModalityManager;

        /// <summary>
        /// XR 原点
        /// </summary>
        public XROrigin XROrigin => xrOrigin;

        /// <summary>
        /// 传送射线交互器
        /// </summary>
        public XRRayInteractor TeleportRayInteractor => teleportRayInteractor;

        #endregion

        #region Public Properties - Hand Tracking State

        /// <summary>
        /// 左手是否正在追踪
        /// </summary>
        public bool IsLeftHandTracked
        {
            get
            {
                if (leftHandTracking != null)
                {
                    return leftHandTracking.handIsTracked;
                }
                return false;
            }
        }

        /// <summary>
        /// 右手是否正在追踪
        /// </summary>
        public bool IsRightHandTracked
        {
            get
            {
                if (rightHandTracking != null)
                {
                    return rightHandTracking.handIsTracked;
                }
                return false;
            }
        }

        #endregion

        #region Public Properties - Input Modality State

        /// <summary>
        /// 是否处于手柄模式
        /// </summary>
        public bool IsMotionControllerMode
        {
            get
            {
                if (inputModalityManager != null)
                {
                    return XRInputModalityManager.currentInputMode.Value == XRInputModalityManager.InputMode.MotionController;
                }
                return false;
            }
        }

        /// <summary>
        /// 是否处于手势追踪模式
        /// </summary>
        public bool IsHandTrackingMode
        {
            get
            {
                if (inputModalityManager != null)
                {
                    return XRInputModalityManager.currentInputMode.Value == XRInputModalityManager.InputMode.TrackedHand;
                }
                return false;
            }
        }

        #endregion

        #region Initialization

        /// <summary>
        /// 初始化所有 XR 组件
        /// </summary>
        private void InitializeComponents()
        {
            Debug.Log("[XRComponentManager] 开始初始化 XR 组件...");

            // 查找手部追踪组件
            XRHandTrackingEvents[] handTrackingEvents = GetComponentsInChildren<XRHandTrackingEvents>(true);
            foreach (var handTracking in handTrackingEvents)
            {
                if (handTracking.handedness == Handedness.Left)
                {
                    leftHandTracking = handTracking;
                    leftHandSkeletonDriver = handTracking.GetComponent<XRHandSkeletonDriver>();
                    Debug.Log("[XRComponentManager] 找到左手追踪组件");
                }
                else if (handTracking.handedness == Handedness.Right)
                {
                    rightHandTracking = handTracking;
                    rightHandSkeletonDriver = handTracking.GetComponent<XRHandSkeletonDriver>();
                    Debug.Log("[XRComponentManager] 找到右手追踪组件");
                }
            }

            // 查找输入模态管理器（包括未激活的对象）
            inputModalityManager = GetComponentInChildren<XRInputModalityManager>(true);
            if (inputModalityManager != null)
            {
                Debug.Log("[XRComponentManager] 找到输入模态管理器");
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] 未找到 XRInputModalityManager");
            }

            // 查找 XR Origin
            xrOrigin = GetComponentInChildren<XROrigin>(true);
            if (xrOrigin != null)
            {
                Debug.Log("[XRComponentManager] 找到 XROrigin");
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] 未找到 XROrigin");
            }

            // 查找传送射线交互器
            XRRayInteractor[] rayInteractors = GetComponentsInChildren<XRRayInteractor>(true);
            foreach (var rayInteractor in rayInteractors)
            {
                // 通过名称或其他特征识别传送射线交互器
                if (rayInteractor.name.Contains("Teleport") || rayInteractor.gameObject.layer == LayerMask.NameToLayer("Teleport"))
                {
                    teleportRayInteractor = rayInteractor;
                    Debug.Log($"[XRComponentManager] 找到传送射线交互器: {rayInteractor.name}");
                    break;
                }
            }

            Debug.Log("[XRComponentManager] XR 组件初始化完成");
        }

        #endregion

        #region Public Methods - Hand Tracking

        /// <summary>
        /// 查询指定手部是否正在追踪
        /// </summary>
        /// <param name="isLeftHand">true=左手, false=右手</param>
        /// <returns>是否正在追踪</returns>
        public bool IsHandTracked(bool isLeftHand)
        {
            return isLeftHand ? IsLeftHandTracked : IsRightHandTracked;
        }

        /// <summary>
        /// 获取手部根节点 Transform
        /// </summary>
        /// <param name="isLeftHand">true=左手, false=右手</param>
        /// <returns>手部根节点 Transform，如果未找到返回 null</returns>
        public Transform GetHandRootTransform(bool isLeftHand)
        {
            XRHandSkeletonDriver driver = isLeftHand ? leftHandSkeletonDriver : rightHandSkeletonDriver;
            if (driver != null && driver.rootTransform != null)
            {
                return driver.rootTransform;
            }

            // 如果没有 SkeletonDriver，尝试返回 HandTrackingEvents 的 Transform
            XRHandTrackingEvents handTracking = isLeftHand ? leftHandTracking : rightHandTracking;
            if (handTracking != null)
            {
                Debug.LogWarning($"[XRComponentManager] {(isLeftHand ? "左手" : "右手")} XRHandSkeletonDriver 未找到，返回 XRHandTrackingEvents Transform");
                return handTracking.transform;
            }

            Debug.LogError($"[XRComponentManager] 无法获取{(isLeftHand ? "左手" : "右手")}根节点 Transform");
            return null;
        }

        /// <summary>
        /// 获取手部追踪事件组件
        /// </summary>
        /// <param name="isLeftHand">true=左手, false=右手</param>
        /// <returns>XRHandTrackingEvents 组件</returns>
        public XRHandTrackingEvents GetHandTrackingEvents(bool isLeftHand)
        {
            return isLeftHand ? leftHandTracking : rightHandTracking;
        }

        #endregion

        #region Public Methods - Input Modality Events

        /// <summary>
        /// 注册手柄模式开始事件
        /// </summary>
        /// <param name="callback">回调函数</param>
        public void RegisterMotionControllerModeStarted(UnityAction callback)
        {
            if (inputModalityManager != null)
            {
                inputModalityManager.motionControllerModeStarted.AddListener(callback);
            }
            else
            {
                Debug.LogError("[XRComponentManager] InputModalityManager 为空，无法注册事件");
            }
        }

        /// <summary>
        /// 注册手势追踪模式开始事件
        /// </summary>
        /// <param name="callback">回调函数</param>
        public void RegisterHandTrackingModeStarted(UnityAction callback)
        {
            if (inputModalityManager != null)
            {
                inputModalityManager.trackedHandModeStarted.AddListener(callback);
            }
            else
            {
                Debug.LogError("[XRComponentManager] InputModalityManager 为空，无法注册事件");
            }
        }

        /// <summary>
        /// 取消注册手柄模式开始事件
        /// </summary>
        /// <param name="callback">回调函数</param>
        public void UnregisterMotionControllerModeStarted(UnityAction callback)
        {
            if (inputModalityManager != null)
            {
                inputModalityManager.motionControllerModeStarted.RemoveListener(callback);
            }
        }

        /// <summary>
        /// 取消注册手势追踪模式开始事件
        /// </summary>
        /// <param name="callback">回调函数</param>
        public void UnregisterHandTrackingModeStarted(UnityAction callback)
        {
            if (inputModalityManager != null)
            {
                inputModalityManager.trackedHandModeStarted.RemoveListener(callback);
            }
        }

        #endregion

        #region Public Methods - Manual Refresh

        /// <summary>
        /// 手动刷新组件引用（在运行时组件可能动态创建的情况下使用）
        /// </summary>
        public void RefreshComponents()
        {
            InitializeComponents();
        }

        #endregion
    }
}
#else
using UnityEngine;
using UnityEngine.Events;

namespace Yomov
{
    /// <summary>
    /// XR 组件管理器 Stub 实现
    /// 当 XR 相关包未安装时使用此实现，提供默认值避免编译错误
    /// </summary>
    public class XRComponentManager : MonoBehaviour
    {
        private static XRComponentManager instance;

        public static XRComponentManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<XRComponentManager>();
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            Debug.LogWarning("[XRComponentManager] XR 包未安装，使用 Stub 实现");
        }

        // 返回默认值的 stub 属性和方法
        public bool IsLeftHandTracked => false;
        public bool IsRightHandTracked => false;
        public bool IsMotionControllerMode => false;
        public bool IsHandTrackingMode => false;
        public bool IsHandTracked(bool isLeftHand) => false;
        public Transform GetHandRootTransform(bool isLeftHand) => null;
        public void RegisterMotionControllerModeStarted(UnityAction callback) { }
        public void RegisterHandTrackingModeStarted(UnityAction callback) { }
        public void UnregisterMotionControllerModeStarted(UnityAction callback) { }
        public void UnregisterHandTrackingModeStarted(UnityAction callback) { }
        public void RefreshComponents() { }
    }
}
#endif
