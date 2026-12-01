using System;
using System.Reflection;
using UnityEngine;

namespace BlockPuzzleGameToolkit.Scripts.Services
{
    /// <summary>
    /// Gives the Block Puzzle assembly access to the project's shared DataSaver,
    /// which is compiled into Assembly-CSharp.
    /// </summary>
    public static class DataSaverBridge
    {
        private static readonly Type DataSaverType = FindDataSaverType();

        public static bool IsMusicOn()
        {
            return InvokeGetter(nameof(IsMusicOn));
        }

        public static void SetMusic(bool isOn)
        {
            InvokeSetter(nameof(SetMusic), isOn);
        }

        public static bool IsSoundOn()
        {
            return InvokeGetter(nameof(IsSoundOn));
        }

        public static void SetSound(bool isOn)
        {
            InvokeSetter(nameof(SetSound), isOn);
        }

        public static int GetCoins()
        {
            var method = DataSaverType?.GetMethod(nameof(GetCoins), BindingFlags.Public | BindingFlags.Static);
            return method != null ? (int)method.Invoke(null, null) : 0;
        }

        public static bool SpendCoins(int amount)
        {
            var method = DataSaverType?.GetMethod(nameof(SpendCoins), BindingFlags.Public | BindingFlags.Static);
            return method != null && (bool)method.Invoke(null, new object[] { amount });
        }

        public static void AddCoins(int amount)
        {
            var method = DataSaverType?.GetMethod(nameof(AddCoins), BindingFlags.Public | BindingFlags.Static);
            method?.Invoke(null, new object[] { amount });
        }

        private static Type FindDataSaverType()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType("DataSaver");
                if (type != null)
                {
                    return type;
                }
            }

            Debug.LogError("Shared DataSaver type could not be found.");
            return null;
        }

        private static bool InvokeGetter(string methodName)
        {
            var method = DataSaverType?.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            return method != null && (bool)method.Invoke(null, null);
        }

        private static void InvokeSetter(string methodName, bool value)
        {
            var method = DataSaverType?.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
            method?.Invoke(null, new object[] { value });
        }
    }
}
