#if YOMOV_XR_TOOLKIT
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

namespace Yomov
{

    /// <summary>
    /// 传送区域开启装置
    /// </summary>
    public class YomovTeleportAreaInit : MonoBehaviour
    {
        TeleportationArea teleportationArea;

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(2);
            teleportationArea = gameObject.AddComponent<TeleportationArea>();
            teleportationArea.interactionLayers = 1 << InteractionLayerMask.NameToLayer("Teleport");
            teleportationArea.enabled = true;
        }
    }
}
#endif
