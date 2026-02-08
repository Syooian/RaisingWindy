using System.Collections;
using System.Collections.Generic;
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
}
