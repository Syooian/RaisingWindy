
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MessageBox_RiceCooker : MessageBox<MessageBox_RiceCooker>
{
    /// <summary>
    /// 訊息框文字大小縮放時的範圍
    /// </summary>
    [SerializeField, Header("訊息框文字大小縮放時的範圍"), Tooltip("因為文字物件的RectTransform是設置成\"拉伸模式(Stretch)\"，所以會依據母物件的大小進行變動，當文字框要縮小時，畫面上呈現的是文字框物件的底部距離母物件底部的距離變長了，所以Min值會比較大，反之當文字框比較大時，距離母物件底部的值就小。")]
    Range TextSizeExtendedValue;

    /// <summary>
    /// 註記文字
    /// </summary>
    [SerializeField, Header("註記文字")]
    TextMeshProUGUI NoteText;

    /// <summary>
    /// 訊息框主體
    /// </summary>
    [SerializeField]
    RectTransform MessageBody;
    /// <summary>
    /// 
    /// </summary>
    /// <param name=""></param>
    public void SetMessageBox(RiceCookerMessageBoxTransformData Data)
    {
        //Debug.Log($"FlipX : {Data.FlipX}, FlipY : {Data.FlipY}");

        //設定圖片翻轉
        if (Data.FlipX && Data.FlipY)
            MessageBody.GetComponent<ImageFlip>().FlipType = FlipType.Both;
        else if (Data.FlipX)
            MessageBody.GetComponent<ImageFlip>().FlipType = FlipType.Horizontal;
        else if (Data.FlipY)
            MessageBody.GetComponent<ImageFlip>().FlipType = FlipType.Vertical;
        else
            MessageBody.GetComponent<ImageFlip>().FlipType = FlipType.Nothing;

        MessageBody.anchoredPosition = Data.ScreenPosition;
    }

    //private void Awake()
    //{
    //    Main = this;
    //}

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Message"></param>
    /// <param name="NoteMessage">註記文字訊息</param>
    public void ShowMessage(string Message, string NoteMessage, UnityAction<bool> EndAction)
    {
        //依據註記文字是否為空來決定訊息框文字的大小
        Vector2 OffsetMin = Text.rectTransform.offsetMin;
        if (string.IsNullOrEmpty(NoteMessage))
        {
            OffsetMin.y = TextSizeExtendedValue.Max;
        }
        else
        {
            OffsetMin.y = TextSizeExtendedValue.Min;
        }
        Text.rectTransform.offsetMin = OffsetMin;

        NoteText.text = NoteMessage;

        ShowMessage(Message, EndAction: EndAction);
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void ShowMessageAction()
    {

    }
}