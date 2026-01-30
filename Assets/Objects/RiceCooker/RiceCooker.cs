using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RiceCooker : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    [SerializeField, Header("文本Key")]
    string Key;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnMouseUp()
    {
        if (string.IsNullOrEmpty(Key))//選錯海域
        {

        }
        else
        {

        }
    }
}
