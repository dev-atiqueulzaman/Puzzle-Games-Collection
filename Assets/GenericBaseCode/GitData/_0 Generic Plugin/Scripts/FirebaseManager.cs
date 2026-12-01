using System.Collections.Generic;
using Firebase;
using Firebase.Analytics;
//using Firebase.RemoteConfig;
using UnityEngine;
using System;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    private static bool isInitialized = false;
    public static bool eidOffer = true;
    public static int appOpenDelay = 14; // default fallback, will be overridden by remote config value if available
    public static int noAdsPanelDelay = 7; // default fallback, will be overridden by remote config value if available

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Invoke(nameof(InitializeFirebase), 1);
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
               
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                isInitialized = true;
                SetupDefaults();
                FetchRemoteConfig();
               // Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
                //Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;
                Debug.Log("Firebase initialized successfully.");
                FirebaseManager.LogEvent("game_started");
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
            }
        });
    }

    #region Firebase Cloud Messaging

    //public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token)
    //{
    //    Debug.Log("Received Registration Token: " + token.Token);
    //}

    //public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e)
    //{
    //    Debug.Log("Received a new message from: " + e.Message.From);
    //}

    #endregion

    /// <summary>
    /// Logs a custom Firebase Analytics event.
    /// </summary>
    /// <param name="eventName">Name of the event.</param>
    /// <param name="parameters">Optional parameters for the event.</param>
    public static void LogEvent(string eventName, Dictionary<string, object> parameters = null)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Firebase not initialized yet.");
            return;
        }

        if (parameters == null)
        {
            FirebaseAnalytics.LogEvent(eventName);
        }
        else
        {
            var firebaseParams = new Parameter[parameters.Count];
            int i = 0;
            foreach (var param in parameters)
            {
                firebaseParams[i++] = new Parameter(param.Key, param.Value.ToString());
            }

            FirebaseAnalytics.LogEvent(eventName, firebaseParams);
        }

        Debug.Log($"Logged event: {eventName}");
    }

    void SetupDefaults()
    {
        //var defaults = new Dictionary<string, object>()
        //{
        //    { "AppOpenDelay", 14 }, // default fallback
        //    { "NoAdsPanelDelay", 1 }, // default fallback
        //    { "eid_offer", true } // default fallback
        //};

      //  FirebaseRemoteConfig.DefaultInstance.SetDefaultsAsync(defaults);
    }

        void FetchRemoteConfig()
    {
        //TimeSpan cacheExpiration = TimeSpan.Zero; // force fetch (for testing)

        //FirebaseRemoteConfig.DefaultInstance.FetchAsync(cacheExpiration)
        //.ContinueWithOnMainThread(fetchTask =>
        //{
        //    if (fetchTask.IsCompleted)
        //    {
        //        Debug.Log("Fetch completed");

        //        FirebaseRemoteConfig.DefaultInstance.ActivateAsync()
        //        .ContinueWithOnMainThread(activateTask =>
        //        {
        //            Debug.Log("Remote Config Activated");

        //            GetValues();
        //        });
        //    }
        //    else
        //    {
        //        Debug.LogError("Fetch failed");
        //    }
        //});
    }

    void GetValues()
    {
        //var remoteConfig = FirebaseRemoteConfig.DefaultInstance;

        //appOpenDelay = (int)remoteConfig.GetValue("AppOpenDelay").LongValue;
        //noAdsPanelDelay = (int)remoteConfig.GetValue("noAdsPanelDelay").LongValue;
        //eidOffer = (bool)remoteConfig.GetValue("eid_offer").BooleanValue;
        ////appOpenDelay = (int)FirebaseRemoteConfig
        ////    .DefaultInstance
        ////    .GetValue("AppOpenDelay")
        ////    .LongValue;

        ////noAdsPanelDelay = (int)FirebaseRemoteConfig
        ////    .DefaultInstance
        ////    .GetValue("noAdsPanelDelay")
        ////    .LongValue;

        //Debug.Log("AppOpenDelay: " + appOpenDelay);
        //Debug.Log("NoAdsPanelDelay: " + FirebaseManager.noAdsPanelDelay);
        //Debug.Log("Eid_Offer: " + eidOffer);
    }
}
