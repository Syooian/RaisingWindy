
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;

public class MessageBox_RiceCooker : MessageBox<MessageBox_RiceCooker>
{
    /// <summary>
    /// 註記文字
    /// </summary>
    [SerializeField, Header("註記文字")]
    TextMeshProUGUI NoteText;

    //private void Awake()
    //{
    //    Main = this;
    //}

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Message"></param>
    /// <param name="NoteMessage"></param>
    public void ShowMessage(string Message, string NoteMessage, UnityAction<bool> EndAction)
    {
        //switch (TropicalCycloneArea)
        //{
        //    case TropicalCycloneArea.NorthWestPacific:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.SouthPacific:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.SouthEastPacific:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.Indian:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.NorthAtlantic:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.SouthAtlantic:
        //        {

        //            break;
        //        }
        //    case TropicalCycloneArea.Equator:
        //        {
        //            MainText = GetLocalizedString("Map_RiceCooker_Equator");
        //            NoteText.text = GetLocalizedString("Map_RiceCooker_Equator_Note");
        //            break;
        //        }
        //}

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