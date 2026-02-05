using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CloudController : MonoBehaviour
{
    /*
     * 1. 偵測畫圈動作
        •	使用滑鼠或觸控輸入來偵測玩家在畫面上的畫圈動作。
        •	可以透過記錄滑鼠或觸控點的軌跡，判斷是否形成圓形。
        2. 計算雲物件的移動方向
        •	當偵測到畫圈動作後，計算每個雲物件到畫面中心的方向向量。
        •	使用插值（Lerp）或平滑移動的方式，讓雲物件逐漸移動到畫面中心。
        3. 實現雲物件的移動
        •	在每個雲物件的 Update 方法中，根據計算出的方向向量，逐步更新雲物件的位置，讓它們逐漸靠近中心點。
     * */

    /// <summary>
    /// 所有雲的物件
    /// </summary>
    [SerializeField]
    [Header("所有雲的物件")]
    Cloud[] Clouds;
    /// <summary>
    /// 雲的原始位置
    /// </summary>
    Vector3[] CloudsOriginalPosition;

    /// <summary>
    /// 判斷畫圈的閾值
    /// </summary>
    [SerializeField]
    [Header("判斷畫圈的閾值")]
    float CircleThrehold = 0.5f;
    /// <summary>
    /// 雲移動的速度
    /// </summary>
    [SerializeField]
    [Header("雲移動的速度")]
    float AttractionSpeed = 1.0f;

    /// <summary>
    /// 記錄滑鼠軌跡
    /// </summary>
    [SerializeField]
    List<Vector2> MousePositions = new List<Vector2>();
    /// <summary>
    /// 是否正在畫圈
    /// </summary>
    [SerializeField]
    bool IsDrawingCircle = false;

    /// <summary>
    /// 最小半徑
    /// </summary>
    [SerializeField]
    [Header("最小半徑")]
    float MinRadius = 10;

    /// <summary>
    /// 畫圓的圈數
    /// </summary>
    [SerializeField]
    [Header("畫圓的圈數")]
    int CircleTime;

    #region 測試
    [SerializeField]
    GameObject Prb_Dot;
    [SerializeField]
    GameObject CircleCenter;
    List<GameObject> Dots = new List<GameObject>();
    [SerializeField]
    Text Txt_CircleTime;
    #endregion

    // Start is called before the first frame update
    void Start()
    {
        #region 紀錄雲的原始位置
        CloudsOriginalPosition = new Vector3[Clouds.Length];
        for (int a = 0; a < Clouds.Length; a++)
        {
            CloudsOriginalPosition[a] = Clouds[a].transform.position;
        }
        #endregion

        CircleCenter.SetActive(false);
    }

    /// <summary>
    /// 上一個點擊位置
    /// </summary>
    Vector3 LastMousePoint;

    /// <summary>
    /// 熱帶氣旋的生成區域
    /// </summary>
    static TropicalCycloneArea TropicalCycloneArea;
    /// <summary>
    /// 旋轉方向
    /// <para>-1：逆時針, 0 : 無, 1 : 順時針</para>
    /// </summary>
    static RotationDirection RotationDirection;
    /// <summary>
    /// 設置熱帶氣旋的生成區域以判斷旋轉方向
    /// </summary>
    /// <param name="TropicalCycloneArea"></param>
    public static void SetTropicalCycloneArea(TropicalCycloneArea TropicalCycloneArea)
    {
        CloudController.TropicalCycloneArea = TropicalCycloneArea;

        switch (TropicalCycloneArea)
        {
            //北半球
            case TropicalCycloneArea.NorthIndian:
            case TropicalCycloneArea.NorthWestPacific:
            case TropicalCycloneArea.NorthAtlantic:
                {
                    Debug.LogWarning($"{TropicalCycloneArea}熱帶氣旋為逆時針方向");
                    RotationDirection = RotationDirection.CounterClockwise;
                    break;
                }
            //南半球
            case TropicalCycloneArea.SouthIndian:
            case TropicalCycloneArea.SouthPacific:
                {
                    Debug.LogWarning($"{TropicalCycloneArea}熱帶氣旋為順時針方向");
                    RotationDirection = RotationDirection.Clockwise;
                    break;
                }
            case TropicalCycloneArea.Equator:
            case TropicalCycloneArea.SouthEastPacific:
            case TropicalCycloneArea.SouthAtlantic:
                {
                    Debug.LogWarning($"{TropicalCycloneArea}無法形成熱帶氣旋");
                    RotationDirection = RotationDirection.None;
                    break;
                }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Txt_CircleTime)
            Txt_CircleTime.text = CircleTime.ToString();

        //偵測滑鼠按下與移動
        if (Input.GetMouseButtonDown(0))
        {
            IsDrawingCircle = true;
            ResetDot();
        }
        else if (Input.GetMouseButton(0) && IsDrawingCircle)
        {
            if (Vector3.Distance(LastMousePoint, Input.mousePosition) < 10)
            {
                //如果點擊位置一直停留在原點則跳出不計算
                Debug.LogWarning("滑鼠停留在原點不動");
                return;
            }

            LastMousePoint = Input.mousePosition;


            MousePositions.Add(Input.mousePosition);

            SetDot(Input.mousePosition);

            if (IsCircleDrawn())
            {
                //IsDrawingCircle = false;
                //AttractCloudsToCenter();

                ResetDot();

                CircleTime++;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            IsDrawingCircle = false;
        }
    }

    /// <summary>
    /// 生成一個點
    /// </summary>
    /// <param name="DotPosition"></param>
    void SetDot(Vector2 DotPosition)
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
            GetDot = Instantiate(Prb_Dot, Vector3.zero, Quaternion.identity);
            Dots.Add(GetDot);
        }

        Vector2 DotPositionToWorldPoint = Camera.main.ScreenToWorldPoint(new Vector3(DotPosition.x, DotPosition.y, 0));
        GetDot.transform.position = DotPositionToWorldPoint;
        GetDot.SetActive(true);
    }

    /// <summary>
    /// 判斷是否畫圓
    /// </summary>
    /// <returns></returns>
    bool IsCircleDrawn()
    {
        if (MousePositions.Count < 10)
            return false;

        Vector2 FirstPoint = MousePositions[0];
        Vector2 LastPoint = MousePositions[MousePositions.Count - 1];

        //判斷第一個點與最後一個點的距離是否小於閾值
        if (Vector2.Distance(FirstPoint, LastPoint) < CircleThrehold)
        {
            //============確認軌跡是否大致形成圓形============

            //計算滑鼠軌跡的中心點
            Vector2 Center = Vector2.zero;
            foreach (var Point in MousePositions)
            {
                Center += Point;
            }
            Center /= MousePositions.Count;
            /*
                •  計算滑鼠軌跡的中心點。
                •	MousePositions 是一個 List<Vector2>，用來記錄滑鼠移動時的每一個點的螢幕座標。
                •	透過將所有點的座標相加，然後除以點的數量，計算出這些點的平均值，這個平均值可以視為滑鼠軌跡的中心點。
             */
            CircleCenter.SetActive(true);
            Vector2 CenterToWorldPoint = Camera.main.ScreenToWorldPoint(Center);
            CircleCenter.transform.position = CenterToWorldPoint;

            //計算滑鼠軌跡的平均半徑
            float AverageRadius = 0;
            foreach (var Point in MousePositions)
            {
                AverageRadius += Vector2.Distance(Center, Point);
            }
            AverageRadius /= MousePositions.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡中每個點到中心點的距離的平均值，這個值可以視為滑鼠軌跡的平均半徑。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後將所有距離相加，最後除以點的數量，得到平均半徑。
             */

            Debug.Log($"Avg : {AverageRadius}, Min : {MinRadius}");
            if (AverageRadius < MinRadius)
            {
                Debug.LogWarning($"半徑過小 (Avg {AverageRadius} < Min {MinRadius}");
                return false;
            }

            //計算滑鼠軌跡的半徑變異數
            float Variance = 0;
            foreach (var Point in MousePositions)
            {
                Variance += Mathf.Abs(Vector2.Distance(Center, Point) - AverageRadius);
            }
            Variance /= MousePositions.Count;
            /*
                •	這段程式碼的目的是計算滑鼠軌跡的半徑變異數，用來判斷滑鼠軌跡是否接近圓形。
                •	Vector2.Distance(Center, Point) 計算每個點到中心點的距離，然後與平均半徑 AverageRadius 的差值取絕對值，表示該點的半徑偏差。
                •	將所有點的偏差值相加，然後除以點的數量，得到平均偏差（變異數）。
             */

            //return Variance < CircleThrehold;
            bool IsCircle = Variance < CircleThrehold;
            Debug.Log("IsCircle : " + IsCircle);
            return IsCircle;
        }

        return false;
    }

    /// <summary>
    /// 吸引所有雲到中心點
    /// </summary>
    void AttractCloudsToCenter()
    {
        Debug.Log("AttractCloudsToCenter");
        foreach (var Cloud in Clouds)
        {
            Cloud.SetTargetPosition(transform.position, AttractionSpeed);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void ResetController()
    {
        ResetDot();
        ResetCloud();

        CircleTime = 0;
        CircleCenter.SetActive(false);
    }

    /// <summary>
    /// 重設觸碰點
    /// </summary>
    void ResetDot()
    {
        for (int a = 0; a < Dots.Count; a++)
            Dots[a].SetActive(false);

        MousePositions.Clear();
    }

    /// <summary>
    /// 重設雲的位置
    /// </summary>
    void ResetCloud()
    {
        for (int a = 0; a < Clouds.Length; a++)
        {
            Clouds[a].SetTargetPosition(CloudsOriginalPosition[a], 0);
            Clouds[a].transform.position = CloudsOriginalPosition[a];
        }
    }
}

