using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;
using Yomov;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using YomovFramework;
using Yomov.DI;

namespace Yomov
{
    /// <summary>
    /// 片头管理器 - 负责片头玩家同步和播控指令处理
    /// </summary>
    public class YomovOpenManager : MonoSingleton<YomovOpenManager>, BridgeClient.IContentSyncHandler
    {
        private BridgeClient _client;
        private object _lock = new object();

        public GameObject playerPrefab;

        private ConcurrentDictionary<string,DateTime> _deleteContentPlayerTimeDic = new();
        private ConcurrentDictionary<string,OpenPlayer> playerObjectDic = new();
        private ConcurrentDictionary<string, SyncTeamData> _teamDataDic = new ();
        //保存玩家id,玩家数据
        private ConcurrentDictionary<string, SyncPlayerData> _playerDataDic = new ();

        private List<string> _teamPlayerDic = new();

        private SyncContentData syncContentData;
        
        /// <summary>
        /// 本地玩家
        /// </summary>
        public SingleAvatar singleAvatar;
        /// <summary>
        /// 本地玩家位置
        /// </summary>
        private static Vector3 localPlayerPos;
        private float _UpdateTime = 0;
        private VRAvatar.MultiBodySyncData _BodyData = new();
        private VRAvatar.MultiHandsSyncData _HandsData = new();

        public long contentID;
        public string contentName;
        public long teamOriginID;
        public string teamName;
        public long playerOriginID;
        public string playerNick;

        public Action OnStartGame;

        // 片头创建来源
        public class ContentSyncOtherData
        {
            public string source;
        }

        public ContentSyncOtherData contentSyncOtherData = new ContentSyncOtherData();

        // Start is called before the first frame update
        async void Start()
        {
            // 初始化BridgeClient
            if (_client == null)
            {
                lock (_lock)
                {
                    if (_client == null)
                    {
                        _client = BridgeClient.Instance;
                        _client.ContentSyncHandler = this;
                        // 这里可以设置默认的桥接服务器地址和端口
                        _client.Connect(CommandLineArgs.JsonData.bridgeServerIP, CommandLineArgs.JsonData.bridgeServerPort);
                    }
                }
            }

            contentID = CommandLineArgs.contentID;
            contentName = CommandLineArgs.contentName;
            teamOriginID = CommandLineArgs.teamOriginID;
            teamName = CommandLineArgs.teamName;
            playerOriginID = CommandLineArgs.playerOriginID;
            playerNick = CommandLineArgs.playerNick;

            Debug.Log($"片头接收参数 contentID: {contentID}, contentName: {contentName}, teamOriginID: {teamOriginID}, teamName: {teamName}, playerOriginID: {playerOriginID}, playerNick: {playerNick}");

            InitSyncData();

            _ = SyncData();
        }

        // Update is called once per frame
        void Update()
        {
            List<string> deleteContentPlayerTimeKeys = new List<string>();
            List<string> deletePlayerSyncKeys = new List<string>();
            foreach (var deleteContentPlayerTime in _deleteContentPlayerTimeDic)
            {
                if (DateTime.Now > deleteContentPlayerTime.Value)
                {
                    deleteContentPlayerTimeKeys.Add(deleteContentPlayerTime.Key);
                    foreach (var item in playerObjectDic.Where((pair) => pair.Value.contentId.ToString() == deleteContentPlayerTime.Key))
                    {
                        Debug.Log("删除片头玩家模型");
                        Debug.Log($"删除片头玩家模型 name: {item.Value.gameObject.name}");
                        Destroy(item.Value.gameObject);
                        deletePlayerSyncKeys.Add(item.Key);
                    }
                }
            }
            foreach (var key in deleteContentPlayerTimeKeys)
            {
                _deleteContentPlayerTimeDic.TryRemove(key, out _);
            }
            foreach (var key in deletePlayerSyncKeys)
            {
                playerObjectDic.TryRemove(key, out _);
            }

            GetSingleAvatarData();
        }


