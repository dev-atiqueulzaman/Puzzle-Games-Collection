using System;
using UnityEngine;

namespace BrickFlow
{
    [System.Serializable]
    public class BrickCachedPages
    {
        [SerializeField] PageData[] pages;
        public PageData[] Pages => pages;

        private BrickUIController controller;

        public void Init(BrickUIController controller)
        {
            this.controller = controller;
        }

        public bool HasPage(Type pageType)
        {
            foreach(PageData page in pages)
            {
                BrickUIPage pagePrefab = page.PagePrefab;
                if (pagePrefab == null) continue;
                if (pagePrefab.GetType() == pageType)
                    return true;
            }

            return false;
        }

        public bool HasPage<T>(T page)
        {
            return HasPage(typeof(T));
        }

        public PageData GetPageData(Type pageType)
        {
            foreach (PageData page in pages)
            {
                BrickUIPage pagePrefab = page.PagePrefab;
                if (pagePrefab == null) continue;
                if (pagePrefab.GetType() == pageType)
                    return page;
            }

            return null;
        }

        public BrickUIPage InstantiateCachedPage(Type pageType)
        {
            PageData pageData = GetPageData(pageType);
            if (pageData == null)
            {
                Debug.LogWarning($"[BrickUIController]: Cached page {pageType} was not found. Make sure the BrickUIController is initialized and the page prefab is properly linked!");

                return null;
            }

            if(pageData.PagePrefab == null)
            {
                Debug.LogWarning($"[BrickUIController]: Cached page {pageType} has been registered, but the linked prefab reference is missing!");

                return null;
            }

            BrickUIPage page = GameObject.Instantiate(pageData.PagePrefab, controller.transform);
            page.CacheComponents();

            Canvas prefabCanvas = pageData.PagePrefab.GetComponent<Canvas>();
            if(prefabCanvas != null)
            {
                int sortingOrder = prefabCanvas.sortingOrder;
                if (sortingOrder != 0)
                {
                    Canvas canvas = page.Canvas;
                    Tween.NextFrame(() =>
                    {
                        canvas.overrideSorting = true;
                        canvas.sortingOrder = sortingOrder;
                    });
                }
            }

            page.PreparePage();
            page.Init();
            page.MarkAsCached();

            controller.PagesLink.Add(pageType, page);
            controller.Pages.Add(page);

            return page;
        }

        [System.Serializable]
        public class PageData
        {
            [SerializeField] BrickUIPage pagePrefab;
            public BrickUIPage PagePrefab => pagePrefab;

            [SerializeField] bool autoDestroy = true;
            public bool AutoDestroy => autoDestroy;
        }
    }
}