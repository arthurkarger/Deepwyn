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
        readonly Gallery gallery;
        readonly Material lit,flat;
        readonly Tile[] blocks,beds,edges,veins,cracks,relief;
        readonly Sprite[] outlines=Frames("DMark",16);
        readonly Transform root;
        readonly Color32[] pixels=new Color32[18*18];
        class SectorView
        {
            public GameObject go;
            public Tilemap stone,face,earth,ore,damage,details;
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
        readonly SpriteRenderer[] fog=new SpriteRenderer[3];
        readonly SpriteRenderer rays;
        readonly ValleyScene world;
        readonly SpriteRenderer[] strata=new SpriteRenderer[36];
        static readonly string[] Profiles={"CaveFar","CaveArch","CaveShelf","CaveSpurs"};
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
        public MineTerrain(ValleyScene scene,MineGrid model,Transform parent,Material rock,Material unlit,Light2D source,Landmark[] sites)
        {
            world=scene;grid=model;lit=rock;flat=unlit;light=new MineLighting(grid);
            root=new GameObject("Eastern gallery").transform;root.SetParent(parent,false);
            gallery=new Gallery(sites,grid,light,root,lit,flat);
            // Opaque backing behind deep cuts prevents the surface sky from appearing below the shore.
            curtain=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width,0,SpriteMeshType.FullRect);
            var backing=SpriteAt("Basalt", -41,curtain,flat);
            backing.transform.position=new Vector3((Left+Right)/32f,(Top+Bottom)/32f,0);
            backing.transform.localScale=new Vector3((Right-Left)/16f,(Top-Bottom)/16f+32,1);
            backing.color=new Color(.058f,.05f,.142f);
            var deep=SpriteAt("Lower wall", -42,curtain,flat);
            deep.transform.position=new Vector3(Left/16f,-66,0);
            deep.transform.localScale=new Vector3(70,112,1);deep.color=backing.color;
            blocks=Tiles("DStone",256,true);beds=Tiles("DBeds",256);edges=Tiles("DEdge",256);veins=Tiles("DVeins",100);cracks=Tiles("DChip",4);relief=Tiles("DRelief",12);
            for(int i=0;i<Size;i++)if(grid.Stone[i]==7)crystals.Add(i);
            for(int i=0;i<lamps.Length;i++){
                var l=lamps[i]=Object.Instantiate(source,root);l.enabled=false;
                l.pointLightInnerRadius=.28f;l.pointLightOuterRadius=5.8f;
                var halo=halos[i]=SpriteAt("Glow",13,Resources.Load<Sprite>(Art+"Halo"),flat);
                halo.enabled=false;
            }
            marker=SpriteAt("Aim",24,outlines[0],flat);marker.enabled=false;
            for(int k=0;k<Profiles.Length;k++){
                var sprite=Resources.Load<Sprite>(Art+Profiles[k]);
                for(int j=k*9;j<(k+1)*9;j++){
                    strata[j]=SpriteAt(Profiles[k],-35+k*4,sprite,flat);
                    strata[j].enabled=false;
                }
            }
            rays=SpriteAt("Shaft",-19,Resources.Load<Sprite>(Art+"CaveSun"),flat);
            rays.transform.position=new Vector3(1610,-27,0)/16;
            for(int i=0;i<fog.Length;i++)
                fog[i]=SpriteAt("Rock mist",-26+i*4,Resources.Load<Sprite>(Art+"Mist"),flat);
            foreach(var t in grid.Torches)Fire(t.Key);
        }
        public void Mark(int i,bool reachable)
        {
            marker.enabled=i>=0;
            if(i<0)return;
            int mask=Exposure(i);
            marker.sprite=outlines[mask];
            marker.transform.position=Pixel(i)/16;
            float a=.84f+.15f*Mathf.Sin(Time.time*6);
            marker.color=reachable?new Color(1,1,1,a):new Color(1,.31f,.3f,a*.78f);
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
            v.stone=Layer(tr,"Collision",8,lit);
            v.stone.GetComponent<TilemapRenderer>().enabled=false;
            v.face=Layer(tr,"Slate",7,lit);v.earth=Layer(tr,"Clay",8,lit);
            v.face.tileAnchor=v.earth.tileAnchor=new Vector3(0,1,0);
            v.ore=Layer(tr,"Veins",9,lit);
            v.damage=Layer(tr,"Fractures",10,flat);v.details=Layer(tr,"Roots and spires",-2,lit);
            for(int y=0;y<16;y++)for(int x=0;x<16;x++)Paint(first+y*Width+x);
            // The terminal vertices belong to no subsequent sector.
            if(first%Width==Width-16)for(int y=0;y<16;y++)Vertex(v,Width,first/Width+y);
            if(first/Width==Height-16)for(int x=0;x<16;x++)Vertex(v,first%Width+x,Height);
            if(first==Size-15*Width-16)Vertex(v,Width,Height);
            v.collider=Collision(v.stone);
            v.shade=new Texture2D(18,18,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            v.mask=Sprite.Create(v.shade,new Rect(1,1,16,16),new Vector2(0,1),1,0,SpriteMeshType.FullRect);
            var shade=SpriteAt("Depth and shadow",14,v.mask,flat);shade.transform.SetParent(tr,false);
            RefreshShade(s);return v;
        }
        static readonly int[] compass={-Width,1,Width,-1};
        int Exposure(int i){
            int mask=0;
            for(int k=0;k<4;k++)if(!grid.Solid(Neighbor(i,compass[k])))mask|=1<<k;
            return mask;
        }
        void Vertex(SectorView v,int x,int y)
        {
            int mask=0,soil=0;
            for(int k=0;k<4;k++){
                int i=Index(x-1+(k&1),y-1+(k>>1));
                if(!grid.Solid(i))continue;
                mask|=1<<k;if(grid.Stone[i]==1)soil|=1<<k;
            }
            var p=new Vector3Int(x==Width?16:x%16,y==Height?-17:-1-y%16,0);
            int variant=((x&3)+4*(y&3))*16;
            int layer=(x&15)+(y&7)*16;
            v.face.SetTile(p,mask==0||soil==mask?null:mask==15?beds[layer]:blocks[variant+mask]);
            v.earth.SetTile(p,soil==0?null:soil==15?beds[128+layer]:edges[variant+soil]);
        }
        void Paint(int i)
        {
            if(i<0)return;
            var v=chunks[Sector(i)];if(v==null)return;
            var p=new Vector3Int(i%16,-1-(i/Width%16),0);
            int id=grid.Stone[i],seed=(i*41^(i/Width*337)^(i>>2))&0x7fffffff;
            Vertex(v,i%Width,i/Width);
            v.stone.SetTile(p,id==0?null:blocks[15]);
            Tile mineral=null;
            if(id>=3&&id<=7&&Exposure(i)!=0){
                int join=0;
                for(int k=0;k<4;k++){
                    int j=Neighbor(i,compass[k]);
                    if(j>=0&&grid.Stone[j]==id)join|=1<<k;
                }
                mineral=veins[(id-3)*20+(join==0?16+seed%4:join)];
            }
            v.ore.SetTile(p,mineral);
            v.damage.SetTile(p,grid.Damage[i]==0?null:cracks[Mathf.Min(3,grid.Damage[i]*4/ItemInfo.All[id].Life)]);
            Tile deco=null;
            if(id==0&&seed%4==0){
                bool above=grid.Solid(Neighbor(i,-Width)),below=grid.Solid(Neighbor(i,Width));
                // Keep the walking silhouette clear in narrow passages.
                int step=above?Width:-Width;
                int next=Neighbor(i,step);
                if((above||below)&&!grid.Solid(next)&&!grid.Solid(Neighbor(next,step)))
                    deco=relief[(above?(i/Width<21?0:4):8)+(seed/7)%4];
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
                int sight=light.Sight[i];
                float local=Mathf.Clamp01((sight-27)*.28f);
                bool wall=grid.Solid(i);
                float cavity=0;
                if(!wall)foreach(int step in Directions)if(grid.Solid(Neighbor(i,step)))cavity+=.047f;
                float dark=.16f+.34f*depth+cavity+(wall?.04f:0);
                float alpha=Mathf.Max(0,dark-light.Field[i]*.069f-local*.65f);
                // A narrow penumbra on the first rock face. Unseen rooms and ores
                // use the same opaque tone so a sealed opening has no visible outline.
                if(sight==0){
                    int edge=0;
                    if(wall)foreach(int step in Directions){
                        int j=Neighbor(i,step);
                        if(j>=0)edge=Mathf.Max(edge,light.Sight[j]);
                    }
                    alpha=edge>5?.51f:1;
                }else if(sight<9)alpha=Mathf.Lerp(1,alpha,sight/9f);
                var shade=new Color32(18,18,37,(byte)(alpha*255));
                // Catch cool light on visible facets near the eyes, never through rock.
                if(wall&&local>0&&light.Field[i]<4)
                    shade=new Color32(182,177,151,(byte)(local*37));
                pixels[x+1+(16-y)*18]=shade;
            }
            chunks[s].shade.SetPixels32(pixels);chunks[s].shade.Apply(false);
        }
        public void Changed(int i,bool geometry)
        {
            Paint(i);
            if(geometry){
                int x=i%Width,y=i/Width;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                    if(dx!=0||dy!=0)Paint(Index(x+dx,y+dy));
                light.Visit(light.Origin,true);
                var view=chunks[Sector(i)];
                if(view!=null&&view.go.activeSelf)view.collider.ProcessTilemapChanges();
                crystals.Remove(i);
            }
            light.Refresh(i);
            for(int s=0;s<chunks.Length;s++)if(chunks[s]!=null){
                int a=Start(s);
                int radius=geometry?40:20;
                if(Mathf.Abs(a%Width+8-i%Width)<=radius&&Mathf.Abs(a/Width+8-i/Width)<=radius)RefreshShade(s);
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
                if(v!=null&&on!=v.go.activeSelf){v.go.SetActive(on);if(on)RefreshShade(s);}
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
            Color tint=Color.Lerp(new Color(.96f,.85f,.73f),new Color(.72f,.85f,1f),Mathf.SmoothStep(0,1,d*3));
            tint=Color.Lerp(tint,new Color(.68f,.79f,.99f),Mathf.InverseLerp(.45f,1,d));
            tint*=Gallery.Tint(Regions.Sample(center.x,center.y));
            for(int k=0;k<Profiles.Length;k++){
                float depth=k==0?.47f:k==1?.31f:k==2?.17f:.064f;
                float left=1596+Mathf.Round(Mathf.Max(0,center.x-1760)*depth);
                float baseY=-276+Mathf.Round((center.y+24)*depth)+k*13;
                int cy=Mathf.FloorToInt((center.y-baseY)/512);
                for(int j=0;j<9;j++){
                    int y=cy+j/3-1;
                    float offset=left;
                    int x=Mathf.FloorToInt((center.x-offset)/960)+j%3-1;
                    float px=offset+480+x*960,py=baseY+y*512;
                    var b=strata[9*k+j];
                    b.enabled=x>=0&&Mathf.Abs(px-center.x)<=size.x*.5f+481&&Mathf.Abs(py+256-center.y)<=size.y*.5f+257;
                    if(!b.enabled)continue;
                    b.transform.position=new Vector3(px,py,0)/16;
                    b.color=tint;
                }
            }
        }
        public void Tick(Vector2 center,Vector2 size,float clock,Atmosphere fx)
        {
            var feet=world.Player.Pixel;
            int eye=feet.x<Left-460?-1:Cell(Mathf.Max(Left+2,feet.x),feet.x<Left?-14:feet.y+14);
            bool moved=light.Visit(eye);
            Stream(center,size);
            if(moved)for(int s=0;s<chunks.Length;s++)
                if(chunks[s]!=null&&chunks[s].go.activeSelf)RefreshShade(s);
            bool near=center.x+size.x/2>Left-100;
            int q=(int)world.Settings.quality;
            int count=near?Mathf.Min(lamps.Length,1+q*2):0;
            for(int j=0;j<lamps.Length;j++){cost[j]=140000;candidates[j]=-1;}
            Recesses(center,size);
            int vein=gallery.Show(near,center,size,world.Player,clock);
            var region=Regions.Sample(feet.x,feet.y);
            rays.color=new Color(1,1,1,world.Light*(1-world.Rain*.8f));
            for(int i=0;i<fog.Length;i++){
                var haze=fog[i];haze.enabled=near&&q>0&&center.x>1930&&center.y<90;
                if(!haze.enabled)continue;
                var u=center.x+Mathf.Repeat(clock*(i+1)*2-center.x*.73f+302*i,906)-453;
                haze.transform.position=new Vector3(Mathf.Round(u),Mathf.Round(center.y*.92f-44+i*27),0)/16;
                haze.color=Gallery.Tint(region)*new Color(.49f,.73f,.84f,.14f+.10f*region.Wet);
            }
            FireGain=0;
            foreach(var pair in torches){
                int i=pair.Key;var f=pair.Value;
                float d=(Pixel(i)-world.Player.Pixel).sqrMagnitude;
                f.enabled=near&&d<220000&&light.Sight[i]>2;
                if(!f.enabled)continue;
                FireGain=Mathf.Max(FireGain,1-Mathf.Sqrt(d)/170);
                f.sprite=flame[((int)(clock*10)+i)%6];Offer(i,d,count);
                if(d<35000&&Random.value<Time.deltaTime*1.1f)fx.Smolder(X(i),Y(i)+13);
            }
            if(near)foreach(int i in crystals)if(light.Sight[i]>0)Offer(i,(Pixel(i)-world.Player.Pixel).sqrMagnitude+1700,count);
            if(vein>=0&&count>1)Offer(vein,(Pixel(vein)-feet).sqrMagnitude+8400,count);
            for(int k=0;k<lamps.Length;k++){
                int i=candidates[k];var l=lamps[k];var halo=halos[k];l.enabled=halo.enabled=i>=0;
                if(i<0)continue;
                bool crystal=grid.Stone[i]==7;
                var hue=crystal?new Color(.22f,.9f,1):new Color(1,.49f,.14f);
                l.transform.position=new Vector3(X(i),Y(i)+(crystal?0:9),-1)/16;
                l.color=hue;l.intensity=crystal?.74f:1.55f+.1f*Mathf.Sin(clock*11+i)+.05f*Mathf.Cos(clock*17);
                l.pointLightOuterRadius=crystal?2.6f:6.6f;
                if(i==vein){
                    var mix=Regions.Sample(X(i),Y(i));
                    hue=mix.Forest>mix.Gems?new Color(.31f,.84f,.61f):new Color(.48f,.49f,.96f);
                    l.color=hue;l.intensity=.68f+.05f*Mathf.Sin(clock*2+i);
                    l.pointLightOuterRadius=3.4f;crystal=true;
                }
                l.shadowsEnabled=k==0&&q>=2;l.shadowIntensity=.55f;
                float scale=crystal?.31f:.68f;
                halo.transform.position=l.transform.position-Vector3.up*(58*scale/16);
                halo.transform.localScale=Vector3.one*scale;hue.a=l.intensity*.34f;halo.color=hue;
            }
        }
        public void Dispose()
        {
            Object.Destroy(curtain);
            foreach(var chunk in chunks)if(chunk!=null){Object.Destroy(chunk.mask);Object.Destroy(chunk.shade);}
            foreach(var set in new[]{blocks,beds,edges,veins,cracks,relief})foreach(var t in set)Object.Destroy(t);
        }
    }
}
