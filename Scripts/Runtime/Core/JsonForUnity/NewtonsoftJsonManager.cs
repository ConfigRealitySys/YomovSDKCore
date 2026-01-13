using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Yomov
{
    public class NewtonsoftJsonManager : MonoBehaviour
    {
        public static NewtonsoftJsonManager Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        public bool InstallJillejrNewtonsoftJson()
        {
            #if JILLEJR_1_6_3
            return true;
            #else
            return false;
            #endif
        }
    }
}
