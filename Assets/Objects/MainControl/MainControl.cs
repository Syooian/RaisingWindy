using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainControl : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public static MainControl Main;

    /// <summary>
    /// 攝影機原始大小
    /// </summary>
    public float CameraOriginalSize;

    /// <summary>
    /// 
    /// </summary>
    private void Awake()
    {
        if (Main == null)
        {
            Main = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// 熱帶氣旋生成區域
    /// </summary>
    public static TropicalCycloneArea TropicalCycloneArea;


    // Start is called before the first frame update
    void Start()
    {
        CameraOriginalSize = Camera.main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
