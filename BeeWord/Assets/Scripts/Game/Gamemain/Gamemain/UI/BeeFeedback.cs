using DG.Tweening;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    internal static class BeeFeedback
    {
        private static Sprite puff;
        private static AudioClip crack;
        private static float nextPulse;

        private static Sprite Puff()
        {
            if (puff) return puff;
            var tex = new Texture2D(48,48,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp };
            for (int y=0;y<48;y++)
            for (int x=0;x<48;x++)
            {
                float r = new Vector2(x-23.5f,y-23.5f).magnitude / 23.5f;
                tex.SetPixel(x,y,new Color(1,1,1,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,1,r))));
            }
            tex.Apply(false,true);
            return puff = Sprite.Create(tex,new Rect(0,0,48,48),Vector2.one*.5f,48,0,SpriteMeshType.FullRect);
        }

        public static Image ImageAt(Transform parent, string name, Vector2 size, Color color, Sprite sprite=null)
        {
            var go = new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));
            go.layer = parent.gameObject.layer;
            var image = go.GetComponent<Image>();
            image.transform.SetParent(parent,false);
            image.rectTransform.sizeDelta = size;
            image.sprite = sprite;
            image.raycastTarget = false;
            image.color = color;
            return image;
        }

        public static void Burst(Transform root, Vector3 position, bool ice)
        {
            int n = ice ? 8 : 5;
            for (int i=0;i<n;i++)
            {
                float a = i * Mathf.PI * 2 / n + Random.Range(-.2f,.2f);
                var dir = new Vector3(Mathf.Cos(a),Mathf.Sin(a));
                var dot = ImageAt(root,ice?"Ice":"Smoke",ice ? new Vector2(6,14) : Vector2.one * Random.Range(22,35),
                    ice ? Color.Lerp(Color.white,Color.cyan,Random.Range(.1f,.45f)) : new Color(1,.97f,.88f,.84f),
                    ice ? null : Puff());
                var t=dot.transform;
                t.position=position;
                t.localPosition+=dir*(ice?14:5);
                t.localScale=Vector3.one*(ice?1:.45f);
                float time=Random.Range(.22f,.4f);
                var seq=DOTween.Sequence().SetLink(dot.gameObject);
                seq.Append(t.DOLocalMove(t.localPosition+dir*Random.Range(24,47)+Vector3.up*(ice?-14:25),time).SetEase(Ease.OutQuad));
                seq.Join(t.DOScale(ice?.25f:1.4f,time));
                if (ice) seq.Join(t.DOLocalRotate(new Vector3(0,0,a*90),time,RotateMode.FastBeyond360));
                seq.Insert(time*.22f,dot.DOFade(0,time*.78f));
                seq.OnComplete(()=>Object.Destroy(dot.gameObject));
            }
        }

        // 合成短促的冰裂声和两层玻璃泛音，复用音频并跟随音效音量。
        public static void IceSound(AudioSource source)
        {
            if (!crack)
            {
                const int rate=24000;
                var samples=new float[8400];
                var rng=new System.Random(17);
                for (int n=0;n<samples.Length;n++)
                {
                    float t=(float)n/rate;
                    for (int i=0;i<4;i++)
                    {
                        float u=t-i*.028f;
                        if (u<0) continue;
                        float noise=(float)rng.NextDouble()*2-1;
                        float glass=Mathf.Sin(2*Mathf.PI*(1250+390*i)*u)+.34f*Mathf.Sin(2*Mathf.PI*(2680+440*i)*u);
                        samples[n]+=.23f*noise*Mathf.Exp(-145*u)+.09f*glass*Mathf.Exp(-20*u);
                    }
                }
                crack=AudioClip.Create("BeeIceBreak",samples.Length,1,rate,false);
                crack.SetData(samples,0);
            }
            source.PlayOneShot(crack,Mathf.Clamp01(ManagerCenter.SoundMgr.GetEffectVolume()/100f)*.65f);
        }

        public static void Pulse()
        {
            if (Time.unscaledTime < nextPulse) return;
            nextPulse=Time.unscaledTime+.16f;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                activity.Call("runOnUiThread",new AndroidJavaRunnable(() =>
                {
                    try
                    {
                        using var window=activity.Call<AndroidJavaObject>("getWindow");
                        using var decor=window.Call<AndroidJavaObject>("getDecorView");
                        decor.Call<bool>("performHapticFeedback",3);
                    }
                    catch (AndroidJavaException) { }
                    finally { activity.Dispose(); }
                }));
            }
            catch (AndroidJavaException) { }
#elif UNITY_IOS && !UNITY_EDITOR
            if (UnityEngine.iOS.Device.generation != UnityEngine.iOS.DeviceGeneration.Unknown) Handheld.Vibrate();
#endif
        }
    }
}
