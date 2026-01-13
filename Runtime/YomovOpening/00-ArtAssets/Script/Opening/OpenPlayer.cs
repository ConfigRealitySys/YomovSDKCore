using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Yomov.DI;
using System.Threading;
using System.Threading.Tasks;
using Yomov;
using UnityEngine.SceneManagement;

namespace Yomov
{
    /// <summary>
    /// 片头玩家 - 同步玩家
    /// </summary>
    public class OpenPlayer : MonoBehaviour
    {
        public long teamId;
        public string avatarResourceName;
        public string avatarSkinResourceName;
        public long playerOriginId;
        public string nickname;
        public long contentId;
        // 创建来源
        public string source;

        public VRAvatar.MultiBodySyncData multiBodySyncData;

        public VRAvatar.MultiHandsSyncData multiHandsSyncData;

        /// <summary>
        /// 远程玩家模型
        /// </summary>
        public GameObject model;

        /// <summary>
        /// 远程玩家
        /// </summary>
        public MultiAvatar multiAvatar;

        public int Count;

        // Start is called before the first frame update
        void Start()
        {
            Debug.Log($"OpenPlayer 片头创建模型");
            _ = CreatePlayerAvatar();

            DontDestroyOnLoad(this.gameObject);
            
            // 订阅场景加载事件
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Update()
        {
            if(model != null)
            {
                OnMultiAvatarSyncData();
            }
        }

        private void OnDestroy()
        {
            Debug.Log($"OpenPlayer 销毁模型");
            Debug.Log($"OpenPlayer 销毁模型 name: {model.name}");
            // 取消订阅场景加载事件
            SceneManager.sceneLoaded -= OnSceneLoaded;
            
            Destroy(model);
        }
        
        /// <summary>
        /// 场景加载时的回调
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"OpenPlayer 场景加载，重新片头创建模型: {scene.name}");
            _ = CreatePlayerAvatar();
        }

        /// <summary>
        /// 如果是其他队的玩家,则创建otherTeamModelPrefab,如果是同队玩家,根据playerIndex创建模型,模型的索引是playerIndex-1.模型prefab在CMPManager.globalSettingAsset.PArray_PlayerGroup中.
        /// </summary>
        async Task CreatePlayerAvatar()
        {
            // 获取取消令牌
            var cancellationToken = CancellationToken.None;
            var iCancellationToken = DIConfigManager.Instance.UnityAsyncOperations.GetCancellationTokenOnDestroy(this.gameObject);
            if (iCancellationToken is UniTaskCancellationToken uniTaskToken)
            {
                cancellationToken = uniTaskToken.Token;
            }

            await DIConfigManager.Instance.AsyncOperations.NextFrame();
            // await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => !string.IsNullOrEmpty(LocalData.teamId));
            await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => teamId != 0, cancellationToken);
            await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => playerOriginId != 0, cancellationToken);
            await DIConfigManager.Instance.AsyncOperations.WaitUntil(() => contentId != 0, cancellationToken);
            // new C2S_LogClientInfoRequest() { msg = $"检测到Fishnet重连回来了..{CommandLineArgs.playerOriginID}" }.Broadcast();

            cancellationToken.ThrowIfCancellationRequested();
            
            if (model != null)
            {
                Debug.Log($"片头创建模型 删除已有模型");
                Destroy(model);
            }


            if (teamId == CommandLineArgs.teamOriginID)
            {
                Debug.Log(
                    $"片头创建模型 同队远程玩家 contentId:{contentId}  teamId：{teamId} LocalTeamId：{CommandLineArgs.teamOriginID} playerIndex {playerOriginId} avatarResourceName {avatarSkinResourceName}");
                var avatarConfig = YomovConfig.Instance.ConfigData.avatarConfigs.Find(config => config.name == avatarSkinResourceName);
                if(avatarConfig == null){
                    Debug.Log($"avatarConfig为空，查询avatarConfigs中的第一个");
                    // 查询avatarConfigs中的第一个
                    avatarConfig = YomovConfig.Instance.ConfigData.avatarConfigs.FirstOrDefault();
                }
                if(playerOriginId != CommandLineArgs.playerOriginID){
                    // 如果是同队，且avatarConfig不为空，则使用avatarConfig.model
                    model = Instantiate(avatarConfig.model);
                    Debug.Log("生成同队片头玩家模型");
                }
            }else{
                Debug.Log($"片头创建模型 其他队远程玩家 contentId:{contentId} teamId：{teamId} LocalTeamId：{CommandLineArgs.teamOriginID} playerIndex {playerOriginId} avatarResourceName {avatarSkinResourceName}");

                model = Instantiate(YomovConfig.Instance.OtherContentAvatarPrefab);
            }

            

            if (model)
            {
                multiAvatar = model.GetComponent<MultiAvatar>();
                model.AddComponent<DontDestroyOnLoad>();
                model.name = $"OpenPlayer_teamId：{teamId}_playerOriginId：{playerOriginId}";
                Debug.Log($"OpenPlayer 设置模型名称: {model.name}");
                if (multiAvatar)
                {
                    if (teamId != 0)
                    {
                        multiAvatar.isOnSameTeamWithPlayer = teamId == CommandLineArgs.teamOriginID;
                    }

                    var nickCanvas = multiAvatar.GetComponentInChildren<NickCanvas>();
                    if (nickCanvas)
                    {
                        nickCanvas.SetNickName(nickname);
                    }
                }


                Debug.Log($"片头玩家创建模型 {model.name}");
            }
        }

        public void OnMultiAvatarSyncData()
        {
            multiAvatar.bodyData = multiBodySyncData;
            transform.position = multiBodySyncData.RootPoint.position;
            transform.rotation = multiBodySyncData.HeadPoint.rotation;
            if(multiHandsSyncData != null)
            {
                multiAvatar.handsData = multiHandsSyncData;
            }
        }
    }
}
