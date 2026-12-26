using UnityEngine;
using UnityEngine.InputSystem;
using Touch=UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace Deepwyn
{
    public sealed class SatchelHud
    {
        const string Art="Deepwyn/Art/";
        readonly Texture2D icons=Resources.Load<Texture2D>(Art+"DItems"),
            wood=Resources.Load<Texture2D>(Art+"DPanel"),slot=Resources.Load<Texture2D>(Art+"DSlot"),
            blade=Resources.Load<Texture2D>(Art+"DGuard"),
            button=Resources.Load<Texture2D>(Art+"DButton");
        readonly Expedition game;
        readonly ValleyScene world;
        readonly Satchel bag;
        readonly bool mobile;
        static readonly Color gold=new(1,.77f,.37f),paper=new(1,.913f,.72f);
        readonly string[] counts=new string[100];
        int focus,drag=-1,dragId=-1,mineId=-1,aimId=-1;
        bool split,trash,dragging,hasAim;
        float fade,unit,openedAt,noticeTime;
        Vector2 origin,last,start,worldAim;
        string notice="";
        GUIStyle font;
        public bool Talking,Advance,Attack,Roll,Dive;
        Rect sword,roll;
        Rect bar,pack,mine,torch,service,safe;
        public bool Open {get;private set;}
        public bool Dig {get;private set;}
        public bool Place {get;private set;}
        public bool ButtonAim {get;private set;}
        Vector2 pressedAt,deflection;
        public bool Guided {get;private set;}
        public Vector2 Bearing=>deflection.sqrMagnitude>.0004f?deflection:new Vector2(world.Player.Facing,0);
        string pickup="";
        int collected,total;
        float expires;
        public void Collected(int item,int amount)
        {
            total=collected==item&&Time.time<expires?total+amount:amount;
            collected=item;expires=Time.time+1.55f;
            pickup="+"+total+" "+ItemInfo.All[item].Name;
        }
        public Vector2 Aim=>hasAim?worldAim:world.Player.Pixel+new Vector2(27*world.Player.Facing,10);
        bool AtMine=>!world.Inside&&world.Player.Pixel.x>MineGrid.Left-64;
        public SatchelHud(Expedition owner,ValleyScene scene,Satchel items,bool touch)
        {
            game=owner;world=scene;bag=items;mobile=touch;
            for(int i=0;i<100;i++)counts[i]=i.ToString();
        }
        public void Message(string msg){notice=msg;noticeTime=Time.time+2.1f;}
        public void ResetTouches(){mineId=dragId=aimId=drag=-1;Dig=Place=hasAim=Guided=false;deflection=Vector2.zero;}
        void Toggle()
        {
            Open=!Open;focus=bag.Selected;split=trash=dragging=false;
            ResetTouches();openedAt=Time.time;game.Sound("satchel");
        }
        void Select(int index)
        {
            if(bag.Selected!=index)game.Sound("shift");
            bag.Selected=index;focus=index;
        }
        static Vector2 GUIPos(Vector2 p)=>new(p.x,Screen.height-p.y);
        Rect Panel(float x,float y,float w,float h)=>new(origin.x+x*unit,origin.y+y*unit,w*unit,h*unit);
        Rect Slot(int i)=>Panel(11+27*(i%5),30+27*(i/5),26,26);
        Rect Action(int i)=>Panel(153,85+i*18,80,17);
        Rect Quick(int i)=>new(bar.x+i*bar.height,bar.y,bar.height,bar.height);
        Rect Close=>Panel(220,6,17,17);
        Rect Return=>Panel(11,139,133,15);
        Rect Vibrate=>Panel(153,139,80,15);
        void Layout()
        {
            var area=Screen.safeArea;
            safe=new Rect(area.x,Screen.height-area.yMax,area.width,area.height);
            float h=safe.height,b=Mathf.Clamp(h*.081f,30,94);
            bar=new Rect(safe.center.x-2.5f*b,safe.y+h*.019f,b*5,b);
            pack=new Rect(safe.xMax-1.5f*b,safe.y+h*.02f,1.18f*b,1.18f*b);
            float s=.133f*h;
            mine=new Rect(safe.xMax-1.46f*s,safe.yMax-3.48f*s,s,s);
            torch=new Rect(safe.xMax-2.64f*s,safe.yMax-3.48f*s,s,s);
            sword=new Rect(safe.xMax-(AtMine?3.87f:1.46f)*s,safe.yMax-3.48f*s,s,s);
            roll=new Rect(safe.xMax-(AtMine?3.87f:2.64f)*s,safe.yMax-(AtMine?4.69f:3.48f)*s,s,s);
            service=new Rect(safe.center.x-h*.197f,safe.yMax-h*.335f,h*.394f,h*.09f);
            unit=Mathf.Min(h*.85f/158,safe.width*.94f/244);
            origin=safe.center-new Vector2(122,79)*unit+Vector2.down*(1-fade)*h*.025f;
        }
        void Down(Vector2 p,int id,bool right)
        {
            if(Open){
                if(dragId>=0)return;
                if(Close.Contains(p)){Toggle();return;}
                if(Return.Contains(p)&&AtMine){Toggle();game.Return();return;}
                if(Vibrate.Contains(p)&&mobile){world.Settings.haptics=!world.Settings.haptics;game.Sound("shift");return;}
                for(int i=0;i<20;i++)if(Slot(i).Contains(p)){
                    if(split&&focus!=i){
                        if(bag.Move(focus,i,true)){game.Sound("shift");focus=i;split=false;}
                        else Message("Escolha um espaço vazio ou compatível");
                        return;
                    }
                    focus=drag=i;dragId=id;start=last=p;dragging=false;trash=false;
                    split=right&&bag.Slots[i].count>1;return;
                }
                var s=bag.Slots[focus];
                if(s.id==0)return;
                if(Action(0).Contains(p)){
                    focus=bag.Equip(focus);game.Sound("shift");split=trash=false;
                }else if(Action(1).Contains(p)&&s.count>1){split=!split;trash=false;}
                else if(Action(2).Contains(p)&&s.id!=Satchel.Pick){
                    if(trash){game.Discard(focus);trash=false;}else trash=true;
                    split=false;
                }
                return;
            }
            if(pack.Contains(p)){Toggle();return;}
            if(world.Room==1&&service.Contains(p)){game.Service();return;}
            for(int i=0;i<5;i++)if(Quick(i).Contains(p)){Select(i);return;}
            if(mobile&&!world.Inside){
                if(sword.Contains(p)){Attack=true;Dive=p.y>sword.y+sword.height*.65f;return;}
                if(roll.Contains(p)){Roll=true;return;}
            }
            if(!AtMine)return;
            if(mobile&&mine.Contains(p)){
                if(mineId>=0)return;
                int tool=bag.Locate(Satchel.Pick);
                if(tool<0||bag.Slots[tool].wear==0){Message("Recupere a picareta na loja");return;}
                focus=bag.Equip(tool);
                pressedAt=p;deflection=Vector2.zero;hasAim=false;
                mineId=id;Dig=Guided=ButtonAim=true;return;
            }
            if(mobile&&torch.Contains(p)){Place=true;ButtonAim=true;return;}
            if(mobile&&!AimArea(p))return;
            if(mobile&&aimId>=0)return;
            if(!mobile&&right){Place=true;return;}
            aimId=id;worldAim=ScreenToWorld(p);hasAim=true;
            if(bag.Equipped.id==Satchel.Torch)Place=true;
            else Dig=true;
        }
        void Move(Vector2 p,int id)
        {
            if(id==dragId&&drag>=0){
                last=p;dragging|=(p-start).sqrMagnitude>unit*unit*16;
            }
            if(id==mineId){
                var v=p-pressedAt;
                deflection=Vector2.ClampMagnitude(new Vector2(v.x,-v.y)*(1/safe.height),.095f);
            }
            if(id==aimId&&mobile){worldAim=ScreenToWorld(p);hasAim=true;}
        }
        void Up(Vector2 p,int id,bool cancel)
        {
            if(dragId==id){
                if(drag>=0&&dragging&&!cancel){
                    for(int i=0;i<20;i++)if(Slot(i).Contains(p)&&bag.Move(drag,i,split)){
                        focus=i;game.Sound("shift");break;
                    }
                    split=trash=false;
                }
                dragId=drag=-1;dragging=false;
            }
            if(aimId==id)aimId=-1;
            if(mineId==id)mineId=-1;
        }
        Vector2 ScreenToWorld(Vector2 p)
        {
            var v=world.View;
            var offset=new Vector2(p.x-Screen.width*.5f,Screen.height*.5f-p.y);
            return v.center+offset*Mathf.Max(v.size.x/Screen.width,v.size.y/Screen.height);
        }
        bool AimArea(Vector2 p)
        {
            if(p.y>safe.yMax-safe.height*.29f){
                // At bedrock the camera stops descending before the player.
                // Keep both thumb zones free but accept a reachable torch target
                // beside the player's boots in the middle of the screen.
                var delta=ScreenToWorld(p)-world.Player.Pixel-Vector2.up*14;
                return bag.Equipped.id==Satchel.Torch&&Mathf.Abs(p.x-safe.center.x)<safe.width*.18f
                    &&delta.sqrMagnitude<=world.Settings.reach*world.Settings.reach;
            }
            return p.x>safe.center.x||Mathf.Abs(ScreenToWorld(p).x-world.Player.Pixel.x)<82;
        }
        public bool Consumes(Vector2 screen)
        {
            var p=GUIPos(screen);
            return Talking||mobile&&!world.Inside&&(sword.Contains(p)||roll.Contains(p))||Open||Time.time-openedAt<.06f||bar.Contains(p)||pack.Contains(p)||world.Room==1&&service.Contains(p)
                ||AtMine&&(mine.Contains(p)||torch.Contains(p)||AimArea(p));
        }
        public void Poll()
        {
            fade=Mathf.MoveTowards(fade,Open?1:0,Time.unscaledDeltaTime*8);Layout();
            Dig=Place=ButtonAim=Guided=false;
            var k=Keyboard.current;
            Attack=Roll=Dive=Advance=false;
            if(Talking){
                Advance=k!=null&&(k.eKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame);
                if(mobile){foreach(var t in Touch.activeTouches)if(t.phase==Phase.Began)Advance=true;}
                else if(Mouse.current!=null)Advance|=Mouse.current.leftButton.wasPressedThisFrame;
                return;
            }
            if(k!=null&&!Open&&!world.Inside){
                Attack=k.jKey.wasPressedThisFrame;Dive=k.sKey.isPressed;Roll=k.kKey.wasPressedThisFrame;
            }
            if(k!=null){
                if(k.tabKey.wasPressedThisFrame||Open&&k.escapeKey.wasPressedThisFrame)Toggle();
                if(!Open){
                    if(k.digit1Key.wasPressedThisFrame)Select(0);
                    if(k.digit2Key.wasPressedThisFrame)Select(1);
                    if(k.digit3Key.wasPressedThisFrame)Select(2);
                    if(k.digit4Key.wasPressedThisFrame)Select(3);
                    if(k.digit5Key.wasPressedThisFrame)Select(4);
                }
            }
            if(!mobile){
                var m=Mouse.current;if(m==null)return;
                var p=GUIPos(m.position.ReadValue());worldAim=ScreenToWorld(p);hasAim=true;
                if(m.leftButton.wasPressedThisFrame||m.rightButton.wasPressedThisFrame)Down(p,0,m.rightButton.wasPressedThisFrame);
                Move(p,0);
                if(m.leftButton.wasReleasedThisFrame||m.rightButton.wasReleasedThisFrame)Up(p,0,false);
            }else{
                if(hasAim&&(worldAim-world.Player.Pixel).sqrMagnitude>92*92)hasAim=false;
                foreach(var t in Touch.activeTouches){
                    var p=GUIPos(t.screenPosition);
                    if(t.phase==Phase.Began)Down(p,t.touchId,false);
                    else if(t.phase==Phase.Ended||t.phase==Phase.Canceled)Up(p,t.touchId,t.phase==Phase.Canceled);
                    else Move(p,t.touchId);
                }
            }
            ButtonAim|=mineId>=0;
            Guided|=mineId>=0;
            if(!mobile&&k!=null&&k.leftCtrlKey.isPressed&&!Place&&bag.Equipped.id==Satchel.Pick){
                Guided=true;
                deflection=Aim-world.Player.Pixel-new Vector2(0,14);
            }
            Dig|=mineId>=0||aimId>=0&&bag.Equipped.id==Satchel.Pick;
            if(Open||Roll||Attack)Dig=Place=false;
        }
        void Text(Rect r,string label,float height,Color color,TextAnchor anchor=TextAnchor.MiddleCenter,bool wrap=false)
        {
            if(font==null)font=new GUIStyle(GUI.skin.label){padding=new RectOffset(0,0,0,0)};
            font.fontSize=Mathf.RoundToInt(height);font.alignment=anchor;font.wordWrap=wrap;
            GUI.contentColor=color;GUI.Label(r,label,font);GUI.contentColor=Color.white;
        }
        static Rect Inset(Rect r,float portion)
        {
            float x=r.width*portion;return new Rect(r.x+x,r.y+x,r.width-2*x,r.height-2*x);
        }
        void Icon(Rect r,int i)=>GUI.DrawTextureWithTexCoords(r,icons,new Rect(i/14f,0,1/14f,1));
        void Cell(Rect r,int index,bool selected)
        {
            var s=bag.Slots[index];float w=r.width;
            if(selected){
                GUI.color=gold;GUI.DrawTexture(Inset(r,-.035f),Texture2D.whiteTexture);GUI.color=Color.white;
            }
            GUI.DrawTexture(r,slot);
            if(s.id==0)return;
            Icon(Inset(r,.1f),s.id);
            if(s.count>1){
                var label=new Rect(r.x+.42f*w,r.y+.55f*w,w*.49f,w*.34f);
                GUI.color=new Color(.06f,.04f,.08f,.9f);GUI.DrawTexture(label,Texture2D.whiteTexture);GUI.color=Color.white;
                Text(label,counts[s.count],w*.275f,paper);
            }
            if(s.id==Satchel.Pick){
                var meter=new Rect(r.x+w*.13f,r.y+w*.824f,w*.74f,w*.065f);
                GUI.color=new Color(.46f,.11f,.11f);GUI.DrawTexture(meter,Texture2D.whiteTexture);
                meter.width*=Mathf.Clamp01((float)s.wear/world.Settings.maxDurability);
                GUI.color=new Color(.62f,.85f,.51f);GUI.DrawTexture(meter,Texture2D.whiteTexture);GUI.color=Color.white;
            }
        }
        void Button(Rect rect,string label,bool enabled=true)
        {
            GUI.DrawTexture(rect,button);Text(rect,label,rect.height*.49f,enabled?paper:new Color(.54f,.46f,.42f));
        }
        public void Draw()
        {
            if(!Open){
                for(int i=0;i<5;i++)Cell(Quick(i),i,bag.Selected==i);
                GUI.DrawTexture(pack,slot);Icon(Inset(pack,.08f),11);
                if(mobile&&!world.Inside){
                    GUI.color=new Color(1,1,1,.82f);
                    GUI.DrawTexture(sword,slot);GUI.DrawTexture(roll,slot);
                    GUI.DrawTextureWithTexCoords(Inset(sword,.08f),blade,new Rect(0,0,.5f,1));
                    GUI.DrawTextureWithTexCoords(Inset(roll,.08f),blade,new Rect(.5f,0,.5f,1));
                    GUI.color=Color.white;
                }
                if(mobile&&AtMine){
                    GUI.DrawTexture(mine,slot);
                    var knob=Inset(mine,.1f);
                    if(mineId>=0){
                        var offset=Vector2.ClampMagnitude(deflection*safe.height,mine.width*.52f);
                        knob=new Rect(knob.x+offset.x,knob.y-offset.y,knob.width,knob.height);
                    }
                    Icon(knob,9);
                    GUI.DrawTexture(torch,slot);Icon(Inset(torch,.1f),10);
                }
                if(Time.time<expires){
                    float h=safe.height;
                    var rect=new Rect(safe.center.x-h*.126f,safe.y+h*(.145f-.025f*(1-Mathf.Clamp01(expires-Time.time))),h*.252f,h*.05f);
                    GUI.color=new Color(.06f,.04f,.08f,.82f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white;
                    Icon(new Rect(rect.x,rect.y,rect.height,rect.height),collected);
                    Text(new Rect(rect.x+rect.height,rect.y,rect.width-rect.height,rect.height),pickup,h*.026f,paper);
                }
                if(world.Room==1)Button(service,"Repor kit");
            }
            if(fade>0||Open){
                GUI.color=new Color(.035f,.022f,.065f,fade*.63f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
                GUI.color=new Color(1,1,1,Mathf.Max(fade,.05f));
                GUI.DrawTexture(Panel(0,0,244,158),wood);
                Text(Panel(11,7,133,20),"MOCHILA",11*unit,gold);
                Icon(Close,12);
                for(int i=0;i<20;i++)Cell(Slot(i),i,i==focus);
                var s=bag.Slots[focus];
                Text(Panel(152,24,83,14),s.Info.Name,8.7f*unit,gold);
                if(s.id!=0){
                    string stats=s.id==9?s.wear+" / "+world.Settings.maxDurability:s.Info.Category+" × "+s.count;
                    Text(Panel(152,38,83,11),stats,7.7f*unit,paper);
                }
                Text(Panel(152,49,83,35),split?"Escolha o destino da metade da pilha.":s.Info.Description,7.1f*unit,paper,TextAnchor.MiddleCenter,true);
                Button(Action(0),focus<5?"Selecionar":"Na barra",s.id>0);
                Button(Action(1),split?"Cancelar":"Dividir",s.count>1);
                Button(Action(2),trash?"Confirmar?":"Descartar",s.id!=9&&s.id!=0);
                if(AtMine)Button(Return,"Voltar à entrada");
                else Text(Return,"Arraste para organizar",7.2f*unit,paper);
                if(mobile)Button(Vibrate,world.Settings.haptics?"Vibrar · Sim":"Vibrar · Não");
                if(dragging&&drag>=0)Icon(new Rect(last.x-13*unit,last.y-13*unit,26*unit,26*unit),bag.Slots[drag].id);
                GUI.color=Color.white;
            }
            if(Time.time<noticeTime){
                var r=new Rect(safe.center.x-safe.height*.39f,safe.y+safe.height*.12f,safe.height*.78f,safe.height*.069f);
                GUI.color=new Color(.09f,.05f,.09f,.9f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;
                Text(r,notice,r.height*.47f,paper);
            }
        }
    }
}
