using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Yomov;

public class MirrorObjManager : MonoBehaviour
{
    [HideInInspector]public List<MirrorObjSkinMesh> mirrorObjs = new List<MirrorObjSkinMesh>();

    public event UnityAction OnSwitchAvatar;
    public Transform mirrorRoot;
    public GameObject switchFX;
    private void Start()
    {
        FindMirrorObj();
        InitMirrorObj();
    }

    private void InitMirrorObj()
    {
        foreach (var mirrorObj in mirrorObjs)
        {
            mirrorObj.mirrorObjManager = this;
            mirrorObj.Init();
        }
    }

    private void FindMirrorObj()
    {
        mirrorObjs = FindObjectsOfType<MirrorObjSkinMesh>().ToList();
    }
    [ContextMenu("SwitchAvatar")]
    public void SwitchAvatar()
    {
        OnSwitchAvatar?.Invoke();
    }

}
