using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Threading;

namespace Yomov
{
    public class InitBoundOnStart : MonoBehaviour
    {
        private string _prefabPath = "Plot/Boundary_Plot";
        public Vector3 center;
        public AudioSource Audio1;
        public AudioSource Audio2;
        private YomovOpeningBoundary _openingBoundary;
        public float DelayTime = 12;
        public YomovPlotTransition CommonLoadScene;

        [HideInInspector]
        public List<Vector3> points = new List<Vector3>();

        async void Start()
        {
            _reminderDelay += DelayTime;
            
            // 根据游戏类型初始化边界点
            bool isFixedPath = CommandLineArgs.JsonData.pathType == "fixed";
            if (isFixedPath)
                InitializeMRBoundary();
            else
                await InitializeNonMRBoundary();

            // 设置边界
            SetupBoundary();
        }

        /// <summary>
        /// 初始化 MR 游戏边界
        /// </summary>
        private void InitializeMRBoundary()
        {
            Debug.Log("MR游戏模式：根据CommandLineArgs生成边界");
            
            var jsonData = CommandLineArgs.JsonData;
            
            // 设置transform的位置和旋转
            transform.position = new Vector3(jsonData.originX, 0, jsonData.originY);
            transform.rotation = Quaternion.Euler(0, jsonData.originRotation, 0);
            
            // 生成矩形的4个角点（局部坐标）
            float halfWidth = jsonData.gameWidth / 2f;
            float halfLength = jsonData.gameLength / 2f;
            
            points.Clear();
            points.Add(new Vector3(-halfWidth, 0, halfLength));   // 左前
            points.Add(new Vector3(halfWidth, 0, halfLength));    // 右前
            points.Add(new Vector3(halfWidth, 0, -halfLength));   // 右后
            points.Add(new Vector3(-halfWidth, 0, -halfLength));  // 左后
            
            Debug.Log($"MR边界设置 - 原点:({jsonData.originX}, {jsonData.originY}), 旋转:{jsonData.originRotation}°, 尺寸:{jsonData.gameWidth}x{jsonData.gameLength}");
        }

        /// <summary>
        /// 初始化非 MR 游戏边界
        /// </summary>
        private async System.Threading.Tasks.Task InitializeNonMRBoundary()
        {
            try
            {
                await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => YomovActConfig.Instance.ActInfos != null);

                if (YomovActConfig.Instance.ActInfos != null && YomovActConfig.Instance.ActInfos.Count > 1)
                {
                    LoadBoundaryFromActInfo();
                }
                else
                {
                    Debug.LogError("ActInfos为空，使用默认边界");
                    CreateDefaultBoundary();
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"加载ActInfos异常: {ex.Message}，使用默认边界");
                CreateDefaultBoundary();
            }
        }

        /// <summary>
        /// 从 ActInfo 加载边界数据
        /// </summary>
        private void LoadBoundaryFromActInfo()
        {
            int index = 1;
            string stageName = CommandLineArgs.JsonData.stageName;
            
            if (!string.IsNullOrEmpty(stageName))
            {
                index = YomovActConfig.Instance.ActInfos.FindIndex(act => act.StageName == stageName);
                Debug.Log($"stageName: {stageName}, index: {index}");
            }

            var actInfo = YomovActConfig.Instance.ActInfos[index];
            Vector3 pos = YomovActConfig.Instance.RealBoundary.transform.TransformPoint(actInfo.Position);
            
            points = actInfo.StartArea;
            transform.position = pos;
            transform.rotation = YomovActConfig.Instance.RealBoundary.transform.rotation * Quaternion.Euler(actInfo.EulerAngle);
        }

        /// <summary>
        /// 创建默认边界（2x2 正方形）
        /// </summary>
        private void CreateDefaultBoundary()
        {
            points.Clear();
            points.Add(new Vector3(-1, 0, -1));
            points.Add(new Vector3(-1, 0, 1));
            points.Add(new Vector3(1, 0, 1));
            points.Add(new Vector3(1, 0, -1));
        }

