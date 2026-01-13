using UnityEngine;

/// <summary>
/// 转换雾颜色
/// </summary>
public class FogColorTransition : MonoBehaviour
{
    public Color startColor = Color.gray;
    public Color endColor = Color.blue;
    public float duration = 5.0f;
    
    private float timer = 0f;
    
    void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = startColor;
    }
    
    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);
        RenderSettings.fogColor = Color.Lerp(startColor, endColor, t);
    }
}