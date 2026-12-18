using System;
using System.Reflection;
using UnityEngine;

namespace BlockPuzzleGameToolkit.Scripts.Services
{
    /// <summary>
    /// Gives the Block Puzzle assembly access to the shared BoosterWallet (compiled into
    /// Assembly-CSharp). Only the "revive" booster is needed here.
    /// </summary>
    public static class BoosterWalletBridge
    {
        private static readonly Type WalletType = FindType("BoosterWallet");

        // The wallet's ExtraSlot booster doubles as a revive in this game
        private static object ReviveValue()
        {
            var enumType = WalletType?.GetNestedType("Type");
            return enumType != null ? Enum.Parse(enumType, "ExtraSlot") : null;
        }

        public static bool TryUseRevive()
        {
            var method = WalletType?.GetMethod("TryUse", BindingFlags.Public | BindingFlags.Static);
            var value = ReviveValue();
            return method != null && value != null && (bool)method.Invoke(null, new[] { value });
        }

        /// <summary>Opens the Get More popup; onGranted runs when the player gets one.</summary>
        public static void RequestRevive(Action onGranted)
        {
            var method = WalletType?.GetMethod("RequestMore", BindingFlags.Public | BindingFlags.Static);
            var value = ReviveValue();
            if (method != null && value != null)
                method.Invoke(null, new[] { value, onGranted });
        }

        private static Type FindType(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(name);
                if (type != null) return type;
            }

            Debug.LogError(name + " could not be found.");
            return null;
        }
    }
}
