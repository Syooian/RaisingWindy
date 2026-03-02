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

    /// <summary>
    /// 點的預製物
    /// </summary>
    [SerializeField, Header("點的預製物")]
    GameObject Prb_Dot;
    /// <summary>
    /// 點擊路徑的點的物件
    /// </summary>
    List<GameObject> Dots = new List<GameObject>();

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
            Txt_CircleTime.text = DrawCircleController.CircleTime.ToString();

            Obj_MouseCenter.transform.position = DrawCircleController.MouseCircleWorldCenter;

            IsAttracting = CloudController.Main.IsAttracting;
        }
    }

    /// <summary>
    /// 生成一個路徑點物件
    /// </summary>
    /// <param name="DotPosition">點的座標<para>須為ScreenPosition</para></param>
    public void SetDot(Vector2 DotPosition)
    {
        GameObject GetDot = null;

        //找出有沒有空的點
        for (int a = 0; a < Dots.Count; a++)
        {
            if (!Dots[a].activeSelf)
            {
                GetDot = Dots[a];

                break;
            }
        }

        if (GetDot == null)
        {
            //沒有空的點，生成一個新的
            GetDot = Instantiate(Prb_Dot, Vector3.zero, Quaternion.identity, transform);
            Dots.Add(GetDot);
        }

        Vector2 DotPositionToWorldPoint = Camera.main.ScreenToWorldPoint(new Vector3(DotPosition.x, DotPosition.y, 0));
        GetDot.transform.position = DotPositionToWorldPoint;
        GetDot.SetActive(true);
    }

    /// <summary>
    /// 設置熱帶氣旋的生成區域
    /// </summary>
    public void SetTropicalCycloneArea()
    {
        MainControl.TropicalCycloneArea = (TropicalCycloneArea)Dd_TropicalCycloneArea.value;
        CloudController.SetRotationDirection();

        Txt_RotationDirection.text = DrawCircleController.RotationDirection.ToRotationDirectionString();
    }

    /// <summary>
    /// 重設路徑點
    /// </summary>
    public void ResetDot()
    {
        for (int a = 0; a < Dots.Count; a++)
            Dots[a].SetActive(false);
    }
}
