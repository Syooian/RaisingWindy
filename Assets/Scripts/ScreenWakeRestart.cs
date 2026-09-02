using UnityEngine;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

using Debug = UnityEngine.Debug;

public class AudioStatusRestart : MonoBehaviour
{
    static AudioStatusRestart instance;

    // ===== Win32 API 監聽設備變動 =====
    private const int WM_DEVICECHANGE = 0x0219;
    private const int DBT_DEVNODES_CHANGED = 0x0007; // 設備節點變更（包含音訊）

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    private bool shouldRestart = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        // 1. 監聽系統訊息變更（這在 Windows 下非常有效）
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

        // 2. 監聽音訊配置變更 (部分 Windows 版本適用)
        // 注意：Unity 內部 AudioSettings 也有相關事件
        AudioSettings.OnAudioConfigurationChanged += OnAudioConfigChanged;
    }

    void OnDisable()
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
        AudioSettings.OnAudioConfigurationChanged -= OnAudioConfigChanged;
    }

    // 當 Unity 偵測到音訊硬體改變 (例如 HDMI 重新連線)
    void OnAudioConfigChanged(bool deviceWasChanged)
    {
        if (deviceWasChanged)
        {
            Debug.Log("Unity 偵測到音訊設備變動 → 準備重啟");
            shouldRestart = true;
        }
    }

    // 當系統偏好設定變更 (包含預設音訊輸出變更)
    void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        // UserPreferenceCategory.General 或 Category.Audio
        Debug.Log($"系統設定變更: {e.Category}");
        shouldRestart = true;
    }

    void Update()
    {
        // 在主線程執行重啟
        if (shouldRestart)
        {
            shouldRestart = false;
            RestartApp("Audio Device Changed/Reset");
        }
    }

    // ===== 重啟邏輯 =====
    void RestartApp(string reason)
    {
        Debug.Log($"[Restart] 原因: {reason}");

        try
        {
            string exePath = Process.GetCurrentProcess().MainModule.FileName;
            Process.Start(exePath);
            Application.Quit();
        }
        catch (Exception e)
        {
            Debug.LogError("重啟失敗: " + e.Message);
        }
    }
}