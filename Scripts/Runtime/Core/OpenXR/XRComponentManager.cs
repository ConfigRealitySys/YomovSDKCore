#if YOMOV_XR_HANDS && YOMOV_XR_TOOLKIT
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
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

        #region Public Methods - Component Retrieval for CustomVoidManage


        /// <summary>
        /// 获取输入模态管理器的左右手和控制器 Transform
        /// </summary>
        /// <param name="leftHandTransform">左手 Transform</param>
        /// <param name="rightHandTransform">右手 Transform</param>
        /// <param name="leftControllerTransform">左控制器 Transform</param>
        /// <param name="rightControllerTransform">右控制器 Transform</param>
        /// <returns>是否成功获取所有 Transform</returns>
        public bool GetInputModalityTransforms(out Transform leftHandTransform, out Transform rightHandTransform, 
            out Transform leftControllerTransform, out Transform rightControllerTransform)
        {
            leftHandTransform = null;
            rightHandTransform = null;
            leftControllerTransform = null;
            rightControllerTransform = null;

            XRInputModalityManager _inputModalityManager = GetComponentInChildren<XRInputModalityManager>(true);
            if (_inputModalityManager == null)
            {
                Debug.LogWarning("[XRComponentManager] XRInputModalityManager 未找到");
                return false;
            }

            // 获取 Hand Tracking 的左右手
            if (_inputModalityManager.leftHand != null)
            {
                leftHandTransform = _inputModalityManager.leftHand.transform;
            }
            if (_inputModalityManager.rightHand != null)
            {
                rightHandTransform = _inputModalityManager.rightHand.transform;
            }

            // 获取 Motion Controllers 的左右控制器
            if (_inputModalityManager.leftController != null)
            {
                leftControllerTransform = _inputModalityManager.leftController.transform;
            }
            if (_inputModalityManager.rightController != null)
            {
                rightControllerTransform = _inputModalityManager.rightController.transform;
            }

            bool success = leftHandTransform != null && rightHandTransform != null &&
                          leftControllerTransform != null && rightControllerTransform != null;

            if (!success)
            {
                Debug.LogWarning($"[XRComponentManager] 部分输入模态 Transform 未找到 - LeftHand:{leftHandTransform != null}, RightHand:{rightHandTransform != null}, " +
                               $"LeftController:{leftControllerTransform != null}, RightController:{rightControllerTransform != null}");
            }

            return success;
        }

        /// <summary>
        /// 获取 XROrigin 和 Camera Transform
        /// </summary>
        /// <param name="xrOriginTransform">XROrigin Transform</param>
        /// <param name="cameraTransform">Camera Transform</param>
        /// <returns>是否成功获取</returns>
        public bool GetXROriginAndCamera(out Transform xrOriginTransform, out Transform cameraTransform)
        {
            xrOriginTransform = null;
            cameraTransform = null;

            XROrigin _xrOrigin = GetComponentInChildren<XROrigin>(true);
            if (_xrOrigin == null)
            {
                Debug.LogWarning("[XRComponentManager] XROrigin 未找到");
                return false;
            }

            xrOriginTransform = _xrOrigin.transform;

            // 获取 Camera
            if (_xrOrigin.Camera != null)
            {
                cameraTransform = _xrOrigin.Camera.transform;
            }
            else    
            {
                Debug.LogWarning("[XRComponentManager] XROrigin.Camera 未找到");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取移动提供者的 Transform（仅编辑器使用）
        /// 从 LocomotionMediator 子对象中查找 Turn 和 Move 物体
        /// </summary>
        /// <param name="snapTurnProviderTransform">Turn 物体 Transform</param>
        /// <param name="dynamicMoveProviderTransform">Move 物体 Transform</param>
        /// <returns>是否成功获取</returns>
        public bool GetLocomotionProviders(out Transform snapTurnProviderTransform, out Transform dynamicMoveProviderTransform)
        {
            snapTurnProviderTransform = null;
            dynamicMoveProviderTransform = null;

            // 查找 LocomotionMediator 组件（Unity XR Interaction Toolkit 中的类型）
            var locomotionMediator = GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Locomotion.LocomotionMediator>(true);
            if (locomotionMediator == null)
            {
                Debug.LogWarning("[XRComponentManager] LocomotionMediator 未找到");
                return false;
            }

            Debug.Log($"[XRComponentManager] 找到 LocomotionMediator: {locomotionMediator.name}");

            // 在 LocomotionMediator 物体的子集中查找 Turn 和 Move 物体
            Transform locomotionTransform = locomotionMediator.transform;

            // 查找 Turn 物体
            Transform turnTransform = locomotionTransform.Find("Turn");
            if (turnTransform != null)
            {
                snapTurnProviderTransform = turnTransform;
                Debug.Log($"[XRComponentManager] 找到 Turn 物体: {snapTurnProviderTransform.name}");
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] 在 LocomotionMediator 子集中未找到名为 'Turn' 的物体");
            }

            // 查找 Move 物体
            Transform moveTransform = locomotionTransform.Find("Move");
            if (moveTransform != null)
            {
                dynamicMoveProviderTransform = moveTransform;
                Debug.Log($"[XRComponentManager] 找到 Move 物体: {dynamicMoveProviderTransform.name}");
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] 在 LocomotionMediator 子集中未找到名为 'Move' 的物体");
            }

            return snapTurnProviderTransform != null || dynamicMoveProviderTransform != null;
        }

        /// <summary>
        /// 从左右手中获取 SkinnedMeshRenderer 的 RootBone
        /// </summary>
        /// <param name="leftHandRootBone">左手 RootBone Transform</param>
        /// <param name="rightHandRootBone">右手 RootBone Transform</param>
        /// <returns>是否成功获取</returns>
        public bool GetHandRootBones(out Transform leftHandRootBone, out Transform rightHandRootBone)
        {
            leftHandRootBone = null;
            rightHandRootBone = null;

             XRInputModalityManager _inputModalityManager = GetComponentInChildren<XRInputModalityManager>(true);
            if (_inputModalityManager == null)
            {
                Debug.LogWarning("[XRComponentManager] XRInputModalityManager 未找到，无法获取手部 RootBone");
                return false;
            }

            // 获取左手 RootBone
            if (_inputModalityManager.leftHand != null)
            {
                Debug.Log($"[XRComponentManager] 找到左手: {_inputModalityManager.leftHand.name}");
                // 在左手子对象中查找所有 SkinnedMeshRenderer
                SkinnedMeshRenderer[] leftSkinnedMeshRenderers = _inputModalityManager.leftHand.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Debug.Log($"[XRComponentManager] 找到 {leftSkinnedMeshRenderers.Length} 个左手 SkinnedMeshRenderer");
                
                // 遍历所有 SkinnedMeshRenderer，取第一个有值的 rootBone
                foreach (SkinnedMeshRenderer renderer in leftSkinnedMeshRenderers)
                {
                    if (renderer != null && renderer.rootBone != null)
                    {
                        leftHandRootBone = renderer.rootBone;
                        Debug.Log($"[XRComponentManager] 找到左手 RootBone: {leftHandRootBone.name} (来自 {renderer.name})");
                        break; // 找到第一个有效的就跳出循环
                    }
                }
                
                if (leftHandRootBone == null)
                {
                    Debug.LogWarning("[XRComponentManager] 在 LeftHand 子对象中未找到有效的 RootBone");
                }
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] LeftHand GameObject 未找到");
            }

            // 获取右手 RootBone
            if (_inputModalityManager.rightHand != null)
            {
                Debug.Log($"[XRComponentManager] 找到右手: {_inputModalityManager.rightHand.name}");
                // 在右手子对象中查找所有 SkinnedMeshRenderer
                SkinnedMeshRenderer[] rightSkinnedMeshRenderers = _inputModalityManager.rightHand.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Debug.Log($"[XRComponentManager] 找到 {rightSkinnedMeshRenderers.Length} 个右手 SkinnedMeshRenderer");
                
                // 遍历所有 SkinnedMeshRenderer，取第一个有值的 rootBone
                foreach (SkinnedMeshRenderer renderer in rightSkinnedMeshRenderers)
                {
                    if (renderer != null && renderer.rootBone != null)
                    {
                        rightHandRootBone = renderer.rootBone;
                        Debug.Log($"[XRComponentManager] 找到右手 RootBone: {rightHandRootBone.name} (来自 {renderer.name})");
                        break; // 找到第一个有效的就跳出循环
                    }
                }
                
                if (rightHandRootBone == null)
                {
                    Debug.LogWarning("[XRComponentManager] 在 RightHand 子对象中未找到有效的 RootBone");
                }
            }
            else
            {
                Debug.LogWarning("[XRComponentManager] RightHand GameObject 未找到");
            }

            return leftHandRootBone != null && rightHandRootBone != null;
        }

        /// <summary>
        /// 确保 VRRig 下的 InputActionManager 已包含指定的 InputActionAsset（仅编辑器使用）
        /// </summary>
        /// <param name="vrRig">VRRig GameObject</param>
        /// <param name="resourcePath">Resources 下的 InputActionAsset 路径</param>
        /// <returns>是否添加或已存在</returns>
        public bool EnsureInputActionAsset(GameObject vrRig, string resourcePath = "XRISetting/CMP XRI Default Input Actions")
        {
            if (vrRig == null)
            {
                Debug.LogWarning("[XRComponentManager] VRRig 为空，无法配置 InputActionManager");
                return false;
            }

            InputActionManager inputActionManager = vrRig.GetComponentInChildren<InputActionManager>(true);
            if (inputActionManager == null)
            {
                Debug.LogWarning("[XRComponentManager] VRRig 下未找到 InputActionManager 组件，跳过配置");
                return false;
            }

            InputActionAsset actionAsset = Resources.Load<InputActionAsset>(resourcePath);
            if (actionAsset == null)
            {
                Debug.LogWarning($"[XRComponentManager] 无法加载 Resources/{resourcePath}.inputactions，跳过配置");
                return false;
            }

            if (inputActionManager.actionAssets == null)
            {
                inputActionManager.actionAssets = new System.Collections.Generic.List<InputActionAsset>();
            }

            if (inputActionManager.actionAssets.Contains(actionAsset))
            {
                Debug.Log("[XRComponentManager] InputActionManager 已包含 CMP XRI Default Input Actions，跳过重复添加");
                return true;
            }

            inputActionManager.actionAssets.Add(actionAsset);
            Debug.Log("[XRComponentManager] 已为 InputActionManager 添加 CMP XRI Default Input Actions");
            return true;
        }

        /// <summary>
        /// 确保VRRig下有XRInteractionManager组件（仅编辑器使用）
        /// </summary>
        /// <param name="vrRig">VRRig GameObject</param>
        /// <returns>创建的或已存在的GameObject，失败返回null</returns>
        public GameObject EnsureXRInteractionManager(GameObject vrRig)
        {
            if (vrRig == null)
            {
                Debug.LogWarning("[XRComponentManager] VRRig 为空，无法创建 XRInteractionManager");
                return null;
            }

            // 查找VRRig下是否已有XRInteractionManager组件
            XRInteractionManager existingManager = vrRig.GetComponentInChildren<XRInteractionManager>(true);
            if (existingManager != null)
            {
                Debug.Log($"[XRComponentManager] VRRig 下已存在 XRInteractionManager: {existingManager.gameObject.name}");
                return existingManager.gameObject;
            }

            // 如果不存在，创建空物体并添加组件
            GameObject managerObject = new GameObject("XRInteractionManager");
            managerObject.transform.SetParent(vrRig.transform);
            managerObject.transform.localPosition = Vector3.zero;
            managerObject.transform.localRotation = Quaternion.identity;
            managerObject.transform.localScale = Vector3.one;

            XRInteractionManager interactionManager = managerObject.AddComponent<XRInteractionManager>();
            Debug.Log($"[XRComponentManager] 成功创建 XRInteractionManager: {managerObject.name}");

            return managerObject;
        }

        /// <summary>
        /// 确保VRRig下有EventSystem物体（包含XRUIInputModule和EventSystem组件）（仅编辑器使用）
        /// </summary>
        /// <param name="vrRig">VRRig GameObject</param>
        /// <returns>创建的或已存在的GameObject，失败返回null</returns>
        public GameObject EnsureEventSystem(GameObject vrRig)
        {
            if (vrRig == null)
            {
                Debug.LogWarning("[XRComponentManager] VRRig 为空，无法创建 EventSystem");
                return null;
            }

            // 查找VRRig下是否已有XRUIInputModule组件
            UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule existingInputModule = vrRig.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule>(true);
            if (existingInputModule != null)
            {
                Debug.Log($"[XRComponentManager] VRRig 下已存在 XRUIInputModule: {existingInputModule.gameObject.name}");
                return existingInputModule.gameObject;
            }

            // 如果不存在，创建空物体并添加组件
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.transform.SetParent(vrRig.transform);
            eventSystemObject.transform.localPosition = Vector3.zero;
            eventSystemObject.transform.localRotation = Quaternion.identity;
            eventSystemObject.transform.localScale = Vector3.one;

            // 添加EventSystem组件
            UnityEngine.EventSystems.EventSystem eventSystem = eventSystemObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
            
            // 添加XRUIInputModule组件
            UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule xrUIInputModule = eventSystemObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule>();

            Debug.Log($"[XRComponentManager] 成功创建 EventSystem: {eventSystemObject.name}");

            return eventSystemObject;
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
        public bool GetInputModalityTransforms(out Transform leftHandTransform, out Transform rightHandTransform, 
            out Transform leftControllerTransform, out Transform rightControllerTransform)
        {
            leftHandTransform = null;
            rightHandTransform = null;
            leftControllerTransform = null;
            rightControllerTransform = null;
            return false;
        }
        public bool GetXROriginAndCamera(out Transform xrOriginTransform, out Transform cameraTransform)
        {
            xrOriginTransform = null;
            cameraTransform = null;
            return false;
        }
        public bool GetLocomotionProviders(out Transform snapTurnProviderTransform, out Transform dynamicMoveProviderTransform)
        {
            snapTurnProviderTransform = null;
            dynamicMoveProviderTransform = null;
            return false;
        }
        public bool GetHandRootBones(out Transform leftHandRootBone, out Transform rightHandRootBone)
        {
            leftHandRootBone = null;
            rightHandRootBone = null;
            return false;
        }

        // 编辑器专用的方法
        public GameObject EnsureXRInteractionManager(GameObject vrRig)
        {
            return null;
        }
        public GameObject EnsureEventSystem(GameObject vrRig)
        {
            return null;
        }
        public bool EnsureInputActionAsset(GameObject vrRig, string resourcePath = "XRISetting/CMP XRI Default Input Actions")
        {
            return false;
        }
    }
}
#endif
