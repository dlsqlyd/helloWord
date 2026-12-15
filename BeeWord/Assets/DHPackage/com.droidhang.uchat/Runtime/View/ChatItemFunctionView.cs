using System;
using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using UnityEngine;
using UnityEngine.UI;

public class ChatItemFunctionView : BaseItemView
{
    public RectTransform RightLongPressMenuRt;
    public RectTransform LeftLongPressMenuRt;
    public Button CopyBtn;
    public Button SelfCopyBtn;
    public Button ReportBtn;
    
    public bool Show { get; set; }
    public Action CloseAction { get; set; }

    private RectTransform selfRt;
    private RectTransform curDetectRect;
    private RectTransform playerListContentRt;
    private Camera uiCamera;

    public override void Create()
    {
        uiCamera = DH.UChat.UChat.Instance.ChatAdapter.GetUICamera();
        selfRt = transform as RectTransform;
        
        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();
        
        BindingSet<ChatItemFunctionView, ChatItemFunctionViewModel> bindingSet = this.CreateBindingSet<ChatItemFunctionView, ChatItemFunctionViewModel>();
        
        bindingSet.Bind(this).For(v => v.Show).To(vm => vm.Show);
        bindingSet.Bind(this).For(v => v.CloseAction).To(vm => vm.CloseAction);
        
        bindingSet.Bind(CopyBtn).For(v => v.onClick).To(vm => vm.CopyChatContentCmd);
        bindingSet.Bind(SelfCopyBtn).For(v => v.onClick).To(vm => vm.CopyChatContentCmd);
        bindingSet.Bind(ReportBtn).For(v => v.onClick).To(vm => vm.ReportChatContentCmd);
        
        bindingSet.Bind(RightLongPressMenuRt.gameObject).For(v => v.activeSelf).To(vm => vm.IsRight);
        bindingSet.Bind(LeftLongPressMenuRt.gameObject).For(v => v.activeSelf).ToExpression(vm => !vm.IsRight);
        
        bindingSet.Bind(RightLongPressMenuRt).For(v => v.localPosition).ToExpression(vm => GetContentMenuPosition(vm.AdapterRectTrans, vm.IsRight, true));
        bindingSet.Bind(LeftLongPressMenuRt).For(v => v.localPosition).ToExpression(vm => GetContentMenuPosition(vm.AdapterRectTrans, vm.IsRight, false));

        bindingSet.Build();
    }

    public override void Release()
    {
        base.Release();
        Localization.UnRegisterLocalize(gameObject.GetInstanceID());
    }

    private void Update()
    {
        if (Show)
        {
            if (Input.GetMouseButtonDown(0))
            {
                var mousePos = Input.mousePosition;
                if (RectTransformUtility.RectangleContainsScreenPoint(curDetectRect, new Vector2(mousePos.x, mousePos.y), uiCamera))
                    return;
        
                CloseAction?.Invoke();
            }
        }
    }

    private Vector3 GetContentMenuPosition(RectTransform adapterRt, bool vmIsRight, bool curIsRight)
    {
        if (!adapterRt || vmIsRight != curIsRight)
        {
            return curIsRight
                ? RightLongPressMenuRt.localPosition
                : LeftLongPressMenuRt.localPosition;
        }
        
        var rect = adapterRt.rect;
        //右下角
        var x = rect.x + rect.width + 10;
        var y = rect.y;
        var worldPos = adapterRt.TransformPoint(x, y, 0);
        var localPos = transform.InverseTransformPoint(worldPos);
        localPos.z = 0;
        
        if (localPos.y < -600)
        {
            localPos.y = -600;
        }

        curDetectRect = curIsRight ? RightLongPressMenuRt : LeftLongPressMenuRt;
        return localPos;
    }

    private async UniTask OnLanguageChanged()
    {
    }
}
