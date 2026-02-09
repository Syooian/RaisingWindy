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
    /// <param name="CloudSprite">雲的圖</param>
    /// <param name="Range">距離圓心的距離</param>
    public void SetCloud(Sprite CloudSprite)
    {
        Obj_CloudSprite.sprite = CloudSprite;

    }
}
