using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : ControllerBase<CameraController>
{
    /// <summary>
    /// 攝影機ZoomIn後的數值
    /// </summary>
    [SerializeField, Header("攝影機ZoomIn後的數值")]
    float CameraZoomInSize = 10;
    /// <summary>
    /// 
    /// </summary>
    [SerializeField]
    Camera Camera;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public override void RunController()
    {

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="RiceCookerPosition"></param>
    public void StartCameraZoomIn(Vector2 RiceCookerPosition)
    {

    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="RiceCookerPosition"></param>
    /// <returns></returns>
    IEnumerator IE_CameraZoomIn(Vector2 RiceCookerPosition)
    {
        yield return null;
    }

    /// <summary>
    /// 
    /// </summary>
    public override void ResetController()
    {

    }
}
