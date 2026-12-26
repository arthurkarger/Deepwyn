using UnityEngine;

namespace Deepwyn
{
    public sealed partial class ValleyScene
    {
        readonly SpriteRenderer[] locals=new SpriteRenderer[7];
        readonly AudioClip[] syllables=new AudioClip[6];
        Sprite[] gestures;
        AudioSource voice;
        AudioClip swish,thud;
        int nearby=-1,speaker=-1,page;
        float letters,rock;
        string phrase,revealed;
        GUIStyle dialogue;
        Vector2 post;
        int practiceHit=-1;
        internal void TargetHit(){rock=.7f;View.Impact();voice.PlayOneShot(thud,.55f);depths.Straw(post,1,1);}

        void PreparePeople()
        {
            gestures=MineTerrain.Frames("DPeople",56);
            voice=gameObject.AddComponent<AudioSource>();voice.playOnAwake=false;
            swish=Resources.Load<AudioClip>(Root+"Audio/swipe");
            thud=Resources.Load<AudioClip>(Root+"Audio/straw");
            for(int i=0;i<locals.Length;i++){
                bool target=i==6;
                int x=target?Voices.Post:Voices.Places[i];
                var s=locals[i]=new GameObject(target?"Palha":Voices.Names[i]).AddComponent<SpriteRenderer>();
                s.transform.SetParent(outside.transform,false);
                s.sharedMaterial=lit;s.sortingOrder=17;s.sprite=gestures[i*8];s.flipX=i==1||i==3||i==5;
                Pin(s,x,Map.Height(x));
                if(!target)syllables[i]=Resources.Load<AudioClip>(Root+"Audio/voice"+i);
            }
            post=new Vector2(Voices.Post,Mathf.Round(Map.Height(Voices.Post)));
        }
        void TurnPage()
        {
            phrase=Room==2?(page==0?"Reconheci a picareta. Seu pai talhou esse cabo aqui, no banco da janela.":
                "Traga duas pedras de cobre para cada barra. Vamos pôr o fole pra trabalhar?"):Voices.Line(speaker,page,depths.Bag);letters=0;revealed="";
        }
        void TickPeople(float dt)
        {
            var ui=depths.UI;nearby=-1;
            if(Inside&&Room!=2||passage.Changing||ui.Open)return;
            var p=Player.Pixel;
            if(Room==2){if(Mathf.Abs(p.x-Town.InteriorX-34)<30)nearby=0;}
            else for(int i=0;i<6;i++){
                var s=locals[i];
                var offset=(Vector2)s.transform.position*P-p;
                s.enabled=Mathf.Abs(offset.x)<View.size.x*.55f+60;
                if(!s.enabled)continue;
                if(Mathf.Abs(offset.x)<29&&Mathf.Abs(offset.y)<6&&Player.Grounded)nearby=i;
                int frame=i==speaker?6+(int)(age*4)%2:(int)(age*(i==0?6:3)+i*3)%6;
                s.sprite=gestures[i*8+frame];
            }
            if(!ui.Talking){
                if(nearby<0||!input.interact||Player.Sword.Busy)return;
                speaker=nearby;page=0;TurnPage();ui.ResetTouches();ui.Talking=true;
                input.interact=input.pressed=false;input.axis=0;
            }else if(ui.Advance){
                if(letters<phrase.Length){letters=phrase.Length;revealed=phrase;}
                else if(++page==2){ui.Talking=false;speaker=-1;if(Room==2)ui.OpenForge();return;}
                else TurnPage();
            }
            int before=(int)letters;
            letters=Mathf.Min(phrase.Length,letters+dt*38);
            if((int)letters!=before){
                revealed=phrase.Substring(0,(int)letters);
                if(before==0||before/6!=(int)letters/6){
                    voice.pitch=.95f+.09f*Mathf.Sin(letters);
                    voice.PlayOneShot(syllables[speaker],.29f);
                }
            }
        }
        void DrawSpeech()
        {
            if(dialogue==null)dialogue=new GUIStyle(GUI.skin.label){wordWrap=true,alignment=TextAnchor.UpperLeft};
            var area=Screen.safeArea;
            float w=Mathf.Min(area.width*.85f,area.height*1.18f),u=w/400;
            float x=area.center.x-w*.5f,y=Screen.height-area.yMin-100*u;
            int prior=GUI.depth;GUI.depth=-30;
            GUI.color=new Color(.84f,.58f,.29f);
            GUI.DrawTexture(new Rect(x,y,w,86*u),veil);
            GUI.color=new Color(.09f,.066f,.116f,.99f);
            GUI.DrawTexture(new Rect(x+2*u,y+2*u,w-4*u,82*u),veil);
            dialogue.fontSize=Mathf.RoundToInt(13*u);
            GUI.color=new Color(1,.78f,.4f);GUI.Label(new Rect(x+12*u,y+4*u,w-24*u,22*u),Voices.Names[speaker],dialogue);
            GUI.Label(new Rect(x+348*u,y+4*u,50*u,22*u),input.mobile?"Toque":"[E]",dialogue);
            GUI.color=Color.white;
            GUI.Label(new Rect(x+12*u,y+25*u,w-24*u,58*u),revealed,dialogue);
            GUI.depth=prior;
        }
        void Practice(float dt)
        {
            var b=Player.Sword;var ui=depths.UI;
            if(Inside||passage.Changing||ui.Open||ui.Talking){b.Clear();return;}
            int dir=Mathf.Abs(input.axis)>.18f?(input.axis>0?1:-1):Player.Facing;
            b.Held=ui.Held;
            if(ui.Attack&&b.Form==Style.Bow&&depths.Bag.Count(Smithing.Arrow)==0)ui.Message("Sem flechas · Abra a mochila");
            b.Tick(dt,Player.Grounded,dir,ui.Attack,ui.Dive,ui.Roll,
                Mathf.Abs(input.axis)>.18f||Mathf.Abs(Player.Speed)>.6f,ui.Dig||ui.Place);
            if(b.StartSound||b.Released){
                if(b.Form==Style.Sword){voice.pitch=1.16f-b.Force*.09f;voice.PlayOneShot(swish,.45f);}
                else if(b.Form!=Style.Bow||b.Released)depths.Sound(b.Form switch{
                    Style.Knife=>"knife",Style.Axe=>"chop",Style.Spear=>"thrust",_=>"string"});
            }
            var dummy=locals[6];
            Vector2 d=post-Player.Pixel;
            dummy.enabled=Mathf.Abs(d.x)<View.size.x*.55f+48;
            if(!dummy.enabled)return;
            rock=Mathf.Max(0,rock-dt*3.4f);
            if(!b.Frozen&&practiceHit!=b.Serial&&b.Hit(d.x,d.y)){
                practiceHit=b.Serial;
                rock=.54f+.15f*b.Force;dummy.flipX=b.Face<0;
                View.Impact();depths.Straw(post+new Vector2(-b.Face*5,b.State==Move.Dive?26:17),b.Face,b.Force);
                voice.pitch=1.1f-.086f*b.Force;voice.PlayOneShot(thud,.5f+.12f*b.Force);
            }
            dummy.sprite=gestures[48+(rock>0?1+(int)((1-rock)*7):0)];
            dummy.color=rock>.61f?new Color(1.65f,1.4f,1.2f):Color.white;
        }
    }
}
