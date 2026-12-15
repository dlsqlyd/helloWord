using System;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework;
using TMPro;

public class TimeLineItemView : BaseItemView
{
    public TMP_Text TimeText;
    
    public override void Create()
    {
        BindingSet<TimeLineItemView, ChatItemModel> bindingSet = this.CreateBindingSet<TimeLineItemView, ChatItemModel>();

        bindingSet.Bind(TimeText).For(v => v.text).ToExpression(vm => GetTimeStr(vm.ChatData.SendTime));
        bindingSet.Build();
    }

    private string GetTimeStr(long seconds)
    {
        var span = TimeSpan.FromSeconds(seconds);
        var time = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc) + span;
        time = time.ToLocalTime();
        var str = time.ToString("yyyy-MM-dd HH:mm:ss");
        return DHUtility.Format("{0}", str);
    }
}
