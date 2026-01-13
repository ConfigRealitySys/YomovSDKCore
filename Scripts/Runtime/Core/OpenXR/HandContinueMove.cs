#if YOMOV_XR_TOOLKIT
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

namespace Yomov
{
    /// <summary>
    /// 手部持续移动
    /// </summary>
    public class HandContinueMove : MonoBehaviour
    {
        //检测到捏住状态
        public XRInputValueReader<float> m_SelectInput = new XRInputValueReader<float>("Value");

        //检测手势的位置
        public XRInputValueReader<Vector3> m_aimPos = new XRInputValueReader<Vector3>("Value");

        //当前是否开启了持续移动
        private bool isOpenHandContinueMove = false;

        [Header("人物的速度")]
        public float moveSpeed = 1;

        public Transform xrRig;

        private Vector2 startPos;

        private Vector2 curPos;

        public void Update()
        {
            Debug.Log("当前的selectInput : " + m_SelectInput.ReadValue());
            Debug.Log("当前的m_aimPos ：" + m_aimPos.ReadValue());

            if (!isOpenHandContinueMove && m_SelectInput.ReadValue() ==  1f)
            {
                isOpenHandContinueMove = true;
                startPos = new Vector2(m_aimPos.ReadValue().x, m_aimPos.ReadValue().z);
            }
            else if(isOpenHandContinueMove && m_SelectInput.ReadValue() < 0.9f)
            {
                isOpenHandContinueMove = false;
            }

            if (isOpenHandContinueMove)
            {
                curPos = new Vector2(m_aimPos.ReadValue().x, m_aimPos.ReadValue().z);
                Vector2 dir = (curPos - startPos).normalized;
                Vector3 dirV3 = new Vector3(dir.x, xrRig.position.y, dir.y);
                xrRig.Translate(dirV3.normalized * moveSpeed * Time.deltaTime, Space.Self);
            }
        }
    }
}
#endif
