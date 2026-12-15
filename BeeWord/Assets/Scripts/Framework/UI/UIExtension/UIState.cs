using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using TMPro;
using static UIState;
using System.IO;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using Slot.Config;
using UnityEngine.AddressableAssets;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class UIState : MonoBehaviour
{
    [Serializable]
    public class ActiveModule
    {
        public string name => "隐藏组件";
        public bool isFoldout = true;
        public bool isFoldoutTemp = true;
        public GameObject gameObject = null;
        public bool isGameObject = false;
        public bool isActive = false;
        public bool isActiveTemp = false;

        public void Init()
        {
            isGameObject = true;
            isActiveTemp = isActive = gameObject.activeSelf;
        }
    }

    [Serializable]
    public class TransformModule
    {
        public string name => "坐标组件";
        public bool isFoldout = true;
        public bool isFoldoutTemp = true;
        public GameObject gameObject = null;
        public bool isGameObject = false;
        public RectTransform rectTransform = null;
        public Vector3 position = Vector3.zero;
        public Vector2 positionTemp = Vector3.zero;
        public Vector2 widthHeight = Vector2.zero;
        public Vector2 widthHeightTemp = Vector3.zero;
        public Vector3 rotation = Vector3.zero;
        public Vector2 rotationTemp = Vector3.zero;
        public Vector3 scale = Vector3.zero;
        public Vector2 scaleTemp = Vector3.zero;

        public void Init()
        {
            isGameObject = true;
            rectTransform = gameObject.GetComponent<RectTransform>();
            positionTemp = position = rectTransform.anchoredPosition3D;
            rotationTemp = rotation = rectTransform.localEulerAngles;
            scaleTemp = scale = rectTransform.localScale;
            widthHeightTemp = widthHeight = rectTransform.sizeDelta;
        }
    }

    [Serializable]
    public class ImageModule
    {
        public string name => "图片组件";
        public bool isFoldout = true;
        public bool isFoldoutTemp = true;
        public GameObject gameObject = null;
        public bool isGameObject = false;
        public Image image = null;
        public Sprite sprite = null;
        public Sprite spriteTemp = null;
        public string spriteAddressable = string.Empty;
        public string spriteAddressableTemp = string.Empty;
        public Color color = Color.white;
        public Color colorTemp = Color.white;
        public bool isNative = false;
        public Vector2 nativeSize = Vector2.zero;

        public void Init()
        {
            isGameObject = true;
            image = gameObject.GetComponent<Image>();
            spriteTemp = sprite = image.sprite;
            colorTemp = color = image.color;
            nativeSize = gameObject.GetComponent<RectTransform>().sizeDelta;
        }
    }

    [Serializable]
    public class TextModule
    {
        public string name => "文本组件";
        public bool isFoldout = true;
        public bool isFoldoutTemp = true;
        public GameObject gameObject = null;
        public bool isGameObject = false;
        public TextMeshProUGUI text = null;
        public Color color = Color.white;
        public Color colorTemp = Color.white;
        public float size = 0;
        public float sizeTemp = 0;
        public string content = string.Empty;
        public string contentTemp = string.Empty;
        public string languageId = string.Empty;

        public void Init()
        {
            isGameObject = true;
            text = gameObject.GetComponent<TextMeshProUGUI>();
            colorTemp = color = text.color;
            sizeTemp = size = text.fontSize;
            contentTemp = content = text.text;
            languageId = string.Empty;
        }
    }

    [Serializable]
    public class ModuleContainer
    {
        public List<ActiveModule> activeModules = new List<ActiveModule>();
        public List<TransformModule> transformModules = new List<TransformModule>();
        public List<ImageModule> imageModules = new List<ImageModule>();
        public List<TextModule> textModules = new List<TextModule>();
        public bool isFoldoutInitState = false; //是否展开还原状态
    }

    // State包含的组件
    [HideInInspector] public List<ModuleContainer> states = new List<ModuleContainer>();
    [HideInInspector] public List<string> names = new List<string>();
    [HideInInspector] [NonSerialized] public int curIndex = -1;

    public void SetState(string name)
    {
        Revert();
        SetStateWithoutRevert(name);
    }

    public void SetStateWithoutRevert(string name)
    {
        curIndex = -1;
        for (int i = 0; i < names.Count; i++)
        {
            if (name == names[i])
            {
                curIndex = i;
                break;
            }
        }

        if (curIndex == -1)
            return;
        var state = states[curIndex];
        foreach (var item in state.activeModules)
        {
            if (item.gameObject == null)
                continue;
            item.gameObject.SetActive(item.isActive);
        }

        foreach (var item in state.transformModules)
        {
            if (item.gameObject == null)
                continue;
            item.rectTransform.localEulerAngles = item.rotation;
            item.rectTransform.localScale = item.scale;
            item.rectTransform.sizeDelta = item.widthHeight;
            item.rectTransform.anchoredPosition3D = item.position;
        }

        foreach (var item in state.imageModules)
        {
            if (item.gameObject == null)
                continue;
            item.image.color = item.color;
            if (!Application.isPlaying || item.spriteAddressable == string.Empty)
            {
                item.image.sprite = item.sprite;
            }
            else
            {
                if (item.spriteAddressable.EndsWith(".png"))
                {
#if BEEWORD_DH_ONLINE
                    AssetsManager.LoadSpriteAsync(item.spriteAddressableTemp, (Sprite sprite) =>
                    { 
                         if (item.image != null && !ReferenceEquals(item.image, null))
                        item.image.sprite = sprite;
                    });
#endif
                }
                else
                {
                    var temp = item;
#if BEEWORD_DH_ONLINE
                    AssetsManager.LoadSpriteAsync(CorrectSpriteAddressablePath(temp.spriteAddressable), (Sprite sprite) =>
                    {
                        if (temp.image != null && !ReferenceEquals(temp.image, null))
                            temp.image.sprite = sprite;
                    });
#endif
                }
            }

            if (item.isNative)
                item.image.SetNativeSize();
        }

        foreach (var item in state.textModules)
        {
            if (item.gameObject == null)
                continue;
            item.text.color = item.color;
            item.text.fontSize = item.size;
            if (!Application.isPlaying)
            {
                item.text.text = item.content;
            }
            else
            {
                var config = ConfigCenter.GlobalLanguageCfgColl.GetDataById(item.languageId);
                if (config != null)
                    item.text.text = config.Name;
                else
                    item.text.text = item.content;
            }
        }
    }

    public string GetState()
    {
        return curIndex == -1 || names.Count <= curIndex ? string.Empty : names[curIndex];
    }

    public void Revert()
    {
        if (curIndex == -1)
            return;
        var state = states[curIndex];
        foreach (var item in state.activeModules)
        {
            if (item.gameObject == null)
                continue;
            item.gameObject.SetActive(item.isActiveTemp);
        }

        foreach (var item in state.transformModules)
        {
            if (item.gameObject == null)
                continue;
            item.rectTransform.localEulerAngles = item.rotationTemp;
            item.rectTransform.localScale = item.scaleTemp;
            item.rectTransform.sizeDelta = item.widthHeightTemp;
            item.rectTransform.anchoredPosition3D = item.positionTemp;
        }

        // foreach (var item in state.imageModules)
        // {
        //     if (item.gameObject == null)
        //         continue;
        //     item.image.color = item.colorTemp;
        //     if (!Application.isPlaying || item.spriteAddressableTemp == string.Empty)
        //     {
        //         item.image.sprite = item.spriteTemp;
        //     }
        //     else
        //     {
        //         if (item.spriteAddressableTemp.EndsWith(".png"))
        //         {
        //             AssetsManager.LoadSpriteAsync(item.spriteAddressableTemp, (Sprite sprite) =>
        //             { 
        //                  if (item.image != null && !ReferenceEquals(item.image, null))
        //                 item.image.sprite = sprite;
        //             });
        //         }
        //         else
        //         {
        //             AssetsManager.LoadSpriteAsync(CorrectSpriteAddressablePath(item.spriteAddressableTemp), (Sprite sprite) =>
        //             {
        //                 if (item.image != null && !ReferenceEquals(item.image, null))
        //                     item.image.sprite = sprite;
        //             });
        //         }
        //     }

        //     item.gameObject.GetComponent<RectTransform>().sizeDelta = item.nativeSize;
        // }

        foreach (var item in state.textModules)
        {
            if (item.gameObject == null)
                continue;
            item.text.color = item.colorTemp;
            item.text.fontSize = item.sizeTemp;
            if (Application.isPlaying)
            {
                var config = ConfigCenter.GlobalLanguageCfgColl.GetDataById(item.languageId);
                if (config != null)
                    item.text.text = config.Name;
                else
                    item.text.text = item.contentTemp;
            }
        }
    }

    private string CorrectSpriteAddressablePath(string path)
    {
        return path.Replace("\\", "/").Replace("Assets/GameRes/", "");
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(UIState))]
public class UIStateEditor : Editor
{
    UIState uiState;
    List<ModuleContainer> states => uiState.states;
    List<string> names => uiState.names;

