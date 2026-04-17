using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using UnityEngine;

public abstract class ControllerBase<T> : MonoBehaviour where T : ControllerBase<T>
{
    /// <summary>
    /// 
    /// </summary>
    public static T Main { get; private set; }

    protected virtual void Awake()
    {
        Main = (T)this;
    }

    /// <summary>
    /// 執行控制器
    /// </summary>
    public abstract void RunController();

    /// <summary>
    /// 重設控制器
    /// <para>恢復所有物件, 數值最初始的狀態</para>
    /// </summary>
    public abstract void ResetController();
}
