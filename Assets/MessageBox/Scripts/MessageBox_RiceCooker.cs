
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using System.Linq;

public class MessageBox_RiceCooker : MessageBox<MessageBox_RiceCooker>
{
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
    /// <param name="Key"></param>
    /// <param name="EndAction"></param>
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