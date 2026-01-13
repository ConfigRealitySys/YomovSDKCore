using System;
using UnityEngine;

namespace Yomov
{
    /// <summary>
    /// 仅同步手指旋转,并未同步手的位置
    /// </summary>
    public class HandTrackingSync : MonoBehaviour
    {
        /// <summary>
        /// 手部跟踪数据 用于传输
        /// </summary>
        [Serializable]
        public struct HandTrackingData
        {
            public HandTrackingData_hand LeftHand;
            public HandTrackingData_hand RightHand;
        }
        [Serializable]
        public struct HandTrackingData_hand
        {
            public HandTrackingData_finger Thumb;
            public HandTrackingData_finger Index;
            public HandTrackingData_finger Middle;
            public HandTrackingData_finger Ring;
            public HandTrackingData_finger Little;
        }
        [Serializable]
        public struct HandTrackingData_finger
        {
            public Quaternion Metacarpal;
            public Quaternion Proximal;
            public Quaternion Intermediate;
            public Quaternion Distal;
        }

        /// <summary>
        /// 手部跟踪对象
        /// </summary>
        [Serializable]
        public struct HandTrackingObj
        {
            public HandTracking_hand LeftHand;
            public HandTracking_hand RightHand;
        }
        [Serializable]
        public struct HandTracking_hand
        {
            public HandTracking_finger Thumb;
            public HandTracking_finger Index;
            public HandTracking_finger Middle;
            public HandTracking_finger Ring;
            public HandTracking_finger Little;
        }
        [Serializable]
        public struct HandTracking_finger
        {
            public Transform Metacarpal;
            public Transform Proximal;
            public Transform Intermediate;
            public Transform Distal;
        }

        public static void GetHandData(in HandTracking_hand handTracking_Hand, ref HandTrackingData_hand handTrackingData_Hand)
        {
            GetFingerData(handTracking_Hand.Thumb, ref handTrackingData_Hand.Thumb);
            GetFingerData(handTracking_Hand.Index, ref handTrackingData_Hand.Index);
            GetFingerData(handTracking_Hand.Middle, ref handTrackingData_Hand.Middle);
            GetFingerData(handTracking_Hand.Ring, ref handTrackingData_Hand.Ring);
            GetFingerData(handTracking_Hand.Little, ref handTrackingData_Hand.Little);
        }

        public static void SetHandData(in HandTrackingData_hand handTrackingData,ref HandTracking_hand handTracking_Hand)
        {
            SetFinggerData(handTrackingData.Thumb, ref handTracking_Hand.Thumb);
            SetFinggerData(handTrackingData.Index, ref handTracking_Hand.Index);
            SetFinggerData(handTrackingData.Middle, ref handTracking_Hand.Middle);
            SetFinggerData(handTrackingData.Ring, ref handTracking_Hand.Ring);
            SetFinggerData(handTrackingData.Little, ref handTracking_Hand.Little);        
        }

        public static void GetFingerData(in HandTracking_finger handTracking_Finger, ref HandTrackingData_finger fingerData)
        {
            if (handTracking_Finger.Metacarpal == null)
            {
                fingerData.Metacarpal = Quaternion.identity;
            }
            else
            {
                fingerData.Metacarpal = handTracking_Finger.Metacarpal.localRotation;
            }
            if (handTracking_Finger.Proximal == null)
            {
                fingerData.Proximal = Quaternion.identity;
            }
            else
            {
                fingerData.Proximal = handTracking_Finger.Proximal.localRotation;
            }
            if (handTracking_Finger.Intermediate == null)
            {
                fingerData.Intermediate = Quaternion.identity;
            }
            else
            {
                fingerData.Intermediate = handTracking_Finger.Intermediate.localRotation;
            }
            if (handTracking_Finger.Distal == null)
            {
                fingerData.Distal = Quaternion.identity;
            }
            else
            {
                fingerData.Distal = handTracking_Finger.Distal.localRotation;
            }
        }

        public static void SetFinggerData(in HandTrackingData_finger handTrackingData_Finger, ref HandTracking_finger handTracking_Finger , float smoothnessLerp = 10f)
        {
            if (handTracking_Finger.Metacarpal != null)
            {
                handTracking_Finger.Metacarpal.localRotation = Quaternion.Lerp(handTracking_Finger.Metacarpal.localRotation.normalized, handTrackingData_Finger.Metacarpal.normalized, smoothnessLerp*Time.deltaTime);
            }
            if (handTracking_Finger.Proximal != null)
            {
                handTracking_Finger.Proximal.localRotation = Quaternion.Lerp(handTracking_Finger.Proximal.localRotation.normalized, handTrackingData_Finger.Proximal.normalized, smoothnessLerp*Time.deltaTime);
            }
            if (handTracking_Finger.Intermediate != null)
            {
                handTracking_Finger.Intermediate.localRotation = Quaternion.Lerp(handTracking_Finger.Intermediate.localRotation.normalized, handTrackingData_Finger.Intermediate.normalized, smoothnessLerp*Time.deltaTime);
            }
            if (handTracking_Finger.Distal != null)
            {
                handTracking_Finger.Distal.localRotation = Quaternion.Lerp(handTracking_Finger.Distal.localRotation.normalized, handTrackingData_Finger.Distal.normalized, smoothnessLerp*Time.deltaTime);
            }
        }
    }
}
