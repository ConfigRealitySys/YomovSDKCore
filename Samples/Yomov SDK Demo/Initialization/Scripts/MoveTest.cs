using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MoveDirection
{
    ZAxis,  // Z轴方向（前后）
    XAxis,  // X轴方向（左右）
    YAxis   // Y轴方向（上下）
}

public enum RotateDirection
{
    XAxis,  // 绕X轴旋转（俯仰）
    YAxis,  // 绕Y轴旋转（偏航）
    ZAxis   // 绕Z轴旋转（翻滚）
}

public class MoveTest : MonoBehaviour
{
    [Header("移动参数")]
    [Tooltip("延迟时间（秒），在开始移动前等待的时间")]
    public float delayTime = 0f;
    
    [Tooltip("移动时间（秒）")]
    public float moveTime = 60f;
    
    [Tooltip("移动速度（米/秒）")]
    public float moveSpeed = 0.5f;
    
    [Tooltip("移动方向")]
    public MoveDirection moveDirection = MoveDirection.ZAxis;
    
    [Header("旋转参数")]
    [Tooltip("旋转速度（度/秒），设置为0则不旋转")]
    public float rotateSpeed = 0f;
    
    [Tooltip("旋转轴")]
    public RotateDirection rotateDirection = RotateDirection.YAxis;
    
    private float elapsedTime = 0f;
    private bool isMoving = false;
    
    // Start is called before the first frame update
    void Start()
    {
        string directionText = moveDirection == MoveDirection.ZAxis ? "Z轴（前后）" : 
                              moveDirection == MoveDirection.XAxis ? "X轴（左右）" : "Y轴（上下）";
        string rotateText = rotateSpeed > 0f ? 
            $"，旋转速度{rotateSpeed}度/秒，旋转轴{GetRotateAxisText()}" : "，不旋转";
        
        if (delayTime > 0f)
        {
            Debug.Log($"MoveTest将在{delayTime}秒后开始：时间{moveTime}秒，速度{moveSpeed}米/秒，方向{directionText}{rotateText}");
            StartCoroutine(DelayedStart());
        }
        else
        {
            isMoving = true;
            Debug.Log($"MoveTest开始：时间{moveTime}秒，速度{moveSpeed}米/秒，方向{directionText}{rotateText}");
        }
    }
    
    /// <summary>
    /// 延迟开始移动的协程
    /// </summary>
    private IEnumerator DelayedStart()
    {
        yield return new WaitForSeconds(delayTime);
        isMoving = true;
        string directionText = moveDirection == MoveDirection.ZAxis ? "Z轴（前后）" : 
                              moveDirection == MoveDirection.XAxis ? "X轴（左右）" : "Y轴（上下）";
        string rotateText = rotateSpeed > 0f ? 
            $"，旋转速度{rotateSpeed}度/秒，旋转轴{GetRotateAxisText()}" : "，不旋转";
        Debug.Log($"MoveTest延迟结束，开始：时间{moveTime}秒，速度{moveSpeed}米/秒，方向{directionText}{rotateText}");
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (isMoving)
        {
            // 根据选择的方向移动
            Vector3 moveVector = GetMoveVector();
            transform.Translate(moveVector * moveSpeed * Time.deltaTime);
            
            // 旋转
            if (rotateSpeed > 0f)
            {
                Vector3 rotateAxis = GetRotateAxis();
                transform.Rotate(rotateAxis, rotateSpeed * Time.deltaTime, Space.Self);
            }
            
            // 累计时间
            elapsedTime += Time.deltaTime;
            
            // 检查是否达到移动时间
            if (elapsedTime >= moveTime)
            {
                isMoving = false;
                string directionText = moveDirection == MoveDirection.ZAxis ? "Z轴" : 
                                     moveDirection == MoveDirection.XAxis ? "X轴" : "Y轴";
                string rotateText = rotateSpeed > 0f ? 
                    $"，总旋转角度：{rotateSpeed * moveTime}度" : "";
                Debug.Log($"MoveTest完成，总移动距离：{moveSpeed * moveTime}米，移动方向：{directionText}{rotateText}");
                // Yomov.YomovManager.Instance.LoadNextPlot(true);
            }
        }
    }
    
    /// <summary>
    /// 根据选择的方向返回移动向量
    /// </summary>
    /// <returns>移动方向向量</returns>
    private Vector3 GetMoveVector()
    {
        switch (moveDirection)
        {
            case MoveDirection.ZAxis:
                return Vector3.forward;  // Z轴正方向
            case MoveDirection.XAxis:
                return Vector3.right;    // X轴正方向
            case MoveDirection.YAxis:
                return Vector3.up;    // Y轴正方向
            default:
                return Vector3.forward;  // 默认Z轴
        }
    }
    
    /// <summary>
    /// 根据选择的旋转方向返回旋转轴向量
    /// </summary>
    /// <returns>旋转轴向量</returns>
    private Vector3 GetRotateAxis()
    {
        switch (rotateDirection)
        {
            case RotateDirection.XAxis:
                return Vector3.right;    // 绕X轴旋转（俯仰）
            case RotateDirection.YAxis:
                return Vector3.up;       // 绕Y轴旋转（偏航）
            case RotateDirection.ZAxis:
                return Vector3.forward;  // 绕Z轴旋转（翻滚）
            default:
                return Vector3.up;       // 默认绕Y轴旋转
        }
    }
    
    /// <summary>
    /// 获取旋转轴的文本描述
    /// </summary>
    /// <returns>旋转轴文本</returns>
    private string GetRotateAxisText()
    {
        switch (rotateDirection)
        {
            case RotateDirection.XAxis:
                return "X轴（俯仰）";
            case RotateDirection.YAxis:
                return "Y轴（偏航）";
            case RotateDirection.ZAxis:
                return "Z轴（翻滚）";
            default:
                return "Y轴（偏航）";
        }
    }
}
