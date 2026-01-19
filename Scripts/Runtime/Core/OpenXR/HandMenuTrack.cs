#if YOMOV_XR_TOOLKIT
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.UI.BodyUI;

public class HandMenuTrack : MonoBehaviour
{
    public enum MenuHandedness
    {
        None,
        Left,
        Right,
        Either,
    }

    public enum UpDirection
    {
        WorldUp,
        TransformUp,
        CameraUp,
    }

    //菜单物体
    public Transform menuFllowObj;
    //菜单的Canvas
    public Transform menuCanvasObj;

    //跟踪的锚点 
    public Transform HandTrackedAnchor;
    //跟踪的是左手或右手
    public MenuHandedness m_MenuHandedness = MenuHandedness.Left;
    public FollowReferenceAxis palmReferenceAxis = FollowReferenceAxis.Down;

    [SerializeField]
    [Tooltip("Determines the up direction of the menu when the hand menu is looking at the camera.")]
    UpDirection m_HandMenuUpDirection = UpDirection.TransformUp;

    [Header("偏移值")]
    public Vector3 positionOffset;
    public Vector3 rotationOffset;

    GameObject OffsetObj;

    //GameObject rightOffsetObj;
    public float smoothTime = 0.3f;
    private Vector3 velocity = Vector3.zero;
    public float rotateSpeed = 5f;

    public float updateThreshold = 0.005f;
    
    // 动画相关变量
    private Coroutine scaleCoroutine;
    private bool isMenuVisible = false;

    private void Start()
    {
        OffsetObj = new GameObject("LeftmenuOffsetObj");
        OffsetObj.transform.parent = HandTrackedAnchor;
        OffsetObj.transform.position = Vector3.zero;
        OffsetObj.transform.rotation = Quaternion.identity;

        OffsetObj.transform.localPosition = positionOffset;
        OffsetObj.transform.localEulerAngles = rotationOffset;
    }
    
    void LateUpdate()
    {
        bool showMenu = false;

        if (TryGetTrackedAnchors())
        {
            showMenu = true;
        }

        if (Vector3.Distance(menuFllowObj.position, OffsetObj.transform.position) > updateThreshold)
        {
            menuFllowObj.position = Vector3.SmoothDamp(menuFllowObj.position, OffsetObj.transform.position, ref velocity, smoothTime);
        }
        if (Quaternion.Angle(menuFllowObj.rotation, OffsetObj.transform.rotation) > updateThreshold)
        {
            menuFllowObj.rotation = Quaternion.Slerp(menuFllowObj.rotation, OffsetObj.transform.rotation, rotateSpeed * Time.deltaTime);
        }
        
        // 处理菜单显示/隐藏
        if (showMenu && !isMenuVisible)
        {
            ShowMenu();
        }
        else if (!showMenu && isMenuVisible)
        {
            HideMenu();
        }
    }

    private void ShowMenu()
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }
        
        menuFllowObj.gameObject.SetActive(true);
        scaleCoroutine = StartCoroutine(ScaleMenu(0.000625f, 0.1f));
        isMenuVisible = true;
    }

    private void HideMenu()
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
        }
        
        scaleCoroutine = StartCoroutine(ScaleMenu(0f, 0.1f, true));
        isMenuVisible = false;
    }

    private IEnumerator ScaleMenu(float targetScale, float duration, bool hideAfterAnimation = false)
    {
        Vector3 startScale = menuCanvasObj.localScale;
        Vector3 endScale = Vector3.one * targetScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            menuCanvasObj.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        menuCanvasObj.localScale = endScale;
        
        if (hideAfterAnimation)
        {
            menuFllowObj.gameObject.SetActive(false);
        }
    }

    bool TryGetTrackedAnchors()
    {
        Transform cameraTransform;
        TryGetCamera(out cameraTransform);
        var leftMeetsRequirements = HandTrackedAnchor != null ? PalmMeetsRequirements(cameraTransform, HandTrackedAnchor, m_MenuHandedness == MenuHandedness.Right) : false;
        var rightMeetsRequirements = HandTrackedAnchor != null ? PalmMeetsRequirements(cameraTransform, HandTrackedAnchor, m_MenuHandedness == MenuHandedness.Right) : false;

        if (m_MenuHandedness == MenuHandedness.Left)
        {
            if (leftMeetsRequirements)
            {
                return true;
            }
        }

        if (m_MenuHandedness == MenuHandedness.Right)
        {
            if (rightMeetsRequirements)
            {
                return true;
            }
        }
        return false;
    }

    private bool PalmMeetsRequirements(Transform cameraTransform, Transform palmAnchor, bool isRightHand)
    {

        var palmAnchorUp = GetReferenceAxisForTrackingAnchor(palmAnchor, isRightHand, palmReferenceAxis);
        var referenceUpDirection = GetReferenceUpDirection(cameraTransform);

        bool meetsPalmFacingUserThreshold = Vector3.Dot(palmAnchorUp, -cameraTransform.forward) > AngleToDot(90);
        bool meetsPalmFacingUpThreshold =  Vector3.Dot(palmAnchorUp, referenceUpDirection) > AngleToDot(90);
        return meetsPalmFacingUserThreshold && meetsPalmFacingUpThreshold;
    }

    private Vector3 GetReferenceAxisForTrackingAnchor(Transform trackingRoot, bool isRightHand, FollowReferenceAxis followReferenceAxis)
    {
        return trackingRoot.TransformDirection(GetLocalAxis(isRightHand, followReferenceAxis));
    }

    private Vector3 GetLocalAxis(bool isRightHand, FollowReferenceAxis palmReferenceAxis)
    {
        Vector3 result = Vector3.zero;
        bool flag = isRightHand;
        switch (palmReferenceAxis)
        {
            case FollowReferenceAxis.Right:
                result = (flag ? Vector3.left : Vector3.right);
                break;
            case FollowReferenceAxis.Up:
                result = (flag ? Vector3.down : Vector3.up);
                break;
            case FollowReferenceAxis.Forward:
                result = (flag ? Vector3.back : Vector3.forward);
                break;
            case FollowReferenceAxis.Left:
                result = (flag ? Vector3.right : Vector3.left);
                break;
            case FollowReferenceAxis.Down:
                result = (flag ? Vector3.up : Vector3.down);
                break;
            case FollowReferenceAxis.Back:
                result = (flag ? Vector3.forward : Vector3.back);
                break;
        }

        return result;
    }

    Vector3 GetReferenceUpDirection(Transform cameraTransform)
    {
        switch (m_HandMenuUpDirection)
        {
            case UpDirection.WorldUp:
                return Vector3.up;
            case UpDirection.TransformUp:
                return transform.up;
            case UpDirection.CameraUp:
                return cameraTransform.up;
            default:
                return transform.up;
        }
    }

    Transform m_CameraTransform;

    private bool TryGetCamera(out Transform cameraTransform)
    {
        if (m_CameraTransform == null)
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                cameraTransform = null;
                return false;
            }
            m_CameraTransform = mainCamera.transform;
        }
        cameraTransform = m_CameraTransform;
        return true;
    }

    private float AngleToDot(float angleDeg)
    {
        return Mathf.Cos(MathF.PI / 180f * angleDeg);
    }

    private void OnDisable()
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
            scaleCoroutine = null;
        }
        isMenuVisible = false;
    }
}
#endif
