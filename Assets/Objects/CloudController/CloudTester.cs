using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CloudTester : MonoBehaviour
{
    /// <summary>
    /// 畫圓圈數文字
    /// </summary>
    [SerializeField]
    Text Txt_CircleTime;
    /// <summary>
    /// 熱帶氣旋的生成區域選單
    /// </summary>
    [SerializeField, Header("熱帶氣旋的生成區域選單")]
    Dropdown Dd_TropicalCycloneArea;
    /// <summary>
    /// 旋轉方向文字
    /// </summary>
    [SerializeField, Header("旋轉方向文字")]
    Text Txt_RotationDirection;

    /// <summary>
    /// 滑鼠軌跡的中心點
    /// </summary>
    [SerializeField, Header("滑鼠軌跡的中心點")]
    GameObject Obj_MouseCenter;

    [SerializeField]
    bool IsAttracting;

    // Start is called before the first frame update
    void Start()
    {
        //將TropicalCycloneArea的每個選項設定進Dd_TropicalCycloneArea
        Dd_TropicalCycloneArea.options.Clear();
        foreach (var Area in System.Enum.GetValues(typeof(TropicalCycloneArea)))
        {
            Dd_TropicalCycloneArea.options.Add(new Dropdown.OptionData(Area.ToString()));
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (CloudController.Main)
        {
            Txt_CircleTime.text = DrawCircleController.TotalDrawnCircleCount.ToString();

            Obj_MouseCenter.transform.position = DrawCircleController.MouseCircleWorldCenter;

            IsAttracting = CloudController.Main.IsAttracting;
        }
    }

    /// <summary>
    /// 設置熱帶氣旋的生成區域
    /// </summary>
    public void SetTropicalCycloneArea()
    {
        MainControl.TropicalCycloneArea = (TropicalCycloneArea)Dd_TropicalCycloneArea.value;
        CloudController.SetRotationDirection();

        Txt_RotationDirection.text = MainControl.TropicalCycloneType + ", " + DrawCircleController.RotationDirection.ToRotationDirectionString();
    }
}
