using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ApplicationQuit : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        #if UNITY_EDITOR
        Debug.Log("ApplicationQuit");
        #else
        Debug.Log("ApplicationQuit");
        Application.Quit();
        #endif
    }

}
