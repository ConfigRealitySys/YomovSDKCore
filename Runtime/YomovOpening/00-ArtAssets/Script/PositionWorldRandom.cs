using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// 随机移动对象位置
/// </summary>
public class PositionWorldRandom : MonoBehaviour
{
    [SerializeField] private Transform[] objArray;
    [SerializeField] private float frequency = 1;
    [SerializeField] private float amplitude = 1;
    [SerializeField] private float speed = 1;

    private Vector3[] _initialPosition;
    private Vector3[] _initialWorldPosition;

    private void Start()
    {
        _initialPosition = new Vector3 [objArray.Length];
        _initialWorldPosition = new Vector3[objArray.Length];
        for (int i = 0; i < objArray.Length; i++)
        {
            _initialPosition[i] = objArray[i].localPosition;
        }
        for (int i = 0; i < objArray.Length; i++)
        {
            _initialWorldPosition[i] = objArray[i].position;
        }
    }

    void Update()
    {
        for (var index = 0; index < objArray.Length; index++)
        {
            objArray[index].localPosition = new Vector3(
                math.sin(_initialWorldPosition[index].y * frequency + Time.time * speed) * amplitude +
                _initialPosition[index].x,
                math.sin(_initialWorldPosition[index].z * frequency + Time.time * speed) * amplitude +
                _initialPosition[index].y, 
                math.sin(_initialWorldPosition[index].x * frequency + Time.time * speed) * amplitude +
                _initialPosition[index].z);
        }
    }
}
