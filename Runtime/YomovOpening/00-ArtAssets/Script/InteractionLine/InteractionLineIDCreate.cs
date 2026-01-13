using UnityEngine;

public class InteractionLineIDCreate : MonoBehaviour
{
    public int id;

    private void Awake()
    {
        id  = Random.Range(0,int.MaxValue);
    }
}
