#pragma warning disable 0414

using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Save Controller", core: true, order: 900)]
    public class BrickSaveInitModule : BrickInitModule
    {
        public override string ModuleName => "Save Controller";

        [SerializeField] float autoSaveDelay = 0;
        [SerializeField] bool cleanSaveStart = false;

        [Space]
        [SerializeField] string webGLPrefix = "gameName";

        public override void CreateComponent()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            BrickBaseSaveWrapper wrapper = BrickBaseSaveWrapper.ActiveWrapper;
            if(wrapper is BrickWebGLSaveWrapper)
            {
                BrickWebGLSaveWrapper webGLWrapper = (BrickWebGLSaveWrapper)wrapper;
                webGLWrapper.Init(webGLPrefix);
            }
#endif

            BrickSaveController.Init(autoSaveDelay, cleanSaveStart);
        }
    }
}
