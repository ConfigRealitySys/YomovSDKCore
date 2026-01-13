using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yomov
{
    public class OpenPlotTrigger : MonoBehaviour
    {
        [SerializeField]
        private List<int> _enteredInstanceIds = new List<int>();

        private GameObject _tipObj;

        private InitBoundOnStart _initBoundOnStart;

        public void SetInitBoundOnStart(InitBoundOnStart initBoundOnStart)
        {
            _initBoundOnStart = initBoundOnStart;
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"StartPlotTrigger 进入:{other.name}");

            if (other.CompareTag("TeamPlayer") || (other.CompareTag("SinglePlayer") && CommandLineArgs.JsonData.openingType != "Full"))
            {
                Debug.Log("StartPlotTrigger 进入: TeamPlayer or SinglePlayer");
                int instanceId = other.GetInstanceID();
                if (_enteredInstanceIds.Contains(instanceId))
                {
                    return;
                }
                _enteredInstanceIds.Add(instanceId);
                
                CheckPlayerInPlot();
            }
        }

        private void CheckPlayerInPlot()
        {
            if(YomovOpenManager.Instance.GetTeamPlayerCount() == _enteredInstanceIds.Count)
            {
                Debug.Log("所有玩家都在Plot内");
                _initBoundOnStart.TeamEnterBoundary();
                // OpenActManager.Instance.ApplicationQuit();
            }
            else
            {
                Debug.Log("同队玩家不在Plot内,同队玩家人数: " + YomovOpenManager.Instance.GetTeamPlayerCount() + ",进入Plot的玩家人数: " + _enteredInstanceIds.Count);
            }
        }

        public void ShowStartPlotTip(Vector3 point)
        {
            var tipPrefab = Resources.Load<GameObject>("StartPlotTip");
            _tipObj = Instantiate(tipPrefab);
            _tipObj.transform.position = new Vector3(point.x, 2, point.z);
        }

        public void HideStartPlotTip()
        {
            if(_tipObj != null)
            {
                Destroy(_tipObj);
            }
        }

    }
}
