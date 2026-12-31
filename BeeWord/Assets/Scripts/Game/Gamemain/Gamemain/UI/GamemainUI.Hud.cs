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

        Sprite cardSprite;
        Texture2D cardTexture;
        RectTransform stagePicker;
        TextMeshProUGUI chainLabel,runStats,resultMode,resultBest;
        Image chainFill;
        int displayPoints=-1,displayCount=-1;
        Button openPicker;
        readonly Image[] stageCards=new Image[SlashCampaign.Levels.Length];
        readonly TextMeshProUGUI[] stageStars=new TextMeshProUGUI[SlashCampaign.Levels.Length];

        void BuildCardSprite()
        {
            const int size=48;
            cardTexture=new Texture2D(size,size,TextureFormat.RGBA32,false)
                { name="SlashFruit rounded card",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear };
            for(int y=0;y<size;y++)
            for(int x=0;x<size;x++)
            {
                float dx=Mathf.Max(0,Mathf.Abs(x-23.5f)-4);
                float dy=Mathf.Max(0,Mathf.Abs(y-23.5f)-4);
                cardTexture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(20-Mathf.Sqrt(dx*dx+dy*dy))));
            }
            cardTexture.Apply(false,true);
            cardSprite=Sprite.Create(cardTexture,new Rect(0,0,size,size),new Vector2(.5f,.5f),
                100,0,SpriteMeshType.FullRect,new Vector4(21,21,21,21));
        }

        Image Card(Transform parent,int color,float x,float y,float w,float h)
        {
            var image=Panel(parent,color,1,x,y,w,h);
            image.sprite=cardSprite;
            image.type=Image.Type.Sliced;
            return image;
        }

        void BuildPicker()
        {
            stagePicker=Rect(menu,"Stage select",.5f,.5f,1,1);
            var block=Panel(stagePicker,0x060D1B,.97f,.5f,.5f,1,1);
            block.raycastTarget=true;
            Label(stagePicker,"选择关卡",.5f,.874f,.84f,.06f,0xFFF1C2,56);
            Label(stagePicker,"金色为首领关   /   青色为当前关",.5f,.80f,.59f,.034f,0x96C7D6,30);
            for(int i=0;i<stageCards.Length;i++)
            {
                int index=i;
                var tile=Card(stagePicker,0x1B3049,.132f+.184f*(i%5),.705f-.102f*(i/5),.165f,.096f);
                stageCards[i]=tile;
                tile.raycastTarget=true;
                var button=tile.gameObject.AddComponent<Button>();
                button.targetGraphic=tile;
                button.onClick.AddListener(()=>{ SelectStage(index-levelIndex); stagePicker.gameObject.SetActive(false); });
                Label(tile.transform,(i+1).ToString("00"),.5f,.7f,.88f,.43f,0xFFFFFF,38);
                Label(tile.transform,SlashCampaign.Levels[i].Name,.5f,.39f,.9f,.24f,0xE2F4FF,24);
                stageStars[i]=Label(tile.transform,"",.5f,.154f,.9f,.2f,0xFFE184,23);
            }
            ActionButton(stagePicker,"返回选果",.5f,.099f,.57f,0xFFCA63,()=>stagePicker.gameObject.SetActive(false));
            stagePicker.gameObject.SetActive(false);
        }

        void ShowPicker()
        {
            for(int i=0;i<stageCards.Length;i++)
            {
                stageCards[i].color=Hex(i==levelIndex?0x087369:SlashCampaign.Levels[i].Boss?0x91521C:0x203550);
                int best=PlayerPrefs.GetInt("SlashFruit.Best."+(i+1),0);
                int stars=PlayerPrefs.GetInt("SlashFruit.Stars."+(i+1),SlashRoster.StarsForBest(best));
                stageStars[i].text=stars>0?new string('★',Mathf.Min(3,stars)):"—";
            }
            stagePicker.gameObject.SetActive(true);
        }

        void SelectStage(int step)
        {
            openPicker.enabled=story;
            if(endless) { stageLabel.text="无尽生存   /   最佳 "+(PlayerPrefs.GetInt(SurvivalKey,0)/10f).ToString("0.0")+" 秒"; return; }
            if(daily) { stageLabel.text=DailyDescription(); return; }
            if(royale)
            {
                stageLabel.text="大逃杀   75 秒   /   夺冠 "+PlayerPrefs.GetInt(WinsKey,0)+" 次";
                return;
            }
            levelIndex=(levelIndex+step+SlashCampaign.Levels.Length)%SlashCampaign.Levels.Length;
            int best=PlayerPrefs.GetInt(RecordKey,0);
            stageLabel.text=$"第 {levelIndex+1} 关  {Level.Name}  ·  选关\n<size=75%>{Level.Seconds} 秒"+
                (best>0?"   最佳 "+(best/10f).ToString("0.0")+"%":"")+"</size>";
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
            var panel=Card(parent,color,x,y,width,.064f);
            Panel(panel.transform,0xFFFFFF,.36f,.5f,.92f,.75f,.025f);
            panel.raycastTarget=true;
            var btn=panel.gameObject.AddComponent<Button>();
            btn.targetGraphic=panel;
            btn.onClick.AddListener(action);
            Label(panel.transform,caption,.5f,.5f,.9f,.72f,0x172237,44);
            return panel.gameObject;
        }
        static Vector2 ChoicePosition(int i)=>new Vector2(.278f+.444f*(i%2),.728f-.131f*(i/2));

        void BuildHud()
        {
            BuildCardSprite();
            hudFont=TMP_FontAsset.CreateFontAsset(typeface);
            viewport=Rect(transform,"Arena",.5f,.5f,1,1).gameObject.AddComponent<RawImage>();
            menu=Rect(transform,"Pick a fruit",.5f,.5f,1,1);
            Panel(menu,0x091327,.035f,.5f,.5f,1,1);
            Panel(menu,0x10182B,.98f,.5f,.912f,1,.176f);
            Label(menu,"SLASH  FRUIT",.5f,.956f,.8f,.043f,0xFFF1C4,48).fontStyle=FontStyles.Bold|FontStyles.Italic;
            Panel(menu,0xFF7549,1,.166f,.954f,.134f,.003f);
            Panel(menu,0xFF7549,1,.834f,.954f,.134f,.003f);
            ModeButtons();
            menuHint=Label(menu,"",.5f,.84f,.92f,.031f,0xFFDA91,33);
            for(int i=0;i<Types.Length;i++)
            {
                int index=i;
                Vector2 p=ChoicePosition(i);
                var spec=Types[i];
                var mat=Card(menu,0x213951,p.x,p.y-.005f,.418f,.122f);
                mat.color=new Color(.24f,.48f,.62f,.11f);
                var accent=Card(menu,spec.Skin,p.x,p.y-.017f,.175f,.009f);
                var shade=accent.color;shade.a=.25f;accent.color=shade;
                var plate=Card(menu,0x0C192E,p.x,p.y-.047f,.418f,.055f);
                Card(plate.transform,spec.Skin,.045f,.5f,.026f,.57f);
                fruitLabels[i]=Label(plate.transform,"",.51f,.5f,.93f,.94f,0xFFFFFF,32);
                var area=Panel(menu,0,0,p.x,p.y,.428f,.129f);
                area.raycastTarget=true;
                var button=area.gameObject.AddComponent<Button>();
                button.targetGraphic=plate;
                button.onClick.AddListener(()=>Pick(index));
            }
            Panel(menu,0x0A1429,.98f,.5f,.061f,1,.122f);
            previousStage=ActionButton(menu,"上关",.115f,.066f,.19f,0xFFCD72,()=>SelectStage(-1));
            followingStage=ActionButton(menu,"下关",.885f,.066f,.19f,0xFFCD72,()=>SelectStage(1));
            stageLabel=Label(menu,"",.5f,.066f,.56f,.054f,0xFFFFFF,32);
            stageLabel.raycastTarget=true;
            openPicker=stageLabel.gameObject.AddComponent<Button>();
            openPicker.targetGraphic=stageLabel;
            openPicker.onClick.AddListener(ShowPicker);
            BuildPicker();
            hud=Rect(transform,"Run",.5f,.5f,1,1);
            Panel(hud,0x0A1429,.84f,.5f,.923f,1,.078f);
            percent=Label(hud,"",.22f,.925f,.4f,.056f,0xFFDF69);
            meters=Label(hud,"",.75f,.925f,.46f,.044f,0xFFFFFF,42);
            modeLabel=Label(hud,"",.5f,.80f,.86f,.033f,0xFFD572,32);
            retire=ActionButton(hud,"结束",.91f,.838f,.15f,0xFFCE67,()=>{if(playing && endless) EndRun(false);});
            cue=Label(hud,"",.5f,.84f,.635f,.05f,0xFFFFFF,45);
            var track=Panel(hud,0x2A4356,.95f,.5f,.882f,.94f,.008f);
            distanceFill=Panel(track.transform,0xFFAA38,1,.5f,.5f,1,1);
            distanceFill.rectTransform.pivot=new Vector2(0,.5f);
            var tip=Card(hud,0x10233C,.5f,.074f,.92f,.059f);
            var ribbon=Card(hud,0x132C44,.5f,.183f,.71f,.047f);
            chainLabel=Label(ribbon.transform,"",.5f,.57f,.94f,.72f,0xFFF1BF,32);
            var timer=Panel(ribbon.transform,0x354B61,1,.5f,.115f,.87f,.075f);
            chainFill=Panel(timer.transform,0x5BF2C2,1,.5f,.5f,1,1);
            dodgeLabel=Label(hud,"",.5f,.765f,.82f,.054f,0xFFDA71,46);
            passiveLabel=Label(hud,"",.5f,.132f,.91f,.043f,0xFFCE6E,34);
            tipLabel=Label(tip.transform,"左右拖动躲开刀光   /   保住果肉",.5f,.5f,.95f,.8f,0xFFFFFF,34);
            hit=Panel(hud,0xFF392A,0,.5f,.5f,1,1);
            results=Rect(transform,"Finish",.5f,.5f,1,1);
            Panel(results,0x050D1D,.69f,.5f,.5f,1,1);
            Card(results,0x263F59,.5f,.505f,.904f,.604f);
            Card(results,0x101F35,.5f,.505f,.894f,.598f);
            for(int side=-1;side<=1;side+=2)
            {
                Panel(results,0x589494,.8f,.5f+side*.305f,.758f,.145f,.002f);
                Card(results,0xFFBE5B,.5f+side*.218f,.758f,.014f,.007f).transform.localRotation=Quaternion.Euler(0,0,45);
            }
            resultMode=Label(results,"",.5f,.758f,.41f,.035f,0x83E7DB,32);
            verdict=Label(results,"",.5f,.691f,.82f,.081f,0xFFF2CF,74);
            award=Label(results,"",.5f,.618f,.80f,.057f,0xFFCB65,52);
            score=Label(results,"",.5f,.558f,.82f,.048f,0xE3F1FF,36);
            Card(results,0x1B344F,.5f,.466f,.785f,.105f);
            runStats=Label(results,"",.5f,.486f,.74f,.042f,0xFFFFFF,39);
            resultBest=Label(results,"",.5f,.441f,.74f,.031f,0x82EDCE,28);
            ActionButton(results,"再来一次",.30f,.356f,.37f,0xFFB638,()=>StartRun(player.kind));
            ActionButton(results,"换水果",.70f,.356f,.37f,0x8DE6D8,Choose);
            nextButton=ActionButton(results,"下一关",.5f,.265f,.77f,0xFFCE67,()=>
            {
                int choice=player.kind;
                SelectStage(1);
                StartRun(choice);
            });
        }

        void FinishScore()
        {
            string key="SlashFruit.Dodge."+(story?"Level."+(levelIndex+1):mode.ToString());
            int previous=PlayerPrefs.GetInt(key,0);
            if(daily && PlayerPrefs.GetInt(key+".Day",-1)!=course.Day) previous=0;
            if(chain.Points>previous)
            {
                if(daily) PlayerPrefs.SetInt(key+".Day",course.Day);
                PlayerPrefs.SetInt(key,chain.Points);
                PlayerPrefs.Save();
            }
            resultMode.text=story?"第 "+(levelIndex+1)+" 关   /   "+Level.Name:
                daily?course.Label+"   /   "+Level.Name:royale?"水果大逃杀":"无尽生存";
            runStats.text="闪避分  "+chain.Points+"     最高连击  "+chain.Peak;
            resultBest.text=(chain.Points>previous?"新纪录   ·   ":"")+
                (daily?"今日":story?"本关":"本模式")+"最高闪避分  "+Mathf.Max(previous,chain.Points);
        }

        void SetPanels(bool choosing,bool finished)
        {
            lens.farClipPlane=choosing?4.5f:65;
            lens.backgroundColor=Hex(choosing?0x152942:0x302344);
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
                t.position=lens.ViewportToWorldPoint(new Vector3(p.x,p.y+.016f,depth));
                t.localScale=Vector3.one*(height*.034f/Types[i].Radius.y);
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
            if(displayPoints!=chain.Points || displayCount!=chain.Count)
            {
                displayPoints=chain.Points;
                displayCount=chain.Count;
                chainLabel.text=chain.Count>0?"闪避分  "+chain.Points+"     "+chain.Count+" 连击   ×"+chain.Multiplier:
                    "闪避分  "+chain.Points+"    /    4 秒内擦边续连击";
            }
            chainFill.rectTransform.anchorMax=new Vector2(Mathf.Clamp01((chain.Until-Time.time)/DodgeChain.Window),1);
            float z=Mathf.Clamp(player.body.position.z,0,Finish);
            percent.text="剩余 "+(player.Ratio*100).ToString("0.0")+"%";
            meters.text=royale?"存活 "+fruits.Count+" / 10   "+Mathf.CeilToInt(Arena.Seconds-arenaTime)+" 秒":
                "距忍者 "+(Finish-z).ToString("0.0")+" m";
            if(endless) meters.text=elapsed.ToString("0.0")+" 秒";
            modeLabel.text=endless?"无尽 · 第 "+tier+" 阶":Level.Boss?
                Level.Name+"  "+Mathf.Max(1,bossPhase)+" / 3":daily?"每日 · "+course.Label:story?"第 "+(levelIndex+1)+" 关 · "+Level.Name:"大逃杀";
            distanceFill.rectTransform.anchorMax=new Vector2(endless?(elapsed%30)/30:RunProgress,1);
            if(Time.time>=noticeUntil)
                passiveLabel.text=player.usedGuard?"护盾已消耗":SlashRoster.Traits[player.kind].Caption;
            flash=Mathf.Max(0,flash-Time.deltaTime);
            hit.color=new Color(1,.18f,.08f,flash);
        }

        void EndRun(bool won)
        {
            if(!playing) return;
            HideMarks();
            FinishScore();
            StopSlowMotion();
            playing=false;
            arc.enabled=false;
            foreach(var f in fruits)
            {
                f.body.collisionDetectionMode=CollisionDetectionMode.Discrete;
                f.body.isKinematic=true;
            }
            foreach(var s in slashes) {s.light.gameObject.SetActive(false);s.warning.gameObject.SetActive(false);}
            SetPanels(false,true);
            if(royale) { ArenaResult(won); return; }
            if(!story) { SpecialResult(won); return; }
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
            verdict.text=won && levelIndex==SlashCampaign.Levels.Length-1?"终章通关！":won && Level.Boss?"首领击破！":won?"突破刀阵！":player.Ratio<lossThreshold?"果肉不足":"掉出传送带";
            if(Training && !won && player.body.position.z>=Finish && player.Ratio>=lossThreshold)
            {
                verdict.text="还差 "+(RequiredDodges-dodges)+" 次主动闪避";
                award.text="看准起手，横移躲开刀光";
            }
            score.text=Types[player.kind].Name+"   剩余 "+(player.Ratio*100).ToString("0.0")+"%   "+
                (Training?"主动闪避 "+dodges+" 次   ":"")+"擦边 "+grazes+" 次";
        }
    }
}
