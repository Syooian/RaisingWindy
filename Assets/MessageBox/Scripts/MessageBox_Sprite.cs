
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using System.Linq;

public class MessageBox_Sprite : MessageBox<MessageBox_Sprite>
{
    /// <summary>
    /// 訊息框主體物件
    /// </summary>
    [SerializeField, Header("訊息框主體物件")]
    RectTransform MessageBody;

    //private void Awake()
    //{
    //    Main = this;
    //}

    /// <summary>
    /// 
    /// </summary>
    /// <param name="TableName"></param>
    /// <param name="Key"></param>
    /// <param name="ScreenPosition">訊息框主體物件的位置</param>
    /// <param name="MessageBodyScale">訊息框尺寸</param>
    /// <param name="EndAction"></param>
    /// <param name="MessageMode">訊息框模式</param>
    /// <param name="EnableCloseAfterOpen">允許在訊息框打開後透過點擊畫面來關閉訊息框，如果帶入False，則需先透過呼叫<see cref="MessageBox{T}.SetEnableClose"/>後才能關閉</param>
    public void ShowMessage(string TableName, string Key, Vector2? ScreenPosition = null, float MessageBodyScale = 1, UnityAction<bool> EndAction = null, MessageMode MessageMode = MessageMode.None, bool EnableCloseAfterOpen = true)
    {
        //Debug.Log($"TableName : {TableName}, Key : {Key}");

        //更換底圖
        var MessageBoxSprite = LocalizationSettings.AssetDatabase.GetLocalizedAsset<Sprite>(TableName, Key);
        MessageBody.GetComponent<Image>().sprite = MessageBoxSprite;

        //設定位置
        MessageBody.anchoredPosition = ScreenPosition == null ? Vector2.zero : (Vector2)ScreenPosition;

        //設定尺寸
        MessageBody.localScale = Vector3.one * MessageBodyScale;

        //重設一次尺寸
        MessageBody.GetComponent<Image>().SetNativeSize();

        ShowMessage("", MessageMode, EndAction, EnableCloseAfterOpen);
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void ShowMessageAction()
    {

    }
}