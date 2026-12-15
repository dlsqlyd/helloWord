using System;
using System.Collections;
using System.Collections.Generic;
using DHFramework;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = System.Object;

namespace DH.Customer
{
    public class SelectImageControl : MonoBehaviour,IPointerClickHandler
    {
        public int maxNumber;
        public Transform layout;
        public GameObject template;

        private List<ImagePreviewControl> previewControls = new List<ImagePreviewControl>();
        private bool opening = false;
        private IList items;

        public IList Items
        {
            get => items;
            set => items = value;
        }


        private void Start()
        {
#if BEEWORD_DH_ONLINE
            Usdk.Subscribe("ChooseSystemMediaCallback",ChooseSystemMedia);
#endif
        }

        private void OnDestroy()
        {
            foreach (var item in previewControls)
            {
                item.Release();
            }
            
#if BEEWORD_DH_ONLINE
            Usdk.Unsubscribe("ChooseSystemMediaCallback",ChooseSystemMedia);
#endif
        }

        public void OnPointerClick(PointerEventData eventData)
        {
#if UNITY_EDITOR
            var result = UnityEditor.EditorUtility.OpenFilePanel("文件选择测试", $"{Application.dataPath}/GameAssets/UI/Image", "png");
            var data = new List<string>();
            if (!string.IsNullOrEmpty(result))
            {
                data.Add(result);
            }
            ChooseSystemMedia(Newtonsoft.Json.JsonConvert.SerializeObject(data));
            return;
#endif
            if (opening)
            {
                Debug.LogError("Already open system media");
                return;
            }
            
            Dictionary<string, object> info = new Dictionary<string, object>
            {
                {"count", maxNumber},
                {"sourceType", new[] {"album"}},
                {"mediaType", new[] {"image"}},
            };

            opening = true;
#if BEEWORD_DH_ONLINE
            Usdk.CallService("ChooseSystemMedia", JsonConvert.SerializeObject(info));
#endif
        }
        
        private void ChooseSystemMedia(string data)
        {
            if (string.IsNullOrEmpty(data))
            {
                return;
            }
            
            var results = JsonConvert.DeserializeObject<List<string>>(data);
            foreach (var item in previewControls)
            {
                item.Release();
                Destroy(item.RawImage.gameObject);
            }
            previewControls.Clear();

            if (items == null)
            {
                return;
            }
            
            items.Clear();
            foreach (var item in results)
            {
                var newItem = Instantiate(template,layout);
                newItem.transform.SetAsFirstSibling();
                newItem.SetActive(true);
                var control = new ImagePreviewControl()
                {
                    RawImage = newItem.GetComponent<RawImage>(),
                    AssetsAddress = item,
                };
                control.LoadImage().Forget();
                previewControls.Add(control);
                items.Add(item);
            }
        }
    }
}