using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
namespace Deepwyn
{
    public sealed partial class ValleyScene : MonoBehaviour
    {
        const float P=16;
        const string Root="Deepwyn/";
        [SerializeField] Foundation profile;
        [SerializeField] Material lit,flat,sway,emissive;
        [SerializeField] RuleTile strata;
        [SerializeField] Light2D point;
        public Foundation Settings {get;private set;}
        public Explorer Player {get;private set;}
        public Viewport View {get;private set;}
        public Valley Map {get;private set;}
        public float Rain {get;private set;}
        public float Light {get;private set;}
        public bool Soil=>depths!=null&&depths.SoftFloor;
        public float Cave {get;private set;}
        public float Wind {get;private set;}
        public float Hour {get;set;}
        public float RainOverride {get;set;}=-1;
        Controls input;
        Atmosphere fx;
        Soundscape sounds;
        Light2D sunLight;
        SpriteRenderer sun,moon,stars,corona;
        SpriteRenderer[] clouds,mist;
        readonly List<(Valley.Element entry,SpriteRenderer sprite)> scenery=new();
        readonly List<(Valley.Lantern data,Light2D light,SpriteRenderer halo)> lanterns=new();
        readonly Dictionary<string,Sprite> images=new();
        float age;
        Expedition depths;
        public void Bind(Foundation config,Material lighting,Material unlit,Material wind,Material emission,RuleTile rocks,Light2D local)
        {profile=config;lit=lighting;flat=unlit;sway=wind;emissive=emission;strata=rocks;point=local;}
        SpriteRenderer Paint(string id,int order,Material mat,Transform parent=null)
        {
            var sprite=new GameObject(id).AddComponent<SpriteRenderer>();sprite.transform.SetParent(parent?parent:outside.transform,false);
            if(!images.TryGetValue(id,out var source))images[id]=source=Resources.Load<Sprite>(Root+"Art/"+id);
            if(!source)throw new System.Exception("Missing sprite "+id);
            sprite.sprite=source;sprite.sortingOrder=order;sprite.sharedMaterial=mat;
            return sprite;
        }
        static void Pin(SpriteRenderer sr,float x,float y) => sr.transform.position=new Vector3(Mathf.Round(x),Mathf.Round(y),0)/P;
        public static GameObject BuildLane(Valley map)
        {
            var land=new GameObject("Continuous shore"){layer=8};
            var edge=land.AddComponent<EdgeCollider2D>();
            var pts=new Vector2[map.ground.Length+1];
            pts[0]=new Vector2(Town.West/P,10);
            for(int i=0;i<map.ground.Length;i++)pts[i+1]=map.ground[i]/P;
            edge.points=pts;
            // Keep endpoints bounded on either side of the camera.
            foreach(float x in new[]{Town.West/P+.125f}) {
                var stop=land.AddComponent<BoxCollider2D>();stop.offset=new Vector2(x,0);stop.size=new Vector2(.25f,24);
            }
            return land;
        }
        void Terrain()
        {
            BuildLane(Map).transform.SetParent(outside.transform,false);
            var grid=new GameObject("Bedrock").AddComponent<Grid>();grid.transform.SetParent(outside.transform,false);
            var tile=new GameObject("Shale").AddComponent<Tilemap>();tile.transform.SetParent(grid.transform,false);
            var renderer=tile.gameObject.AddComponent<TilemapRenderer>();renderer.mode=TilemapRenderer.Mode.Chunk;
            renderer.sharedMaterial=lit;renderer.sortingOrder=12;
            for(int x=Town.West/16;x<131;x++)for(int y=x<94?-12:-9;y<=Mathf.FloorToInt((Map.Height(16*x+8)-8)/P)-1;y++)
                if(!Town.Bridge(16*x+8))tile.SetTile(new Vector3Int(x,y,0),strata);
        }
        void Awake()
        {
            Settings=Instantiate(profile);Hour=Settings.clock;
            Application.targetFrameRate=60;QualitySettings.vSyncCount=0;Time.fixedDeltaTime=1/60f;
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            Map=JsonUtility.FromJson<Valley>(Resources.Load<TextAsset>(Root+"Valley").text);
            input=gameObject.AddComponent<Controls>();input.mobile=Application.isMobilePlatform||Settings.showControls;
#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-market-touch")>=0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-light-touch")>=0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-steel-touch")>=0)input.mobile=true;
#endif
            input.option=Options;PrepareTown();
            Terrain();
            Player=new GameObject("Explorer").AddComponent<Explorer>();
            Player.transform.position=new Vector3(City.rooms[0].door/P,(Map.Height(City.rooms[0].door)+1)/P,0);Player.Init(Settings,input,Map,lit);
            View=gameObject.AddComponent<Viewport>();View.Init(Settings);View.ChangeRoom(false,Player.Pixel);
            stars=Paint("Stars",-111,flat);sun=Paint("Sun",-106,flat);moon=Paint("Moon",-106,flat);
            corona=Paint("Halo",-107,flat);corona.transform.localScale=Vector3.one*1.65f;
            clouds=new SpriteRenderer[6];mist=new SpriteRenderer[7];
            for(int i=0;i<clouds.Length;i++)clouds[i]=Paint("Cloud"+i%3,-96,flat);
            for(int i=0;i<mist.Length;i++)mist[i]=Paint("Mist",i<3?-65:i<6?-51:-8,flat);
            foreach(var e in Map.layers){
                Material mat=e.kind=="lit"?lit:e.kind=="wind"||e.kind=="front"?sway:e.kind=="glow"?emissive:flat;
                // The fixed cap and the cut apron share the URP 2D rock material.
                if(e.id=="Vault")mat=lit;
                string art=e.id=="Quartz"?e.x switch{1805=>"Quartz1",1950=>"Quartz2",2025=>"Quartz3",_=>e.id}:e.id;
                if(e.x>1500&&art.StartsWith("Scree"))art="Talus"+art[5];
                var s=Paint(art,e.order,mat);s.flipX=e.flip;Pin(s,e.x,e.y-(e.id=="Quartz"||e.id=="Torch"&&e.x>1500?2:0));
                if(e.id=="Torch"||e.id=="Scree1"||e.id=="Scree2")s.gameObject.AddComponent<ShadowCaster2D>();
                scenery.Add((e,s));
            }
            sunLight=new GameObject("Skylight").AddComponent<Light2D>();sunLight.lightType=Light2D.LightType.Global;
            foreach(var lamp in Map.lights){
                var light=Instantiate(point,outside.transform);light.transform.position=new Vector3(lamp.x,lamp.y,-.25f)/P;
                light.pointLightOuterRadius=lamp.radius/P; light.pointLightInnerRadius=.22f;
                var halo=Paint("Halo",15,flat);float scale=lamp.radius/83f;
                halo.transform.localScale=Vector3.one*scale;Pin(halo,lamp.x,lamp.y-58*scale);
                lanterns.Add((lamp,light,halo));
            }
            fx=gameObject.AddComponent<Atmosphere>();fx.Init(this);
            sounds=gameObject.AddComponent<Soundscape>();sounds.Init(this);
            depths=new Expedition(this,input,outside.transform,lit,flat,point,fx,sounds);
            input.hud=depths.UI;
            Customers=new ShopFloor(depths.Bag.Shop,System.Environment.TickCount,Settings.arrivalMin,Settings.arrivalMax);
            depths.Restore();
            PreparePeople();
        }
        public void Options(int key)
        {
            if(key<4) Settings.quality=(Detail)key;
            if(key==4)RainOverride=Rain>.25f?0:1;
            if(key==5)Hour=Mathf.Repeat(Hour+1/8f,1);
        }
        void Update()
        {
            float dt=Time.deltaTime;age+=dt;
            if(!depths.Fauna.Down){input.Poll();TickPeople(dt);Interact(dt);Practice(dt);}
            else{input.axis=0;input.pressed=false;}
            depths.Tick(dt,passage.Changing);Player.Sample();Player.Animate(dt);View.Track(Player,Map,dt);
            Hour=Mathf.Repeat(Hour+dt/Settings.daySeconds,1);
            Light=Settings.daylight.Evaluate(Hour);
            Cave=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1470,1680,Player.Pixel.x));
            float weather=Settings.showers?Mathf.SmoothStep(0,1,(Mathf.Sin(age*.048f-1.55f)-.45f)*2):0;
            Rain=Mathf.MoveTowards(Rain,RainOverride>=0?RainOverride:Mathf.Max(Settings.rain,weather),dt*.38f);
            Wind=Settings.wind.Evaluate(Mathf.Repeat(age*.079f,1))+Rain*.6f;
            Shader.SetGlobalFloat("_Breeze",Wind*1.35f);
            depths.Bag.Shop.Sync();
            if(Room==1&&!passage.Changing)ShopTick(dt);
            if(Inside)IndoorLight();else{Sky();LightSources();fx.Tick(dt);}depths.DrawWorld(age);sounds.Tick(dt,depths.FireGain);
        }
        void Sky()
        {
            float x=View.center.x,y=View.center.y,w=View.size.x,h=View.size.y;
            Color sky=Settings.zenith.Evaluate(Hour),low=Settings.horizon.Evaluate(Hour);
            var dull=new Color(.28f,.34f,.45f);
            sky=Color.Lerp(sky,dull,Rain*.54f);low=Color.Lerp(low,dull,Rain*.57f);
            View.Shade(sky,low,Settings.water.Evaluate(Hour),Rain);
            Pin(stars,x,y-h*.27f);stars.color=new Color(1,1,1,(1-Light)*(1-Rain));
            float angle=(Hour-.25f)*Mathf.PI*2;
            float rel=Mathf.Sin(angle);
            float dx=-Mathf.Cos(angle)*w*.325f;
            Pin(sun,x+dx,y-h*.17f+rel*h*.53f);Pin(moon,x-dx,y-h*.17f-rel*h*.51f);
            sun.color=new Color(1,.96f,.69f,(1-Rain)*Mathf.Clamp01(rel*9));
            moon.color=new Color(.88f,.94f,1,(1-Rain)*Mathf.Clamp01(-rel*9));
            Pin(corona,x+(rel>0?dx:-dx),y-h*.17f+Mathf.Abs(rel)*h*.52f-83);
            corona.color=rel>0?new Color(1,.72f,.28f,sun.color.a*.75f):new Color(.55f,.8f,1,moon.color.a*.45f);
            for(int i=0;i<clouds.Length;i++){
                Pin(clouds[i],x+Mathf.Repeat(i*190+age*(1+i*.12f)-x*.06f,1140)-570,y+h*(.01f+(i%3)*.11f));
                var color=Color.Lerp(sky,low,.56f);color.a=.5f;clouds[i].color=color;
            }
            for(int i=0;i<mist.Length;i++){
                float k=i<3?.36f:i<6?.67f:1;
                Pin(mist[i],i==6?1830+Mathf.Sin(age*.1f)*80:x+Mathf.Repeat(i*355+age*3*k-x*k,1065)-532,i<3?22:i<6?3:-19);
                var c=i==6?new Color(.73f,.71f,.65f):low;c.a=i==6?.23f:.49f+Rain*.27f;mist[i].color=c;
                mist[i].enabled=Settings.quality!=Detail.Low||i<3;
            }
            var tint=Color.Lerp(Settings.illumination.Evaluate(Hour),new Color(.49f,.57f,.7f),Rain*.55f);
            sunLight.color=Color.Lerp(tint,new Color(.88f,.81f,.81f),Cave);sunLight.intensity=1;Streets(tint);
            foreach(var (e,s) in scenery){
                if(e.depth!=1)Pin(s,e.x+(x-256)*(1-e.depth),e.y);
                switch(e.kind){
                    case "wind":s.color=tint;break;
                    case "front":s.color=new Color(tint.r*.45f,tint.g*.5f,tint.b*.65f);break;
                    case "ridge":s.color=new Color(tint.r,tint.g,tint.b,.65f);break;
                    case "district":s.color=new Color(tint.r,tint.g,tint.b,.63f);break;
                    case "distance":s.color=new Color(tint.r,tint.g,tint.b,.81f);break;
                    case "mid":s.color=new Color(tint.r,tint.g,tint.b,.73f);break;
                    case "cave":if(e.id=="Vault")break;s.color=Color.Lerp(new Color(.62f,.72f,.9f),Color.white,Light);break;
                }
            }
        }
        internal int SurfaceLights {get;private set;}
        void LightSources()
        {
            int q=(int)Settings.quality,budget=1+q*2,shadows=q==3?2:q==2?1:0;
            SurfaceLights=0;
            if(Player.Pixel.x>=MineGrid.Left)budget=Player.Pixel.x>MineGrid.Left+80?0:budget/2;
            // Give the nearest sources the active shadow and light slots.
            for(int i=0;i<budget;i++){
                int best=i;
                float Cost(Valley.Lantern a)=>Mathf.Abs(a.x-View.center.x)+(a.type=="window"?30:0);
                for(int j=i+1;j<lanterns.Count;j++)
                    if(Cost(lanterns[j].data)<Cost(lanterns[best].data))best=j;
                if(best!=i){var tmp=lanterns[i];lanterns[i]=lanterns[best];lanterns[best]=tmp;}
            }
            foreach(var (data,l,halo) in lanterns){
                bool visible=Mathf.Abs(data.x-View.center.x)<View.size.x*.5f+data.radius;
                visible&=Mathf.Abs(data.y-View.center.y)<View.size.y*.5f+data.radius;
                bool quartz=data.type=="quartz";
                float flicker=quartz?1:.92f+.06f*Mathf.Sin(age*8+data.x)+.08f*Mathf.Sin(age*13+data.y);
                float energy=(data.x>1500||data.type=="fire"&&data.x<0?.93f:data.x<0?Mathf.Lerp(.95f,.04f,Light):1-Light*.73f)*flicker;
                if(quartz)energy*=data.x==1950?.42f:.27f;
                Color color=quartz?new Color(.48f,.78f,.87f):new Color(1,.50f,.13f);
                halo.enabled=visible;
                if(!visible){l.enabled=false;continue;}
                color.a=energy*.6f;halo.color=color;color.a=1;
                l.enabled=budget-->0 && !MineTerrain.SoftwareGL;
                if(!l.enabled)continue;
                SurfaceLights++;
                l.color=color;l.intensity=energy*1.78f;
                l.shadowsEnabled=!quartz&&shadows-->0;l.shadowIntensity=.34f+.31f*(1-Light);
            }
        }
        void OnApplicationPause(bool paused){if(paused)depths?.Flush();}
        void OnApplicationQuit()=>depths?.Flush();
        void OnDestroy(){depths?.Dispose();if(cloth)Destroy(cloth);if(Settings)Destroy(Settings);}
    }
}
