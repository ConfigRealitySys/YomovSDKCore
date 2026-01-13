using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using Yomov.DI;
using Newtonsoft.Json;
using System.Linq;

namespace Yomov
{
    /// <summary>
    /// 片头剧情管理器 - 负责片头剧情加载和播放
    /// </summary>
    public class OpenActManager : MonoBehaviour
    {
        public static OpenActManager Instance;

        public CoreConfigManager coreConfigManager;

        private bool isFixedPath = false;

        void Awake()
        {
            Instance = this;
            YomovConfig.Instance.ConfigData.buildType = BuildType.OpenPackage;
            coreConfigManager.isOpen = true;
        }
        
        // Start is called before the first frame update
        async void Start()
        {
            if(CommandLineArgs.JsonData == null){
                Debug.LogError("Json数据为空");
                if(YomovConfig.Instance.ConfigData.buildType == BuildType.Test){
                    CoreConfigManager.Instance.SetCommandLineArgsData();
                }
            }

            isFixedPath = CommandLineArgs.JsonData.pathType == "fixed";

            if(isFixedPath)
            {
                Debug.Log("等待mapData加载完成，最多等待10秒");
                // 等待mapData加载完成，最多等待5秒
                var waitTask = DIConfigManager.Instance.AsyncOperations.WaitUntil(() => !string.IsNullOrEmpty(CommandLineArgs.JsonData.mapData)).ToTask();
                var timeoutTask = Task.Delay(10000); // 10秒超时
                
                var completedTask = await Task.WhenAny(waitTask, timeoutTask);
                
                if(completedTask == timeoutTask)
                {
                    // 超时，触发应用退出
                    Debug.LogError("等待mapData加载超时(10秒)，应用即将退出");
                    ApplicationQuit();
                    return;
                }
            }else
            {
                Debug.Log("等待ActInfos加载完成，最多等待10秒");
                // 如果是动态路径，则等待ActInfos加载完成
                var waitTask = DIConfigManager.Instance.AsyncOperations.WaitUntil(() => YomovActConfig.Instance.ActInfos != null).ToTask();
                var timeoutTask = Task.Delay(10000); // 10秒超时
                
                var completedTask = await Task.WhenAny(waitTask, timeoutTask);
                
                if(completedTask == timeoutTask)
                {
                    // 超时，触发应用退出
                    Debug.LogError("等待ActInfos加载超时(10秒)，应用即将退出");
                    ApplicationQuit();
                    return;
                }
            }

            SwitchScene();
        }

        private void SwitchScene()
        {
            // 根据长片头/短片头加载不同的场景
            // 在当前场景，加载Unity场景，并行两个场景
            string openingType = CommandLineArgs.JsonData.openingType;
            if(openingType == "Full"){
                 // Debug.Log("进入第一个场景");
                //进入第一个场景
                _ = YomovActManager.Instance.LoadNextPlot(false);
                // 加载长片头
                SceneManager.LoadScene("YomovOpening");
            }else{
                // 加载短片头
                SceneManager.LoadScene("YomovOpening_Tiny");
            }
        }


        public async void SetPlotTrigger(InitBoundOnStart initBoundOnStart)
        {
            // 验证输入参数
            await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => initBoundOnStart.points.Count >= 3);

            GameObject _plotTrigger = new GameObject("PlotTrigger");
            _plotTrigger.transform.SetParent(initBoundOnStart.gameObject.transform, false);
            _plotTrigger.transform.localPosition = Vector3.zero;
            _plotTrigger.transform.localRotation = Quaternion.identity;

            var meshCollider = _plotTrigger.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = VectorExtensions.BuildPrismMeshFromPolygon(initBoundOnStart.points, 2f);
            meshCollider.convex = true;
            meshCollider.cookingOptions = MeshColliderCookingOptions.EnableMeshCleaning | MeshColliderCookingOptions.CookForFasterSimulation;
            meshCollider.isTrigger = true;

            _plotTrigger.AddComponent<OpenPlotTrigger>();
            _plotTrigger.GetComponent<OpenPlotTrigger>().SetInitBoundOnStart(initBoundOnStart);
            // var _OpenPlotTriggerComponent = _plotTrigger.GetComponent<OpenPlotTrigger>();
            // _OpenPlotTriggerComponent.ShowStartPlotTip(initBoundOnStart.transform.TransformPoint(initBoundOnStart.center));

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