        /// <summary>
        /// 初始化同步数据
        /// </summary>
        private void InitSyncData(){
            //创建同步数据
            if (syncContentData == default && contentID != default && !string.IsNullOrEmpty(contentName))
            {
                lock (_lock)
                {
                    if (syncContentData == default)
                    {
                        contentSyncOtherData.source = "credits";
                        Debug.Log($"片头初始化同步数据 contentSyncOtherData.source: {contentSyncOtherData.source}");
                        syncContentData = new SyncContentData()
                        {
                            ID = contentID.ToString(),
                            ContentName = contentName,
                            JsonData = JsonTool.SerializeObject(contentSyncOtherData)
                        };
                    }
                }
            }

            //创建队伍数据
            if (syncContentData != default && teamOriginID != default && !string.IsNullOrEmpty(teamName))
            {
                if (syncContentData.Teams.FindIndex((team) => team.ID == teamOriginID.ToString()) == -1)
                {
                    lock (_lock)
                    {
                        var syncTeamData = new SyncTeamData()
                        {
                            ID = teamOriginID.ToString(),
                            TeamName = teamName,
                            ContentID = contentID.ToString(),
                            JsonData = "{}",
                            Players = {  },
                            CurArea = "",
                            CurStage = "",
                            SpanTime = 0,
                        };
                        syncContentData.Teams.Add(syncTeamData);
                        _teamDataDic.TryAdd(teamOriginID.ToString(),syncTeamData);
                    }
                }
            }

            //创建玩家数据 
            if (_teamDataDic.TryGetValue(teamOriginID.ToString(),out var teamData) && playerOriginID != default)
            {
                if (teamData.Players.FindIndex((player) => player.ID == playerOriginID.ToString()) == -1)
                {
                    lock (_lock)
                    {
                        var syncPlayerData = new SyncPlayerData()
                        {
                            ID = playerOriginID.ToString(),
                            PlayerNick = playerNick,
                            TeamName = teamData.TeamName,
                            ContentID = contentID.ToString(),
                            JsonData = "{}",
                            Pos = new FVector3(),
                            Rotation = new FVector4(),
                            PrefabName = "",
                        };
                        teamData.Players.Add(syncPlayerData);
                        _playerDataDic.TryAdd(playerOriginID.ToString(),syncPlayerData);
                    }
                }
            }

            _teamPlayerDic.Add(playerOriginID.ToString());
        }

        /// <summary>
        /// 获取单人模式数据
        /// </summary>
        private void GetSingleAvatarData(){
            if (singleAvatar != null)
            {
                _UpdateTime += Time.deltaTime;
                localPlayerPos = singleAvatar.avatarSyncPointData.RootPoint.position;
                if (0.1f < _UpdateTime)
                {
                    _UpdateTime = 0;
                    _BodyData.SetData(singleAvatar.avatarSyncPointData);
                    SetPlayerTransform(playerOriginID.ToString(), _BodyData.RootPoint.position+_BodyData.HeadPoint.position, _BodyData.HeadPoint.rotation*_BodyData.RootPoint.rotation);

                    _HandsData.SetData(singleAvatar.avatarSyncPointData);
                    SetPlayerHandData(playerOriginID.ToString(), _HandsData, _BodyData.RootPoint.rotation);
                }
            }
            else
            {
                singleAvatar = FindObjectOfType<SingleAvatar>();
            }
        }

        /// <summary>
        /// 同步数据
        /// </summary>
        /// <returns></returns>
        async Task SyncData()
        {
            // 获取取消令牌
            var cancellationToken = CancellationToken.None;
            var iCancellationToken = DIConfigManager.Instance.UnityAsyncOperations.GetCancellationTokenOnDestroy(this.gameObject);
            if (iCancellationToken is UniTaskCancellationToken uniTaskToken)
            {
                cancellationToken = uniTaskToken.Token;
            }

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (syncContentData != default&&syncContentData.Teams.Count>0)
                {
                    //修改时间
                    foreach (var teamData in syncContentData.Teams)
                    {
                        teamData.SpanTime += 100;
                        foreach (var playerData in teamData.Players)
                        {
                            playerData.JsonData = JsonTool.SerializeObject(playerData.PlayerJsonData);
                        }
                    }
                    _client.SendData(500, syncContentData); // 通过接口调用
                }
                await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
            }
        }

        /// <summary>
        /// 设置玩家位置和旋转
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="pos"></param>
        /// <param name="rotation"></param>
        public void SetPlayerTransform(string playerId,Vector3 pos,Quaternion rotation)
        {
            if (_playerDataDic.TryGetValue(playerId,out var playerData))
            {
                playerData.Pos = new FVector3()
                {
                    x = pos.x,
                    y = pos.y,
                    z = pos.z,
                };
                playerData.Rotation = new FVector4()
                {
                    x = rotation.x,
                    y = rotation.y,
                    z = rotation.z,
                    w = rotation.w,
                };
            }
        }

