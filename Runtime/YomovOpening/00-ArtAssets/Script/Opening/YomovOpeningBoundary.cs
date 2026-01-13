using System;
using System.Collections.Generic;
using Clipper2Lib;
using UnityEngine;
using UnityEngine.Events;

namespace Yomov
{
    public class YomovOpeningBoundary : MonoBehaviour, IPlotBoundary
    {
        [SerializeField] [HideInInspector] public string id = Guid.NewGuid().ToString();

        [HideInInspector] public int index;

        private BoundaryGenerator boundaryGenerator;

        //保存边界顶点
        public PathD plotBoundaryPath;

        //显示边界框的距离
        private float showPlotBoundaryDistance = 0.5f;

        //进入当前Plot的时间
        private float enterPlotTime;
        
        bool delayClose = false;
        bool started = false;

        public event Action ExitBoundary;
        public event Action EnterBoundary;
        
        void Start()
        {
            boundaryGenerator = GetComponent<BoundaryGenerator>();
            boundaryGenerator.AllActiveBoundaryCheckIntersection();
            started = true;
            SetBoundaryPath();

        }
        private void SetBoundaryPath()
        {
            plotBoundaryPath = new();
            foreach (var point in boundaryGenerator.convexHull)
            {
                plotBoundaryPath.Add(new PointD(point.x, point.y));
            }
        }

        private void OnEnable()
        {
            if (started)
            {
                //显示后重新激活才再次测边界
                boundaryGenerator.AllActiveBoundaryCheckIntersection();
            }
        }

        private void OnDisable()
        {
            YomovPlotBoundary.playerInPlotBoundaries.Remove(this);
            boundaryGenerator.AllActiveBoundaryCheckIntersection();
        }
        
        
        void Update()
        {
            if (boundaryGenerator)
            {
                if (Camera.main)
                {
                    //相机相对Plot的位置
                    Vector3 relativePos = transform.InverseTransformPoint(Camera.main.transform.position);
                    PointD pointD = new PointD(relativePos.x, relativePos.z);
                    //判断相机是否在边界内
                    if (Clipper.PointInPolygon(pointD, plotBoundaryPath) == PointInPolygonResult.IsInside)
                    {
                        EnterBoundary?.Invoke();

                        //检测相机和边界的距离
                        float distance = (float)UnityClipper.DistancePointToPolygon(pointD, plotBoundaryPath);
                        //距离小于显示边界框的距离，显示边界框
                        // if (distance < showPlotBoundaryDistance)
                        // {
                        boundaryGenerator.SetBoundaryAlpha(Mathf.Clamp01(1 - distance / showPlotBoundaryDistance));
                        if(CommandLineArgs.JsonData.openingType != "Full")
                        {
                            VoidBoundary.Instance.EnterVoidSpace();
                        }else{
                            VoidBoundary.Instance.ExitVoidSpace();
                        }
                        // }
                    }
                    else
                    {
                        ExitBoundary?.Invoke();
                        VoidBoundary.Instance.EnterVoidSpace();
                    }
                }
            }
        }
    }
}
