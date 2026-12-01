using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    public static class BrickVerboseLogging
    {
        private const string DEFINE_NAME = "DEBUG_LOGS";
        private const string MENU_NAME = "Actions/Verbose Logging";

        static BrickVerboseLogging()
        {
            EditorApplication.delayCall += () => {
                Menu.SetChecked(MENU_NAME, IsActive);
            };
        }

        [MenuItem(MENU_NAME)]
        private static void ToggleVerboseLogging()
        {
            if(IsActive)
            {
                BrickDefineManager.DisableDefine(DEFINE_NAME);
            }
            else
            {
                BrickDefineManager.EnableDefine(DEFINE_NAME);
            }
        }

        [MenuItem(MENU_NAME, validate = true)]
        private static bool ToggleVerboseLoggingStatus()
        {
            Menu.SetChecked(MENU_NAME, IsActive);

            return true;
        }

        public static bool IsActive
        {
            get
            {
#if DEBUG_LOGS
                return true;
#else
                return false;
#endif
            }
        }
    }
}
