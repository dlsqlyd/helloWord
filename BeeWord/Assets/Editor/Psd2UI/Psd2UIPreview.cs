// 批处理用：把生成好的 prefab 渲染成 PNG，肉眼比对 PSD。
//   Unity -batchmode -quit -projectPath <proj> -executeMethod Psd2UI.Psd2UIPreview.Render \
//         -psd2ui-preview <prefab 资产路径> <输出 png 绝对路径> [宽] [高]
// 只是给工具做验收用的，不参与打包。

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Psd2UI
{
    public static class Psd2UIPreview
    {
        public static void Render()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-psd2ui-preview");
            if (i < 0 || i + 2 >= args.Length)
            {
                Debug.LogError("[PSD2UI] 参数不足：-psd2ui-preview <prefab> <out.png> [w] [h]");
                EditorApplication.Exit(2);
                return;
            }
            string prefabPath = args[i + 1];
            string outPath = args[i + 2];
            int w = i + 3 < args.Length ? int.Parse(args[i + 3]) : 1080;
            int h = i + 4 < args.Length ? int.Parse(args[i + 4]) : 1920;

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("[PSD2UI] 找不到 prefab：" + prefabPath);
                EditorApplication.Exit(3);
                return;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(w, h);
            rt.position = Vector3.zero;

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 0;

            var camGo = new GameObject("__psd2ui_cam");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = h * 0.5f;
            cam.aspect = (float)w / h;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 1000f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.16f, 1f);
            cam.transform.position = new Vector3(0, 0, -100);
            canvas.worldCamera = cam;

            var rtex = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rtex;
            Canvas.ForceUpdateCanvases();
            cam.Render();

            RenderTexture.active = rtex;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;

            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Debug.Log("[PSD2UI] preview -> " + outPath);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(camGo);
            UnityEngine.Object.DestroyImmediate(tex);
            rtex.Release();
            UnityEngine.Object.DestroyImmediate(rtex);
            EditorApplication.Exit(0);
        }
    }
}