    int curIndex
    {
        get => uiState.curIndex;
        set => uiState.curIndex = value;
    }

    int curIndexTemp = -1;

    private void OnEnable()
    {
        if (Application.isPlaying)
            return;
        if (target == null)
            return;
        uiState = target as UIState;
        SetInitValue();
        //curIndexTemp = curIndex = -1;
        Undo.undoRedoPerformed = () =>
        {
            EditorUtility.SetDirty(target);
            uiState.SetStateWithoutRevert(names[curIndex]);
        };
        EditorUtility.SetDirty(target);
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (Application.isPlaying)
            return;
        if (uiState == null)
            return;

        Undo.RecordObject(target, "uiState");

        DrawStateButton();

        JudgeChangeTab();

        GUILayout.BeginVertical();
        if (curIndex != -1)
        {
            DrawControllerInspector();
            DrawInitControllerInspector();
            DrawAddController();
        }

        GUILayout.EndVertical();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
            uiState.SetStateWithoutRevert(names[curIndex]);
        }
    }

    private void OnDisable()
    {
        if (Application.isPlaying)
            return;
        if (target == null)
            return;
        uiState.Revert();
        Undo.undoRedoPerformed = null;
    }

    private void DrawStateButton() //新增State按钮
    {
        GUILayout.BeginHorizontal();
        curIndex = Mathf.Clamp(curIndex, -1, names.Count - 1);
        if (names.Count > 0)
        {
            if (curIndex == -1)
                curIndex = 0;
            EditorGUI.BeginChangeCheck();
            curIndex = EditorGUILayout.Popup(curIndex, names.ToArray());
            EditorGUI.EndChangeCheck();
            var name = EditorGUILayout.TextField(names[curIndex]);
            if (name != names[curIndex])
            {
                name = ObjectNames.GetUniqueName(names.ToArray(), name);
                names[curIndex] = name;
            }
        }

        if (GUILayout.Button("新增"))
        {
            if (curIndex == -1)
                names.Add("state");
            else
                names.Add(ObjectNames.GetUniqueName(names.ToArray(), "state"));
            curIndex = names.Count - 1;
            states.Add(new ModuleContainer());
        }

        if (names.Count > 0 && GUILayout.Button("删除"))
        {
            names.RemoveAt(curIndex);
            states.RemoveAt(curIndex);
            if (names.Count == 0)
                curIndex = -1;
            else
                curIndex--;
        }

        if (names.Count > 0 && GUILayout.Button("预览"))
        {
            uiState.SetState(names[curIndex]);
        }

        if (names.Count > 0 && GUILayout.Button("还原"))
        {
            uiState.Revert();
        }

        GUILayout.EndHorizontal();
    }

    private void JudgeChangeTab() //判断是否切换了页签需要还原
    {
        if (curIndexTemp == -1)
        {
            curIndexTemp = curIndex;
            return;
        }

        if (curIndex != curIndexTemp)
        {
            int temp = curIndex;
            curIndex = Mathf.Clamp(curIndexTemp, -1, names.Count - 1);
            uiState.Revert();
            curIndexTemp = curIndex = temp;
        }
    }

    private void DrawControllerInspector() //画出每个控制组件
    {
        if (states.Count <= curIndex)
            return;
        var state = states[curIndex];
        DrawActive(state);
        DrawTransform(state);
        DrawImage(state);
        DrawText(state);
    }

    private void DrawActive(ModuleContainer state)
    {
        for (int i = 0; i < state.activeModules.Count; i++)
        {
            var item = state.activeModules[i];
            item.isFoldout = EditorGUILayout.Foldout(item.isFoldout, item.name);
            if (item.isFoldout)
            {
                var module = item as ActiveModule;
                GUILayout.BeginHorizontal();
                module.gameObject = (GameObject)EditorGUILayout.ObjectField("组件", module.gameObject, typeof(GameObject), true);
                if (GUILayout.Button("删除", GUILayout.Width(35)))
                {
                    state.activeModules.RemoveAt(i);
                    i--;
                }

                if (GUILayout.Button("重置", GUILayout.Width(35)) && module.gameObject != null)
                {
                    module.isActive = false;
                }

                GUILayout.EndHorizontal();
                if (module.gameObject != null)
                {
                    if (!module.isGameObject)
                    {
                        module.Init();
                    }

                    module.isActive = GUILayout.Toggle(module.isActive, "激活");
                }
                else
                {
                    module.isGameObject = false;
                }
            }
        }
    }

    private void DrawTransform(ModuleContainer state)
    {
        for (int i = 0; i < state.transformModules.Count; i++)
        {
            var item = state.transformModules[i];
            item.isFoldout = EditorGUILayout.Foldout(item.isFoldout, item.name);
            if (item.isFoldout)
            {
                GUILayout.BeginHorizontal();
                var go = (RectTransform)EditorGUILayout.ObjectField("组件", item.rectTransform, typeof(RectTransform), true);
                if (GUILayout.Button("删除", GUILayout.Width(35)))
                {
                    states[curIndex].transformModules.RemoveAt(i);
                    i--;
                }

                if (GUILayout.Button("重置", GUILayout.Width(35)) && item.gameObject != null)
                {
                    item.position = item.rectTransform.anchoredPosition3D;
                    item.rotation = item.rectTransform.localEulerAngles;
                    item.scale = item.rectTransform.localScale;
                    item.widthHeight = item.rectTransform.sizeDelta;
                }

                GUILayout.EndHorizontal();
                if (go != null)
                {
                    item.gameObject = go.gameObject;
                    if (!item.isGameObject)
                    {
                        item.Init();
                    }

                    item.position = EditorGUILayout.Vector3Field("Position", item.position);
                    item.rotation = EditorGUILayout.Vector3Field("Rotation", item.rotation);
                    item.scale = EditorGUILayout.Vector3Field("Scale", item.scale);
                    item.widthHeight = EditorGUILayout.Vector2Field("WidthHeight", item.widthHeight);
                }
                else
                {
                    item.isGameObject = false;
                }
            }
        }
    }

    private void DrawImage(ModuleContainer state)
    {
        for (int i = 0; i < state.imageModules.Count; i++)
        {
            var item = state.imageModules[i];
            item.isFoldout = EditorGUILayout.Foldout(item.isFoldout, item.name);
            if (item.isFoldout)
            {
                GUILayout.BeginHorizontal();
                var go = (Image)EditorGUILayout.ObjectField("组件", item.image, typeof(Image), true);
                if (GUILayout.Button("删除", GUILayout.Width(35)))
                {
                    states[curIndex].imageModules.RemoveAt(i);
                    i--;
                }

                if (GUILayout.Button("重置", GUILayout.Width(35)) && item.gameObject != null)
                {
                    item.sprite = item.image.sprite;
                    item.color = item.image.color;
                    item.isNative = false;
                }

                GUILayout.EndHorizontal();
                if (go != null)
                {
                    item.gameObject = go.gameObject;
                    if (!item.isGameObject)
                    {
                        item.Init();
                    }

                    item.sprite = (Sprite)EditorGUILayout.ObjectField("Sprite", item.sprite, typeof(Sprite), true, GUILayout.Height(EditorGUIUtility.singleLineHeight));
                    item.color = EditorGUILayout.ColorField("Color", item.color);
                    item.isNative = GUILayout.Toggle(item.isNative, "SetNative");
                    if (item.sprite != null)
                    {
                        item.spriteAddressable = GetSpriteAddressablePath(item.sprite);
                        EditorGUILayout.LabelField("Addressable", item.spriteAddressable);
                    }
                    else
                    {
                        item.spriteAddressable = string.Empty;
                    }
                }
                else
                {
                    item.isGameObject = false;
                }
            }
        }
    }

    private void DrawText(ModuleContainer state)
    {
        for (int i = 0; i < state.textModules.Count; i++)
        {
            var item = state.textModules[i];
            item.isFoldout = EditorGUILayout.Foldout(item.isFoldout, item.name);
            if (item.isFoldout)
            {
                GUILayout.BeginHorizontal();
                var go = (TextMeshProUGUI)EditorGUILayout.ObjectField("组件", item.text, typeof(TextMeshProUGUI), true);
                if (GUILayout.Button("删除", GUILayout.Width(35)))
                {
                    states[curIndex].textModules.RemoveAt(i);
                    i--;
                }

                if (GUILayout.Button("重置", GUILayout.Width(35)) && item.gameObject != null)
                {
                    item.content = item.text.text;
                    item.color = item.text.color;
                    item.size = item.text.fontSize;
                }

                GUILayout.EndHorizontal();
                if (go != null)
                {
                    item.gameObject = go.gameObject;
                    if (!item.isGameObject)
                    {
                        item.Init();
                    }

                    item.content = EditorGUILayout.TextField("文本", item.content);
                    item.languageId = EditorGUILayout.TextField("多语言Id", item.languageId);
                    item.color = EditorGUILayout.ColorField("Color", item.color);
                    item.size = EditorGUILayout.FloatField("大小", item.size);
                }
                else
                {
                    item.isGameObject = false;
                }
            }
        }
    }

    private void DrawInitControllerInspector() //画出每个控制组件的初始值
    {
        if (states.Count <= curIndex)
            return;
        var state = states[curIndex];
        if (state.activeModules.Count == 0 && state.transformModules.Count == 0 && state.imageModules.Count == 0 && state.textModules.Count == 0)
            return;
        bool isGameObjcet = false;
        foreach (var item in state.activeModules)
        {
            if (item.isGameObject)
            {
                isGameObjcet = true;
                break;
            }
        }

        foreach (var item in state.transformModules)
        {
            if (item.isGameObject)
            {
                isGameObjcet = true;
                break;
            }
        }

        foreach (var item in state.imageModules)
        {
            if (item.isGameObject)
            {
                isGameObjcet = true;
                break;
            }
        }

        foreach (var item in state.textModules)
        {
            if (item.isGameObject)
            {
                isGameObjcet = true;
                break;
            }
        }

        if (!isGameObjcet)
        {
            return;
        }

        state.isFoldoutInitState = EditorGUILayout.Foldout(state.isFoldoutInitState, "初始状态");
        EditorGUI.indentLevel++;
        if (state.isFoldoutInitState)
        {
            DrawActiveInit(state);
            DrawTransformInit(state);
            DrawImageInit(state);
            DrawTextInit(state);
        }

        EditorGUI.indentLevel--;
    }

    private void DrawActiveInit(ModuleContainer state)
    {
        for (int i = 0; i < state.activeModules.Count; i++)
        {
            var item = state.activeModules[i];
            if (!item.isGameObject)
                return;
            item.isFoldoutTemp = EditorGUILayout.Foldout(item.isFoldoutTemp, $"{item.name}({item.gameObject.name})");
            if (item.isFoldoutTemp)
            {
                var module = item as ActiveModule;
                module.isActiveTemp = GUILayout.Toggle(module.isActiveTemp, "激活");
            }
        }
    }

    private void DrawTransformInit(ModuleContainer state)
    {
        for (int i = 0; i < state.transformModules.Count; i++)
        {
            var item = state.transformModules[i];
            if (!item.isGameObject)
                return;
            item.isFoldoutTemp = EditorGUILayout.Foldout(item.isFoldoutTemp, $"{item.name}({item.gameObject.name})");
            if (item.isFoldoutTemp)
            {
                item.positionTemp = EditorGUILayout.Vector3Field("Position", item.positionTemp);
                item.rotationTemp = EditorGUILayout.Vector3Field("Rotation", item.rotationTemp);
                item.scaleTemp = EditorGUILayout.Vector3Field("Scale", item.scaleTemp);
                item.widthHeightTemp = EditorGUILayout.Vector2Field("WidthHeight", item.widthHeightTemp);
            }
        }
    }

    private void DrawImageInit(ModuleContainer state)
    {
        for (int i = 0; i < state.imageModules.Count; i++)
        {
            var item = state.imageModules[i];
            if (!item.isGameObject)
                return;
            item.isFoldoutTemp = EditorGUILayout.Foldout(item.isFoldoutTemp, $"{item.name}({item.gameObject.name})");
            if (item.isFoldoutTemp)
            {
                item.spriteTemp =
                    (Sprite)EditorGUILayout.ObjectField("Sprite", item.spriteTemp, typeof(Sprite), true, GUILayout.Height(EditorGUIUtility.singleLineHeight));
                item.colorTemp = EditorGUILayout.ColorField("Color", item.colorTemp);
                item.nativeSize = EditorGUILayout.Vector2Field("NativeSize", item.nativeSize);
                if (item.spriteTemp != null)
                {
                    item.spriteAddressableTemp = GetSpriteAddressablePath(item.spriteTemp);
                    EditorGUILayout.LabelField("Addressable", item.spriteAddressableTemp);
                }
                else
                {
                    item.spriteAddressableTemp = string.Empty;
                }
            }
        }
    }

    private void DrawTextInit(ModuleContainer state)
    {
        for (int i = 0; i < state.textModules.Count; i++)
        {
            var item = state.textModules[i];
            if (!item.isGameObject)
                return;
            item.isFoldoutTemp = EditorGUILayout.Foldout(item.isFoldoutTemp, $"{item.name}({item.gameObject.name})");
            if (item.isFoldoutTemp)
            {
                item.contentTemp = EditorGUILayout.TextField("文本", item.contentTemp);
                item.colorTemp = EditorGUILayout.ColorField("Color", item.colorTemp);
                item.sizeTemp = EditorGUILayout.FloatField("大小", item.sizeTemp);
            }
        }
    }

    private void DrawAddController() //增加控制组件
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("增加控制组件"))
        {
            var options = new GUIContent[]
            {
                new GUIContent("隐藏组件"),
                new GUIContent("坐标组件"),
                new GUIContent("图片组件"),
                new GUIContent("文本组件")
            };
            var current = Event.current;
            var mousePostion = current.mousePosition;
            var width = options.Length;
            var height = 100;
            var position = new Rect(mousePostion.x, mousePostion.y - height, width, height);
            var selected = -1;
            EditorUtility.DisplayCustomMenu(position, options, selected, delegate(object CBuserData, string[] CBoptions, int CBselected)
            {
                string name = CBoptions[CBselected];
                switch (name)
                {
                    case "隐藏组件":
                        states[curIndex].activeModules.Add(new ActiveModule());
                        break;
                    case "坐标组件":
                        states[curIndex].transformModules.Add(new TransformModule());
                        break;
                    case "图片组件":
                        states[curIndex].imageModules.Add(new ImageModule());
                        break;
                    case "文本组件":
                        states[curIndex].textModules.Add(new TextModule());
                        break;
                    default:
                        break;
                }
            }, null);
        }

        GUILayout.EndHorizontal();
    }

    private string GetSpriteAddressablePath(Sprite sprite)
    {
        var path = AssetDatabase.GetAssetPath(sprite);
        if (path.Contains("/bgs/")) //大图
        {
            return path.Replace("Assets/GameRes/", "");
        }
        else //图集
        {
            var directory = Path.GetDirectoryName(path);
            directory = directory.Replace("Assets/GameRes/", "") + ".spriteatlas";
            var file = Path.GetFileNameWithoutExtension(path);
            return $"{directory}[{file}]";
        }
    }

    private void SetInitValue() //设置初始值
    {
        foreach (var state in states)
        {
            foreach (var item in state.activeModules)
            {
                if (!item.isGameObject)
                    continue;
                item.isActiveTemp = item.gameObject.activeSelf;
            }

            foreach (var item in state.transformModules)
            {
                if (!item.isGameObject)
                    continue;
                var transform = item.gameObject.GetComponent<RectTransform>();
                item.positionTemp = transform.anchoredPosition3D;
                item.rotationTemp = transform.localEulerAngles;
                item.scaleTemp = transform.localScale;
                item.widthHeightTemp = transform.sizeDelta;
            }

            foreach (var item in state.imageModules)
            {
                if (!item.isGameObject)
                    continue;
                var image = item.image;
                item.spriteTemp = image.sprite;
                item.spriteAddressableTemp = GetSpriteAddressablePath(image.sprite);
                item.colorTemp = image.color;
                item.nativeSize = item.gameObject.GetComponent<RectTransform>().sizeDelta;
            }

            foreach (var item in state.textModules)
            {
                if (!item.isGameObject)
                    continue;
                var text = item.text;
                item.colorTemp = text.color;
                item.sizeTemp = text.fontSize;
                item.contentTemp = text.text;
            }
        }
    }
}
#endif