using System;
using System.Collections;
using UnityEngine;

namespace BrickFlow
{
    public class BrickRemoteConfigDebugHandler : BrickRemoteConfigHandler
    {
        [SerializeField] string debugConfig;

        private bool isLoaded;

        public override bool IsLoaded()
        {
            return isLoaded;
        }

        protected override void Init()
        {
            StartCoroutine(WaitCoroutine());
        }

        private IEnumerator WaitCoroutine()
        {
            yield return new WaitForSecondsRealtime(0.5f);

            isLoaded = true;
        }

        protected override void OnConfigLoaded()
        {
            BrickRemoteConfigController.Init(debugConfig);
        }

        protected override void OnTimeout()
        {

        }
    }
}
