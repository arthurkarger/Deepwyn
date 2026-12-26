using System.Collections.Generic;
using UnityEngine;
namespace Deepwyn
{
    public sealed partial class Expedition
    {
        readonly List<Find> patches;
        readonly SpriteRenderer[] pool=new SpriteRenderer[32];
        readonly int[] visible=new int[32];
        int near=-1,used;
        Vector2 lastView=new(-32000,0),lastSize;
        float refresh;
        public bool CanCollect=>near>=0&&!world.Inside&&!UI.Open&&!UI.Talking&&!Fauna.Down;
#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
        internal Find Sample(int kind)=>patches.Find(f=>f.Kind==kind);
#endif
        void Plant(Transform root,Material lit){
            for(int i=0;i<pool.Length;i++){
                var r=pool[i]=new GameObject("Achados").AddComponent<SpriteRenderer>();
                r.transform.SetParent(root,false);r.sortingOrder=15;r.sharedMaterial=lit;r.enabled=false;
            }
            var props=new List<Valley.Element>(world.City.objects);props.AddRange(world.Map.layers);
            bool Tree(Valley.Element e)=>e.id is "Alder" or "Linden" or "Hazel" or "Fir0" or "Fir1" or "Ash";
            bool Clear(int x,int y){
                if(Town.Bridge(x)||x<Town.West+48||x>1420||Mathf.Abs(x-Voices.Post)<44)return false;
                foreach(int npc in Voices.Places)if(Mathf.Abs(x-npc)<50)return false;
                foreach(var e in props){
                    int radius=e.kind=="facade"?107:Tree(e)?19:e.id is "TCart" or "TBench" or "TCrates" or "TWell"?30:0;
                    if(Mathf.Abs(x-e.x)<radius)return false;
                }
                foreach(var p in patches)if(Mathf.Abs(x-p.X)<58)return false;
                for(int k=-11;k<=11;k++)if(Mathf.Abs(y-world.Map.Height(x+k))>1)return false;
                return true;
            }
            int count=0;
            foreach(var t in props){
                if(!Tree(t)||t.kind!="wind")continue;
                for(int k=0;k<6;k++){
                    int x=t.x+(k%2==0?1:-1)*(23+4*k),y=Mathf.RoundToInt(world.Map.Height(x));
                    if(!Clear(x,y))continue;
                    int kind=(count%5) switch{1=>1,3=>2,_=>0};
                    patches.Add(new Find(x,y-1,kind,x-20000));count++;break;
                }
            }
        }
        void Survey(){
            near=-1;
            if(world.Inside)return;
            var center=world.View.center;var size=world.View.size;
            if(Time.time>=refresh||(center-lastView).sqrMagnitude>=32*32||size!=lastSize){
                used=0;refresh=Time.time+.5f;lastView=center;lastSize=size;
                for(int i=0;i<patches.Count&&used<pool.Length;i++){
                    var f=patches[i];
                    if(Mathf.Abs(f.X-center.x)>size.x*.5f+48||Mathf.Abs(f.Y-center.y)>size.y*.5f+48||!f.Exists(grid,save))continue;
                    var r=pool[used];r.sprite=world.FindSprites[f.Kind];r.enabled=true;
                    r.transform.position=new Vector3(f.X,f.Y,0)/16;
                    visible[used++]=i;
                }
                for(int i=used;i<pool.Length;i++)pool[i].enabled=false;
            }
            var pos=player.Pixel;
            float best=24;
            for(int k=0;k<used;k++){
                var f=patches[visible[k]];
                float d=Mathf.Abs(f.X-pos.x);
                if(d>=best||Mathf.Abs(pos.y-f.Y)>8||!player.Grounded)continue;
                if(f.Key>=0&&!grid.Reach(pos.x,pos.y+12,f.Key,30))continue;
                near=visible[k];best=d;
            }
        }
        public void Collect(){
            if(!CanCollect)return;
            var f=patches[near];
            if(!f.Collect(grid,save,Bag)){UI.Message("Libere espaço na mochila");return;}
            Sound("gather");UI.Collected(f.Main,f.Units);
            refresh=0;Survey();Flush();
        }
    }
}
