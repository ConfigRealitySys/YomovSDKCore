using System;
using UnityEngine;
using Yomov;

/// <summary>
/// 将Oraginal的位置移动到Target
/// </summary>
public class MoveToTarget : MonoBehaviour
{
    public Transform original;
    public Transform target;
    private InitBoundOnStart _initBound;

    private void Start()
    {
        _initBound = FindObjectOfType<InitBoundOnStart>();
    }

    private void Update()
    {
        target.position = target.parent.TransformPoint(_initBound.center);
        original.transform.position = target.position;
        original.transform.rotation = target.rotation;
    }
}
