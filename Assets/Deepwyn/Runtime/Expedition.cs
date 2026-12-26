using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using static Deepwyn.MineGrid;

namespace Deepwyn
{
    public sealed partial class Expedition
    {
        public bool SoftFloor{
            get{var p=player.Pixel;int i=Cell(p.x,p.y-2);return i>=0&&grid.Stone[i]==1;}
        }
        public Satchel Bag {get;}
        public SatchelHud UI {get;}
        public float FireGain=>world.Inside?0:terrain.FireGain;
        public readonly Encounters Fauna;
        readonly ValleyScene world;
        readonly Explorer player;
        readonly Foundation cfg;
        readonly MineGrid grid;
        readonly MineTerrain terrain;
        readonly LooseItems items;
        readonly ExpeditionSave save;
        readonly Atmosphere fx;
        readonly AudioSource source;
        readonly CavernAir air;
        readonly Dictionary<string,AudioClip> sounds=new();
        readonly SpriteRenderer[] flecks=new SpriteRenderer[36];
        readonly Vector2[] speed=new Vector2[36];
        readonly float[] life=new float[36];
        readonly Sprite[] chips=MineTerrain.Frames("DShards",12);
        float timer,period,pause,autoSave=15;
        int target=-1,pose,cursor;
        bool struck,loaded,saveOK;
        readonly System.Action<int> fall;
        public Expedition(ValleyScene scene,Controls control,Transform outside,Material lit,Material flat,Light2D point,Atmosphere atmosphere,Soundscape audio)
        {
            world=scene;player=scene.Player;cfg=world.Settings;fx=atmosphere;
            Bag=new Satchel(cfg.maxDurability);player.Sword.Gear=Bag;fall=Dislodge;
            // Chunk deltas require the same base map that was present on the first visit.
            string folder=Application.persistentDataPath;
#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
            // QA must never overwrite the save belonging to the person running it.
            folder=Directory.CreateDirectory(Path.Combine(Application.temporaryCachePath,
                "Deepwyn-tour-"+System.Guid.NewGuid().ToString("N"))).FullName;
            cfg.caveSeed=2;
#endif
            string journal=Path.Combine(folder,"Deepwyn-3.sav");
            string prior=Path.Combine(folder,"Deepwyn-035.sav");
            string fresh=Path.Combine(folder,"Deepwyn-Rebirth.sav");
            int seed=351;
            bool legacy=CaveWorld.Exists(journal),handmade=CaveWorld.Exists(prior);
            if(legacy||handmade){
                if(!legacy)journal=prior;
                grid=new MineGrid(Resources.Load<TextAsset>(legacy?"Deepwyn/Depths":"Deepwyn/Depths035").text);
            }else{
                journal=fresh;
                grid=CaveWorld.Open(journal,cfg.caveSeed,out seed);
                Debug.Log("Deepwyn • cave seed "+seed);
            }
            var sites=Landmark.Place(grid,!legacy&&!handmade);
            patches=Find.Salvage(grid,sites);Plant(outside,lit);
            var dens=Nest.Populate(grid,sites,seed);
            save=new ExpeditionSave(journal);
            loaded=save.Load(grid,Bag);
            if(!loaded){Bag.Add(Smithing.Wood,3);Bag.Add(Smithing.Fibre,3);Bag.Add(2,2);Bag.Add(3,1);}
            Smithing.Deposit(grid,seed);
            fx.BindRock(grid);
            terrain=new MineTerrain(scene,grid,outside,lit,flat,point,sites,Bag);
            items=new LooseItems(this,scene,flat);
            Fauna=new Encounters(scene,grid,terrain,audio,items,outside,lit,flat,chips,dens,save);
            UI=new SatchelHud(this,scene,Bag,control.mobile);
            var events=new GameObject("Stone echoes");events.transform.SetParent(scene.transform,false);
            source=events.AddComponent<AudioSource>();source.playOnAwake=false;
            air=new CavernAir(this,scene,grid,outside,flat,chips,source);
            foreach(var clip in new[]{"coins","knife","chop","thrust","string","anvil","earth","strike","metal","chime","crumble","gather","kindle","satchel","shift","snap","seep","slip","coke","cupric","fissure","golden","tinkle"})
                sounds[clip]=Resources.Load<AudioClip>("Deepwyn/Audio/"+clip);
            for(int j=0;j<flecks.Length;j++){
                var s=flecks[j]=new GameObject("Splinter").AddComponent<SpriteRenderer>();
                s.transform.SetParent(outside,false);s.sharedMaterial=flat;s.sortingOrder=22;s.enabled=false;
            }
        }
#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
        public void PrepareFrame(Vector2 pos)=>terrain.Stream(pos,world.View.size);
#endif
        public void Restore()
        {
            if(loaded){
                var pos=new Vector2(save.X,save.Y);
                if(save.Room>=0)world.RestoreRoom(save.Room);
                else terrain.Stream(pos,world.View.size);
                player.Warp(pos,world.Inside);world.View.ChangeRoom(world.Inside,pos);
                Physics2D.SyncTransforms();
                foreach(var item in save.Loose)items.Spawn(item,false,true);
            }
            saveOK=true;
        }
        public void Flush()=>Store();
        public bool Store()
        {
            if(!saveOK)return false;
            save.X=player.Pixel.x;save.Y=player.Pixel.y;save.Room=world.Room;
            if(Fauna.Down){save.X=2072;save.Y=-27;save.Room=-1;save.Health=100;}
            else save.Health=Fauna.Hero.Health;
            items.Snapshot(save.Loose);
            try{save.Save(grid,Bag);}
            catch(System.Exception e){Debug.LogError(e);UI.Message("Falha ao salvar. Verifique o espaço.");return false;}
            autoSave=15;return true;
        }
        public void Dispose(){items.Dispose();terrain.Dispose();}
        public void Service()
        {
            if(world.Room!=1)return;
            bool ok=Bag.Add(10,Mathf.Max(0,8-Bag.Count(10)))==0;
            Sound("metal");UI.Message(ok?"Tochas repostas":"Mochila cheia");
            Flush();
        }
        public void Return()
        {
            if(world.Inside||player.Pixel.x<Left-64)return;
            Cancel();player.Warp(new Vector2(2072,-27),false);world.View.ChangeRoom(false,player.Pixel);
            UI.ResetTouches();Flush();
        }
        public void Sound(string clip)
        {
            source.pitch=Random.Range(.92f,1.08f);source.PlayOneShot(sounds[clip],Random.Range(.33f,.48f));
        }
        public void Discard(int index)
        {
            var stack=Bag.Slots[index];
            if(stack.id==0||stack.id==Satchel.Pick||stack.id==Smithing.Heirloom)return;
            Drop(stack.id,player.Pixel+Vector2.up*15,stack.count,true);Bag.Take(index,stack.count);Sound("shift");
        }
        void Drop(int type,Vector2 position,int n=1,bool tossed=false)
        {
            items.Spawn(new LooseItem{id=type,x=position.x,y=position.y,count=n,room=world.Room},tossed);
        }
        void Dislodge(int i){terrain.Fire(i);Drop(grid.Reinforced.Remove(i)?90:10,MineTerrain.Pixel(i));}
        bool Reach(int i)=>grid.Reach(player.Pixel.x,player.Pixel.y+14,i,cfg.reach);
        void Place(int i)
        {
            if(i<0||!Reach(i))return;
            if(grid.Torches.Remove(i)){
                int kind=grid.Reinforced.Remove(i)?90:10;
                if(Bag.Add(kind,1)!=0)Drop(kind,MineTerrain.Pixel(i));
                Sound("gather");
            }else{
                if(grid.Solid(i)){
                    int best=-1;float d=float.MaxValue;
                    foreach(int step in Directions){
                        int n=Neighbor(i,step);
                        if(n<0||grid.Solid(n)||!Reach(n)||grid.Torches.ContainsKey(n))continue;
                        float score=(MineTerrain.Pixel(n)-player.Pixel-Vector2.up*14).sqrMagnitude;
                        if(score<d){d=score;best=n;}
                    }
                    i=best;
                }
                if(!grid.SetTorch(i,Bag)){
                    UI.Message(Bag.Count(Satchel.Torch)==0?"Reponha tochas na loja":"Escolha uma borda de rocha ou terra");return;
                }
                Sound("kindle");
            }
            terrain.Fire(i);terrain.Changed(i,false);
        }
        void Splinters(int id,int i,bool broken)
        {
            var pos=player.Lip;fx.Impact(pos.x,pos.y);
            int bonus=broken?ItemInfo.All[id].Resistance:0;
            var dustColor=id switch{
                1=>new Color(1,.68f,.46f),3=>new Color(.32f,.29f,.39f),4=>new Color(1,.57f,.32f),
                5=>new Color(.84f,.79f,.72f),6=>new Color(1,.79f,.35f),7=>new Color(.39f,.91f,1),_=>Color.white};
            if(id>=4&&id<=6||id==11||id==12)terrain.Glint(i);
            for(int j=0;j<3+(int)cfg.quality+bonus;j++){
                int k=cursor++%flecks.Length;
                var f=flecks[k];f.enabled=true;bool spark=id>=4&&j%3==0,dust=j%3==1;
                f.sprite=chips[spark?(id==7?9:id==5?8:7):dust?10:id==11?4:id==12?6:id-1];f.transform.position=pos/16;
                f.color=dust?dustColor:spark?Color.Lerp(dustColor,Color.white,.48f):Color.white;
                f.transform.localScale=Vector3.one*(dust?.94f:Random.Range(.42f,.78f));
                speed[k]=new Vector2(Random.Range(-2.2f,2.2f),Random.Range(.8f,3.4f))*(spark?1.7f:1);
                life[k]=Random.Range(.14f,.32f);
            }
        }
        public void Straw(Vector2 point,int direction,int force)
        {
            for(int i=0;i<force+3;i++){
                int k=cursor++%flecks.Length;
                var f=flecks[k];f.enabled=true;f.sprite=chips[i==0?7:0];
                f.transform.position=point/16;f.color=new Color(1,.83f,.52f);
                f.transform.localScale=Vector3.one*(i==0?.89f:.53f);
                speed[k]=new Vector2(direction*Random.Range(.7f,1.9f)*force,Random.Range(.5f,3.6f));
                life[k]=Random.Range(.08f,.19f);
            }
        }
        void Impact()
        {
            var core=MineTerrain.Pixel(target);
            var toward=player.Pixel+Vector2.up*14-core;
            player.Lip=core+toward*(7.7f/Mathf.Max(1,Mathf.Max(Mathf.Abs(toward.x),Mathf.Abs(toward.y))));
            if(!Reach(target))return;
            int id=grid.Stone[target];
            int reward=grid.Hit(target,Bag,Smithing.Power(Bag.Equipped.id),cfg.strength,fall);
            if(reward<0)return;
            Sound(id switch{1=>"earth",2=>"strike",3=>"coke",4=>"cupric",5 or 11=>"metal",6 or 12=>"golden",_=>"chime"});
            if(reward==0&&grid.Damage[target]>1)Sound("fissure");
            pause=reward==0?.016f:.029f;world.View.Impact();Splinters(id,target,reward!=0);
            if(reward!=0){
                refresh=0;Survey();
                terrain.Changed(target,true);Drop(reward,MineTerrain.Pixel(target));Sound(id>=4?"tinkle":"crumble");
            }else terrain.Damage(target);

#if UNITY_ANDROID && !UNITY_EDITOR
            if(cfg.haptics&&reward!=0)Handheld.Vibrate();
#endif
        }
        int AimCell()
        {
            var p=player.Pixel+Vector2.up*14;var v=UI.Aim;
            if(UI.Guided&&!UI.Place)return grid.Guide(p.x,p.y-14,UI.Bearing.x,UI.Bearing.y,cfg.reach);
            int i=Cell(v.x,v.y);
            if(!UI.ButtonAim||Reach(i)&&(grid.Solid(i)||grid.Torches.ContainsKey(i)||UI.Place&&grid.Support(i)>=0))return i;
            var dir=(v-p).normalized;
            for(int distance=5;distance<=cfg.reach;distance+=3){
                var test=p+dir*distance;
                int n=Cell(test.x,test.y);
                if(grid.Solid(n)||UI.Place&&grid.Support(n)>=0)return n;
            }
            return i;
        }
        void Cancel(){player.Swing=target=-1;timer=0;struck=false;}
        public void Tick(float dt,bool changing)
        {
            if(!changing&&!UI.Open&&!UI.Talking&&!Fauna.Down)save.Journey+=dt;
            Survey();
            Fauna.Step(dt,changing||UI.Open||UI.Talking);
            if(Fauna.Down){
                Cancel();terrain.Mark(-1,false);player.Locked=true;
                if(Fauna.Dying(dt)){player.Locked=false;Return();}
                return;
            }
            if(!changing)player.Locked=UI.Open||UI.Talking;
            if((autoSave-=dt)<=0&&!changing)Flush();
            if(changing||UI.Open||UI.Talking||player.Sword.Busy||world.Inside||player.Pixel.x<Left-64){
                Cancel();terrain.Mark(-1,false);return;
            }
            int aim=target>=0&&!struck?target:AimCell();
            bool close=Reach(aim);
            bool placing=UI.Place||Smithing.Torch(Bag.Equipped.id);
            terrain.Mark(aim,close&&(placing?grid.Support(aim)>=0||grid.Solid(aim):grid.CanHit(aim,Bag,cfg.strength)));
            if(UI.Place&&target<0){Place(aim);return;}
            if(target>=0&&!Smithing.IsPick(Bag.Equipped.id))Cancel();
            if(target<0&&UI.Dig&&close&&grid.Solid(aim)&&Smithing.IsPick(Bag.Equipped.id)&&
                Smithing.Tier(Bag.Equipped.id)<Smithing.Required(grid.Stone[aim]))
                UI.Message("Exige "+ItemInfo.All[79+Smithing.Required(grid.Stone[aim])].Name);
            if(target<0&&UI.Dig&&close&&grid.CanHit(aim,Bag,cfg.strength)){
                target=aim;timer=pause=0;struck=false;
                period=cfg.swingPeriod*Smithing.MiningTime(Bag.Equipped.id)*(grid.Stone[aim]<=2?.74f:grid.Stone[aim]<=4?.86f:1);
                var dir=MineTerrain.Pixel(aim)-player.Pixel-Vector2.up*14;
                player.SwingLeft=dir.x<0;
                float angle=Mathf.Atan2(dir.y,Mathf.Abs(dir.x))*Mathf.Rad2Deg;
                pose=angle>67?1:angle< -67?2:angle>22?3:angle< -22?4:0;
            }
            if(target<0)return;
            if(pause>0){pause-=dt;return;}
            timer+=Mathf.Min(dt,period*.24f);
            int frame=Mathf.Min(7,(int)(8*timer/period));
            if(!struck&&frame>=4){frame=4;struck=true;Impact();}
            player.Swing=pose*8+frame;
            if(timer>=period)Cancel();
        }
        public void DrawWorld(float age)
        {
            air.Tick(Time.deltaTime);
            if(!world.Inside)terrain.Tick(world.View.center,world.View.size,age,fx);
            player.Illuminate(world.Inside?Color.white:terrain.Tint(player.Pixel.x,player.Pixel.y+14));
            Fauna.Render(UI.Open?0:Time.deltaTime);
            if(!UI.Open)items.Tick(Time.deltaTime);
            for(int k=0;k<flecks.Length;k++)if(life[k]>0){
                var f=flecks[k];life[k]-=Time.deltaTime;
                speed[k]+=Vector2.down*Time.deltaTime*16;
                f.transform.position+=(Vector3)(speed[k]*Time.deltaTime);
                var pos=f.transform.position*16;
                if(!world.Inside&&pos.x>=Left&&grid.Solid(Cell(pos.x,pos.y)))life[k]=0;
                f.enabled=life[k]>0;
                var color=f.color;color.a=Mathf.Clamp01(life[k]*9);f.color=color;
            }
        }
    }
}
