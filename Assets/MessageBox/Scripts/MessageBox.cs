using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public abstract class MessageBox<T> : MonoBehaviour where T : MessageBox<T>
{
    /// <summary>
    /// 
    /// </summary>
    public static T Main { get; private set; }

    /// <summary>
    /// 訊息框主物件
    /// </summary>
    [SerializeField, Header("訊息框主物件")]
    GameObject MainObject;
    /// <summary>
    /// 訊息框文字
    /// </summary>
    [SerializeField, Header("訊息框文字")]
    protected TextMeshProUGUI Text;

    /// <summary>
    /// 按鈕
    /// </summary>
    [SerializeField, Header("按鈕")]
    protected GameObject Btn_Confirm, Btn_Cancel;

    protected virtual void Awake()
    {
        Main = (T)this;

        MainObject.SetActive(false);
    }

    /// <summary>
    /// 允許關閉訊息框
    /// </summary>
    bool EnableClose;

    void Update()
    {
        if (MainObject.activeSelf && MessageMode == MessageMode.None && EndAction != null && Input.GetMouseButtonUp(0) && EnableClose)
        {
            MainControl.Main.PlayButtonSound();

            CallEndAction(true, false);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected MessageMode MessageMode { get; private set; }
    /// <summary>
    /// 結束動作
    /// </summary>
    UnityAction<bool> EndAction;

    /// <summary>
    /// 
    /// </summary>
    protected abstract void ShowMessageAction();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Message"></param>
    /// <param name="MessageMode"></param>
    /// <param name="EndAction"></param>
    public async void ShowMessage(string Message, MessageMode MessageMode = MessageMode.None, UnityAction<bool> EndAction = null)
    {
        Text.text = Message;
        this.MessageMode = MessageMode;
        this.EndAction = EndAction;

        ShowMessageAction();

        MainObject.SetActive(true);

        //延遲半秒鐘，避免一開啟訊息框就馬上關閉
        await Task.Delay(500);

        EnableClose = true;
    }

    /// <summary>
    /// 設置按鈕啟閉
    /// </summary>
    /// <param name="MessageMode"></param>
    void SetButton(MessageMode MessageMode)
    {
        Btn_Confirm.SetActive(false);
        Btn_Cancel.SetActive(false);

        switch (MessageMode)
        {
            case MessageMode.Both:
                Btn_Confirm.SetActive(true);
                Btn_Cancel.SetActive(true);
                break;
            case MessageMode.OnlyConfirm:
                Btn_Confirm.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// 關閉訊息框
    /// </summary>
    /// <param name="ActionResult">關閉訊息框時傳遞的結果</param>
    public void CloseMessageBox(bool ActionResult)
    {
        CallEndAction(true, ActionResult);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="InvokeEndAction">關閉訊息框時是否觸發事件</param>
    /// <param name="ActionResult">關閉訊息框時傳遞的結果<para>當<paramref name="InvokeEndAction"/>為False時此值無效</para></param>
    public void CloseMessageBox(bool InvokeEndAction, bool ActionResult = false)
    {
        CallEndAction(InvokeEndAction, ActionResult);
    }
    /// <summary>
    /// 按鈕呼叫結束動作
    /// </summary>
    /// <param name="InvokeEndAction">關閉訊息框時是否觸發事件</param>
    /// <param name="ActionResult">關閉訊息框時傳遞的結果<para>當<paramref name="InvokeEndAction"/>為False時此值無效</para></param>
    void CallEndAction(bool InvokeEndAction, bool ActionResult)
    {
        if (InvokeEndAction)
        {
            EndAction?.Invoke(ActionResult);
        }

        EnableClose = false;

        MainObject.SetActive(false);
    }
}

/// <summary>
/// 訊息框模式
/// </summary>
public enum MessageMode
{
    /// <summary>
    /// 無按鈕
    /// </summary>
    None,
    /// <summary>
    /// 確認&取消
    /// </summary>
    Both,
    /// <summary>
    /// 只有確認
    /// </summary>
    OnlyConfirm
}