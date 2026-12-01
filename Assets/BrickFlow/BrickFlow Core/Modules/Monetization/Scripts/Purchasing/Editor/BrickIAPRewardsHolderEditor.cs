using UnityEditor;

namespace BrickFlow
{
    [CustomEditor(typeof(BrickIAPRewardsHolder), true)]
    public class BrickIAPRewardsHolderEditor : BrickRewardsHolderEditor
    {
        protected override void OnEnable()
        {
            base.OnEnable();

            UpdateRewardsSet();
        }

        protected override void OnSettingsPropertyChanges()
        {
            UpdateRewardsSet();
        }

        private void UpdateRewardsSet()
        {
            SerializedProperty iapTypeProperty = serializedObject.FindProperty("productKey");
            if (iapTypeProperty != null)
            {
                BrickProductKeyType type = (BrickProductKeyType)iapTypeProperty.intValue;

                BrickIAPSettings settings = BrickEditorUtils.GetAsset<BrickIAPSettings>();
                if (settings != null)
                {
                    BrickIAPItem[] storeItems = settings.StoreItems;
                    foreach (BrickIAPItem item in storeItems)
                    {
                        if (item == null) continue;
                        if (item.BrickProductKeyType == type)
                        {
                            if(rewardSetProp.objectReferenceValue != item.BrickRewardsSet)
                            {
                                int choice = 1;
                                if(rewardsViewProp.arraySize > 0)
                                {
                                    choice = EditorUtility.DisplayDialogComplex(
                                        "Rewards Update",
                                        "You are assigning a new BrickReward Set. What would you like to do with the current BrickReward Views list?",
                                        "Clear and repopulate",   // 0
                                        "Keep existing",          // 1
                                        "Cancel"                  // 2
                                    );
                                }

                                // Cancel
                                if(choice == 2)
                                    return;

                                rewardSetProp.objectReferenceValue = item.BrickRewardsSet;

                                // Clear
                                if (choice == 0)
                                    rewardsViewProp.arraySize = 0;

                                serializedObject.ApplyModifiedProperties();
                                serializedObject.Update();

                                RevalidateViewsAgainstRewardSet();
                                AutoPopulateFromRewardSet();

                                Repaint();

                                EditorUtility.SetDirty(target);
                            }

                            break;
                        }
                    }
                }
            }
        }

        protected override bool DisableRewardsSetProperty() => true;
    }
}