        /// <summary>
        /// 设置边界并注册事件
        /// </summary>
        private void SetupBoundary()
        {
            GameObject boundaryPrefab = Resources.Load<GameObject>(_prefabPath);
            GameObject boundary = Instantiate(boundaryPrefab, transform);
            
            boundary.transform.localPosition = Vector3.zero;
            boundary.transform.localRotation = Quaternion.identity;
            
            // 生成边界网格
            var boundaryPoints = points.Select(v3 => new Vector2(v3.x, v3.z)).ToList();
            boundary.GetComponent<BoundaryGenerator>().GeneratorBoundary(boundaryPoints);
            
            // 计算并设置中心点
            center = CalculateCenter();
            boundary.GetComponent<BoundaryGenerator>().SetGuidePoint(transform.TransformPoint(center));
            
            // 注册事件
            _openingBoundary = boundary.AddComponent<YomovOpeningBoundary>();
            _openingBoundary.ExitBoundary += ExitBoundary;
            _openingBoundary.EnterBoundary += EnterBoundary;
        }

        /// <summary>
        /// 计算边界点的几何中心
        /// </summary>
        private Vector3 CalculateCenter()
        {
            if (points == null || points.Count == 0)
                return Vector3.zero;

            Vector3 sum = Vector3.zero;
            foreach (var point in points)
            {
                sum += point;
            }
            return sum / points.Count;
        }

        private int count;
        private bool isload = false;
        private float _reminderDelay = 15f;
        private void ExitBoundary()
        {
            updateTime();
        }

        private void updateTime()
        {
            updatetime();
        }

        private void updatetime()
        {
            _reminderDelay -= Time.deltaTime;
            if (_reminderDelay <= 0 && !isload)
            {
            
                switch (count)
                {
                    case 0 :
                        Debug.Log("case 0");
                        if(teamisEnterBoundary){
                            // 如果同队已经进入了
                            _reminderDelay = 1f;
                        }else{
                            // 如果同队人员没有进入
                            _reminderDelay = 15f;
                            if(!isEnterBoundary)
                            {
                                Audio1.Play();
                            }
                        }
                        break;
                    case 1 :
                        Debug.Log("case 1");
                        if(teamisEnterBoundary){
                            // 如果同队已经进入了
                            _reminderDelay = 1f;
                        }else{
                            // 如果同队人员没有进入
                            _reminderDelay = 15f;
                            if(!isEnterBoundary)
                            {
                                Audio1.Play();
                            }
                        }
                        
                        break;
                    case 2 :
                        Debug.Log("case 2");
                        _reminderDelay = 13f;
                        Audio2.Play();//播放第二段提示音
                        break;
                    case 3 :
                        // timeline结束时强制切换
                        Debug.Log("case 3");
                        // 应用退出
                        ApplicationQuit();
                        isload = true;
                        break;
                    case 99 :
                        Debug.Log("case 99");
                        _reminderDelay = 10f;
                        Audio2.Play();//播放第二段提示音
                        break;
                    case 100:
                        Debug.Log("case 100");
                        // timeline结束时强制切换
                        // 应用退出
                        ApplicationQuit();
                        isload = true;
                        break;
                }
                count++;
            }
        }

        bool setcount = false;
        
        private bool isEnterBoundary = false;
        private void EnterBoundary()
        {
            // if (!setcount&&!isload)
            // {
            //     count = 99;
            //     setcount = true;
            // }

            // if (!isload)
            // {
            //     updatetime();
            // }

            isEnterBoundary = true;

            updatetime();
        }

        private bool teamisEnterBoundary = false;
        public void TeamEnterBoundary()
        {
            teamisEnterBoundary = true;
        }

        private void OnDestroy()
        {
            if(_openingBoundary != null)
            {
                _openingBoundary.ExitBoundary -= ExitBoundary;
                _openingBoundary.EnterBoundary -= EnterBoundary;
            }
        }


        public void ApplicationQuit()
        {
            #if UNITY_EDITOR
            Debug.Log("ApplicationQuit");
            #else
            Debug.Log("ApplicationQuit");
            Application.Quit();
            #endif
        }
    }
}