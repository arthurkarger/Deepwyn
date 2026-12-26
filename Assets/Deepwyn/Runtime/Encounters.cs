using UnityEngine;
using System.Collections.Generic;
using static Deepwyn.MineGrid;

namespace Deepwyn
{
    // A den retains its small model as sectors sleep. Renderers, motes and
    // positional voices are bounded pools, independent of the number of dens.
    public sealed partial class Encounters
    {
        sealed class Den
        {
            public Nest Anchor;
            public Creature Actor;
            public bool Ran;
        }
        readonly List<Den>[] sectors=new List<Den>[Size/256];
        readonly Den[] active=new Den[8];
        readonly SpriteRenderer[] eyes=new SpriteRenderer[8],views=new SpriteRenderer[8],dust=new SpriteRenderer[24];
        readonly Vector2[] motion=new Vector2[24],position=new Vector2[24];
        readonly float[] life=new float[24];
        readonly Sprite[] gleams=MineTerrain.Frames("DEyes",128);
        readonly Sprite[] art=MineTerrain.Frames("DWild",640);
        readonly Texture2D gauge=Resources.Load<Texture2D>("Deepwyn/Art/DLife");
        readonly ValleyScene world;
        readonly MineGrid grid;
        readonly MineTerrain terrain;
        readonly Soundscape audio;
        readonly LooseItems drops;
        readonly ExpeditionSave save;
        public readonly Vitality Hero=new();
        float search,blackout,fade,flash;
        int cursor;
        public bool Down=>Hero.Down;
        public Encounters(ValleyScene scene,MineGrid g,MineTerrain map,Soundscape sound,LooseItems items,
            Transform parent,Material lit,Material flat,Sprite[] flecks,Nest[] nests,ExpeditionSave journal)
        {
            world=scene;grid=g;terrain=map;audio=sound;drops=items;save=journal;
            PrepareArrows(parent,lit);
            Hero.Health=save.Health;Hero.Shelter(1.6f);
            foreach(var n in nests){
                if(save.Wounds.TryGetValue(n.Key,out int hp)&&hp==0)continue;
                var den=new Den{Anchor=n};
                (sectors[Sector(n.CellId)]??=new List<Den>()).Add(den);
            }
            SpriteRenderer Make(string label,Material material,int order){
                var s=new GameObject(label).AddComponent<SpriteRenderer>();
                s.transform.SetParent(parent,false);s.sharedMaterial=material;s.sortingOrder=order;s.enabled=false;return s;
            }
            for(int i=0;i<views.Length;i++){views[i]=Make("Cave dweller",lit,5);eyes[i]=Make("Mineral eyes",flat,24);}
            for(int i=0;i<dust.Length;i++){dust[i]=Make("Spores and chips",flat,21);dust[i].sprite=flecks[i%flecks.Length];}
        }
        // Only consider the streamed neighbourhood. Never create an actor over a
        // returning player or at a floor or ceiling removed by a saved excavation.
        void Wake(Vector2 p)
        {
            int limit=5+(int)world.Settings.quality;
            float range=world.View.size.x*.5f+100;
            for(int i=0;i<active.Length;i++){
                if(active[i]==null)continue;
                var a=active[i].Actor;
                if(i>=limit||a.Finished||world.Inside||p.x<Left-40||
                    Mathf.Abs(a.X-p.x)>range+48||Mathf.Abs(a.Y-p.y)>262){
                    active[i].Ran=false;active[i]=null;views[i].enabled=false;
                }
            }
            if(world.Inside||p.x<Left-40)return;
            for(int k=0;k<sectors.Length;k++){
                if(sectors[k]==null||!terrain.Streamed(k))continue;
                foreach(var den in sectors[k]){
                    if(den.Ran||den.Actor!=null&&!den.Actor.Alive)continue;
                    float x=den.Actor?.X??den.Anchor.Px,y=den.Actor?.Y??den.Anchor.Py;
                    if(Mathf.Abs(x-p.x)>range||Mathf.Abs(y-p.y)>220)continue;
                    if(den.Actor==null){
                        if((x-p.x)*(x-p.x)+(y-p.y)*(y-p.y)<72*72||!den.Anchor.Fits(grid))continue;
                    }
                    int slot=0;
                    while(slot<limit&&active[slot]!=null)slot++;
                    if(slot>=limit)return;
                    if(den.Actor==null){
                        den.Actor=new Creature(den.Anchor);
                        if(save.Wounds.TryGetValue(den.Anchor.Key,out int hp))den.Actor.Health=hp;
                    }
                    den.Actor.Resume();active[slot]=den;den.Ran=true;
                }
            }
        }
        void Burst(Creature a)
        {
            bool spores=a.Type==Kind.Wanderer||a.Type==Kind.Keeper;
            int n=(int)world.Settings.quality+(spores?4:2);
            for(int j=0;j<n;j++){
                int i=cursor++%dust.Length;var s=dust[i];
                float d=j-n*.5f;
                motion[i]=new Vector2(d*9,18+8*Mathf.Cos(j*5));
                position[i]=new Vector2(a.X,a.Y+(a.State==Intent.Attack?3:a.BodyHeight*.54f));
                life[i]=spores?.49f:.22f;
                s.color=spores?new Color(.67f,1,.49f):a.Type>=Kind.Scout?new Color(.63f,.88f,1):new Color(1,.74f,.39f);
            }
        }
        public void Step(float dt,bool pause)
        {
            var player=world.Player;var pos=player.Pixel;
            fade=Mathf.Max(0,fade-dt*2.4f);
            if(pause||Down)return;
            Hero.Tick(dt);
            if((search-=dt)<=0){search=.16f;Wake(pos);}
            Shoot(dt,player);
            if(world.Inside||pos.x<Left-40)return;
            var sword=player.Sword;
            // Hit the nearest valid body. A strike consumes its contact once.
            if(sword.Active&&!sword.Frozen){
                Creature chosen=null;float best=10000;
                foreach(var den in active){
                    if(den==null)continue;
                    var a=den.Actor;float x=a.X-pos.x,y=a.Y-pos.y;
                    float score=x*x+y*y;
                    if(sword.Sweep){
                        if(a.Hit(grid,sword,pos.x,pos.y,Random.Range(0,100)))Record(a);
                        continue;
                    }
                    if(score>=best||!a.Alive||!sword.InArc(x,y,a.Spec.Half,0,a.BodyHeight)||!a.Visible(grid,pos.x,pos.y))continue;
                    chosen=a;best=score;
                }
                if(chosen!=null&&chosen.Hit(grid,sword,pos.x,pos.y,Random.Range(0,100)))Record(chosen);
            }
            for(int i=0;i<active.Length;i++){
                var a=active[i]?.Actor;if(a==null)continue;
                if(a.Tick(grid,dt,pos.x,pos.y,sword,Hero)){world.View.Impact();flash=.78f;}
                if(a.Signals!=0){
                    for(int k=0;k<6;k++)if((a.Signals&(1<<k))!=0)
                        audio.CreatureCue(a.Type,(Call)k,a.X,a.Y);
                    if((a.Signals&(1<<(int)Call.Wound))!=0||a.Type==Kind.Keeper&&(a.Signals&(1<<(int)Call.Impact))!=0)Burst(a);
                    a.ClearSignals();
                }
                if(Down){blackout=0;break;}
            }
        }
        public bool Dying(float dt)
        {
            if(!Down)return false;
            blackout+=dt;fade=Mathf.SmoothStep(0,1,blackout*1.52f);
            if(blackout<.78f)return false;
            Hero.Revive();search=0;return true;
        }
        public void Render(float dt)
        {
            world.Player.HurtFlash=flash;flash=Mathf.Max(0,flash-dt);
            var p=world.Player.Pixel;
            for(int i=0;i<views.Length;i++){
                var v=views[i];var a=active[i]?.Actor;eyes[i].enabled=false;
                if(a==null||a.Finished||world.Inside||p.x<Left-40){v.enabled=false;continue;}
                int cell=Cell(a.X,a.Y+a.BodyHeight*.5f);
                float level=terrain.Visibility(cell);
                v.enabled=level>0;
                if(!v.enabled)continue;
                v.sprite=art[a.Art];v.flipX=a.Face<0;
                v.transform.position=new Vector3(Mathf.Round(a.X),Mathf.Round(a.Y),0)/16;
                v.color=a.Flash?new Color(1.8f,1.46f,1.17f,level):
                    new Color(1,1,1,level*(a.Alive?1:Mathf.Clamp01((8-a.Frame)*.25f)));
                v.color*=terrain.Tint(a.X,a.Y+a.BodyHeight*.5f);
                if(a.Alive&&a.Type>=Kind.Scout&&cell>=0&&a.Visible(grid,p.x,p.y)){
                    var s=eyes[i];s.enabled=true;s.sprite=gleams[a.Art-512];
                    s.transform.position=v.transform.position;s.flipX=v.flipX;
                    s.color=new Color(1,1,1,level*.16f*terrain.Darkness(cell));
                }
            }
            for(int i=0;i<dust.Length;i++)if(life[i]>0){
                var s=dust[i];life[i]-=dt;
                position[i]+=motion[i]*dt;motion[i].y-=dt*82;
                var b=position[i];
                if(world.Inside||grid.Solid(Cell(b.x,b.y))||terrain.Visibility(Cell(b.x,b.y))<=0)life[i]=0;
                s.enabled=life[i]>0;
                s.transform.position=new Vector3(Mathf.Round(b.x),Mathf.Round(b.y),0)/16;
                var color=s.color;color.a=Mathf.Clamp01(life[i]*7);s.color=color;
            }
        }
        public void Draw()
        {
            if(fade>0){
                GUI.color=new Color(.055f,.038f,.084f,fade);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            if(world.Inside||world.Player.Pixel.x<Left-32||Down)return;
            Rect safe=Screen.safeArea;
            float size=12*Mathf.Max(1,Mathf.Round(safe.height/255f));
            for(int i=0;i<5;i++){
                int n=Mathf.Clamp((Hero.Health-i*20+4)/5,0,4);
                var target=new Rect(safe.xMin+size*(.6f+i*1.23f),Screen.height-safe.yMax+size*.65f,size*13/12,size);
                GUI.DrawTextureWithTexCoords(target,gauge,new Rect(n*.2f,0,.2f,1));
            }
        }
    }
}
