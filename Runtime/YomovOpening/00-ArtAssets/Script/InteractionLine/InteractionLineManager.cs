using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生成Line,并给Line分配Target
/// </summary>
public class InteractionLineManager : MonoBehaviour
{
    private static InteractionLineManager _instance;
    public GameObject linePrefab;
    public bool start;

    public static InteractionLineManager Instance => _instance;

    private InteractionLineManager()
    {
        _instance = this;
    }

    public List<InteractionLineTarget> targets = new List<InteractionLineTarget>();

    public float maxDistance = 2f;

    private void Update()
    {
        if (start)
        {
            GroupInteractionLineTargets(targets);
        }
    }
    
    void GroupInteractionLineTargets(List<InteractionLineTarget> targets1)
    {
        foreach (var target in targets1)
        {
            if (target.used)
                continue;

            InteractionLineTarget closestTarget = null;
            float closestDistance = float.MaxValue;

            foreach (var otherTarget in targets1)
            {
                if (otherTarget == target || otherTarget.used || otherTarget.id == target.id)
                    continue;

                float distance = Vector3.Distance(target.transform.position, otherTarget.transform.position);
                if (distance < maxDistance && distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = otherTarget;
                }
            }

            if (closestTarget != null)
            {
                // Group the target and closestTarget
                target.used = true;
                closestTarget.used = true;
                InteractionLineRender line =  Instantiate(linePrefab).GetComponent<InteractionLineRender>();
                line.target1 = target;
                line.target2 = closestTarget;
                // For demonstration purposes, you can log or store the group
                //Debug.Log($"Grouped Target {target.id} with Target {closestTarget.id}");
            }
        }
    }
}
