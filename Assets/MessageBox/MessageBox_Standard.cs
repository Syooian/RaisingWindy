using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageBox_Standard : MessageBox<MessageBox_Standard>
{
    /// <summary>
    /// «ö¶s
    /// </summary>
    [SerializeField, Header("«ö¶s")]
    GameObject Btn_Confirm, Btn_Cancel;

    /// <summary>
    /// 
    /// </summary>
    protected override void ShowMessageAction()
    {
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
    }
}
