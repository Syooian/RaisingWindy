using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 時間計時器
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

    // Update is called once per frame
    void Update()
    {
        if (IsCountingDown)
        {
            RemainingTime -= Time.deltaTime;
            remainingTime = RemainingTime;

            if (RemainingTime <= 0)
            {
                IsCountingDown = false;
                OnCountdownComplete?.Invoke(); // 執行倒數結束的Action
            }
        }
    }

    /// <summary>
    /// 啟動倒數計時
    /// </summary>
    /// <param name="Time">倒數時間（秒）</param>
    /// <param name="OnComplete">倒數結束時執行的Action</param>
    public void StartCountdown(float Time, UnityAction OnComplete)
    {
        Debug.Log($"啟動倒數計時：{Time}秒");

        CountdownTime = Time;
        RemainingTime = Time;
        OnCountdownComplete = OnComplete;
        IsCountingDown = true;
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
}
