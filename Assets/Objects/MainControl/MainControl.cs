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

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
