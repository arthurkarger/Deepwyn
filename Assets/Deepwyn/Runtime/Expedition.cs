using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using static Deepwyn.MineGrid;

namespace Deepwyn
{
    public sealed class Expedition
    {
        public Satchel Bag {get;}
        public SatchelHud UI {get;}
        public float FireGain=>world.Inside?0:terrain.FireGain;
        readonly ValleyScene world;
        readonly Explorer player;
        readonly Foundation cfg;
        readonly MineGrid grid;
        readonly MineTerrain terrain;
        readonly LooseItems items;
        readonly ExpeditionSave save;
        readonly Atmosphere fx;
        readonly AudioSource source;
        readonly Dictionary<string,AudioClip> sounds=new();
        readonly SpriteRenderer[] flecks=new SpriteRenderer[36];
        readonly Vector2[] speed=new Vector2[36];
        readonly float[] life=new float[36];
        readonly Sprite[] chips=MineTerrain.Frames("DDrop",11);
        float timer,autoSave=15;
        int target=-1,pose,cursor;
        bool struck,loaded,saveOK;
        readonly System.Action<int> fall;
        public Expedition(ValleyScene scene,Controls control,Transform outside,Material lit,Material flat,Light2D point,Atmosphere atmosphere)
        {
            world=scene;player=scene.Player;cfg=world.Settings;fx=atmosphere;
            Bag=new Satchel(cfg.maxDurability);fall=Dislodge;
            grid=new MineGrid(Resources.Load<TextAsset>("Deepwyn/Depths").text);
            save=new ExpeditionSave(Path.Combine(Application.persistentDataPath,"Deepwyn-3.sav"));
            loaded=save.Load(grid,Bag);
            terrain=new MineTerrain(scene,grid,outside,lit,flat,point);
            items=new LooseItems(this,scene,flat);
            UI=new SatchelHud(this,scene,Bag,control.mobile);
            source=scene.gameObject.AddComponent<AudioSource>();source.playOnAwake=false;
            foreach(var clip in new[]{"earth","strike","metal","chime","crumble","gather","kindle","satchel","shift","snap"})
                sounds[clip]=Resources.Load<AudioClip>("Deepwyn/Audio/"+clip);
            for(int j=0;j<flecks.Length;j++){
                var s=flecks[j]=new GameObject("Splinter").AddComponent<SpriteRenderer>();
                s.transform.SetParent(outside,false);s.sharedMaterial=flat;s.sortingOrder=22;s.enabled=false;
            }
        }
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
        public void Flush()
        {
            if(!saveOK)return;
            save.X=player.Pixel.x;save.Y=player.Pixel.y;save.Room=world.Room;
            items.Snapshot(save.Loose);
            try{save.Save(grid,Bag);}
            catch(System.Exception e){Debug.LogError(e);UI.Message("Falha ao salvar. Verifique o espaço.");}
            autoSave=15;
        }
        public void Dispose(){items.Dispose();terrain.Dispose();}
        public void Service()
        {
            if(world.Room!=1)return;
            bool ok=Bag.Service(cfg.maxDurability);
            Sound("metal");UI.Message(ok?"Picareta restaurada · Tochas repostas":"Picareta restaurada · Mochila cheia");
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
            if(stack.id==0||stack.id==Satchel.Pick)return;
            Drop(stack.id,player.Pixel+Vector2.up*15,stack.count,true);Bag.Take(index,stack.count);Sound("shift");
        }
        void Drop(int type,Vector2 position,int n=1,bool tossed=false)
        {
            items.Spawn(new LooseItem{id=type,x=position.x,y=position.y,count=n,room=world.Room},tossed);
        }
        void Dislodge(int i){terrain.Fire(i);Drop(Satchel.Torch,MineTerrain.Pixel(i));}
        bool Reach(int i)=>grid.Reach(player.Pixel.x,player.Pixel.y+14,i,cfg.reach);
        void Place(int i)
        {
            if(i<0||!Reach(i))return;
            if(grid.Torches.Remove(i)){
                if(Bag.Add(Satchel.Torch,1)!=0)Drop(Satchel.Torch,MineTerrain.Pixel(i));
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
        void Splinters(int id,int i)
        {
            var pos=MineTerrain.Pixel(i);fx.Impact(pos.x,pos.y);
            for(int j=0;j<3+(int)cfg.quality;j++){
                int k=cursor++%flecks.Length;
                var f=flecks[k];f.enabled=true;f.sprite=chips[id];f.transform.position=pos/16;
                f.transform.localScale=Vector3.one*Random.Range(.18f,.42f);
                speed[k]=new Vector2(Random.Range(-2.2f,2.2f),Random.Range(.8f,3.4f));
                life[k]=Random.Range(.14f,.32f);
            }
        }
        void Impact()
        {
            if(!Reach(target))return;
            int id=grid.Stone[target];
            int reward=grid.Hit(target,Bag,cfg.power,cfg.strength,fall);
            if(reward<0)return;
            Sound(id==1?"earth":id<4?"strike":id==7?"chime":"metal");
            world.View.Impact();Splinters(id,target);
            if(reward!=0){
                terrain.Changed(target,true);Drop(reward,MineTerrain.Pixel(target));Sound("crumble");
            }else terrain.Damage(target);
            if(Bag.Equipped.wear==0){Sound("snap");UI.Message("Picareta quebrada · Reponha na loja");}
#if UNITY_ANDROID && !UNITY_EDITOR
            if(cfg.haptics&&reward!=0)Handheld.Vibrate();
#endif
        }
        int AimCell()
        {
            var p=player.Pixel+Vector2.up*14;var v=UI.Aim;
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
            if(!changing)player.Locked=UI.Open;
            if((autoSave-=dt)<=0&&!changing)Flush();
            if(changing||UI.Open||world.Inside||player.Pixel.x<Left-64){
                Cancel();terrain.Mark(-1,false);return;
            }
            int aim=AimCell();
            bool close=Reach(aim);
            terrain.Mark(aim,close&&(grid.Solid(aim)?grid.Stone[aim]!=8:grid.Support(aim)>=0));
            if(UI.Place&&target<0)Place(aim);
            if(target>=0&&Bag.Equipped.id!=Satchel.Pick)Cancel();
            if(target<0&&UI.Dig&&close&&grid.CanHit(aim,Bag,cfg.strength)){
                target=aim;timer=0;struck=false;
                var dir=MineTerrain.Pixel(aim)-player.Pixel-Vector2.up*14;
                player.SwingLeft=dir.x<0;
                float angle=Mathf.Atan2(dir.y,Mathf.Abs(dir.x))*Mathf.Rad2Deg;
                pose=angle>67?1:angle< -67?2:angle>22?3:angle< -22?4:0;
            }
            if(target<0)return;
            timer+=Mathf.Min(dt,cfg.swingPeriod*.24f);
            int frame=Mathf.Min(7,(int)(8*timer/cfg.swingPeriod));
            if(!struck&&frame>=4){frame=4;struck=true;Impact();}
            player.Swing=pose*8+frame;
            if(timer>=cfg.swingPeriod)Cancel();
        }
        public void DrawWorld(float age)
        {
            if(!world.Inside)terrain.Tick(world.View.center,world.View.size,age,fx);
            if(!UI.Open)items.Tick(Time.deltaTime);
            for(int k=0;k<flecks.Length;k++)if(life[k]>0){
                var f=flecks[k];life[k]-=Time.deltaTime;
                speed[k]+=Vector2.down*Time.deltaTime*16;
                f.transform.position+=(Vector3)(speed[k]*Time.deltaTime);f.enabled=life[k]>0;
            }
        }
    }
}
