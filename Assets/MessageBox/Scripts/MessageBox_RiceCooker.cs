
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using System.Linq;

public class MessageBox_RiceCooker : MessageBox<MessageBox_RiceCooker>
{
    /// <summary>
    /// 訊息框文字大小縮放時的範圍
    /// </summary>
    [SerializeField, Header("訊息框文字大小縮放時的範圍"), Tooltip("因為文字物件的RectTransform是設置成\"拉伸模式(Stretch)\"，所以會依據母物件的大小進行變動，當文字框要縮小時，畫面上呈現的是文字框物件的底部距離母物件底部的距離變長了，所以Min值會比較大，反之當文字框比較大時，距離母物件底部的值就小。")]
    Range TextSizeExtendedValue;

    /// <summary>
    /// 熱帶氣旋生成區域文字
    /// </summary>
    [SerializeField, Header("熱帶氣旋生成區域文字")]
    TextMeshProUGUI Txt_TropicalCycloneAreaName;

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
    /// 
    /// </summary>
    /// <param name="Data"></param>
    public void SetMessageBox(RiceCookerMessageBoxTransformData Data)
    {
        //Debug.Log($"FlipX : {Data.FlipX}, FlipY : {Data.FlipY}");

        //依據Localization取得指定的訊息框位置
        var PositionData = Data.ScreenPosition.FirstOrDefault(D => D.Localization.ToLocalizedString() == Functions.GetCurrentLocalizationID());

        MessageBody.anchoredPosition = PositionData.ScreenPosition;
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
    public void ShowMessage(string Key, UnityAction<bool> EndAction)
    {
        //更換底圖
        var MessageBoxSprite = LocalizationSettings.AssetDatabase.GetLocalizedAsset<Sprite>("Phase1_RiceCookerMessageBox", Key);
        MessageBody.GetComponent<Image>().sprite = MessageBoxSprite;

        //重設一次尺寸
        MessageBody.GetComponent<Image>().SetNativeSize();

        ShowMessage("", MessageMode.None, EndAction);
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void ShowMessageAction()
    {

    }
}