using UnityEngine;
using Yomov;

public class SingleAvatarMirrorSpawn : MonoBehaviour
{
    public GameObject singleAvatar;
    private GameObject _singleAvatarInstance;
    //生成SingleAvatar
    private void Start()
    {
        // FindObjectOfType<MirrorObjManager>().OnSwitchAvatar += SpawnAvatar;
        // SpawnAvatar(true);
    }

    private void SpawnAvatar()
    {
        SpawnAvatar(false);
    }

    private void SpawnAvatar(bool isSingleAvatar)
    {
        //销毁旧的Avatar
        if (_singleAvatarInstance != null)
        {
            Destroy(_singleAvatarInstance);
        }

        if (!isSingleAvatar)
        {
            foreach (var avatarConfig in YomovConfig.Instance.ConfigData.avatarConfigs)
            {
                if (avatarConfig.name == CommandLineArgs.JsonData.avatarSkinResourceName)
                {
                    singleAvatar = avatarConfig.model;
                }
            }
        }
        _singleAvatarInstance = Instantiate(singleAvatar);
        _singleAvatarInstance.GetComponent<MultiAvatar>().isSingleAvatar = true;
        _singleAvatarInstance.GetComponent<MirrorObjSkinMesh>().isSingleAvatar = true;
        RemoveAllComponentsExceptSkinnedMeshRenderer(_singleAvatarInstance.transform);
    }
    //销毁SingleAvatar

    private void OnDestroy()
    {
        Destroy(_singleAvatarInstance);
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
    void RemoveAllComponentsExceptSkinnedMeshRenderer(GameObject obj)
    {
        // 获取当前GameObject上的所有组件
        Component[] components = obj.GetComponents<Component>();
        foreach (Component component in components)
        {
            if ((component is InteractionLineTarget))
            {
                Destroy(component);
            }
        }
    }
    
}
