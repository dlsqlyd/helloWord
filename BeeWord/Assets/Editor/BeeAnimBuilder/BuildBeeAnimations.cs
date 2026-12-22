#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public static class BuildBeeAnimations
{
    const string SpriteDir = "Assets/GameRes/ui/img/beeanimation";
    const string AnimDir = "Assets/GameRes/anims/bee";
    const string ControllerPath = AnimDir + "/bee.controller";
    const string PrefabPath = "Assets/GameRes/prefabs/ui/gamemain/gm_bee_obj.prefab";
    const string ImgPath = "e_bee_img";

    static string TempDir => Path.Combine(Application.dataPath, "..", "Temp");
    static string Marker => Path.Combine(TempDir, "BeeAnimBuilder.done");
    static string ResultFile => Path.Combine(TempDir, "BeeAnimBuilderResult.txt");
    static string ErrorFile => Path.Combine(TempDir, "BeeAnimBuilderError.txt");

    // state, 文件名前缀, 帧数, 每帧时长(秒), 是否循环, 是否自动衔接到下一状态
    struct AnimDef
    {
        public string state; public string prefix; public int count; public float frameDur; public bool loop; public string next;
        public AnimDef(string s, string p, int c, float d, bool l, string n)
        { state = s; prefix = p; count = c; frameDur = d; loop = l; next = n; }
    }

    static readonly AnimDef[] Defs =
    {
        new AnimDef("idle",    "bee_idle",    6, 0.110f, true,  null),
        new AnimDef("takeoff", "bee_takeoff", 5, 0.070f, false, "fly"),
        new AnimDef("fly",     "bee_fly",     8, 0.090f, true,  null),
        new AnimDef("harvest", "bee_harvest", 8, 0.085f, false, "carry"),
        new AnimDef("carry",   "bee_carry",   8, 0.090f, true,  null),
        new AnimDef("enter",   "bee_enter",   8, 0.070f, false, "idle"),
    };

    [InitializeOnLoadMethod]
    static void AutoRun()
    {
        // 完整资源已有稳定 GUID，清理 Temp 后也不自动删除重建。
        if (File.Exists(Marker) || (File.Exists(ControllerPath) && File.Exists(PrefabPath) &&
            Array.TrueForAll(Defs, d => File.Exists(AnimDir + "/" + d.prefix + ".anim")))) return;
        EditorApplication.delayCall += () =>
        {
            if (File.Exists(Marker)) return;
            try
            {
                Build();
                File.WriteAllText(Marker, "ok");
            }
            catch (Exception e)
            {
                Directory.CreateDirectory(TempDir);
                File.WriteAllText(ErrorFile, e.ToString());
                Debug.LogException(e);
            }
        };
    }

    [MenuItem("Tools/BeeWord/重建蜜蜂序列帧动画")]
    public static void Build()
    {
        Directory.CreateDirectory(AnimDir);
        Directory.CreateDirectory(TempDir);
        if (File.Exists(ErrorFile)) File.Delete(ErrorFile);
        AssetDatabase.Refresh();

        var sb = new System.Text.StringBuilder();

        // 1) 生成 AnimationClip
        var clips = new Dictionary<string, AnimationClip>();
        foreach (var d in Defs)
        {
            var keys = new ObjectReferenceKeyframe[d.count];
            for (int i = 0; i < d.count; i++)
            {
                string path = string.Format("{0}/{1}_{2:00}.png", SpriteDir, d.prefix, i + 1);
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sp == null) throw new Exception("找不到 Sprite: " + path);
                keys[i] = new ObjectReferenceKeyframe { time = i * d.frameDur, value = sp };
            }
            string clipPath = AnimDir + "/" + d.prefix + ".anim";
            AssetDatabase.DeleteAsset(clipPath);
            var clip = new AnimationClip();
            clip.frameRate = 1f / d.frameDur;
            clip.wrapMode = d.loop ? WrapMode.Loop : WrapMode.ClampForever;
            var binding = EditorCurveBinding.PPtrCurve(ImgPath, typeof(Image), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = d.loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.CreateAsset(clip, clipPath);
            clips[d.state] = clip;
            sb.AppendLine(string.Format("clip {0}: {1} frames x {2:F3}s, loop={3}", d.state, d.count, d.frameDur, d.loop));
        }

        // 2) 生成 AnimatorController：6 个状态 + 6 个 Trigger 参数 + AnyState 切换
        AssetDatabase.DeleteAsset(ControllerPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        var sm = ctrl.layers[0].stateMachine;
        var states = new Dictionary<string, AnimatorState>();
        foreach (var d in Defs)
        {
            ctrl.AddParameter(d.state, AnimatorControllerParameterType.Trigger);
            var st = sm.AddState(d.state);
            st.motion = clips[d.state];
            st.writeDefaultValues = true;
            states[d.state] = st;
        }
        sm.defaultState = states["idle"];
        foreach (var d in Defs)
        {
            var st = states[d.state];
            var t = sm.AddAnyStateTransition(st);
            t.hasExitTime = false;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.canTransitionToSelf = false;
            t.AddCondition(AnimatorConditionMode.If, 0f, d.state);
        }
        foreach (var d in Defs)
        {
            if (string.IsNullOrEmpty(d.next)) continue;
            var t = states[d.state].AddTransition(states[d.next]);
            t.hasExitTime = true;
            t.exitTime = 1f;
            t.hasFixedDuration = true;
            t.duration = 0f;
            t.offset = 0f;
        }
        EditorUtility.SetDirty(ctrl);
        AssetDatabase.SaveAssets();
        sb.AppendLine("controller: " + ControllerPath);

        // 3) 绑定到 gm_bee_obj 预制体：根节点加 Animator，并指定 Controller
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        if (root == null) throw new Exception("打不开预制体: " + PrefabPath);
        var animator = root.GetComponent<Animator>();
        if (animator == null) animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = ctrl;
        animator.applyRootMotion = false;
        animator.updateMode = AnimatorUpdateMode.Normal;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var img = root.GetComponentInChildren<Image>(true);
        if (img != null)
        {
            var idle0 = AssetDatabase.LoadAssetAtPath<Sprite>(SpriteDir + "/bee_idle_01.png");
            if (idle0 != null) img.sprite = idle0;
            img.preserveAspect = true;
            sb.AppendLine("e_bee_img sprite = bee_idle_01, preserveAspect = true");
        }
        else sb.AppendLine("WARN: 找不到 Image 组件");

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.ImportAsset(PrefabPath);

        sb.AppendLine("prefab: " + PrefabPath + " -> Animator + " + ControllerPath);
        File.WriteAllText(ResultFile, sb.ToString());
        Debug.Log("[BuildBeeAnimations] done\n" + sb);
    }
}
#endif