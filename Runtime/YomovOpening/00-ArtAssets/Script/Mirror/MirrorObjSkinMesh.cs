using UnityEngine;

/// <summary>
/// 当对象添加该组件时
/// 1.会生成一个与其SkinMeshRender相同的对象
/// 2.并基于Mirror进行Transform
/// 3.给mirror对象添加一个AvatarSwitch组件
/// </summary>
public class MirrorObjSkinMesh : MonoBehaviour
{
    public MirrorObjManager mirrorObjManager;
    private bool _initialized;

    public Material colorMask0;
    private const int MirrorLayer = 30;

    //Skin对象的完整复制,包括骨骼
    [Tooltip("此处输入的是蒙皮网格的父物体,需要包含骨骼")] public GameObject skinGameObject;
    private Transform[] _skinGameObjectBones;
    private Transform _mirror;
    public GameObject _objMirror;
    private Transform[] _mirrorSkinGameObjectBones;

    public bool isSingleAvatar;
    private void CopySkinMeshObj(GameObject originalSkinGameObject)
    {
        _objMirror = Instantiate(originalSkinGameObject);
        // Debug.LogError("镜像对象创建成功:"+gameObject.GetInstanceID());
        //遍历该对象的所有子物体,移除处理SkinMeshRenderer以外的所有组件
        RemoveAllComponentsExceptSkinnedMeshRenderer(_objMirror);
        // 递归处理所有子物体
        RemoveAllComponentsExceptSkinnedMeshRenderer(_objMirror.transform);
    }


    void RemoveAllComponentsExceptSkinnedMeshRenderer(GameObject obj)
    {
        // 获取当前GameObject上的所有组件
        Component[] components = obj.GetComponents<Component>();
        foreach (Component component in components)
        {
            // 检查是否是SkinnedMeshRenderer，如果不是则移除
            if (!(component is Transform) & !(component is Renderer) & !(component is ParticleSystem) &
                !(component is MeshFilter))
            {
                Destroy(component);
            }
            else if (component is SkinnedMeshRenderer meshRenderer)
            {
                //获取镜像物体的Bone引用
                _mirrorSkinGameObjectBones = meshRenderer.bones;
                meshRenderer.gameObject.layer = MirrorLayer;
                meshRenderer.enabled = true;
            }
            else
            {
                component.gameObject.layer = MirrorLayer;
            }
        }
    }

    void RemoveAllComponentsExceptSkinnedMeshRenderer(Transform parent)
    {
        // 遍历每个子物体
        foreach (Transform child in parent)
        {
            // 递归处理子物体
            RemoveAllComponentsExceptSkinnedMeshRenderer(child);
            // 移除当前子物体的所有无关组件
            RemoveAllComponentsExceptSkinnedMeshRenderer(child.gameObject);
        }
    }

    private void Start()
    {
        FindMirrorManager();
    }

    private void FindMirrorManager()
    {
        mirrorObjManager = FindObjectOfType<MirrorObjManager>();
        if (mirrorObjManager)
        {
            if (!mirrorObjManager.mirrorObjs.Contains(this))
            {
                mirrorObjManager.mirrorObjs.Add(this);
                Init();
            }
        }

    }

    public void Init()
    {
        _mirror = mirrorObjManager.mirrorRoot;
        CopySkinMeshObj(skinGameObject);
        SkinnedMeshRenderer skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        if (skinnedMeshRenderer != null)
        {
            _skinGameObjectBones = skinnedMeshRenderer.bones;
            if (colorMask0&&isSingleAvatar)
            {
                skinnedMeshRenderer.material = colorMask0;
            }
        }

        _initialized = true;
        SyncTransform();
        SpawnFX(_objMirror.transform,skinGameObject.transform);
    }



    private void Update()
    {
        if (!_initialized) return;
        SyncTransform();
    }

    private void SyncTransform()
    {
        if (!_mirror)
        {
            return;
        }
        MirrorPosition(skinGameObject.transform,_objMirror.transform);
        MirrorTransform(_skinGameObjectBones[0], _mirrorSkinGameObjectBones[0]);
        
        for (int i = 1; i < _mirrorSkinGameObjectBones.Length - 1; i++)
        {
            _mirrorSkinGameObjectBones[i].localPosition = _skinGameObjectBones[i].localPosition;
            _mirrorSkinGameObjectBones[i].localRotation = _skinGameObjectBones[i].localRotation;
            _mirrorSkinGameObjectBones[i].localScale = _skinGameObjectBones[i].localScale;
        }
    }

    private void MirrorTransform(Transform originTransform, Transform mirrorTransform)
    {
        Vector3 objMirrorLocal = _mirror.InverseTransformPoint(originTransform.position);
        mirrorTransform.position =
            _mirror.TransformPoint(new Vector3(objMirrorLocal.x, objMirrorLocal.y, -objMirrorLocal.z));

        // 镜像旋转
        Quaternion localRot = Quaternion.Inverse(_mirror.rotation) * originTransform.rotation;
        Matrix4x4 localRotMatrix = Matrix4x4.Rotate(localRot);
        Matrix4x4 mirrorMatrix = Matrix4x4.Scale(new Vector3(1, 1, -1));
        Matrix4x4 mirroredRotMatrix = mirrorMatrix * localRotMatrix * mirrorMatrix;
        Quaternion mirroredLocalRot = mirroredRotMatrix.rotation;
        mirrorTransform.rotation = _mirror.rotation * mirroredLocalRot;

        // 镜像缩放
        Vector3 localScale = originTransform.localScale;
        mirrorTransform.localScale = new Vector3(localScale.x, localScale.y, -localScale.z);
    }
    
    private void MirrorPosition(Transform originTransform, Transform mirrorTransform)
    {
        Vector3 objMirrorLocal = _mirror.InverseTransformPoint(originTransform.position);
        mirrorTransform.position =
            _mirror.TransformPoint(new Vector3(objMirrorLocal.x, objMirrorLocal.y, -objMirrorLocal.z));
    }

    private void SpawnFX(Transform mirrorTransform, Transform originTransform)
    {
        if (isSingleAvatar)
        {
            SpawnFX(mirrorTransform);
        }
        else
        {
            SpawnFX(mirrorTransform);
            SpawnFX(originTransform);
        }
    }

    private void SpawnFX(Transform mirrorTransform)
    {
        GameObject fx = Instantiate(mirrorObjManager.switchFX,mirrorTransform);
        fx.transform.localPosition = Vector3.zero;
        fx.transform.localRotation = Quaternion.identity;
    }

    private void OnDestroy()
    {
        Destroy(_objMirror);
    }
}
  