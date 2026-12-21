using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;
using static Deepwyn.MineGrid;
using Object=UnityEngine.Object;
namespace Deepwyn
{
    public sealed class MineTerrain
    {
        const string Art="Deepwyn/Art/";
        public static Sprite[] Frames(string name,int count){
            var result=new Sprite[count];
            foreach(var s in Resources.LoadAll<Sprite>(Art+name)){
                if(int.TryParse(s.name.Substring(name.Length+1),out int id))result[id]=s;
            }
            for(int i=0;i<count;i++)if(!result[i])throw new System.Exception(name+" frame "+i);
            return result;
        }
        public static Vector2 Pixel(int i)=>new Vector2(X(i),Y(i));
        readonly MineGrid grid;
        readonly MineLighting light;
        readonly Material lit,flat;
        readonly Tile[] blocks,edges,cracks,relief;
        readonly Transform root;
        readonly Color32[] pixels=new Color32[18*18];
        class SectorView
        {
            public GameObject go;
            public Tilemap stone,edge,damage,details;
            public TilemapCollider2D collider;
            public Texture2D shade;
            public Sprite mask;
        }
        readonly SectorView[] chunks=new SectorView[Size/256];
        readonly List<int> crystals=new();
        readonly Dictionary<int,SpriteRenderer> torches=new();
        readonly Stack<SpriteRenderer> recycled=new();
        readonly Sprite[] flame=Frames("DFire",6);
        readonly Light2D[] lamps=new Light2D[6];
        readonly SpriteRenderer[] halos=new SpriteRenderer[6];
        readonly int[] candidates=new int[6];
        readonly float[] cost=new float[6];
        readonly SpriteRenderer marker;
        readonly Sprite curtain;
        readonly ValleyScene world;
        readonly SpriteRenderer[] strata=new SpriteRenderer[27];
        static readonly string[] Profiles={"CaveFar","CaveShelf","CaveSpurs"};
        public float FireGain {get;private set;}
        static Tile[] Tiles(string name,int n,bool solid=false)
        {
            var sprites=Frames(name,n);var tiles=new Tile[n];
            for(int i=0;i<n;i++){
                var t=tiles[i]=ScriptableObject.CreateInstance<Tile>();
                t.sprite=sprites[i];t.colliderType=solid?Tile.ColliderType.Grid:Tile.ColliderType.None;
            }
            return tiles;
        }
        SpriteRenderer SpriteAt(string name,int order,Sprite art,Material material){
            var s=new GameObject(name).AddComponent<SpriteRenderer>();s.transform.SetParent(root,false);
            s.sharedMaterial=material;s.sprite=art;s.sortingOrder=order;return s;
        }
        public MineTerrain(ValleyScene scene,MineGrid model,Transform parent,Material rock,Material unlit,Light2D source)
        {
            world=scene;grid=model;lit=rock;flat=unlit;light=new MineLighting(grid);
            root=new GameObject("Eastern gallery").transform;root.SetParent(parent,false);
            // Opaque backing behind deep cuts prevents the surface sky from appearing below the shore.
            curtain=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width,0,SpriteMeshType.FullRect);
            var backing=SpriteAt("Basalt", -41,curtain,flat);
            backing.transform.position=new Vector3((Left+Right)/32f,(Top+Bottom)/32f,0);
            backing.transform.localScale=new Vector3((Right-Left)/16f,(Top-Bottom)/16f+32,1);
            backing.color=new Color(.058f,.05f,.142f);
            var deep=SpriteAt("Lower wall", -42,curtain,flat);
            deep.transform.position=new Vector3(Left/16f,-66,0);
            deep.transform.localScale=new Vector3(70,112,1);deep.color=backing.color;
            blocks=Tiles("DStone",64,true);edges=Tiles("DEdge",96);cracks=Tiles("DChip",4);relief=Tiles("DRelief",6);
            for(int i=0;i<Size;i++)if(grid.Stone[i]==7)crystals.Add(i);
            for(int i=0;i<lamps.Length;i++){
                var l=lamps[i]=Object.Instantiate(source,root);l.enabled=false;
                l.pointLightInnerRadius=.28f;l.pointLightOuterRadius=5.8f;
                var halo=halos[i]=SpriteAt("Glow",13,Resources.Load<Sprite>(Art+"Halo"),flat);
                halo.enabled=false;
            }
            marker=SpriteAt("Aim",24,Resources.Load<Sprite>(Art+"DMark"),flat);marker.enabled=false;
            for(int k=0;k<3;k++){
                var sprite=Resources.Load<Sprite>(Art+Profiles[k]);
                for(int j=k*9;j<(k+1)*9;j++){
                    strata[j]=SpriteAt(Profiles[k],-35+k*4,sprite,flat);
                    strata[j].enabled=false;
                }
            }
            foreach(var t in grid.Torches)Fire(t.Key);
        }
        public void Mark(int i,bool reachable)
        {
            marker.enabled=i>=0;
            if(i<0)return;
            marker.transform.position=Pixel(i)/16-Vector2.up*9/16;
            marker.color=reachable?new Color(1,1,1,.92f):new Color(1,.35f,.27f,.65f);
        }
        public void Fire(int i)
        {
            if(!grid.Torches.ContainsKey(i)){
                if(torches.TryGetValue(i,out var old)){torches.Remove(i);old.enabled=false;recycled.Push(old);}
                return;
            }
            var s=recycled.Count>0?recycled.Pop():SpriteAt("Flame",16,flame[0],flat);
            torches[i]=s;s.enabled=true;s.transform.position=(Pixel(i)-Vector2.up*8)/16;
            s.flipX=grid.Torches[i]==i+1;
        }
        Tilemap Layer(Transform group,string name,int order,Material m)
        {
            var o=new GameObject(name){layer=8};
            o.transform.SetParent(group,false);
            var t=o.AddComponent<Tilemap>();
            var r=o.AddComponent<TilemapRenderer>();r.mode=TilemapRenderer.Mode.Chunk;r.sharedMaterial=m;r.sortingOrder=order;
            return t;
        }
        public static TilemapCollider2D Collision(Tilemap tiles)
        {
            var obj=tiles.gameObject;
            obj.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Static;
            var union=obj.AddComponent<CompositeCollider2D>();
            union.geometryType=CompositeCollider2D.GeometryType.Polygons;
            var collider=obj.AddComponent<TilemapCollider2D>();
            collider.compositeOperation=Collider2D.CompositeOperation.Merge;
            collider.extrusionFactor=.005f;
            collider.ProcessTilemapChanges();
            return collider;
        }
        SectorView Make(int s)
        {
            int first=Start(s);
            var v=chunks[s]=new SectorView{go=new GameObject("Gallery "+s)};
            Transform tr=v.go.transform;tr.SetParent(root,false);
            tr.position=new Vector3(X(first)-8,Y(first)+8,0)/16;v.go.AddComponent<Grid>();
            v.stone=Layer(tr,"Veins",8,lit);v.edge=Layer(tr,"Outcrops",9,lit);
            v.damage=Layer(tr,"Fractures",10,flat);v.details=Layer(tr,"Roots and spires",-2,lit);
            for(int y=0;y<16;y++)for(int x=0;x<16;x++)Paint(first+y*Width+x);
            v.collider=Collision(v.stone);
            v.shade=new Texture2D(18,18,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            v.mask=Sprite.Create(v.shade,new Rect(1,1,16,16),new Vector2(0,1),1,0,SpriteMeshType.FullRect);
            var shade=SpriteAt("Depth and shadow",14,v.mask,flat);shade.transform.SetParent(tr,false);
            RefreshShade(s);return v;
        }
        void Paint(int i)
        {
            if(i<0)return;
            var v=chunks[Sector(i)];if(v==null)return;
            var p=new Vector3Int(i%16,-1-(i/Width%16),0);
            int id=grid.Stone[i],seed=(i*41^(i/Width*337)^(i>>2))&0x7fffffff;
            int mask=0;
            if(id!=0){
                if(!grid.Solid(Neighbor(i,-Width)))mask|=1;
                if(!grid.Solid(Neighbor(i,1)))mask|=2;
                if(!grid.Solid(Neighbor(i,Width)))mask|=4;
                if(!grid.Solid(Neighbor(i,-1)))mask|=8;
            }
            v.stone.SetTile(p,id==0?null:blocks[(id-1)*8+seed%8]);
            v.edge.SetTile(p,mask==0?null:edges[mask+16*(seed%3+(id==1?3:0))]);
            v.damage.SetTile(p,grid.Damage[i]==0?null:cracks[Mathf.Min(3,grid.Damage[i]*4/ItemInfo.All[id].Life)]);
            Tile deco=null;
            if(id==0&&seed%5==0){
                if(grid.Solid(Neighbor(i,-Width)))deco=relief[(i/Width<24?0:2)+seed%2];
                else if(grid.Solid(Neighbor(i,Width)))deco=relief[4+seed%2];
            }
            v.details.SetTile(p,deco);
            if(deco!=null){
                v.details.SetTileFlags(p,TileFlags.None);
                bool ceiling=grid.Solid(Neighbor(i,-Width));
                v.details.SetTransformMatrix(p,Matrix4x4.TRS(new Vector3(0,ceiling?-1.5f:1.5f,0),Quaternion.identity,new Vector3(1,ceiling?-1:1,1)));
            }
        }
        void RefreshShade(int s)
        {
            int start=Start(s);
            for(int y=-1;y<=16;y++)for(int x=-1;x<=16;x++){
                int row=Mathf.Clamp(start/Width+y,0,Height-1);
                int i=Index(Mathf.Clamp(start%Width+x,0,Width-1),row);
                float depth=Mathf.Clamp01((row-6)/65f);
                float dark=.26f+.43f*depth+(grid.Solid(i)?.15f:0);
                float alpha=Mathf.Clamp01(dark-light.Field[i]*.085f);
                pixels[x+1+(16-y)*18]=new Color32(8,7,25,(byte)(alpha*255));
            }
            chunks[s].shade.SetPixels32(pixels);chunks[s].shade.Apply(false);
        }
        public void Changed(int i,bool geometry)
        {
            Paint(i);
            if(geometry){
                foreach(int d in Directions)Paint(Neighbor(i,d));
                var view=chunks[Sector(i)];
                if(view!=null&&view.go.activeSelf)view.collider.ProcessTilemapChanges();
                crystals.Remove(i);
            }
            light.Refresh(i);
            for(int s=0;s<chunks.Length;s++)if(chunks[s]!=null){
                int a=Start(s);
                if(Mathf.Abs(a%Width+8-i%Width)<=20&&Mathf.Abs(a/Width+8-i/Width)<=20)RefreshShade(s);
            }
        }
        public void Damage(int i)=>Paint(i);
        public void Stream(Vector2 center,Vector2 size)
        {
            for(int s=0;s<chunks.Length;s++){
                int a=Start(s);
                float dx=Mathf.Abs(X(a)+120-center.x)-size.x/2;
                float dy=Mathf.Abs(Y(a)-120-center.y)-size.y/2;
                bool on=dx<206&&dy<216;
                var v=chunks[s];
                if(on&&v==null)v=Make(s);
                if(v!=null&&on!=v.go.activeSelf)v.go.SetActive(on);
            }
        }
        void Offer(int i,float distance,int count)
        {
            for(int k=0;k<count;k++)if(distance<cost[k]){
                (cost[k],distance)=(distance,cost[k]);(candidates[k],i)=(i,candidates[k]);
            }
        }
        // The fixed mouth and the excavated galleries share one continuous backdrop.
        void Recesses(Vector2 center,Vector2 size)
        {
            float d=Mathf.InverseLerp(12,1280,-center.y);
            Color tint=Color.Lerp(new Color(.99f,.72f,.51f),new Color(.72f,.85f,1f),Mathf.SmoothStep(0,1,d*3));
            tint=Color.Lerp(tint,new Color(.5f,.67f,.89f),Mathf.InverseLerp(.45f,1,d));
            for(int k=0;k<3;k++){
                float depth=k==0?.26f:k==1?.135f:.052f;
                float left=1596+Mathf.Round(Mathf.Max(0,center.x-1760)*depth);
                float baseY=-276+Mathf.Round((center.y+24)*depth);
                int cx=Mathf.FloorToInt((center.x-left)/960),cy=Mathf.FloorToInt((center.y-baseY)/512);
                for(int j=0;j<9;j++){
                    int x=cx+j%3-1,y=cy+j/3-1;
                    float px=left+480+x*960,py=baseY+y*512;
                    var b=strata[9*k+j];
                    b.enabled=x>=0&&Mathf.Abs(px-center.x)<=size.x*.5f+481&&Mathf.Abs(py+256-center.y)<=size.y*.5f+257;
                    if(!b.enabled)continue;
                    b.flipX=(x&1)!=0;b.flipY=(y&1)!=0;
                    b.transform.position=new Vector3(px,py+(b.flipY?512:0),0)/16;
                    b.color=tint;
                }
            }
        }
        public void Tick(Vector2 center,Vector2 size,float clock,Atmosphere fx)
        {
            Stream(center,size);
            bool near=center.x+size.x/2>Left-100;
            int q=(int)world.Settings.quality;
            int count=near?Mathf.Min(lamps.Length,1+q*2):0;
            for(int j=0;j<lamps.Length;j++){cost[j]=140000;candidates[j]=-1;}
            Recesses(center,size);
            FireGain=0;
            foreach(var pair in torches){
                int i=pair.Key;var f=pair.Value;
                float d=(Pixel(i)-world.Player.Pixel).sqrMagnitude;
                f.enabled=near&&d<220000;
                if(!f.enabled)continue;
                FireGain=Mathf.Max(FireGain,1-Mathf.Sqrt(d)/170);
                f.sprite=flame[((int)(clock*10)+i)%6];Offer(i,d,count);
                if(d<35000&&Random.value<Time.deltaTime*1.1f)fx.Smolder(X(i),Y(i)+13);
            }
            if(near)foreach(int i in crystals)Offer(i,(Pixel(i)-world.Player.Pixel).sqrMagnitude+1700,count);
            for(int k=0;k<lamps.Length;k++){
                int i=candidates[k];var l=lamps[k];var halo=halos[k];l.enabled=halo.enabled=i>=0;
                if(i<0)continue;
                bool crystal=grid.Stone[i]==7;
                var hue=crystal?new Color(.22f,.9f,1):new Color(1,.49f,.14f);
                l.transform.position=new Vector3(X(i),Y(i)+(crystal?0:9),-1)/16;
                l.color=hue;l.intensity=crystal?.74f:1.55f+.1f*Mathf.Sin(clock*11+i)+.05f*Mathf.Cos(clock*17);
                l.pointLightOuterRadius=crystal?3.1f:5.7f;
                l.shadowsEnabled=k==0&&q>=2;l.shadowIntensity=.55f;
                float scale=crystal?.54f:.92f;
                halo.transform.position=l.transform.position-Vector3.up*(58*scale/16);
                halo.transform.localScale=Vector3.one*scale;hue.a=l.intensity*.34f;halo.color=hue;
            }
        }
        public void Dispose()
        {
            Object.Destroy(curtain);
            foreach(var chunk in chunks)if(chunk!=null){Object.Destroy(chunk.mask);Object.Destroy(chunk.shade);}
            foreach(var set in new[]{blocks,edges,cracks,relief})foreach(var t in set)Object.Destroy(t);
        }
    }
}
