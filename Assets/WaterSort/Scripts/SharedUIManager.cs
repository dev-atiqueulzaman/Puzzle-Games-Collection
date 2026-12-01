using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharedUIManager : Singleton<SharedUIManager>
{

    [SerializeField] private WaterSortLoadingPanel _loadingPanel;
    [SerializeField] private PausePanel _pausePanel;
    [SerializeField] private PausePanel _settingMenuPanel;

    public static WaterSortLoadingPanel LoadingPanel => Instance?._loadingPanel;
    public static PausePanel PausePanel => Instance?._pausePanel;
    public static PausePanel SettingMenuPanel => Instance?._settingMenuPanel;
}

