using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class MessageBox : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public static MessageBox Main;

    /// <summary>
    /// 訊息框主物件
    /// </summary>
    [SerializeField, Header("訊息框主物件")]
    GameObject MainObject;
    /// <summary>
    /// 訊息框文字
    /// </summary>
    [SerializeField, Header("訊息框文字")]
    TextMeshProUGUI Text;

    /// <summary>
    /// 按鈕
    /// </summary>
    [SerializeField, Header("按鈕")]
    GameObject Btn_Confirm, Btn_Cancel;

    private void Awake()
    {
        Main = this;

        MainObject.SetActive(false);
    }

    void Update()
    {
        if (MainObject.activeSelf && MessageMode == MessageMode.None && EndAction != null && Input.GetMouseButtonUp(0))
        {
            MainObject.SetActive(false);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    MessageMode MessageMode;
    /// <summary>
    /// 結束動作
    /// </summary>
    UnityAction<bool> EndAction;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Message"></param>
    /// <param name="EndAction"></param>
    public void ShowMessage(string Message, MessageMode MessageMode = MessageMode.None, UnityAction<bool> EndAction = null)
    {
        Text.text = Message;
        this.MessageMode = MessageMode;
        this.EndAction = EndAction;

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

        MainObject.SetActive(true);
    }

    /// <summary>
    /// 按鈕呼叫結束動作
    /// </summary>
    /// <param name="Mode"></param>
    public void CallEndAction(bool Mode)
    {
        EndAction?.Invoke(Mode);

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