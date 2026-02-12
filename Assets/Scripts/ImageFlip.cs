using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 水平或垂直翻轉UI Image的圖
/// <para></para>
/// </summary>
[RequireComponent(typeof(RectTransform), typeof(Graphics)), DisallowMultipleComponent]
public class ImageFlip : MonoBehaviour, IMeshModifier
{
    /*
     * 來源：https://blog.csdn.net/u011428080/article/details/113442373
     */

    /// <summary>
    /// 
    /// </summary>
    [SerializeField]
    FlipType _FlipType = FlipType.Nothing;
    /// <summary>
    /// 
    /// </summary>
    public FlipType FlipType
    {
        get => _FlipType;
        set
        {
            _FlipType = value;
            RefreshMesh();
        }
    }

    /// <summary>
    /// 當腳本第一次加載，或者值發生變化的時候才調用(僅Editor下)
    /// </summary>
    protected void OnValidate()
    {
        RefreshMesh();
    }

    /// <summary>
    /// 
    /// </summary>
    public void RefreshMesh()
    {
        GetComponent<Graphic>().SetVerticesDirty();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Verts"></param>
    public void ModifyMesh(VertexHelper Verts)
    {
        RectTransform RT = transform as RectTransform;

        for (int a = 0; a < Verts.currentVertCount; ++a)
        {
            UIVertex V = new UIVertex();
            Verts.PopulateUIVertex(ref V, a);

            //修改座標
            float X = V.position.x;
            float Y = V.position.y;
            if (_FlipType == FlipType.Horizontal || _FlipType == FlipType.Both)
            {
                X = 2 * RT.rect.center.x - V.position.x;
            }
            if (_FlipType == FlipType.Vertical || _FlipType == FlipType.Both)
            {
                Y = 2 * RT.rect.center.y - V.position.y;
            }
            V.position = new Vector3(X, Y, V.position.z);

            //套用
            Verts.SetUIVertex(V, a);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="Mesh"></param>
    public void ModifyMesh(Mesh Mesh)
    {

    }
}

/// <summary>
/// 仿照NGUI的效果，添加了四種列舉，對應四種翻轉效果
/// </summary>
public enum FlipType
{
    Nothing,
    Horizontal,
    Vertical,
    Both
}