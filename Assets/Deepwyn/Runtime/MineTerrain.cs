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
        readonly Material lit,flat;
        readonly Tile[] verge=Tiles("DVerge",48),beds,veins,cracks,scarps;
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
        readonly Color32[] pixels=new Color32[18*18];
        class SectorView
        {
            public GameObject go;
            public Tilemap stone,face,earth,ore,damage,details,rim;
            public TilemapCollider2D collider;
            public Texture2D shade;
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
        readonly SpriteRenderer marker;
        readonly Sprite curtain;
        readonly SpriteRenderer[] fog=new SpriteRenderer[3];
        readonly SpriteRenderer rays;
        readonly ValleyScene world;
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
        public MineTerrain(ValleyScene scene,MineGrid model,Transform parent,Material rock,Material unlit,Light2D source,Landmark[] sites)
        {
            world=scene;grid=model;lit=rock;flat=unlit;light=new MineLighting(grid);
            root=new GameObject("Eastern gallery").transform;root.SetParent(parent,false);
            foreach(var s in sites)if(s.Kind==Relic.Pool)
                for(int dx=-s.PoolRadius;dx<=s.PoolRadius;dx++)pools[s.Support+dx]=s;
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
            collisionTile.sprite=blocks[15].sprite;collisionTile.colliderType=Tile.ColliderType.Grid;
            var lower=Resources.Load<Sprite>(Art+"Footwall");
            for(int j=0;j<10;j++)for(int i=0;i<2;i++)
                SpriteAt("Lower beds",6,lower,flat).transform.position=new Vector3(Left-8-128-i*256,-284-j*128,0)/16;
            var cap=Resources.Load<Sprite>(Art+"Caprock");
            for(int i=0;i<Width/16;i++)
                SpriteAt("Upper bed",6,cap,lit).transform.position=new Vector3(Left-8+128+256*i,Top-8,0)/16;
            SpriteAt("Western sill",-20,Resources.Load<Sprite>(Art+"Sill"),lit).transform.position=new Vector3(1606,-26,0)/16;
            beds=Tiles("DBeds",256);veins=Tiles("DVeins",100);cracks=Tiles("DChip",4);scarps=Tiles("DScarp",256);
            for(int i=0;i<Size;i++)if(grid.Stone[i]==7)Sources(i).Add(i);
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
            float a=.84f+.15f*Mathf.Sin(Time.time*6);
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
            v.damage=Layer(tr,"Fractures",11,flat);v.details=Layer(tr,"Weathered edges",9,lit);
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
        void RefreshShade(int s)
        {
            int start=Start(s);
            for(int y=-1;y<=16;y++)for(int x=-1;x<=16;x++){
                int row=Mathf.Clamp(start/Width+y,0,Height-1);
                int i=Index(Mathf.Clamp(start%Width+x,0,Width-1),row);
                float depth=Mathf.Clamp01((row-6)/65f);
                int sight=light.Sight[i];
                bool wall=grid.Solid(i);
                var zone=new Regions(i%Width,row);
                // Only the mouth admits sun. Blend over the approach and first gallery.
                float mouth=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,15,i%Width)))*
                    (1-Mathf.InverseLerp(15,24,row));
                float ambient=.09f+depth*.20f+.035f*zone.Wet+.04f*zone.Gems;
                int contacts=0;
                foreach(int step in Directions)if(grid.Solid(Neighbor(i,step)))contacts++;
                float occlusion=wall?contacts*.022f:contacts*.036f;
                float local=0;
                if(sight>18){
                    int dx=i%Width-light.Origin%Width,dy=row-light.Origin/Width;
                    float distance=.6f*Mathf.Sqrt(dx*dx+dy*dy)+.4f*(31-sight);
                    local=Mathf.SmoothStep(0,1,Mathf.InverseLerp(10,1,distance))*(1-mouth);
                }
                float alpha=ambient+occlusion-light.Field[i]*.034f;
                if(wall&&grid.Stone[i]==1)alpha-=.03f;
                // Conceal unreached cavities completely and grade rock into shadow.
                // Expose bedding without propagating torch or ore light through a wall.
                if(sight==0){
                    alpha=wall?.81f-light.Rind[i]*.088f:1;
                }else{
                    alpha=Mathf.Lerp(1,Mathf.Max(0,alpha),Mathf.SmoothStep(0,1,sight*.13f));
                }
                if(sight>0||light.Rind[i]>0||wall)alpha*=1-mouth;
                if(wall&&row<3)alpha*=Mathf.InverseLerp(0,3,row);
                var shade=new Color32((byte)(25+6*zone.Mine),(byte)(23+6*zone.Forest+3*zone.Wet),
                    (byte)(34+6*zone.Gems),(byte)(Mathf.Clamp01(alpha)*255));
                if(sight>0){
                    // Let the light fall on the faces, leaving the air transparent.
                    // A hard switch of RGB at zero alpha produces coloured fringes
                    // when the half-texel padding between neighbouring cells blends.
                    float fire=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,10,light.Field[i]))*(1-mouth);
                    float warmth=Mathf.Max(local,fire);
                    float blend=Mathf.SmoothStep(0,1,warmth);
                    shade.a=(byte)(shade.a*(1-blend));
                    if(wall){
                        Color32 bounce=new Color32(251,(byte)(194-69*fire),(byte)(122-72*fire),
                            (byte)(255*Mathf.Max(local*.18f,fire*(SoftwareGL?.39f:.18f))));
                        shade=Color32.Lerp(shade,bounce,blend);
                    }
                }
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
                int radius=geometry?45:20;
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
            int eye=feet.x<Left-564?-1:Cell(Mathf.Max(Left+2,feet.x),feet.x<Left?-14:feet.y+14);
            bool moved=light.Visit(eye);
            Stream(center,size);
            if(moved)for(int s=0;s<chunks.Length;s++)
                if(chunks[s]!=null&&chunks[s].go.activeSelf)RefreshShade(s);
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
                    if(d<35000&&Random.value<Time.deltaTime*1.1f)fx.Smolder(X(i),Y(i)+5);
                }
            }
            if(vein>=0&&count>1)Offer(vein,(Pixel(vein)-feet).sqrMagnitude+8400,count);
            for(int k=0;k<lamps.Length;k++){
                int i=candidates[k];var l=lamps[k];var halo=halos[k];halo.enabled=i>=0;l.enabled=i>=0&&!SoftwareGL;
                if(i<0)continue;
                bool crystal=grid.Stone[i]==7;
                var hue=crystal?new Color(.48f,.77f,.83f):new Color(1,.55f,.24f);
                l.transform.position=new Vector3(X(i),Y(i)+(crystal?0:3),-1)/16;
                l.color=hue;l.intensity=crystal?.58f:1.48f+.083f*Mathf.Sin(clock*9+i)+.037f*Mathf.Cos(clock*16.7f+i);
                l.pointLightOuterRadius=crystal?2.6f:6.6f;
                if(i==vein){
                    var mix=Regions.Sample(X(i),Y(i));
                    hue=mix.Forest>mix.Gems?new Color(.31f,.84f,.61f):new Color(.48f,.49f,.96f);
                    l.color=hue;l.intensity=.68f+.05f*Mathf.Sin(clock*2+i);
                    l.pointLightOuterRadius=3.4f;crystal=true;
                }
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
            blocks.Dispose();edges.Dispose();Object.Destroy(collisionTile);Object.Destroy(curtain);
            foreach(var chunk in chunks)if(chunk!=null){Object.Destroy(chunk.mask);Object.Destroy(chunk.shade);}
            foreach(var set in new[]{verge,beds,veins,cracks,scarps})foreach(var t in set)Object.Destroy(t);
        }
    }
}
