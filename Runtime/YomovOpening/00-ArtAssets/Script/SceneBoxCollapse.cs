using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 处理片头场景坍塌效果
/// </summary>
public class SceneBoxCollapse : MonoBehaviour
{
    [SerializeField] private float speed = 100;
    //[SerializeField] private float minY = -2000;
    [SerializeField] private float collapseInterval = 0.005f;
    public List<Transform> matchingObjects;
    private List<Transform> _collapseBox = new List<Transform>();

    private float _t;

    private void Update()
    {
        foreach (var box in _collapseBox)
        {
            box.position -= Vector3.up * (speed * Time.deltaTime);
        }

        if (_t < 0 && matchingObjects.Count > 0)
        {
            for (int i = 0; i < 10; i++)
            {
                int index = Random.Range(0, matchingObjects.Count);
                _collapseBox.Add(matchingObjects[index]);
                _t = collapseInterval;
                matchingObjects.RemoveAt(index);
            }
        }

        _t -= Time.deltaTime;
    }

    [ContextMenu("查找box")]
    void FindBox()
    {
        Debug.Log("开始查找");
        matchingObjects = new List<Transform>();

        // 获取场景中所有的GameObject
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>(false);

        foreach (GameObject obj in allObjects)
        {

            // 检查名称是否包含指定字符串，并且拥有MeshRenderer组件
            if (obj.name.Contains("VRSDK_p001_Cube_1x10"))
            {
                matchingObjects.Add(obj.transform);
            }
        }
    }
}
