using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BrickFlow
{

    [BrickStaticUnload]
    public class BrickUIController : MonoBehaviour
    {
        private static BrickUIController uiController;

        [SerializeField] BrickFloatingCloud currencyCloud;
        [SerializeField] BrickNotchSaveArea notch_SaveArea;
        [SerializeField] BrickCachedPages cached_Pages;

        [Space]
        [SerializeField] bool usePausePopups = true;
        
        private List<BrickUIPage> pages;
        public List<BrickUIPage> Pages => pages;

        private Dictionary<Type, BrickUIPage> pagesLink = new Dictionary<Type, BrickUIPage>();
        public Dictionary<Type, BrickUIPage> PagesLink => pagesLink;

        private List<BrickIPopupWindow> popupWindows;
        public static bool IsPopupOpened
        {
            get
            {
                if(uiController == null)
                {
                    Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                    return false;
                }

                return !uiController.popupWindows.IsNullOrEmpty();
            }
        }

        private List<BrickIPausePopup> pausePopups = new List<BrickIPausePopup>();
        public List<BrickIPausePopup> PausePopups => pausePopups;

        public bool IsPausePopupOpened => !pausePopups.IsNullOrEmpty();

        private bool isTablet;
        public static bool IsTablet 
        { 
            get
            {
                if(uiController == null)
                    return BrickUIUtils.IsWideScreen(Camera.main);

                return uiController.isTablet;
            }
        }

        private static Canvas mainCanvas;
        public static Canvas MainCanvas => mainCanvas;
        public static CanvasScaler CanvasScaler { get; private set; }
        public static float ScaleFactor { get; private set; } = 1.0f;

        private static Camera mainCamera;

        private SimpleCallback localPageClosedCallback;

        public static event PageCallback PageOpened;
        public static event PageCallback PageClosed;

        public static event PopupWindowCallback PopupOpened;
        public static event PopupWindowCallback PopupClosed;

        public void Init()
        {
            uiController = this;

            mainCanvas = GetComponent<Canvas>();
            CanvasScaler = GetComponent<CanvasScaler>();

            mainCamera = Camera.main;
            isTablet = BrickUIUtils.IsWideScreen(mainCamera);

            CanvasScaler.matchWidthOrHeight = isTablet ? 1 : 0;

            popupWindows = new List<BrickIPopupWindow>();
            pausePopups = new List<BrickIPausePopup>();

            pages = new List<BrickUIPage>();
            pagesLink = new Dictionary<Type, BrickUIPage>();
            for (int i = 0; i < transform.childCount; i++)
            {
                BrickUIPage uiPage = transform.GetChild(i).GetComponent<BrickUIPage>();
                if(uiPage != null)
                {
                    uiPage.CacheComponents();

                    if(pagesLink.ContainsKey(uiPage.GetType()))
                    {
                        Debug.LogError($"[UI Controller] Page {uiPage.GetType()} is already added to the BrickUIController. Please remove the duplicate object to resolve this issue.", uiPage);

                        continue;
                    }

                    pagesLink.Add(uiPage.GetType(), uiPage);

                    pages.Add(uiPage);
                }
            }

            cached_Pages.Init(this);

            // Initialize global overlay
            BrickOverlay.Init(this);
        }

        private void RecalculateScaleFactor(CanvasScaler canvasScaler)
        {
            Vector2 refRes = CanvasScaler.referenceResolution;
            float match = CanvasScaler.matchWidthOrHeight;

            float screenRatio = (float)Screen.width / Screen.height;
            float targetRatio = refRes.x / refRes.y;

            if (screenRatio > targetRatio)
            {
                ScaleFactor = Screen.height / refRes.y;
            }
            else
            {
                ScaleFactor = Screen.width / refRes.x;
            }
        }

        public void InitPages()
        {
            RecalculateScaleFactor(CanvasScaler);

            // Refresh notch save area
            notch_SaveArea.Init(new Vector2(Screen.width / ScaleFactor, Screen.height / ScaleFactor));

            // Initialize currency cloud
            currencyCloud.Init();

            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].PreparePage();
                pages[i].Init();
            }
        }

        public static void ResetPages()
        {
            BrickUIController controller = uiController;
            if (controller != null)
            {
                List<BrickUIPage> pages = controller.pages;
                for (int i = 0; i < pages.Count; i++)
                {
                    if (pages[i].IsPageDisplayed)
                    {
                        pages[i].Unload();
                    }
                }
            }
        }

        public static void ShowPage<T>() where T : BrickUIPage
        {
            if(uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return;
            }

            BrickUIPage page = null;
            Type pageType = typeof(T);

            Dictionary<Type, BrickUIPage> pagesLink = uiController.pagesLink;
            List<BrickUIPage> pages = uiController.pages;

            if(!pagesLink.ContainsKey(pageType))
            {
                if(!uiController.cached_Pages.HasPage(pageType))
                {
                    Debug.LogError($"[BrickUIController]: Page {pageType} not found in the scene and not linked as a cached page. Ensure it’s instantiated or registered before showing.");

                    return;
                }

                page = uiController.cached_Pages.InstantiateCachedPage(pageType);
            }
            else
            {
                page = pagesLink[pageType];
            }

            if (!page.IsPageDisplayed)
            {
                page.GraphicRaycaster.enabled = true;
                page.PlayShowAnimation();
                page.EnableCanvas();
            }
        }

        public static void ShowPage(BrickUIPage page)
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return;
            }

            if(page == null)
            {
                Debug.LogError("[BrickUIController]: Provided page reference cannot be null!");

                return;
            }

            if (!page.IsPageDisplayed)
            {
                page.GraphicRaycaster.enabled = true;
                page.PlayShowAnimation();
                page.EnableCanvas();
            }
        }

        public static void HidePage<T>(SimpleCallback onPageClosed = null) where T : BrickUIPage
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                onPageClosed?.Invoke();

                return;
            }

            Dictionary<Type, BrickUIPage> pagesLink = uiController.pagesLink;
            Type pageType = typeof(T);

            if (!pagesLink.ContainsKey(pageType))
            {
                Debug.LogError($"[BrickUIController]: Page type {pageType.Name} was not found in the registered pages!");

                onPageClosed?.Invoke();

                return;
            }

            BrickUIPage page = pagesLink[pageType];
            if (!page.IsPageDisplayed)
            {
                onPageClosed?.Invoke();

                return;
            }

            uiController.localPageClosedCallback = onPageClosed;

            page.GraphicRaycaster.enabled = false;
            page.PlayHideAnimation();
        }

        public static void HidePage(BrickUIPage page, SimpleCallback onPageClosed = null)
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                onPageClosed?.Invoke();

                return;
            }

            if (page == null)
            {
                Debug.LogError("[BrickUIController]: Provided page reference cannot be null!");

                onPageClosed?.Invoke();

                return;
            }

            if (!page.IsPageDisplayed)
            {
                onPageClosed?.Invoke();

                return;
            }

            uiController.localPageClosedCallback = onPageClosed;

            page.GraphicRaycaster.enabled = false;
            page.PlayHideAnimation();
        }

        public static void DisablePage<T>()
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return;
            }

            Dictionary<Type, BrickUIPage> pagesLink = uiController.pagesLink;
            Type pageType = typeof(T);

            if (!pagesLink.ContainsKey(pageType))
            {
                Debug.LogError($"[BrickUIController]: Page type {pageType.Name} was not found in the registered pages!");

                return;
            }

            BrickUIPage page = pagesLink[pageType];
            if (page.IsPageDisplayed)
            {
                page.DisableCanvas();

                OnPageClosed(page);
            }
        }

        public static bool IsDisplayed<T>() where T : BrickUIPage
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return false;
            }

            Dictionary<Type, BrickUIPage> pagesLink = uiController.pagesLink;
            Type pageType = typeof(T);

            if (!pagesLink.ContainsKey(pageType))
            {
                Debug.LogError($"[BrickUIController]: Page type {pageType.Name} was not found in the registered pages!");

                return false;
            }

            return pagesLink[pageType].IsPageDisplayed;
        }

        public static void OnPageClosed(BrickUIPage page)
        {
            page.DisableCanvas();

            PageClosed?.Invoke(page, page.GetType());

            if (page is BrickIPopupWindow popup)
            {
                if (uiController.popupWindows.Contains(popup))
                {
                    uiController.popupWindows.Remove(popup);

                    if (popup is BrickIPausePopup pausePopup)
                    {
                        uiController.pausePopups.Remove(pausePopup);

                        if (uiController.pausePopups.Count == 0)
                        {
                            if (uiController.usePausePopups)
                                Time.timeScale = 1.0f;
                        }
                    }

                    PopupClosed?.Invoke(popup, false);
                }
            }

            if (uiController.localPageClosedCallback != null)
            {
                uiController.localPageClosedCallback.Invoke();
                uiController.localPageClosedCallback = null;
            }

            if(page.IsCached)
            {
                Type pageType = page.GetType();

                BrickCachedPages.PageData data = uiController.cached_Pages.GetPageData(pageType);
                if (data != null)
                {
                    if(data.AutoDestroy)
                    {
                        uiController.pagesLink.Remove(pageType);
                        uiController.pages.Remove(page);

                        Destroy(page.gameObject);
                    }
                }
            }
        }

        public static void OnPageOpened(BrickUIPage page)
        {
            PageOpened?.Invoke(page, page.GetType());

            if(page is BrickIPopupWindow popup)
            {
                if (!uiController.popupWindows.Contains(popup))
                {
                    uiController.popupWindows.Add(popup);

                    if (popup is BrickIPausePopup pausePopup)
                    {
                        uiController.pausePopups.Add(pausePopup);

                        if (uiController.usePausePopups)
                            Time.timeScale = 0.0f;
                    }

                    PopupOpened?.Invoke(popup, true);
                }
            }
        }

        [Obsolete("Use only OnPageOpened method")]
        public static void OnPopupWindowOpened(BrickIPopupWindow popupWindow)
        {
            // Will be removed in the next update
            // All logic has been moved to the OnPageOpened method
        }

        [Obsolete("Use only OnPageClosed method")]
        public static void OnPopupWindowClosed(BrickIPopupWindow popupWindow)
        {
            // Will be removed in the next update
            // All logic has been moved to the OnPageClosed method
        }

        public static T GetPage<T>() where T : BrickUIPage
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return null;
            }

            BrickUIPage page = null;
            Type pageType = typeof(T);

            Dictionary<Type, BrickUIPage> pagesLink = uiController.pagesLink;
            List<BrickUIPage> pages = uiController.pages;

            if (!pagesLink.ContainsKey(pageType))
            {
                if (!uiController.cached_Pages.HasPage(pageType))
                {
                    Debug.LogError($"[BrickUIController]: Page {pageType} not found in the scene and not linked as a cached page. Ensure it’s instantiated or registered before showing.");

                    return null;
                }

                page = uiController.cached_Pages.InstantiateCachedPage(pageType);
            }
            else
            {
                page = pagesLink[pageType];
            }

            return (T)page;
        }

        public static bool HasPage<T>() where T : BrickUIPage
        {
            if (uiController == null)
            {
                Debug.LogError("[BrickUIController]: Controller is not initialized. Make sure the component exists in the scene and that the Init and InitPages methods have been called!");

                return false;
            }

            Type pageType = typeof(T);

            if (uiController.pagesLink.ContainsKey(pageType))
                return true;

            if (uiController.cached_Pages.HasPage(pageType))
                return true;

            return false;
        }

        public static Vector3 FixUIElementToWorld(Transform target, Vector3 offset)
        {
            Vector3 targPos = target.transform.position + offset;
            Vector3 camForward = mainCamera.transform.forward;

            float distInFrontOfCamera = Vector3.Dot(targPos - (mainCamera.transform.position + camForward), camForward);
            if (distInFrontOfCamera < 0f)
            {
                targPos -= camForward * distInFrontOfCamera;
            }

            return RectTransformUtility.WorldToScreenPoint(mainCamera, targPos);
        }

        public static BrickTweenCase WaitForPopupsClose(SimpleCallback callback)
        {
            if (uiController.popupWindows.IsNullOrEmpty())
            {
                callback?.Invoke();

                return null;
            }

            return Tween.DoWaitForCondition(waitTween =>
            {
                if (uiController.pausePopups.Count == 0)
                    callback?.Invoke();
            }, unscaledTime: true);
        }

        private void OnDestroy()
        {
            BrickFloatingCloud.Clear();

            BrickOverlay.Clear();

            if(usePausePopups)
                Time.timeScale = 1.0f;
        }

        private static void UnloadStatic()
        {
            PageOpened = null;
            PageClosed = null;

            PopupOpened = null;
            PopupClosed = null;
        }

        public delegate void PageCallback(BrickUIPage page, Type pageType);
        public delegate void PopupWindowCallback(BrickIPopupWindow popupWindow, bool state);
    }
}