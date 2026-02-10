using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Cloud : MonoBehaviour
{
    /// <summary>
    /// 移動速度
    /// </summary>
    [SerializeField]
    [Header("移動速度")]
    public float MoveSpeed = 1.0f;
    /// <summary>
    /// 目標位置
    /// </summary>
    Vector3 TargetPosition;

    /// <summary>
    /// 雲的圖的物件
    /// </summary>
    [SerializeField, Header("雲的圖的物件")]
    SpriteRenderer Obj_CloudSprite;

    // Start is called before the first frame update
    void Start()
    {
        // 預設目標位置為當前位置
        TargetPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // 平滑移動到目標位置
        transform.position = Vector3.Lerp(transform.position, TargetPosition, Time.deltaTime * MoveSpeed);
    }

    /// <summary>
    /// 設定目標位置和速度
    /// </summary>
    /// <param name="TargetPosition"></param>
    /// <param name="MoveSpeed"></param>
    public void SetTargetPosition(Vector3 TargetPosition, float MoveSpeed)
    {
        this.TargetPosition = TargetPosition;
        this.MoveSpeed = MoveSpeed;
    }

    /// <summary>
    /// 設置雲
    /// </summary>
    /// <param name="CloudSprites">雲的圖</param>
    /// <param name="DistanceRange">距離圓心的距離</param>
    /// <param name="SizeRange">生成大小的範圍</param>
    /// <param name="SpeedRange">照著中心旋轉的速度</param>
    public void SetCloud(Sprite[] CloudSprites, Range DistanceRange, Range SizeRange, Range SpeedRange)
    {
        Obj_CloudSprite.sprite = CloudSprites[Random.Range(0, CloudSprites.Length)];

        #region 設定出現位置
        //隨機指定與圓心的距離
        float RandomDistance = Random.Range(DistanceRange.Min, DistanceRange.Max);

        //隨機指定一個角度
        float RandomAngle = Random.Range(0, 360);

        //將距離和角度轉換為世界座標
        float Radians = RandomAngle * Mathf.Deg2Rad;
        Vector3 RandomPosition = new Vector3(Mathf.Cos(Radians) * RandomDistance, Mathf.Sin(Radians) * RandomDistance, transform.position.z);

        //指定位置
        transform.localPosition = RandomPosition;
        #endregion

        //設定尺寸
        transform.localScale = Vector3.one * Random.Range(SizeRange.Min, SizeRange.Max);
    }
}
