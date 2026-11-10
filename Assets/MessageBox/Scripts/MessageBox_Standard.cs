using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class MessageBox_Standard : MonoBehaviour
{
    /// <summary>
    /// 訊息框主物件
    /// </summary>
    [SerializeField, Header("訊息框主物件")]
    GameObject MainObject;

    /// <summary>
    /// 訊息框主體物件
    /// </summary>
    [SerializeField, Header("訊息框主體物件")]
    RectTransform MessageBody;

    /// <summary>
    /// 訊息框文字
    /// </summary>
    [SerializeField, Header("訊息框文字")]
    protected TextMeshProUGUI Text;

    /// <summary>
    /// 
    /// </summary>
    protected MessageMode MessageMode { get; private set; }
    /// <summary>
    /// 結束動作
    /// </summary>
    UnityAction<bool> EndAction;

    /// <summary>
    /// 允許關閉訊息框
    /// </summary>
    bool EnableClose;

    protected virtual void Awake()
    {
        MainObject.SetActive(false);
    }

    public async void ShowMessage(string Message, MessageMode MessageMode = MessageMode.None, UnityAction<bool> EndAction = null, bool EnableCloseAfterOpen = true)
    {
        Text.text = Message;
        this.MessageMode = MessageMode;
        this.EndAction = EndAction;

        if (EnableCloseAfterOpen)
        {
            //延遲半秒鐘，避免一開啟訊息框就馬上關閉
            await Task.Delay(500);

            EnableClose = true;
        }

        MainObject.SetActive(true);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ActionResult"></param>
    public void CloseMessageBox(bool ActionResult)
    {
        CallEndAction(ActionResult);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ActionResult"></param>
    public void CallEndAction(bool ActionResult)
    {
        EndAction?.Invoke(ActionResult);

        EnableClose = false;

        MainObject.gameObject.SetActive(false);
    }
}
