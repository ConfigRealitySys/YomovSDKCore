using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Playables;

namespace Yomov
{
    public class CommonLoadScene : MonoBehaviour
    {
        //需要运营人员控制的TimeLine1
        public PlayableDirector timeLine;

        private bool isPlay = false;

        //需要隐藏的物体
        public GameObject hideObj;

        public GameObject PlotObj;

        public InitBoundOnStart initBoundOnStart;

        public void Start()
        {
            // 如果是片头模式，则自动播放TimeLine
            if(CoreConfigManager.Instance.isOpen){
                PlayTimeLine();
            }else{
                YomovClientManager.Instance.OnStartGame += StartGame;
            }
        }
        
        private void OnDestroy()
        {
            if(!CoreConfigManager.Instance.isOpen && YomovClientManager.Instance != null)
            {
                YomovClientManager.Instance.OnStartGame -= StartGame;
            }
        }

        private void StartGame()
        {
            PlayTimeLine();
        }

        //教学场景播放TimeLine1
        public void PlayTimeLine()
        {
            Debug.Log("PlayTimeLine");
            if (!isPlay)
            {
                timeLine.Play();
                if(hideObj != null)
                {
                    hideObj.SetActive(false);
                }
                isPlay = true;
            }
        }

        /// <summary>
        /// 隐藏PlotObj，Timeline控制
        /// </summary>
        public void HidePlotObj()
        {
            if(PlotObj != null)
            {
                PlotObj.SetActive(false);
            }
            if(initBoundOnStart != null && CoreConfigManager.Instance.isOpen)
            {
                OpenActManager.Instance.SetPlotTrigger(initBoundOnStart);
            }
        }

        public void ApplicationQuit()
        {
            if(CoreConfigManager.Instance.isOpen)
            {
                OpenActManager.Instance.ApplicationQuit();
            }
        }
    }
}