using UnityEngine;
using UnityEditor;

namespace BrickFlow
{
    public static class BrickCurrencyActionsMenu
    {
        [MenuItem("Actions/BrickCurrency/Get 200K Coins", priority = 21)]
        private static void GetCoins()
        {
            BrickCurrencyController.Set(BrickCurrencyType.Coins, 200000);
        }

        [MenuItem("Actions/BrickCurrency/Get 200K Coins", true)]
        private static bool GetCoinsValidation()
        {
            return Application.isPlaying;
        }

        [MenuItem("Actions/BrickCurrency/No Money", priority = 21)]
        private static void NoMoney()
        {
            BrickCurrencyController.Set(BrickCurrencyType.Coins, 0);
        }

        [MenuItem("Actions/BrickCurrency/No Money", true)]
        private static bool NoMoneyValidation()
        {
            return Application.isPlaying;
        }
    }
}