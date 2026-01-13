using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yomov
{
    public partial class VRAvatar : MonoBehaviour
    {

        #region  类型

        //不直接作为同步数据，分为MultiBodySyncData和MultiHandsSyncData同步
        [Serializable]
        public class MultiAvatarSyncData
        {
            public AvatarSyncPointData RootPoint;
            public AvatarSyncPointData HeadPoint;
            public AvatarSyncPointData RightHandPoint;
            public AvatarSyncPointData LeftHandPoint;
            public SyncPointState syncPointState;
            public float BodyScale = 1;
            public bool LeftHandISTracking;
            public bool RightHandISTracking;
            public Dictionary<string,float> HandAnimatorParameter = new ();
        }

        //同步角色位置数据
        [Serializable]
        public class MultiBodySyncData
        {
            public AvatarSyncPointData RootPoint;
            public AvatarSyncPointData HeadPoint;
            public SyncPointState syncPointState;
            public float BodyScale = 1;
            public Dictionary<string, float> HandAnimatorParameter = new();
            public void SetData(MultiAvatarSyncData data)
            {
                RootPoint.SetData(data.RootPoint);
                HeadPoint.SetData(data.HeadPoint);
                syncPointState = data.syncPointState;
                BodyScale = data.BodyScale;
                HandAnimatorParameter = data.HandAnimatorParameter;
            }
        }

        //同步角色手位置数据
        [Serializable]
        public class MultiHandsSyncData
        {
            public AvatarSyncPointData RightHandPoint;
            public AvatarSyncPointData LeftHandPoint;
            public bool LeftHandISTracking;
            public bool RightHandISTracking;
            public void SetData(MultiAvatarSyncData newData)
            {
                LeftHandISTracking = newData.LeftHandISTracking;
                RightHandISTracking = newData.RightHandISTracking;
                RightHandPoint.SetData(newData.RightHandPoint);
                LeftHandPoint.SetData(newData.LeftHandPoint); 
            }
        }

        [Serializable]
        public struct AvatarSyncPointData
        {
            public Vector3 position;
            public Quaternion rotation;
            public void SetData(in AvatarSyncPointData data)
            {
                position.x = data.position.x;
                position.y = data.position.y;
                position.z = data.position.z;
            
                rotation.x = data.rotation.x;
                rotation.y = data.rotation.y;
                rotation.z = data.rotation.z;
                rotation.w = data.rotation.w;
            }
        }

        [Serializable]
        public enum SyncPointState
        {
            RealWorld,
            GameWorld,
            BindingMode
        }
        #endregion


        #region  公共方法
        //同步坐标转换
        /// <summary>
        /// 将世界坐标转换为以目标中心坐标轴为坐标轴的坐标
        /// </summary>
        /// <param name="position"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public Vector3 WorldToTargetCenter_Position(Vector3 position, Transform target)
        {
            return target.transform.InverseTransformPoint(position);
        }

        /// <summary>
        /// 将世界坐标转换为以目标中心坐标轴为坐标轴的旋转
        /// </summary>
        /// <param name="rotation"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public Quaternion WorldToTargetCenter_Rotation(Quaternion rotation, Transform target)
        {
            return Quaternion.Inverse(target.rotation) * rotation;
        }

        /// <summary>
        /// 将以目标中心坐标轴为坐标轴的旋转转换回世界坐标系中的旋转
        /// </summary>
        /// <param name="rotation"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public Quaternion TargetCenterToWorld_Rotation(Quaternion rotation, Transform target)
        {
            return target.rotation * rotation;
        }

        /// <summary>
        /// 将以目标中心坐标轴为坐标轴的坐标转换回世界坐标系中的坐标
        /// </summary>
        /// <param name="position"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static Vector3 TargetCenterToWorld_Position(Vector3 position, Transform target)
        {
            return target.TransformPoint(position);
        }

        #endregion
    }
}
