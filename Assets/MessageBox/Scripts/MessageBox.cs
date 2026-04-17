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
        if (MainObject.activeSelf && /*MessageMode == MessageMode.None &&*/ EndAction != null && Input.GetMouseButtonUp(0) && EnableClose)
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
    /// <param name="EnableCloseAfterOpen">允許在訊息框打開後透過點擊畫面來關閉訊息框，如果帶入False，則需先透過呼叫<see cref="SetEnableClose"/>後才能關閉</param>
    public async void ShowMessage(string Message, MessageMode MessageMode = MessageMode.None, UnityAction<bool> EndAction = null, bool EnableCloseAfterOpen = true)
    {
        Text.text = Message;
        this.MessageMode = MessageMode;
        this.EndAction = EndAction;

        ShowMessageAction();

        SetButton(MessageMode);

        MainObject.SetActive(true);

        if (EnableCloseAfterOpen)
        {
            //延遲半秒鐘，避免一開啟訊息框就馬上關閉
            await Task.Delay(500);

            EnableClose = true;
        }
    }

    /// <summary>
    /// 允許使用點擊畫面關閉訊息框
    /// </summary>
    public void SetEnableClose() => EnableClose = true;

    #region 按鈕
    /// <summary>
    /// 按鈕
    /// </summary>
    [SerializeField, Header("按鈕")]
    protected RectTransform Btn_Confirm, Btn_Cancel;
    /// <summary>
    /// 兩個按鈕同時出現時偏離中心的距離
    /// </summary>
    [SerializeField, Header("兩個按鈕同時出現時偏離中心的距離")]
    float ButtonPositionX = 140;
    /// <summary>
    /// 設置按鈕啟閉
    /// </summary>
    /// <param name="MessageMode"></param>
    void SetButton(MessageMode MessageMode)
    {
        Btn_Confirm.gameObject.SetActive(false);
        Btn_Cancel.gameObject.SetActive(false);

        switch (MessageMode)
        {
            case MessageMode.Both:
                Btn_Confirm.gameObject.SetActive(true);
                Btn_Confirm.anchoredPosition = new Vector2(-ButtonPositionX, Btn_Confirm.anchoredPosition.y);
                Btn_Cancel.gameObject.SetActive(true);
                Btn_Cancel.anchoredPosition = new Vector2(ButtonPositionX, Btn_Cancel.anchoredPosition.y);
                break;
            case MessageMode.OnlyConfirm:
                Btn_Confirm.gameObject.SetActive(true);
                Btn_Confirm.anchoredPosition = new Vector2(0, Btn_Confirm.anchoredPosition.y);
                break;
        }
    }
    #endregion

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