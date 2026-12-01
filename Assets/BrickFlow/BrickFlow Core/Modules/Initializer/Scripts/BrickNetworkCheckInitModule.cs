using UnityEngine;

namespace BrickFlow
{
    [BrickRegisterModule("Network Check", false)]
    public class BrickNetworkCheckInitModule : BrickInitModule
    {
        public override string ModuleName => "Network Check";

        [SerializeField] GameObject popupPrefab;

        public override void CreateComponent()
        {
            if(popupPrefab != null)
            {
                GameObject popupObject = Instantiate(popupPrefab);
                popupObject.name = "[Network Check Popup]";

                BrickNetworkCheckPopup networkCheckPopup = popupObject.GetComponent<BrickNetworkCheckPopup>();
                networkCheckPopup.Init();
            }
        }
    }
}