        /// <summary>
        /// 设置玩家手部数据
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="handsSyncData"></param>
        /// <param name="rootRotation"></param>
        public void SetPlayerHandData(string playerId,VRAvatar.MultiHandsSyncData handsSyncData,Quaternion rootRotation)
        {
            if (_playerDataDic.TryGetValue(playerId,out var playerData))
            {
                playerData.PlayerJsonData.LeftHandPos = (rootRotation*handsSyncData.LeftHandPoint.position).ToFVector3();
                playerData.PlayerJsonData.LeftHandRotation = (rootRotation*handsSyncData.LeftHandPoint.rotation).ToFVector4();
                playerData.PlayerJsonData.RightHandPos = (rootRotation*handsSyncData.RightHandPoint.position).ToFVector3();
                playerData.PlayerJsonData.RightHandRotation = (rootRotation*handsSyncData.RightHandPoint.rotation).ToFVector4();
                playerData.PlayerJsonData.LeftHandISTracking = handsSyncData.LeftHandISTracking;
                playerData.PlayerJsonData.RightHandISTracking = handsSyncData.RightHandISTracking;
            }
        }
        
        /// <summary>
        /// 设置队伍关卡和区域
        /// </summary>
        /// <param name="teamId"></param>
        public void SetTeamStageAndArea(string teamId)
        {
            if (_teamDataDic.TryGetValue(teamId,out var teamData))
            {
                teamData.CurStage = "YomovOpening_Act Act";
                teamData.CurArea = "YomovOpening_Act Plot";
            }
        }

        public int GetTeamPlayerCount()
        {
            return _teamPlayerDic.Count;
        }
        
        #region BridgeClient.IContentSyncHandler 实现

        /// <summary>
        /// 同步内容数据
        /// </summary>
        /// <param name="data"></param>
        public void HandleSyncContentData(SyncContentData data)
        {
            // 处理同步内容数据的逻辑
            ReceiveSyncContentData(data);
        }

        /// <summary>
        /// 同步播控指令
        /// </summary>
        /// <param name="data"></param>
        public void HandleSyncContentControlData(SyncContentControlData data)
        {
            // 处理同步播控指令的逻辑
            Debug.Log($"YomovOpenManager 收到同步播控指令: {data.cmd}");
            ReceiveSyncCommand(data);
        }

      
        /// <summary>
        /// 同步内容数据
        /// </summary>
        /// <param name="syncData"></param>
        public void ReceiveSyncContentData(SyncContentData syncData)
        {
            // Debug.Log("syncData: " + JsonTool.SerializeObject(syncData));
            _deleteContentPlayerTimeDic.AddOrUpdate(syncData.ID,DateTime.Now.AddSeconds(5),(s, time) => DateTime.Now.AddSeconds(5));

            long.TryParse(syncData.ID, out var syncContentId);
            
            // 处理 JsonData 可能为空或 {} 的情况
            ContentSyncOtherData _contentSyncOtherData = null;
            string _source = "";
            // Debug.Log($"片头接收数据 syncData.JsonData: {syncData.JsonData}");
            if (!string.IsNullOrEmpty(syncData.JsonData) && syncData.JsonData != "{}")
            {
                try
                {
                    _contentSyncOtherData = JsonTool.DeserializeObject<ContentSyncOtherData>(syncData.JsonData);
                    _source = _contentSyncOtherData.source;
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"片头解析桥接内容失败: {e.Message}");
                }
            }
            // Debug.Log($"片头接收来源 syncContentId: {syncContentId} _source: {_source}");
            
