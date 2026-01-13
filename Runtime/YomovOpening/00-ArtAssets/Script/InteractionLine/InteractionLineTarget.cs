using UnityEngine;
using UnityEngine.Serialization;

public class InteractionLineTarget : MonoBehaviour
{
    public bool used;
    public InteractionLineIDCreate idCreate;
    [HideInInspector] public int id;

    private void Start()
    {
        id = idCreate.id;
        if (null != InteractionLineManager.Instance)
        {
            InteractionLineManager.Instance.targets.Add(this);//注册到管理类上
        }
    }

    private void OnDisable()
    {
        if (null != InteractionLineManager.Instance)
        {
            InteractionLineManager.Instance.targets.Remove(this);//移除注册    
        }
    }
}
