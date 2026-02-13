using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class RiceCooker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    /// <summary>
    /// 文本Key
    /// </summary>
    [SerializeField, Header("文本Key")]
    string Key;
    /// <summary>
    /// 熱帶氣旋生成區域
    /// </summary>
    [SerializeField, Header("熱帶氣旋生成區域")]
    TropicalCycloneArea TropicalCycloneArea;

    /// <summary>
    /// 電鍋圖
    /// </summary>
    [SerializeField, Header("電鍋圖")]
    Sprite[] Sp_RiceCooker;

    /// <summary>
    /// 電鍋圖物件
    /// </summary>
    [SerializeField]
    SpriteRenderer SR;

    [SerializeField]
    GameObject MessageBox_zhTW;
    [SerializeField]
    GameObject MessageBox_enUS;

    // Start is called before the first frame update
    IEnumerator Start()
    {
        #region 電鍋圖循環
        int ID = 0;

        while (true)
        {
            SR.sprite = Sp_RiceCooker[ID];

            yield return new WaitForSeconds(0.5f);

            if (ID + 1 == Sp_RiceCooker.Length)
            {
                ID = 0;
            }
            else
            {
                ID++;
            }
        }
        #endregion
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPointerDown(PointerEventData EventData)
    {
        //需保留此Function，不然OnPointerUp不會被觸發
    }

    public void OnPointerUp(PointerEventData EventData)
    {
        if (RiceCookerController.EnableRiceCookerClick)
            RiceCookerController.Main.ShowMessage(TropicalCycloneArea);
    }
}