            //如果playerObjectDic中没有玩家信息，则创建玩家信息，并添加到playerObjectDic。有则更新玩家信息
            foreach (var teamData in syncData.Teams)
            {
                long.TryParse(teamData.ID, out var teamId);
                foreach (var playerData in teamData.Players)
                {
                    // 如果是同队伍,且是同个玩家,则跳过
                    if(teamId == teamOriginID && playerData.ID == playerOriginID.ToString()){
                        // Debug.Log($"同队伍,同个玩家,跳过: {playerData.ID}");
                        continue;
                    }

                    // 如果是同队伍，不同内容ID，则跳过
                    if(teamId == teamOriginID && syncContentId != contentID){
                        // Debug.Log($"片头同步数据 同队伍,不同内容ID,跳过: {playerData.ID} ,teamOriginID:{teamOriginID} ,syncContentId:{syncContentId} contentID:{contentID}");
                        continue;
                    }

                    if (!playerObjectDic.TryGetValue(playerData.ID, out var openPlayer))
                    {
                        openPlayer = Instantiate(playerPrefab).GetComponent<OpenPlayer>();
                        playerObjectDic.TryAdd(playerData.ID, openPlayer);

                        
                        openPlayer.playerOriginId = long.Parse(playerData.ID);
                        openPlayer.teamId = teamId; 
                        openPlayer.contentId = syncContentId;
                        openPlayer.nickname = playerData.PlayerNick;
                        openPlayer.source = _source;
                        Debug.Log($"片头创建玩家{playerData.ID} 内容{syncContentId}  队伍{teamId} 来源{_source}");
                    }


                    if(openPlayer.source == "" && _source == "credits")
                    {
                        // 如果片头玩家来源为空，且同步数据来源为片头，则设置片头玩家内容为片头的内容ID
                        // Debug.Log("设置片头内容为片头的内容ID");
                        openPlayer.contentId = syncContentId;
                    }
                    
                    // Debug.Log($"片头玩家{playerData.ID} 内容{syncContentId}  队伍{teamId} 来源{_source}");

                    // 如果玩家不在_teamPlayerDic中，且玩家属于当前队伍，则添加到_teamPlayerDic
                    if(!_teamPlayerDic.Contains(playerData.ID) && teamId == teamOriginID){
                        _teamPlayerDic.Add(playerData.ID);
                    }
                    
                    openPlayer.transform.position = playerData.Pos.ToVector3();
                    openPlayer.transform.rotation = playerData.Rotation.ToQuaternion();
                    // Debug.Log($"位置同步片头玩家{playerData.ID} 位置{openPlayer.transform.position} 旋转{openPlayer.transform.rotation}");
                    openPlayer.multiBodySyncData = new VRAvatar.MultiBodySyncData()
                    {
                        HeadPoint = new ()
                        {
                            position = new Vector3(0, playerData.Pos.y<0.2f?1.6f:playerData.Pos.y, 0),
                            rotation = openPlayer.transform.rotation,
                        },
                        RootPoint = new()
                        {
                            position = new Vector3(playerData.Pos.x, 0, playerData.Pos.z),
                            rotation = Quaternion.identity
                        },
                    };
                    
                    SyncPlayerJsonData data = JsonTool.DeserializeObject<SyncPlayerJsonData>(playerData.JsonData);
                    if (data != null && (data.LeftHandISTracking || data.RightHandISTracking))
                    {
                        openPlayer.multiHandsSyncData = new VRAvatar.MultiHandsSyncData()
                        {
                            LeftHandPoint = new()
                            {
                                position = data.LeftHandPos.ToVector3(),
                                rotation = data.LeftHandRotation.ToQuaternion(),
                            },
                            RightHandPoint = new()
                            {
                                position = data.RightHandPos.ToVector3(),
                                rotation = data.RightHandRotation.ToQuaternion(),
                            },
                            LeftHandISTracking = data.LeftHandISTracking,
                            RightHandISTracking = data.RightHandISTracking,
                        };
                    }
                }
            }
        }

        /// <summary>
        /// 接收桥接服务器播控指令
        /// </summary>
        public void ReceiveSyncCommand(SyncContentControlData controlData)
        {
            if (_teamDataDic.TryGetValue(controlData.TeamID,out var teamData))
            {
                int cmd = controlData.cmd;
                switch ((ContentControlType)cmd)
                {
                    case ContentControlType.Pause:
                        break;
                    case ContentControlType.Resume:
                        break;
                    case ContentControlType.Seek:
                        break;
                    case ContentControlType.Exit:
                        break;
                    case ContentControlType.Start:
                        SetTeamStageAndArea(controlData.TeamID);
                        OnStartGame?.Invoke();
                        break;
                    case ContentControlType.SetHeight:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        #endregion
    }
}
