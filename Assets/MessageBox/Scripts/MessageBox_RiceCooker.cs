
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
    /// 訊息框主體物件
    /// </summary>
    [SerializeField, Header("訊息框主體物件")]
    RectTransform MessageBody;
    /// <summary>
    /// 訊息框主體背景物件
    /// </summary>
    [SerializeField, Header("訊息框主體背景物件")]
    RectTransform MessageBodyBG;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="Data"></param>
    public void SetMessageBox(RiceCookerMessageBoxTransformData Data)
    {
        //Debug.Log($"FlipX : {Data.FlipX}, FlipY : {Data.FlipY}");

        #region 設定圖片翻轉
        //上下翻轉
        switch (Data.FlipType)
        {
            case FlipType.Nothing:
            case FlipType.Horizontal:
                {
                    // 設置錨點為 Top Center
                    MessageBodyBG.anchorMin = new Vector2(0.5f, 1);
                    MessageBodyBG.anchorMax = new Vector2(0.5f, 1);
                    // 設置 Pivot 為 Top Center
                    MessageBodyBG.pivot = new Vector2(0.5f, 1);
                    break;
                }
            case FlipType.Vertical:
            case FlipType.Both:
                {
                    // 設置錨點為 Bottom Center
                    MessageBodyBG.anchorMin = new Vector2(0.5f, 0);
                    MessageBodyBG.anchorMax = new Vector2(0.5f, 0);
                    // 設置 Pivot 為 Bottom Center
                    MessageBodyBG.pivot = new Vector2(0.5f, 0);
                    break;
                }
        }
        // 設置偏移，確保位置正確
        MessageBodyBG.anchoredPosition = Vector2.zero;

        MessageBodyBG.GetComponent<ImageFlip>().FlipType = Data.FlipType;
        #endregion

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