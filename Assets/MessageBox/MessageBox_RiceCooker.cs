
using TMPro;
using UnityEngine;

public class MessageBox_RiceCooker : MessageBox
{
    /// <summary>
    /// 註記文字
    /// </summary>
    [SerializeField, Header("註記文字")]
    TextMeshProUGUI NoteText;

    private void Awake()
    {
        Main = this;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    public void ShowMessage(TropicalCycloneArea TropicalCycloneArea)
    {
        string MainText = "";

        switch (TropicalCycloneArea)
        {
            case TropicalCycloneArea.NorthWestPacific:
                {

                    break;
                }
            case TropicalCycloneArea.SouthPacific:
                {

                    break;
                }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void ShowMessageAction()
    {

    }
}