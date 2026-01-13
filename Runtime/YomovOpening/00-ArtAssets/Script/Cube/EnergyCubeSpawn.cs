using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnergyCubeSpawn : MonoBehaviour
{
    public GameObject energyCube;
    public Vector2 xAxisRange = new Vector2(-1,1);
    public Vector2 yAxisRange = new Vector2(-1,1);
    public Vector2 zAxisRange = new Vector2(-1,1);
    private List<GameObject> _objs = new List<GameObject>();
    public float delayHiddenTime = 20;
    private void Awake()
    {
        for (int i = 0; i < 20; i++)
        { 
            GameObject obj = Instantiate(energyCube,transform);
            obj.transform.position =
                new Vector3(transform.position.x+Random.Range(xAxisRange.x,xAxisRange.y),
                    transform.position.y+Random.Range(yAxisRange.x,yAxisRange.y), 
                    transform.position.z + Random.Range(zAxisRange.x,zAxisRange.y));
            _objs.Add(obj);
        } 
    }

    private void Update()
    {
        delayHiddenTime -= Time.deltaTime;
        if (delayHiddenTime<0)
        {
            foreach (var obj in _objs)
            {
                obj.transform.localScale *= 0.95f;
            }
        }

        if (delayHiddenTime<-5)
        {
            Destroy(gameObject);
        }
    }
}

    
