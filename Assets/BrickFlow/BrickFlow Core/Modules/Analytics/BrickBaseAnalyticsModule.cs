using System;
using System.Collections.Generic;
using UnityEngine;

namespace BrickFlow
{
    public abstract class BrickBaseAnalyticsModule
    {
        private List<SimpleCallback> eventsBeforeInitialization;
        private bool isInitialized = false;

        private Dictionary<BrickAnalyticsEventType, Action<BrickIAnalyticsEventData>> handlers;

        public BrickBaseAnalyticsModule()
        {
            handlers = GetHandlers();

            isInitialized = false;
            eventsBeforeInitialization = new List<SimpleCallback>();

            BrickAnalyticsController.EventFired += OnEventFired;

            Debug.Log($"[Analytics]: {GetType()} created.");
        }

        public void Init()
        {
            if (isInitialized) return;

            isInitialized = true;

            foreach (SimpleCallback analyticEvent in eventsBeforeInitialization)
            {
                analyticEvent?.Invoke();
            }

            eventsBeforeInitialization = null;

            Debug.Log($"[Analytics]: {GetType()} initialized.");

            OnInitialized();
        }

        private void OnEventFired(BrickAnalyticsEventType type, BrickIAnalyticsEventData analyticsEventData)
        {
            Action<BrickIAnalyticsEventData> handler = null;
            handlers.TryGetValue(type, out handler);

            void InvokeHandler()
            {
                if (handler != null)
                {
                    handler.Invoke(analyticsEventData);
                }
            }

            if (isInitialized)
            {
                InvokeHandler();
            }
            else
            {
                eventsBeforeInitialization.Add(() =>
                {
                    InvokeHandler();
                });
            }
        }

        public abstract Dictionary<BrickAnalyticsEventType, Action<BrickIAnalyticsEventData>> GetHandlers();
        public abstract void OnInitialized();
    }
}
