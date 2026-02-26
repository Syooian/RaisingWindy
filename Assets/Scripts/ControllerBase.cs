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
    /// 磅︽北竟
    /// </summary>
    public abstract void RunController();

    /// <summary>
    /// 砞北竟
    /// <para>確┮Τン, 计程﹍篈</para>
    /// </summary>
    public abstract void ResetController();
}
