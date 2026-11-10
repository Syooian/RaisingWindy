using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 倒數計時器
/// </summary>
public class TimeCounter : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public static TimeCounter Main { get; private set; }

    /// <summary>
    /// 倒數時間
    /// </summary>
    private float CountdownTime;

    /// <summary>
    /// 倒數結束時執行的Action
    /// </summary>
    private UnityAction OnCountdownComplete;

    /// <summary>
    /// 是否正在倒數
    /// </summary>
    private bool IsCountingDown;

    /// <summary>
    /// 剩餘時間
    /// </summary>
    public float RemainingTime { get; private set; }
    [SerializeField, Header("剩餘時間")]
    float remainingTime;

    private void Awake()
    {
        if (Main)
            Destroy(gameObject);
        else
            Main = this;
    }

    /// <summary>
    /// 時間文字
    /// </summary>
    [SerializeField, Header("時間文字")]
    TextMeshProUGUI TimeText;

    // Update is called once per frame
    void Update()
    {
        if (IsCountingDown && !MainControl.OnPause)
        {
            RemainingTime -= Time.deltaTime;
            remainingTime = RemainingTime;

            if (RemainingTime <= 0)
            {
                IsCountingDown = false;
                OnCountdownComplete?.Invoke(); // 執行倒數結束的Action
            }

            if (TimeText)
                TimeText.text = Mathf.Ceil(RemainingTime).ToString(); // 顯示剩餘時間（向上取整）
        }
    }

    /// <summary>
    /// 啟動倒數計時
    /// </summary>
    /// <param name="Time">倒數時間（秒）</param>
    /// <param name="OnComplete">倒數結束時執行的Action</param>
    /// <param name="ShowTimeText">顯示時間文字</param>
    public void StartCountdown(float Time, UnityAction OnComplete, bool ShowTimeText = false)
    {
        Debug.Log($"啟動倒數計時：{Time}秒, 顯示時間文字：{ShowTimeText}");

        CountdownTime = Time;
        RemainingTime = Time;
        OnCountdownComplete = OnComplete;
        IsCountingDown = true;

        if (TimeText)
            TimeText.gameObject.SetActive(ShowTimeText);
    }

    /// <summary>
    /// 重設倒數計時
    /// </summary>
    public void ResetCountdown()
    {
        Debug.Log("重設倒數計時");

        RemainingTime = CountdownTime;
        IsCountingDown = true;
    }

    /// <summary>
    /// 停止倒數計時
    /// </summary>
    public void StopCountdown()
    {
        Debug.Log("停止倒數計時");

        IsCountingDown = false;
    }

    /// <summary>
    /// 關閉時間文字
    /// </summary>
    public void CloseTimeText()
    {
        if (TimeText)
            TimeText.gameObject.SetActive(false);
    }

    /// <summary>
    /// 初始化倒數計時器
    /// </summary>
    public void ResetTimeCounter()
    {
        StopCountdown();
        CloseTimeText();
    }
}
