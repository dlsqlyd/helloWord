using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        RawImage viewport;
        TextMeshProUGUI cue,stageLabel,award;
        GameObject nextButton;
        string RecordKey=>"SlashFruit.Best."+(levelIndex+1);

        void SelectStage(int step)
        {
            if(royale)
            {
                stageLabel.text="大逃杀   75 秒   /   夺冠 "+PlayerPrefs.GetInt(WinsKey,0)+" 次";
                return;
            }
            levelIndex=(levelIndex+step+SlashCampaign.Levels.Length)%SlashCampaign.Levels.Length;
            int best=PlayerPrefs.GetInt(RecordKey,0);
            stageLabel.text=$"第 {levelIndex+1} 关  {Level.Name}   /   {Level.Seconds} 秒"+
                (best>0?"   最佳 "+(best/10f).ToString("0.0")+"%":"");
        }
        TMP_FontAsset hudFont;
        RectTransform menu,hud,results;
        TextMeshProUGUI percent,meters,verdict,score;
        Image distanceFill,hit;
        float flash,dragStart,fruitStart;
        bool dragging;

        RectTransform Rect(Transform parent,string title,float x,float y,float w,float h)
        {
            var obj=new GameObject(title,typeof(RectTransform));
            obj.layer=gameObject.layer;
            var r=(RectTransform)obj.transform;
            r.SetParent(parent,false);
            var at=new Vector2(x,y);
            var extent=new Vector2(w,h)*.5f;
            r.anchorMin=at-extent; r.anchorMax=at+extent;
            r.offsetMin=r.offsetMax=Vector2.zero;
            return r;
        }
        Image Panel(Transform parent,int tint,float opacity,float x,float y,float w,float h)
        {
            var img=Rect(parent,"Panel",x,y,w,h).gameObject.AddComponent<Image>();
            var c=Hex(tint);
            c.a=opacity;
            img.color=c; img.raycastTarget=false;
            return img;
        }
        TextMeshProUGUI Label(Transform parent,string caption,float x,float y,float w,float h,int tint,int max=58)
        {
            var label=Rect(parent,"Label",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            label.font=hudFont;
            label.alignment=TextAlignmentOptions.Center;
            label.enableAutoSizing=true;
            label.fontSizeMin=8;label.fontSizeMax=max;
            label.enableWordWrapping=false;
            label.color=Hex(tint);
            label.text=caption;
            label.raycastTarget=false;
            return label;
        }

        GameObject ActionButton(Transform parent,string caption,float x,float y,float width,int color,UnityEngine.Events.UnityAction action)
        {
            var panel=Panel(parent,color,1,x,y,width,.075f);
            panel.raycastTarget=true;
            var btn=panel.gameObject.AddComponent<Button>();
            btn.targetGraphic=panel;
            btn.onClick.AddListener(action);
            Label(panel.transform,caption,.5f,.5f,.9f,.72f,0x172237,44);
            return panel.gameObject;
        }
        static Vector2 ChoicePosition(int i)=>new Vector2(.255f+.49f*(i%2),.735f-.147f*(i/2));

        void BuildHud()
        {
            hudFont=TMP_FontAsset.CreateFontAsset(typeface);
            viewport=Rect(transform,"Arena",.5f,.5f,1,1).gameObject.AddComponent<RawImage>();
            menu=Rect(transform,"Pick a fruit",.5f,.5f,1,1);
            Panel(menu,0x10182B,.92f,.5f,.884f,1,.139f);
            Label(menu,"SLASH\n<color=#FFBA40>FRUIT</color>",.19f,.905f,.29f,.079f,0xFFFFFF,46);
            storyTab=ActionButton(menu,"闯关",.487f,.906f,.25f,0xFFCD72,()=>{royale=false;RefreshRoster();}).GetComponent<Image>();
            royaleTab=ActionButton(menu,"大逃杀",.793f,.906f,.295f,0x8DE6D8,()=>{royale=true;RefreshRoster();}).GetComponent<Image>();
            menuHint=Label(menu,"",.5f,.846f,.92f,.038f,0xFFDA91,33);
            for(int i=0;i<Types.Length;i++)
            {
                int index=i;
                Vector2 p=ChoicePosition(i);
                var spec=Types[i];
                var plate=Panel(menu,0x0A1429,.94f,p.x,p.y-.047f,.425f,.058f);
                Panel(plate.transform,spec.Skin,1,.015f,.5f,.03f,1);
                fruitLabels[i]=Label(plate.transform,"",.51f,.5f,.93f,.94f,0xFFFFFF,32);
                var area=Panel(menu,0,0,p.x,p.y,.445f,.14f);
                area.raycastTarget=true;
                var button=area.gameObject.AddComponent<Button>();
                button.targetGraphic=plate;
                button.onClick.AddListener(()=>Pick(index));
            }
            previousStage=ActionButton(menu,"上关",.115f,.066f,.19f,0xFFCD72,()=>SelectStage(-1));
            followingStage=ActionButton(menu,"下关",.885f,.066f,.19f,0xFFCD72,()=>SelectStage(1));
            stageLabel=Label(menu,"",.5f,.066f,.56f,.054f,0xFFFFFF,32);
            hud=Rect(transform,"Run",.5f,.5f,1,1);
            Panel(hud,0x0A1429,.84f,.5f,.923f,1,.078f);
            percent=Label(hud,"",.22f,.925f,.4f,.056f,0xFFDF69);
            meters=Label(hud,"",.75f,.925f,.46f,.044f,0xFFFFFF,42);
            cue=Label(hud,"",.5f,.84f,.85f,.05f,0xFFFFFF,45);
            var track=Panel(hud,0x2A4356,.95f,.5f,.882f,.94f,.008f);
            distanceFill=Panel(track.transform,0xFFAA38,1,.5f,.5f,1,1);
            distanceFill.rectTransform.pivot=new Vector2(0,.5f);
            var tip=Panel(hud,0x0A1429,.75f,.5f,.074f,.92f,.059f);
            dodgeLabel=Label(hud,"",.5f,.765f,.82f,.054f,0xFFDA71,46);
            passiveLabel=Label(hud,"",.5f,.132f,.91f,.043f,0xFFCE6E,34);
            tipLabel=Label(tip.transform,"左右拖动躲开刀光   /   保住果肉",.5f,.5f,.95f,.8f,0xFFFFFF,34);
            hit=Panel(hud,0xFF392A,0,.5f,.5f,1,1);
            results=Rect(transform,"Finish",.5f,.5f,1,1);
            Panel(results,0x0B1226,.91f,.5f,.50f,.89f,.51f);
            verdict=Label(results,"",.5f,.681f,.8f,.08f,0xFFCB65,74);
            award=Label(results,"",.5f,.6f,.82f,.063f,0xFFCB65,56);
            score=Label(results,"",.5f,.523f,.82f,.076f,0xFFFFFF,41);
            ActionButton(results,"再来一次",.303f,.414f,.35f,0xFFB638,()=>StartRun(player.kind));
            ActionButton(results,"换水果",.699f,.414f,.35f,0x8DE6D8,Choose);
            nextButton=ActionButton(results,"下一关",.5f,.318f,.745f,0xFFCE67,()=>
            {
                int choice=player.kind;
                SelectStage(1);
                StartRun(choice);
            });
        }

        void SetPanels(bool choosing,bool finished)
        {
            menu.gameObject.SetActive(choosing);
            results.gameObject.SetActive(finished);
            hud.gameObject.SetActive(!choosing && !finished);
            flash=0; dragging=false;
        }

        void Choose()
        {
            ResetRun();
            RefreshRoster();
            SetPanels(true,false);
            Follow(0);
            for(int i=0;i<Types.Length;i++) Spawn(i,Vector3.zero,true);
            ArrangeChoices();
        }
        void ArrangeChoices()
        {
            float depth=3;
            float height=2*depth*Mathf.Tan(lens.fieldOfView*.5f*Mathf.Deg2Rad);
            for(int i=0;i<fruits.Count;i++)
            {
                var t=fruits[i].mesh.transform;
                var p=ChoicePosition(i);
                t.position=lens.ViewportToWorldPoint(new Vector3(p.x,p.y+.019f,depth));
                t.localScale=Vector3.one*(height*.039f/Types[i].Radius.y);
                t.rotation=lens.transform.rotation*Quaternion.Euler(-12,Time.time*31+37*i,10);
            }
        }

        void ReadSteering()
        {
            float axis=(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)
                -(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0);
            bool touch=Input.touchCount>0;
            if(touch || Input.GetMouseButton(0))
            {
                float x=touch?Input.GetTouch(0).position.x:Input.mousePosition.x;
                if(!dragging) { dragging=true; dragStart=x; fruitStart=player.body.position.x; }
                float width=2*Vector3.Dot(player.body.position-lens.transform.position,lens.transform.forward)*Mathf.Tan(lens.fieldOfView*.5f*Mathf.Deg2Rad)*lens.aspect;
                float delta=fruitStart+(x-dragStart)*width/Screen.width-player.body.position.x;
                steer=Mathf.Clamp(delta*12,-5.8f,5.8f);
            }
            else { dragging=false; steer=axis*5.8f; }
        }

        void UpdateHud()
        {
            float z=Mathf.Clamp(player.body.position.z,0,Finish);
            percent.text="剩余 "+(player.Ratio*100).ToString("0.0")+"%";
            meters.text=royale?"存活 "+fruits.Count+" / 10   "+Mathf.CeilToInt(Arena.Seconds-arenaTime)+" 秒":
                "距忍者 "+(Finish-z).ToString("0.0")+" m";
            distanceFill.rectTransform.anchorMax=new Vector2(royale?ArenaPhase:z/Finish,1);
            if(Time.time>=noticeUntil)
                passiveLabel.text=player.usedGuard?"护盾已消耗":SlashRoster.Traits[player.kind].Caption;
            flash=Mathf.Max(0,flash-Time.deltaTime);
            hit.color=new Color(1,.18f,.08f,flash);
        }

        void EndRun(bool won)
        {
            StopSlowMotion();
            playing=false;
            foreach(var f in fruits)
            {
                f.body.collisionDetectionMode=CollisionDetectionMode.Discrete;
                f.body.isKinematic=true;
            }
            foreach(var s in slashes) {s.light.gameObject.SetActive(false);s.warning.gameObject.SetActive(false);}
            SetPanels(false,true);
            if(royale) { ArenaResult(won); return; }
            int stars=SlashCampaign.Stars(player.Ratio,won);
            award.text=won?(player.Ratio>=1?"完美无伤   ":"")+new string('★',stars):"第 "+(levelIndex+1)+" 关";
            if(won)
            {
                string starKey="SlashFruit.Stars."+(levelIndex+1);
                int previous=PlayerPrefs.GetInt(starKey,SlashRoster.StarsForBest(PlayerPrefs.GetInt(RecordKey,0)));
                PlayerPrefs.SetInt(starKey,Mathf.Max(previous,stars));
                int value=Mathf.RoundToInt(player.Ratio*1000);
                if(value>PlayerPrefs.GetInt(RecordKey,0))
                {
                    PlayerPrefs.SetInt(RecordKey,value);
                }
                PlayerPrefs.Save();
                int after=TotalStars();
                for(int i=0;i<Types.Length;i++)
                    if(earnedStars<SlashRoster.Traits[i].Stars && after>=SlashRoster.Traits[i].Stars)
                        award.text+="   解锁 "+Types[i].Name;
                earnedStars=after;
            }
            nextButton.SetActive(won && levelIndex+1<SlashCampaign.Levels.Length);
            verdict.text=won && Level.Boss?"首领击破！":won?"突破刀阵！":player.Ratio<lossThreshold?"果肉不足":"掉出传送带";
            score.text=Types[player.kind].Name+"   剩余 "+(player.Ratio*100).ToString("0.0")+"%   极限闪避 "+grazes+" 次";
        }
    }
}
