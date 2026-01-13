using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yomov;

public class EyeBlinkPlayer : MonoBehaviour
{
    public void OpenEye()
    {
        YomovEventBus.Publish(new FaddInEvent()
        {
            time = 2,
        });
    }

    public void CloseEye()
    {
        YomovEventBus.Publish(new FadeOutEvent()
        {
            time = 2,
        });
    }
}
