using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.U2D;

/// <summary>
/// 跑序列圖
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class ImageRunner : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    [SerializeField]
    Sprite[] SeqSprites;
    /// <summary>
    /// 換圖速度
    /// </summary>
    [SerializeField, Header("換圖速度")]
    float Speed = 30;
    /// <summary>
    /// 循環撥放
    /// </summary>
    [SerializeField, Header("循環撥放")]
    bool Loop;

    SpriteRenderer SR;

    private void Awake()
    {
        SR = GetComponent<SpriteRenderer>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    /// <summary>
    /// 物件開啟時自動跑圖
    /// </summary>
    [SerializeField, Header("物件開啟時自動跑圖")]
    bool AutoRun;

    private void OnEnable()
    {
        if (AutoRun)
            Run();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="SpriteAtlas"></param>
    public void SetSeqSprite(Sprite[] SpriteAtlas)
    {
        SeqSprites = SpriteAtlas;
    }

    /// <summary>
    /// 正在運行圖片
    /// </summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public void Run()
    {
        CleanSprite();

        gameObject.SetActive(true);

        StartCoroutine(IE_Run());
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator IE_Run()
    {
        int i = 0;

        IsRunning = true;

        yield return new WaitUntil(() => SR != null);

        while (true)
        {
            SR.sprite = SeqSprites[i];

            // 等待指定的時間間隔
            yield return new WaitForSeconds(1.0f / Speed);

            i++;

            // 如果到達最後一張圖片
            if (i >= SeqSprites.Length)
            {
                if (Loop)
                {
                    // 循環播放，重置索引
                    i = 0;
                }
                else
                {
                    // 非循環播放，結束協程
                    IsRunning = false;
                    gameObject.SetActive(false);
                    yield break;
                }
            }
        }
    }


    void CleanSprite()
    {
        if (SR)
            SR.sprite = null;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnDisable()
    {
        IsRunning = false;
    }
}
