//using Unity.XR.PXR;
using UnityEngine;

/// <summary>
/// 教学场景中切换MR使用,但是现阶段的SDK不支持切换MR,等待后续更新
/// </summary>
public class ControlMrc : MonoBehaviour
{
    public void OpenMrcFunc()
    {
        //Camera.main.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
        //Camera.main.clearFlags = CameraClearFlags.SolidColor;
        //Camera.main.backgroundColor = new Color(0, 0, 0, 0);
        //PXR_Manager.EnableVideoSeeThrough = true;
        //RenderSettings.fog = false;
        Debug.Log("开启AR");
    }

    public void CloseMrcFunc()
    {
        //Camera.main.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
        //Camera.main.backgroundColor = new Color(0, 0, 0, 0);
        //PXR_Manager.EnableVideoSeeThrough = false;
        //RenderSettings.fog = true;
        Debug.Log("关闭AR");
    }

    private void Start()
    {
        OpenMrcFunc();
    }
}
