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
        // The software OpenGL renderer produces clipped black quads under point lights.
        // Keep the incident field and luminous sprites on that renderer.
        internal static readonly bool SoftwareGL=SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.OpenGLCore
            &&SystemInfo.graphicsDeviceName.ToLowerInvariant().Contains("llvmpipe");
        readonly MineGrid grid;
        readonly MineLighting light;
        readonly Gallery gallery;
        readonly Dictionary<int,Landmark> pools=new();
        readonly Material lit,flat,incident;
        readonly Tile[] verge=Tiles("DVerge",48),beds,veins,facets,cracks,scarps;
        // Do not allocate thousands of scriptable tiles on startup. Cache only
        // the phases and silhouettes encountered in streamed sectors.
        sealed class Contours
        {
            readonly Sprite[] sprites;
            readonly Tile[] used=new Tile[128*16];
            public Contours(string id){sprites=Frames(id,used.Length);}
            public Tile this[int k] {
                get {
                    if(!used[k]){
                        var t=used[k]=ScriptableObject.CreateInstance<Tile>();
                        t.sprite=sprites[k];t.colliderType=Tile.ColliderType.None;
                    }
                    return used[k];
                }
            }
            public void Dispose(){foreach(var t in used)if(t)Object.Destroy(t);}
        }
        readonly Contours blocks=new("DStone"),edges=new("DEdge");
        readonly Tile collisionTile=ScriptableObject.CreateInstance<Tile>();
        readonly Sprite[] outlines=Frames("DMark",16);
        readonly Transform root;
        readonly Color32[] pixels=new Color32[34*34];
        readonly Color32[] field=new Color32[18*18];
        class SectorView
        {
            public GameObject go;
            public Tilemap stone,face,earth,ore,glint,damage,details,rim;
            public TilemapCollider2D collider;
            public Texture2D shade;
            public readonly byte[] visibility=new byte[18*18];
            public Sprite mask;
        }
        readonly SectorView[] chunks=new SectorView[Size/256];
        readonly List<int>[] sources=new List<int>[Size/256];
        readonly float[] radius=new float[Size];
        readonly List<SpriteRenderer> visibleFlames=new(32);
        List<int> Sources(int i)=>sources[Sector(i)]??=new List<int>();
        readonly Dictionary<int,SpriteRenderer> torches=new();
        readonly Stack<SpriteRenderer> recycled=new();
        readonly Sprite[] flame=Frames("DFire",6);
        readonly Light2D[] lamps=new Light2D[6];
        readonly SpriteRenderer[] halos=new SpriteRenderer[6];
        readonly int[] candidates=new int[6];
        readonly float[] cost=new float[6];
        readonly SpriteRenderer marker,spark;
        float gleam;
        int impact;
        public float Darkness(int i)=>Mathf.Clamp01(1-light.Sky(i,world.Light)*5-light.Energy[i].Total*2);
        public void Glint(int i){
            var e=light.Energy[i];
            if(e.Total<.02f)return;
            var v=chunks[Sector(i)];
            if(v==null)return;
            var tile=v.glint.GetTile<Tile>(new Vector3Int(i%16,-1-i/Width%16,0));
            if(!tile)return;
            spark.sprite=tile.sprite;spark.transform.position=Pixel(i)/16;
            gleam=.11f;impact=i;
        }
        readonly Sprite curtain;
        readonly SpriteRenderer[] fog=new SpriteRenderer[3];
        readonly SpriteRenderer rays;
        readonly ValleyScene world;
        readonly Satchel inventory;
        readonly SpriteRenderer[] strata=new SpriteRenderer[36];
        readonly SpriteRenderer[] scenes=new SpriteRenderer[36];
        readonly Sprite[] subjects=new Sprite[4];
        static readonly string[] Landmarks={"OldRoad","Rill","OldGrowth","Lodes"};
        static readonly int[] PanelOffsets={0,-56,18,-87};
        static readonly int[] PanelWidths={960,1088,816,944};
        static readonly string[] Profiles={"CaveFar","CaveArch","CaveShelf","CaveSpurs"};
        public float FireGain {get;private set;}
        static Tile[] Tiles(string name,int n)
        {
            var sprites=Frames(name,n);var tiles=new Tile[n];
            for(int i=0;i<n;i++){
                var t=tiles[i]=ScriptableObject.CreateInstance<Tile>();
                t.sprite=sprites[i];t.colliderType=Tile.ColliderType.None;
            }
            return tiles;
        }
        SpriteRenderer SpriteAt(string name,int order,Sprite art,Material material){
            var s=new GameObject(name).AddComponent<SpriteRenderer>();s.transform.SetParent(root,false);
            s.sharedMaterial=material;s.sprite=art;s.sortingOrder=order;return s;
        }
        public MineTerrain(ValleyScene scene,MineGrid model,Transform parent,Material rock,Material unlit,Light2D source,Landmark[] sites,Satchel bag)
        {
            inventory=bag;world=scene;grid=model;lit=rock;flat=unlit;light=new MineLighting(grid,sites);
            root=new GameObject("Eastern gallery").transform;root.SetParent(parent,false);
            var shader=Resources.Load<Shader>("Deepwyn/Shaders/Incident");
            if(shader&&shader.isSupported)incident=new Material(shader);
            approach=new Texture2D(40,Height+16,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            apron=Sprite.Create(approach,new Rect(0,0,40,Height+16),new Vector2(0,1),1,0,SpriteMeshType.FullRect);
            SpriteAt("Last daylight",23,apron,incident?incident:flat).transform.position=new Vector3(Left-640,Top+256,0)/16;
            curtain=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),new Vector2(.5f,.5f),Texture2D.whiteTexture.width,0,SpriteMeshType.FullRect);
            var roof=SpriteAt("Roof",23,curtain,flat);
            roof.color=Color.black;roof.transform.position=new Vector3(Left+Width*8,Top+128,0)/16;
            roof.transform.localScale=new Vector3(Width,16,1);
            var bottom=SpriteAt("Basal rock",23,curtain,flat);
            bottom.color=Color.black;bottom.transform.position=new Vector3(Left+Width*8-320,Bottom-128,0)/16;
            bottom.transform.localScale=new Vector3(Width+40,16,1);
            foreach(var s in sites)if(s.Kind==Relic.Pool)
                for(int dx=-s.PoolRadius;dx<=s.PoolRadius;dx++)pools[s.Support+dx]=s;
            gallery=new Gallery(sites,grid,light,root,lit,flat);
            // Opaque backing behind deep cuts prevents the surface sky from appearing below the shore.
            var backing=SpriteAt("Basalt", -41,curtain,flat);
            backing.transform.position=new Vector3((Left+Right)/32f,(Top+Bottom)/32f,0);
            backing.transform.localScale=new Vector3((Right-Left)/16f,(Top-Bottom)/16f+32,1);
            backing.color=new Color(.058f,.05f,.142f);
            var deep=SpriteAt("Lower wall", -42,curtain,flat);
            deep.transform.position=new Vector3(Left/16f,-66,0);
            deep.transform.localScale=new Vector3(70,112,1);deep.color=backing.color;
            collisionTile.sprite=blocks[15].sprite;collisionTile.colliderType=Tile.ColliderType.Grid;
            var lower=Resources.Load<Sprite>(Art+"Footwall");
            for(int j=0;j<10;j++)for(int i=0;i<2;i++)
                SpriteAt("Lower beds",6,lower,flat).transform.position=new Vector3(Left-8-128-i*256,-284-j*128,0)/16;
            var cap=Resources.Load<Sprite>(Art+"Caprock");
            for(int i=0;i<Width/16;i++)
                SpriteAt("Upper bed",6,cap,lit).transform.position=new Vector3(Left-8+128+256*i,Top-8,0)/16;
            SpriteAt("Western sill",-20,Resources.Load<Sprite>(Art+"Sill"),lit).transform.position=new Vector3(1606,-26,0)/16;
            beds=Tiles("DBeds",256);veins=Tiles("DVeins",140);facets=Tiles("DFacet",100);
            foreach(var tile in facets)tile.flags=TileFlags.None;
            cracks=Tiles("DChip",4);scarps=Tiles("DScarp",256);
            for(int i=0;i<Size;i++)if(grid.Stone[i]==7)Sources(i).Add(i);
            for(int i=0;i<lamps.Length;i++){
                var l=lamps[i]=Object.Instantiate(source,root);l.enabled=false;
                l.pointLightInnerRadius=.28f;l.pointLightOuterRadius=5.8f;
                var halo=halos[i]=SpriteAt("Glow",13,Resources.Load<Sprite>(Art+"Halo"),flat);
                halo.enabled=false;
            }
            spark=SpriteAt("Facet strike",20,null,flat);spark.enabled=false;
            marker=SpriteAt("Aim",24,outlines[0],flat);marker.enabled=false;
            for(int k=0;k<Profiles.Length;k++){
                var sprite=Resources.Load<Sprite>(Art+Profiles[k]);
                for(int j=k*9;j<(k+1)*9;j++){
                    strata[j]=SpriteAt(Profiles[k],-35+k*4,sprite,flat);
                    strata[j].enabled=false;
                }
            }
            for(int k=0;k<subjects.Length;k++)subjects[k]=Resources.Load<Sprite>(Art+Landmarks[k]);
            rays=SpriteAt("Shaft",-19,Resources.Load<Sprite>(Art+"CaveSun"),flat);
            rays.transform.position=new Vector3(1610,-27,0)/16;
            for(int i=0;i<fog.Length;i++)
                fog[i]=SpriteAt("Rock mist",-26+i*4,Resources.Load<Sprite>(Art+"Mist"),flat);
            foreach(var t in grid.Torches)Fire(t.Key);
        }
        public bool Streamed(int s)=>chunks[s]!=null&&chunks[s].go.activeSelf;
        public float Visibility(int i)=>i<0?0:Mathf.Clamp01(light.Sight[i]*.15f);
        public void Mark(int i,bool reachable)
        {
            marker.enabled=i>=0;
            if(i<0)return;
            int mask=Exposure(i);
            marker.sprite=outlines[mask];
            marker.transform.position=Pixel(i)/16;
            float a=(.84f+.15f*Mathf.Sin(Time.time*6))*(1-.74f*Darkness(i));
            marker.color=reachable?new Color(1,1,1,a):new Color(1,.31f,.3f,a*.78f);
        }
        public void Fire(int i)
        {
            if(!grid.Torches.ContainsKey(i)){
                if(torches.TryGetValue(i,out var old)){torches.Remove(i);Sources(i).Remove(i);old.enabled=false;recycled.Push(old);}
                return;
            }
            var s=recycled.Count>0?recycled.Pop():SpriteAt("Flame",16,flame[0],flat);
            torches[i]=s;Sources(i).Add(i);s.enabled=false;s.transform.position=(Pixel(i)-Vector2.up*8)/16;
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
            v.rim=Layer(tr,"Damp edges",6,lit);
            v.ore=Layer(tr,"Veins",10,lit);
            v.glint=Layer(tr,"Mineral facets",11,flat);
            v.damage=Layer(tr,"Fractures",12,flat);v.details=Layer(tr,"Weathered edges",9,lit);
            for(int y=0;y<16;y++)for(int x=0;x<16;x++)Paint(first+y*Width+x);
            // The terminal vertices belong to no subsequent sector.
            if(first%Width==Width-16)for(int y=0;y<16;y++)Vertex(v,Width,first/Width+y);
            if(first/Width==Height-16)for(int x=0;x<16;x++)Vertex(v,first%Width+x,Height);
            if(first==Size-15*Width-16)Vertex(v,Width,Height);
            v.collider=Collision(v.stone);
            v.shade=new Texture2D(34,34,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            v.mask=Sprite.Create(v.shade,new Rect(1,1,32,32),new Vector2(0,1),2,0,SpriteMeshType.FullRect);
            var shade=SpriteAt("Incident field",23,v.mask,incident?incident:flat);shade.transform.SetParent(tr,false);
            RefreshShade(s,true);return v;
        }
        static readonly int[] compass={-Width,1,Width,-1};
        int Exposure(int i){
            int mask=0;
            for(int k=0;k<4;k++)if(!grid.Solid(Neighbor(i,compass[k])))mask|=1<<k;
            return mask;
        }
        void Vertex(SectorView v,int x,int y)
        {
            RockFace.Vertex(grid,x,y,out int mask,out int soil);
            var p=new Vector3Int(x==Width?16:x%16,y==Height?-17:-1-y%16,0);
            int layer=(x&15)+(y&7)*16,variant=layer*16;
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
            v.stone.SetTile(p,id==0?null:collisionTile);
            Tile mineral=null,facet=null;
            if((id>=3&&id<=7||id==11||id==12)&&Exposure(i)!=0){
                int join=0;
                for(int k=0;k<4;k++){
                    int j=Neighbor(i,compass[k]);
                    if(j>=0&&grid.Stone[j]==id)join|=1<<k;
                }
                int variant=join==0?16+seed%4:join;
                mineral=veins[(id>=11?id-6:id-3)*20+variant];
                if(id>=11)facet=facets[(id-8)*20+variant];
                if(id>=4&&id<=6)facet=facets[(id-4)*20+variant];
            }
            v.ore.SetTile(p,mineral);v.glint.SetTile(p,facet);
            v.damage.SetTile(p,grid.Damage[i]==0?null:cracks[Mathf.Min(3,(grid.Damage[i]-1)*4/Mathf.Max(1,ItemInfo.All[id].Life-1))]);
            int exposed=id==0?0:RockFace.Open(grid,i);
            v.details.SetTile(p,exposed==0?null:scarps[exposed]);
            Tile plant=null;
            if(id!=0&&(exposed&5)!=0&&id<8){
                var z=new Regions(i%Width,i/Width);
                bool damp=z.Forest+z.Wet>.27f;
                int age=i/Width;
                int choice=-1;
                if((exposed&1)!=0){
                    if(damp)choice=z.Wet>z.Forest?0:2;
                    else if(age<18)choice=seed%3==0?0:1;
                    else if(seed%4==1)choice=3;
                }else if((exposed&4)!=0&&(damp||age<16)&&seed%3!=2)choice=damp?5:4;
                if(choice>=0)plant=verge[choice*8+seed%8];
            }
            if(plant!=null&&pools.TryGetValue(i,out var pond)&&pond.Supported(grid))plant=null;
            v.rim.SetTile(p,plant);
        }
        // Incident colour is a multiplier, never an additive glow in unlit air.
        // The compatibility path is for old QA players without the new shader.
        Color32 Filter(float ambient,MineLighting.Incident e)
        {
            float r=ambient+e.Warm*1.25f+e.Cold*.54f+e.Green*.49f;
            float g=ambient+e.Warm*.87f+e.Cold*.92f+e.Green;
            float b=ambient+e.Warm*.58f+e.Cold*1.16f+e.Green*.76f;
            if(incident)return new Color(r,g,b,1);
            float gain=Mathf.Clamp01(.31f*r+.52f*g+.17f*b);
            float inv=1-gain;
            return new Color((r-gain)*.46f,(g-gain)*.46f,(b-gain)*.46f,inv);
        }
        int daylight=-1;
        readonly Texture2D approach;
        readonly Sprite apron;
        // Follow the existing shore, fires and quartz into the first sector.
        void Daylight()
        {
            int level=Mathf.RoundToInt(world.Light*32);
            if(daylight==level)return;
            daylight=level;
            for(int row=0;row<approach.height;row++)for(int x=0;x<approach.width;x++){
                float px=Left-640+x*16+8,py=Top+256-row*16-8;
                float t=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1510,Left,px));
                float depth=Mathf.InverseLerp(-86,-202,py);
                float ambient=Mathf.Lerp(1,.195f+.155f*world.Light,t);
                float roof=Mathf.InverseLerp(24,132,py);
                ambient*=1-t*roof;
                var e=new MineLighting.Incident();
                if(t>0&&depth<1)foreach(var lamp in world.Map.lights){
                    if(lamp.x<1490||lamp.x>=Left)continue;
                    float dx=lamp.x-px,dy=lamp.y-py;
                    float u=Mathf.SmoothStep(1,0,Mathf.Sqrt(dx*dx+dy*dy)/Mathf.Max(43,lamp.radius));
                    if(lamp.type=="fire")e.Warm+=u*t*.64f;else e.Cold+=u*t*.34f;
                }
                approach.SetPixel(x,approach.height-1-row,Filter(ambient*(1-depth),e));
            }
            approach.Apply(false);
            if(chunks[0]!=null&&chunks[0].go.activeSelf)RefreshShade(0);
        }
        internal Color Tint(float px,float py)
        {
            var e=light.Sample(px,py);
            return new Color(1-.26f*e.Cold-.23f*e.Green,1-.17f*e.Warm,1-.34f*e.Warm-.15f*e.Green);
        }
        Color Facet(int i)
        {
            var e=light.Energy[i];
            float nx=(i&1)==0?.8f:-.8f,ny=(i&2)==0?.6f:-.6f;
            float glint=.24f*e.Total+.69f*e.Specular(nx,ny)+.33f*e.Specular(-ny,nx);
            var tint=Color.Lerp(new Color(.7f,.91f,1),new Color(1,.91f,.68f),e.Warm/(e.Total+.001f));
            tint.a=Mathf.Clamp01(glint);return tint;
        }
        void RefreshShade(int s,bool minerals=false,bool sightOnly=false)
        {
            int start=Start(s);var v=chunks[s];
            // Only transitions in the visible range affect the texture.
            // Moving within a chamber usually changes just the outer sectors.
            bool dirty=!sightOnly;
            for(int y=-1;y<=16;y++)for(int x=-1;x<=16;x++){
                int i=Index(Mathf.Clamp(start%Width+x,0,Width-1),Mathf.Clamp(start/Width+y,0,Height-1));
                byte key=light.Sight[i]==0?(byte)(8+light.Rind[i]):(byte)Mathf.Min(7,light.Sight[i]);
                int k=x+1+(y+1)*18;
                if(v.visibility[k]!=key){v.visibility[k]=key;dirty=true;}
            }
            if(!dirty)return;
            for(int y=-1;y<=16;y++)for(int x=-1;x<=16;x++){
                int row=Mathf.Clamp(start/Width+y,0,Height-1);
                int i=Index(Mathf.Clamp(start%Width+x,0,Width-1),row);
                var e=grid.Solid(i)?light.Bedding[i]:light.Energy[i];
                int sight=light.Sight[i];
                float visible=Mathf.SmoothStep(0,1,sight*.15f);
                float sun=light.Sky(i,world.Light);
                if(sight==0&&light.Rind[i]>0)visible=.12f*light.Rind[i];
                float ambient=sun*visible;
                if(i%Width<8&&grid.Solid(i)){
                    float mouth=1-Mathf.SmoothStep(0,1,(i%Width)/7f);
                    float open=(1-Mathf.InverseLerp(24,132,Y(i)))*(1-Mathf.InverseLerp(-86,-202,Y(i)));
                    ambient=Mathf.Lerp(ambient,(.195f+.155f*world.Light)*open,mouth);
                }
                // The closed roof continues upward into the caprock.
                if(row==0&&grid.Solid(i))ambient=0;
                if(row>=Height-2)ambient*=.42f;
                field[x+1+(y+1)*18]=Filter(ambient,MineLighting.Incident.Mix(default,e,visible));
                if(minerals&&x>=0&&y>=0&&x<16&&y<16&&(grid.Stone[i]>=4&&grid.Stone[i]<=6||grid.Stone[i]>=11)){
                    var p=new Vector3Int(x,-1-y,0);
                    if(v.glint.HasTile(p))v.glint.SetColor(p,Facet(i));
                }
            }
            // Sample the same padded field on both sides of a sector seam.
            // Air behind a shadow edge never interpolates light from a lit wall.
            for(int y=0;y<34;y++)for(int x=0;x<34;x++){
                int col=(x+1)/2,row=(y+1)/2,k=col+row*18;
                int dx=(x&1)==0?1:-1,dy=(y&1)==0?18:-18;
                int i=Index(Mathf.Clamp(start%Width+col-1,0,Width-1),Mathf.Clamp(start/Width+row-1,0,Height-1));
                int a=Neighbor(i,dx),b=Neighbor(i,dy<0?-Width:Width);
                Color32 c=field[k];
                if(grid.Solid(i)){
                    if(Behind(a)||Behind(b))c=Filter(light.Sky(i,world.Light)*Mathf.Clamp01(light.Sight[i]*.15f),default);
                }else if(Behind(i)){
                    if(grid.Solid(a))dx=0;
                    if(grid.Solid(b))dy=0;
                }
                pixels[x+(33-y)*34]=Color32.Lerp(Color32.Lerp(c,field[k+dx],.25f),
                    Color32.Lerp(field[k+dy],field[k+dx+dy],.25f),.25f);
            }
            v.shade.SetPixels32(pixels);v.shade.Apply(false);
        }
        bool Behind(int i)=>i>=0&&!grid.Solid(i)&&(light.Sight[i]==0||light.Energy[i].Total<=.001f);
        public void Changed(int i,bool geometry)
        {
            Paint(i);
            if(geometry){
                int x=i%Width,y=i/Width;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                    if(dx!=0||dy!=0)Paint(Index(x+dx,y+dy));
                if(pools.TryGetValue(i,out var pond))
                    for(int dx=-pond.PoolRadius;dx<=pond.PoolRadius;dx++)Paint(pond.Support+dx);
                light.Visit(light.Origin,true);
                var view=chunks[Sector(i)];
                if(view!=null&&view.go.activeSelf)view.collider.ProcessTilemapChanges();
                Sources(i).Remove(i);
                for(int row=Mathf.Max(0,y-8);row<=Mathf.Min(Height-1,y+8);row++)
                    System.Array.Clear(radius,Index(Mathf.Max(0,x-8),row),Mathf.Min(Width-1,x+8)-Mathf.Max(0,x-8)+1);
            }
            light.Refresh(i);
            for(int s=0;s<chunks.Length;s++)if(chunks[s]!=null&&chunks[s].go.activeSelf){
                int a=Start(s);
                bool local=Mathf.Abs(a%Width+8-i%Width)<=24&&Mathf.Abs(a/Width+8-i/Width)<=24;
                if(local||geometry)RefreshShade(s,local,!local);
            }
        }
        public void Damage(int i){
            var v=chunks[Sector(i)];
            if(v==null)return;
            int state=(grid.Damage[i]-1)*4/Mathf.Max(1,ItemInfo.All[grid.Stone[i]].Life-1);
            v.damage.SetTile(new Vector3Int(i%16,-1-i/Width%16,0),cracks[Mathf.Clamp(state,0,3)]);
        }
        public void Stream(Vector2 center,Vector2 size)
        {
            for(int s=0;s<chunks.Length;s++){
                int a=Start(s);
                float dx=Mathf.Abs(X(a)+120-center.x)-size.x/2;
                float dy=Mathf.Abs(Y(a)-120-center.y)-size.y/2;
                bool on=dx<206&&dy<216;
                var v=chunks[s];
                if(on&&v==null)v=Make(s);
                if(v!=null&&on!=v.go.activeSelf){v.go.SetActive(on);if(on)RefreshShade(s,true);}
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
            Color tint=Color.Lerp(new Color(1.06f,.92f,.81f),new Color(.88f,.86f,.93f),Mathf.SmoothStep(0,1,d*3));
            tint=Color.Lerp(tint,new Color(.73f,.72f,.83f),Mathf.InverseLerp(.45f,1,d));
            float daylight=(1-Mathf.InverseLerp(1540,2220,center.x))*(1-world.Rain*.5f);
            tint*=Color.Lerp(Color.white,Color.Lerp(new Color(.65f,.76f,.96f),new Color(1.16f,1.09f,.98f),world.Light),daylight);
            var basin=Regions.Sample(center.x,center.y);
            tint*=Gallery.Tint(basin);
            for(int k=0;k<Profiles.Length;k++){
                float depth=k==0?.35f:k==1?.238f:k==2?.129f:.053f;
                int span=PanelWidths[k];
                float left=1596+Mathf.Round(Mathf.Max(0,center.x-2024)*depth);
                float baseY=-246+Mathf.Round((center.y+24)*depth)+PanelOffsets[k];
                int cy=Mathf.FloorToInt((center.y-baseY)/512);
                for(int j=0;j<9;j++){
                    int y=cy+j/3-1;
                    float offset=left;
                    int x=Mathf.FloorToInt((center.x-offset)/span)+j%3-1;
                    float px=offset+span/2+x*span,py=baseY+y*512;
                    var b=strata[9*k+j];
                    b.enabled=x>=0&&Mathf.Abs(px-center.x)<=size.x*.5f+span/2+1&&Mathf.Abs(py+256-center.y)<=size.y*.5f+257;
                    // A vignette and its supporting wall always share the same
                    // snapped pixel offset, even during a vertical panel wrap.
                    if(k==2)for(int region=0;region<subjects.Length;region++){
                        int slot=region*9+j;
                        var v=scenes[slot];
                        float weight=basin.Channel(region);
                        if(!b.enabled||weight<=.002f){if(v)v.enabled=false;continue;}
                        if(!v)v=scenes[slot]=SpriteAt(Landmarks[region],-28,subjects[region],flat);
                        v.enabled=true;
                        v.transform.position=new Vector3(px,py,0)/16;
                        v.color=new Color(tint.r,tint.g,tint.b,weight);
                    }
                    if(!b.enabled)continue;
                    b.transform.position=new Vector3(px,py,0)/16;
                    b.color=tint;
                }
            }
        }
        public void Tick(Vector2 center,Vector2 size,float clock,Atmosphere fx)
        {
            var feet=world.Player.Pixel;
            spark.enabled=gleam>0;
            if(spark.enabled){
                var shade=Facet(impact);shade.a=Mathf.Clamp01(light.Energy[impact].Total)*gleam/.11f;
                spark.color=shade;gleam-=Time.deltaTime;
            }
            int eye=feet.x<Left-564?-1:Cell(Mathf.Max(Left+2,feet.x),feet.x<Left?-14:feet.y+14);
            if(center.x+size.x/2>Left-640&&center.x-size.x/2<Left+256)Daylight();
            int portable=inventory.Worn[7];
            int priorCell=light.Portable;
            bool changed=light.Carry(eye,portable,inventory.Has(88));
            bool moved=light.Visit(eye);
            if(changed)for(int s=0;s<chunks.Length;s++)if(Streamed(s)){
                int first=Start(s);
                bool Near(int i)=>i>=0&&Mathf.Abs(first%Width+8-i%Width)<=24&&Mathf.Abs(first/Width+8-i/Width)<=24;
                if(Near(priorCell)||Near(light.Portable))RefreshShade(s,true);
            }
            Stream(center,size);
            if(moved)for(int s=0;s<chunks.Length;s++)
                if(chunks[s]!=null&&chunks[s].go.activeSelf)RefreshShade(s,false,true);
            bool near=center.x+size.x/2>Left-100;
            int q=(int)world.Settings.quality;
            int count=near?Mathf.Min(lamps.Length,1+q*2-world.SurfaceLights):0;
            for(int j=0;j<lamps.Length;j++){cost[j]=140000;candidates[j]=-1;}
            Recesses(center,size);
            int vein=gallery.Show(near,center,size,world.Player,clock);
            var region=Regions.Sample(feet.x,feet.y);
            rays.color=Color.Lerp(new Color(.41f,.59f,.94f,.17f),new Color(1,.93f,.78f,1-world.Rain*.78f),world.Light);
            for(int i=0;i<fog.Length;i++){
                var haze=fog[i];haze.enabled=near&&q>0&&center.x>1930&&center.y<90;
                if(!haze.enabled)continue;
                var u=center.x+Mathf.Repeat(clock*(i+1)*2-center.x*.73f+302*i,906)-453;
                haze.transform.position=new Vector3(Mathf.Round(u),Mathf.Round(center.y*.92f-44+i*27),0)/16;
                haze.color=Gallery.Tint(region)*new Color(.69f,.72f,.72f,.085f+.17f*region.Wet);
            }
            FireGain=0;
            foreach(var old in visibleFlames)old.enabled=false;
            visibleFlames.Clear();
            if(near)for(int sector=0;sector<sources.Length;sector++){
                var group=sources[sector];
                if(group==null||chunks[sector]==null||!chunks[sector].go.activeSelf)continue;
                foreach(int i in group){
                    if(light.Sight[i]<3)continue;
                    float d=(Pixel(i)-feet).sqrMagnitude;
                    if(grid.Stone[i]==7){
                        if(Exposure(i)!=0)Offer(i,d+1700,count);
                        continue;
                    }
                    if(!torches.TryGetValue(i,out var f))continue;
                    f.enabled=true;visibleFlames.Add(f);
                    FireGain=Mathf.Max(FireGain,1-Mathf.Sqrt(d)/170);
                    f.sprite=flame[((int)(clock*10)+i)%6];Offer(i,d,count);
                    if(d<35000&&Random.value<Time.deltaTime*2.3f)fx.Smolder(X(i),Y(i)+5);
                }
            }
            if(light.Portable>=0&&portable!=0&&count>0&&!grid.Torches.ContainsKey(eye))Offer(eye,88,count);
            if(vein>=0&&count>1)Offer(vein,(Pixel(vein)-feet).sqrMagnitude+8400,count);
            for(int k=0;k<lamps.Length;k++){
                int i=candidates[k];var l=lamps[k];var halo=halos[k];halo.enabled=i>=0;l.enabled=i>=0&&!SoftwareGL;
                if(i<0)continue;
                bool crystal=grid.Stone[i]==7;
                float flutter=Mathf.Sin(clock*8.81f+i)*.63f+Mathf.Cos(clock*15.4f+i*.7f)*.24f+Mathf.Sin(clock*3.4f-i)*.13f;
                var hue=crystal?new Color(.48f,.77f,.87f):new Color(1,.61f+.04f*flutter,.28f+.033f*flutter);
                l.transform.position=new Vector3(X(i),Y(i)+(crystal?0:3),-1)/16;
                l.color=hue;l.intensity=crystal?.42f:1.08f+.097f*flutter;
                l.pointLightOuterRadius=crystal?2.2f:5.8f;
                if(i==vein){
                    var mix=Regions.Sample(X(i),Y(i));
                    hue=mix.Forest>mix.Gems?new Color(.31f,.84f,.61f):new Color(.48f,.49f,.96f);
                    l.color=hue;l.intensity=.34f+.05f*Mathf.Sin(clock*2+i);
                    l.pointLightOuterRadius=2.4f;crystal=true;
                }
                if(i==light.Portable&&portable!=0&&!grid.Torches.ContainsKey(i)){
                    l.color=hue=portable==93?new Color(.52f,.83f,.92f):new Color(1,.73f,.46f);
                    l.intensity=Smithing.Brightness(portable);l.pointLightOuterRadius=Smithing.Radius(portable)*.72f;
                    crystal=true;
                }else if(grid.Reinforced.Contains(i)){l.intensity*=1.12f;l.pointLightOuterRadius=6.3f;}
                if(radius[i]==0)radius[i]=light.Radius(i);
                l.pointLightOuterRadius=Mathf.Min(l.pointLightOuterRadius,radius[i]);
                l.shadowsEnabled=k==0&&q>=2;l.shadowIntensity=.55f;
                float scale=Mathf.Min(crystal?.24f:.81f,l.pointLightOuterRadius*.31f);
                halo.transform.position=l.transform.position-Vector3.up*(58*scale/16);
                halo.transform.localScale=Vector3.one*scale;hue.a=l.intensity*.48f;halo.color=hue;
            }
        }
        public void Dispose()
        {
            Object.Destroy(approach);Object.Destroy(apron);if(incident)Object.Destroy(incident);
            blocks.Dispose();edges.Dispose();Object.Destroy(collisionTile);Object.Destroy(curtain);
            foreach(var chunk in chunks)if(chunk!=null){Object.Destroy(chunk.mask);Object.Destroy(chunk.shade);}
            foreach(var set in new[]{verge,beds,veins,facets,cracks,scarps})foreach(var t in set)Object.Destroy(t);
        }
    }
}
