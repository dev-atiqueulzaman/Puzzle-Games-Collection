using UnityEngine;

namespace BrickFlow
{
    [BrickStaticUnload]
    public class BrickRaycastController : MonoBehaviour
    {
        private static bool isActive;

        public static event SimpleCallback OnInputActivated;
        public static event SimpleCallback OnObjectTouched;

        public void Init()
        {
            isActive = true;
        }

        private void Update()
        {
            if (!isActive || BrickUIController.IsPopupOpened) return;

            if (BrickInputController.ClickAction.WasPressedThisFrame())
            {
                Ray ray = Camera.main.ScreenPointToRay(BrickInputController.MousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    BrickIClickableObject clickableObject = hit.transform.GetComponent<BrickIClickableObject>();
                    if (clickableObject != null)
                    {
                        OnObjectTouched?.Invoke();

                        BrickPUBehavior selectedPU = BrickPUController.SelectedPU;
                        if(selectedPU != null)
                        {
                            BrickPUController.ApplyToElement(clickableObject, hit.point);
                        }
                        else
                        {
                            if (clickableObject.CanBeClicked())
                            {
                                clickableObject.OnObjectClicked();
                            }
                            else
                            {
                                clickableObject.OnClickBlocked();
                            }
                        }
                    }
                }
            }
            else if(BrickInputController.ClickAction.WasReleasedThisFrame())
            {
                BrickLevelController.OnObjectReleased();
            }
        }

        public static void Disable()
        {
            isActive = false;
        }

        public static void Enable()
        {
            isActive = true;

            OnInputActivated?.Invoke();
        }

        private static void UnloadStatic()
        {
            isActive = false;

            OnInputActivated = null;
            OnObjectTouched = null;
        }
    }
}
