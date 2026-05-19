using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Cloud : MonoBehaviour
{
    /// <summary>
    /// 照著中心旋轉的速度
    /// </summary>
    [SerializeField, Header("照著中心旋轉的速度")]
    float MoveSpeed = 1.0f;

    /// <summary>
    /// 目標位置
    /// <para>世界座標</para>
    /// </summary>
    Vector3 TargetPosition;
    /// <summary>
    /// 初始與目標位置的距離
    /// </summary>
    float StartDistanceFromTargetPosition;
    /// <summary>
    /// 移動位置
    /// <para>世界座標</para>
    /// </summary>
    Vector3 MovePosition;

    /// <summary>
    /// 雲的圖的物件
    /// </summary>
    [SerializeField, Header("雲的圖的物件")]
    SpriteRenderer Obj_CloudSprite;

    // Start is called before the first frame update
    void Start()
    {
        // 預設目標位置為當前位置
        //TargetPosition = transform.position;
    }

    private void OnEnable()
    {
        StartDistanceFromTargetPosition = Vector2.Distance(transform.position, TargetPosition);

        //物件開啟時設置一次當前位置，避免因為TargetPosition殘留上次的位置而發生不協調的移動
        MovePosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        CalculateNewMovePosition();

        //移動到目標位置
        transform.position = Vector3.MoveTowards(transform.position, MovePosition, Time.deltaTime * MoveSpeed);
        //transform.position = Vector3.SmoothDamp(transform.position, TargetPosition, ref VC, MoveSpeed);

        //使用 MoveTowards 平滑移動改變距離圓心的距離，因為如果直接改動DistanceToCenter的話，會導致雲的位置瞬間改變，造成不協調的移動
        if (Mathf.Abs(NewDistanceToCenter - DistanceToCenter) > 0.01f && DrawCircleController.IsCorrectDirection)
        {
            DistanceToCenter = Mathf.MoveTowards(DistanceToCenter, NewDistanceToCenter, Time.deltaTime * MoveSpeed * (0.01f * DrawCircleController.TotalDrawnCircleCountOnCorrectDirection));
        }
    }

    Vector3 VC = Vector3.zero;

    /// <summary>
    /// 距離圓心的距離
    /// </summary>
    float DistanceToCenter;
    /// <summary>
    /// 設置雲
    /// </summary>
    /// <param name="TargetPosition">最終的目標位置<para>WorldPosition</para></param>
    /// <param name="DistanceRange">距離圓心的距離</param>
    /// <param name="SizeRange">生成大小的範圍</param>
    /// <param name="SpeedRange">照著中心旋轉的速度</param>
    public void SetCloud(Vector2 TargetPosition, Range DistanceRange, Range SizeRange, Range SpeedRange)
    {
        #region 設定出現位置
        //隨機指定與圓心的距離
        DistanceToCenter = Random.Range(DistanceRange.Min, DistanceRange.Max);
        NewDistanceToCenter = DistanceToCenter;

        //隨機指定一個角度
        CurrentAngle = Random.Range(0, 360);

        //將距離和角度轉換為世界座標
        float Radians = CurrentAngle * Mathf.Deg2Rad;
        Vector3 RandomPosition = new Vector3(Mathf.Cos(Radians) * DistanceToCenter, Mathf.Sin(Radians) * DistanceToCenter, transform.position.z);

        //指定位置
        transform.localPosition = RandomPosition;
        #endregion

        //設定尺寸
        transform.localScale = Vector3.one * Random.Range(SizeRange.Min, SizeRange.Max);

        //設定移動速度
        MoveSpeed = Random.Range(SpeedRange.Min, SpeedRange.Max);

        this.TargetPosition = TargetPosition;
    }

    /// <summary>
    /// 當前角度
    /// </summary>
    float CurrentAngle;
    /// <summary>
    /// 計算新的移動位置
    /// </summary>
    void CalculateNewMovePosition()
    {
        //計算旋轉角度
        float AngleDelta = MoveSpeed * Time.deltaTime;
        switch (DrawCircleController.RotationDirection)
        {
            case RotationDirection.Clockwise://順時針旋轉
                AngleDelta = -AngleDelta;
                break;
        }

        CurrentAngle += AngleDelta;

        //計算新的位置
        float Radians = CurrentAngle * Mathf.Deg2Rad;
        MovePosition = new Vector3(
            transform.parent.position.x + Mathf.Cos(Radians) * DistanceToCenter,
            transform.parent.position.y + Mathf.Sin(Radians) * DistanceToCenter,
            transform.position.z
        );
    }

    /// <summary>
    /// 新的距離圓心的距離
    /// </summary>
    float NewDistanceToCenter;
    /// <summary>
    /// 計算與圓心的新距離，隨著 CircleTime 增加逐漸靠近中心
    /// </summary>
    public void SetNewDistanceToCenter()
    {
        //新的目標距離
        NewDistanceToCenter = Mathf.Lerp(DistanceToCenter, 0, Mathf.Clamp01(DrawCircleController.TotalDrawnCircleCountOnCorrectDirection * 0.1f));
    }
}
