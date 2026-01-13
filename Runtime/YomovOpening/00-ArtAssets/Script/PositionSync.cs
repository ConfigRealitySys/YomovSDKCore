using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// 同步点位置,有优先级
/// </summary>
public class PositionSync : MonoBehaviour
{
    public bool l;
    public Transform target;
    public bool lowPriority;
    private void Start()
    {
        FindTarget();
    }

    private void FindTarget()
    {
        if (target!=null) return;
        if (SceneManager.GetActiveScene().name == "YomovOpening")
        {
            var go = l ? GameObject.FindGameObjectWithTag("LHand_Target") : GameObject.FindGameObjectWithTag("RHand_Target");
            if (go != null)
            {
                target = go.transform;
            }
        }
    }

    private void Update()
    {
        FindTarget();
        if (lowPriority && target)
        {
            target.position = transform.position;
        }
    }

    private void LateUpdate()
    {
        if (!lowPriority && target)
        {
            target.position = transform.position;
        }
    }
}
