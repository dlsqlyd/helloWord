using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SP.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIBgBlur : MonoBehaviour
{
    // 高斯模糊迭代次数
    [Range(0, 4)]
    public int Iterations = 3;
    // 每次迭代纹理坐标偏移的速度
    [Range(0.2f, 3.0f)]
    public float BlurSpread = 0.6f;
    // 降采样比率 
    [Range(1, 8)]
    public int DownSample = 2;
    public RawImage rawImage;
    private RawImage _blurImage;
    private RenderTexture _srcTexture, _destTexture;
    private Texture2D _texture2D;
    private Material _material; 
    private Canvas canvas,parentCanvas;
    private void Awake()
    {
        _blurImage = rawImage;
        _material = _blurImage.material;
        _blurImage.material = null;
        _blurImage.gameObject.SetActive(false);
        _srcTexture = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
        _destTexture = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
        canvas = _blurImage.GetComponent<Canvas>();
        parentCanvas = _blurImage.transform.parent.GetComponent<Canvas>();
        ManagerCenter.UiMgr.openUICall += OpenUI;
        ManagerCenter.UiMgr.closeUICall += CloseUI;
    }

    private void OnDestroy()
    {
        ManagerCenter.UiMgr.openUICall -= OpenUI;
        ManagerCenter.UiMgr.closeUICall -= CloseUI;
    }

    public void OpenUI(string ui)
    {
        BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
        if(baseUI != null && baseUI.IsBlur)
        { 
            int sort = baseUI.BaseCanvas.sortingOrder - 1;
            SetSortingOrder(sort);
            SetEnanble(true); 
        } 
    }

    public void CloseUI()
    {
        List<BaseUI> baseUIs  = ManagerCenter.UiMgr.GetShowUIList(); 
        if(baseUIs.Count == 0 || baseUIs.Count == 1)
        {
            _blurImage.gameObject.SetActive(false);
            return;
        }
        BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
        if(baseUI != null && baseUI.IsBlur)
        {
            if(!_blurImage.gameObject.activeSelf)
            { 
                SetEnanble(true); 
            } 
            int sort = baseUI.BaseCanvas.sortingOrder - 1;
            SetSortingOrder(sort);
        }
        else
        {
            _blurImage.gameObject.SetActive(false);
        }
    }

    public void SetSortingOrder(int order)
    { 
        canvas.overrideSorting = true;
        canvas.sortingOrder = order;
    }

    public void SetEnanble(bool isOK)
    {
        Camera camera = Camera.main;  
        if (isOK)
            DrawCameraBlur(camera,ManagerCenter.UiMgr.uiCamera,parentCanvas);
        _blurImage.gameObject.SetActive(isOK && camera != null);
    } 

    /// <summary>
    /// 绘制相机的图片
    /// </summary> 
    private void DrawCameraBlur(Camera mainCamera,Camera uiCamera ,Canvas canvas)
    { 
        if (mainCamera == null)
            return; 
        int mainCullingMask = mainCamera.cullingMask;
        //把所有相机设置为主相机
        uiCamera.gameObject.SetActive(false);
        mainCamera.cullingMask = (1 << 0) + (1 << 1) + (1 << 2) + (1 << 3) + (1 << 4) + (1 << 5);
        canvas.worldCamera = mainCamera;
        var texRect = new Rect(0, 0, _destTexture.width, _destTexture.height);
        RenderTexture originRT = mainCamera.targetTexture;      // 临时把camera中的targetTexture替换掉 
        mainCamera.targetTexture = _srcTexture;
        mainCamera.Render();
        OnRender(_srcTexture, _destTexture);
        // 设置当前活动的渲染纹理
        RenderTexture.active = _destTexture;
        if (_texture2D == null)
            _texture2D = new Texture2D(_destTexture.width, _destTexture.height, TextureFormat.RGB24, false);
        _texture2D.ReadPixels(texRect, 0, 0);                  // 读取的是 RenderTexture.active 中的像素
        _texture2D.Apply(); 
        RenderTexture.active = null;
        mainCamera.targetTexture = originRT;
        _blurImage.texture = _texture2D;  
        //恢复相机
        uiCamera.gameObject.SetActive(true);
        mainCamera.cullingMask = mainCullingMask;
        canvas.worldCamera = uiCamera;
        Debug.Log("截屏成功!!!");
    }

    /// <summary>
    /// 用Shader渲染高斯模糊
    /// </summary> 
    private void OnRender(RenderTexture src, RenderTexture dest)
    {
        if (_material != null)
        {
            // 降采样的纹理宽度
            int rtW = src.width / DownSample;
            // 降采样的纹理高度
            int rtH = src.height / DownSample;
            RenderTexture buffer0 = RenderTexture.GetTemporary(rtW, rtH, 0);
            // 滤波模式设置为双线性
            buffer0.filterMode = FilterMode.Bilinear;
            Graphics.Blit(src, buffer0);
            for (int i = 0; i < Iterations; i++)
            {
                // 设置模糊尺寸(纹理坐标的偏移量)
                _material.SetFloat("_BlurSize", 1.0f + i * BlurSpread);
                RenderTexture buffer1 = RenderTexture.GetTemporary(rtW, rtH, 0);
                // 渲染垂直的Pass
                Graphics.Blit(buffer0, buffer1, _material, 0);
                RenderTexture.ReleaseTemporary(buffer0);
                buffer0 = buffer1;
                buffer1 = RenderTexture.GetTemporary(rtW, rtH, 0);
                // 渲染水平的Pass
                Graphics.Blit(buffer0, buffer1, _material, 1);
                RenderTexture.ReleaseTemporary(buffer0);
                buffer0 = buffer1;
            }
            Graphics.Blit(buffer0, dest);
            RenderTexture.ReleaseTemporary(buffer0);
        }
        else
        {
            Graphics.Blit(src, dest);
        }
    }
}