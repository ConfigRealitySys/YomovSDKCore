using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using Yomov;
using System.Collections;

/// <summary>
/// 在运行时生成边界Mesh并正确赋值给需要的组件
/// </summary>
//[RequireComponent(typeof(BoundaryMeshGenerator))]
public class YomovOpeningBoundaryEducation : MonoBehaviour
{
    private static readonly int Alpha = Shader.PropertyToID("_Alpha");
    [SerializeField] private Material material;
    [SerializeField] private float meshHeight = 3f;
    public List<Vector2> convexHull = new();
    [Range(0, 1)] [SerializeField] private float alpha = 1;
    private MeshRenderer meshRenderer;
    private MeshFilter encircleMeshFilter;
    public InitBoundOnStart _initBoundOnStart;

    private Coroutine _updateBoundaryCoroutine;

    private GameObject boundaryObject;

    private bool isFinish = false;

    private void Start()
    {
        if(CommandLineArgs.JsonData.openingType != "Full" && _initBoundOnStart != null)
        {
            GeneratorBoundary(_initBoundOnStart.points.Select(v3 => new Vector2(v3.x, v3.z)).ToList());
        }else{
            GeneratorBoundary(convexHull);
        }
    }

    /// <summary>
    /// 生成边界
    /// </summary>
    /// <param name="points"></param>
    public void GeneratorBoundary(List<Vector2> points)
    {
        boundaryObject = new GameObject();
        // initBoundOnStart.gameObject.transform
        if(CommandLineArgs.JsonData.openingType != "Full" && _initBoundOnStart != null){
            boundaryObject.transform.SetParent(_initBoundOnStart.gameObject.transform);
        }else{
            boundaryObject.transform.SetParent(transform);
        }
        boundaryObject.transform.localPosition = Vector3.zero;
        boundaryObject.transform.localRotation = Quaternion.identity;
        boundaryObject.layer = LayerMask.NameToLayer("Boundary");
        convexHull = points;
      

         // 停止之前的更新协程（如果有）
        if (_updateBoundaryCoroutine != null)
        {
            StopCoroutine(_updateBoundaryCoroutine);
        }
        // 使用协程实现无闪烁更新
        _updateBoundaryCoroutine = StartCoroutine(UpdateBoundaryCoroutine());

    }

    /// <summary>
    /// 无闪烁更新边界的协程
    /// </summary>
    private IEnumerator UpdateBoundaryCoroutine()
    {
        meshRenderer = boundaryObject.AddComponent<MeshRenderer>();
        encircleMeshFilter = boundaryObject.AddComponent<MeshFilter>();

        meshRenderer.material = material;
       
        // 步骤1: 立即设置 Alpha 为 0（完全透明）
        if (meshRenderer != null && meshRenderer.material != null)
        {
            meshRenderer.material.SetFloat(Alpha, 0f);
        }
        
        // 步骤2: 等待一帧，确保透明状态已经渲染
        yield return null;
        
        // 步骤3: 更新 Mesh（此时对玩家不可见）
        Mesh mesh = MeshGenerator.GenerateMesh(convexHull.ToArray(), meshHeight);
        encircleMeshFilter.mesh = mesh;
        
        // 步骤6: 等待一帧，确保新 Mesh 和材质已加载完成
        yield return null;
        
        _updateBoundaryCoroutine = null;

        isFinish = true;
    }
    
    
    private void Update()
    {
        if(isFinish)
        {
            meshRenderer.material.SetFloat(Alpha, alpha);
        }
    }
}