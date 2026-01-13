using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// 随机移动对象位置YAxis
/// </summary>
public class PositionWorldSinYAxis : MonoBehaviour
{
    [SerializeField] private Transform[] objArray;
    [SerializeField] private float frequency = 1;
    [SerializeField] private float amplitude = 1;
    [SerializeField] private float speed = 1;

    private Vector3[] _initialPosition;
    [SerializeField] private bool sourceLocationAdd;

    private void OnEnable()
    {
        _initialPosition = new Vector3 [objArray.Length];
        for (int i = 0; i < objArray.Length; i++)
        {
            _initialPosition[i] = objArray[i].position;
        }
    }

    void Update()
    {
        for (var index = 0; index < objArray.Length; index++)
        {
            if (sourceLocationAdd)
            {
                objArray[index].position = new Vector3(_initialPosition[index].x, math.sin(_initialPosition[index].z*frequency + Time.time * speed) * amplitude+_initialPosition[index].y, _initialPosition[index].z);
            }
            else
            {
                objArray[index].position = new Vector3(_initialPosition[index].x, math.sin(_initialPosition[index].z*frequency + Time.time * speed) * amplitude, _initialPosition[index].z);
            }
            
        }
    }
}
