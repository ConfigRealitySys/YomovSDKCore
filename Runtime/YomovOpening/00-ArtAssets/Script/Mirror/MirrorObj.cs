using UnityEngine;

/// <summary>
/// 当对象添加该组件时
/// 1.会生成一个与其MeshRender对象相同的对象(遍历子Render)
/// 2.并基于Mirror进行Transform
/// </summary>
public class MirrorObj : MonoBehaviour
{
    [SerializeField] private Transform mirror;
    private Transform _objMirror;
    private void Start()
    {
        _objMirror = new GameObject(name+"_Mirror").transform;
        _objMirror.gameObject.AddComponent<MeshFilter>().mesh = GetComponent<MeshFilter>().mesh;
        _objMirror.gameObject.AddComponent<MeshRenderer>().materials = GetComponent<MeshRenderer>().materials;
        _objMirror.gameObject.layer = 30;
    }

    private void Update()
    {
        // 镜像位置
        Vector3 objMirrorLocal = mirror.InverseTransformPoint(transform.position);
        _objMirror.position = mirror.TransformPoint(new Vector3(objMirrorLocal.x, objMirrorLocal.y, -objMirrorLocal.z));

        // 镜像旋转
        Quaternion localRot = Quaternion.Inverse(mirror.rotation) * transform.rotation;
        Matrix4x4 localRotMatrix = Matrix4x4.Rotate(localRot);
        Matrix4x4 mirrorMatrix = Matrix4x4.Scale(new Vector3(1, 1, -1));
        Matrix4x4 mirroredRotMatrix = mirrorMatrix * localRotMatrix * mirrorMatrix;
        Quaternion mirroredLocalRot = mirroredRotMatrix.rotation;
        _objMirror.rotation = mirror.rotation * mirroredLocalRot;

        // 镜像缩放
        Vector3 localScale = transform.localScale;
        _objMirror.localScale = new Vector3(localScale.x, localScale.y, -localScale.z);
    }
}
  