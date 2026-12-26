using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Deepwyn
{
    [Serializable] public class Town
    {
        [Serializable] public class Door
        {
            public string label,facade,art;
            public int x,door,exit;
        }
        public Vector2[] ground,smoke;
        public Valley.Element[] objects;
        public Valley.Lantern[] lights;
        public Door[] rooms;
        public const float InteriorX=-6200, HalfRoom=128;
        public const int West=-12288;
        public static bool Bridge(float x)=>x>=-387 && x<=-185;
        public static bool RiverOrLake(float x)=>x>=West&&x<1488;
        public int Near(Vector2 p,Valley map)
        {
            if(Mathf.Abs(p.y-map.Height(p.x))>3)return -1;
            for(int i=0;i<rooms.Length;i++)if(Mathf.Abs(p.x-rooms[i].door)<=20)return i;
            return -1;
        }
        public void Join(Valley map)
        {
            // Each flat section and incline is authored once for the artwork and contacts.
            var points=new List<Vector2>(ground);points.AddRange(map.ground);map.ground=points.ToArray();
            var lamps=new List<Valley.Lantern>(map.lights);lamps.AddRange(lights);
            map.lights=lamps.ToArray();
        }
        public static void Walls(Transform parent)
        {
            // Furniture and street façades occupy the plane behind the walkable lane.
            // The side walls, floor and rafters close the playable interior.
            void Wall(float x,float y,float w,float h)
            {
                var go=new GameObject("Interior boundary"){layer=8};go.transform.SetParent(parent,false);
                var box=go.AddComponent<BoxCollider2D>();
                box.offset=new Vector2(x,y)/16;box.size=new Vector2(w,h)/16;
            }
            Wall(0,-4,280,8);Wall(-HalfRoom-4,44,8,96);Wall(HalfRoom+4,44,8,96);Wall(0,88,280,8);
        }
    }

    // Keep the original door until the second half of the fade has finished.
    public sealed class Passage
    {
        public int Room {get;private set;}=-1;
        public int Door {get;private set;}=-1;
        public float Fade {get;private set;}
        public bool Changing {get;private set;}
        bool opening;
        public bool Begin(int nearby)
        {
            if(Changing||Room<0&&nearby<0)return false;
            Door=Room<0?nearby:Room;
            Changing=true;opening=false;
            return true;
        }
        public void Restore(int room){Room=Door=room;}
        public bool Advance(float dt)
        {
            if(!Changing)return false;
            Fade=Mathf.MoveTowards(Fade,opening?0:1,dt*3.65f);
            if(!opening&&Fade>=1){
                Room=Room<0?Door:-1;
                opening=true;
                return true;
            }
            if(opening&&Fade<=0)Changing=false;
            return false;
        }
    }

    public sealed partial class ValleyScene
    {
        internal bool ActionAt(Vector2 p)=>input.actionVisible&&input.ActionRect().Contains(p);
        public Town City {get;private set;}
        readonly Passage passage=new();
        public int Room=>passage.Room;
        public bool Inside=>Room>=0;
        GameObject outside,interior;
        Material cloth;
        class District
        {
            public float center,radius;
            public readonly List<Valley.Element> items=new();
            public readonly List<(SpriteRenderer renderer,string kind)> animated=new();
            public GameObject root;
        }
        readonly Dictionary<int,District> sectors=new();
        readonly List<Light2D> roomLights=new();
        readonly List<SpriteRenderer> embers=new();
        int door=-1;
        GUIStyle label;
        Texture2D veil;
        void PrepareTown()
        {
            City=JsonUtility.FromJson<Town>(Resources.Load<TextAsset>(Root+"Town").text);
            City.Join(Map);
            outside=new GameObject("Outdoors");outside.transform.SetParent(transform);
            cloth=new Material(Resources.Load<Shader>(Root+"Shaders/Cloth"));
            veil=Texture2D.whiteTexture;
            foreach(var item in City.objects)
            {
                int cell=Mathf.FloorToInt(item.x/512f);
                if(!sectors.TryGetValue(cell,out var sector))
                    sectors[cell]=sector=new District{center=cell*512+256,radius=256};
                sector.items.Add(item);
                sector.radius=Mathf.Max(sector.radius,Mathf.Abs(item.x-sector.center)+(item.id.StartsWith("TLane")?512:118));
            }
            // Continue the existing parallax over the negative coordinates of the town.
            var all=new List<Valley.Element>(Map.layers);
            void Back(string id,int x,int y,int order,float depth,string kind,bool flip)
                =>all.Add(new Valley.Element{id=id,x=x,y=y,order=order,depth=depth,kind=kind,flip=flip});
            for(int i=1;i<=3;i++)Back("Ridge",520-i*959,-17,-82,.14f,"ridge",i%2!=0);
            for(int i=1;i<=5;i++)Back("Wilds",579-i*1295,-17,-72,.39f,"distance",i%2!=0);
            Map.layers=all.ToArray();
        }
        void LoadDistrict(District sector)
        {
            sector.root=new GameObject("Street "+sector.center);sector.root.transform.SetParent(outside.transform,false);
            foreach(var e in sector.items){
                var mat=e.kind=="banner"||e.kind=="laundry"?cloth:e.kind=="wind"?sway:e.kind=="front"?flat:lit;
                var sprite=Paint(e.id,e.order,mat,sector.root.transform);
                sprite.flipX=e.flip;Pin(sprite,e.x,e.id.StartsWith("TBasalt")?Map.Height(e.x)-5:e.y);
                if(e.id=="TForge"){
                    var logs=new GameObject("Lenha").AddComponent<SpriteRenderer>();
                    logs.transform.SetParent(sector.root.transform,false);logs.sortingOrder=8;
                    logs.sharedMaterial=lit;logs.sprite=FindSprites[6];Pin(logs,e.x-63,Map.Height(e.x-63)-1);
                }
                if(e.kind=="facade"){
                    var glow=Paint(e.id+"Glow",e.order+1,flat,sector.root.transform);
                    glow.flipX=e.flip;Pin(glow,e.x,e.y);
                    sector.animated.Add((glow,"glow"));
                }
                if(e.kind=="wind"||e.kind=="front"||e.kind=="laundry"||e.kind=="banner")sector.animated.Add((sprite,e.kind));
                if(e.kind=="wall")sprite.color=new Color(.58f,.65f,.81f);
                if(e.id=="TWell"||e.id=="TCrates"||e.id=="TBench"||e.id=="TCart")sprite.gameObject.AddComponent<ShadowCaster2D>();
            }
        }
        void Streets(Color tint)
        {
            foreach(var district in sectors.Values){
                float gap=Mathf.Abs(View.center.x-district.center)-district.radius-View.size.x*.5f;
                if(!district.root){
                    if(gap>180)continue;
                    LoadDistrict(district);
                }
                bool on=gap<68;
                if(district.root.activeSelf!=on)district.root.SetActive(on);
                if(!on)continue;
                foreach(var (s,kind) in district.animated){
                    if(kind=="glow"){
                        float k=.14f+.86f*Mathf.SmoothStep(0,1,1-Light+Rain*.25f);
                        s.color=new Color(1,.97f,.86f,k);
                    } else s.color=kind!="front"?tint:new Color(tint.r*.65f,tint.g*.65f,tint.b*.69f);
                }
            }
        }
        public static Vector2 Entrance(Town.Door d,Valley map)=>new Vector2(d.door,map.Height(d.door)+.6f);
        public void RestoreRoom(int room){passage.Restore(room);SwapRoom();}
        void SwapRoom()
        {
            // Only one room exists at any time. The outside lane is inactive while both occupy the same coordinates.
            fx.ClearWeather();
            outside.SetActive(!Inside);
            if(Inside){
                var d=City.rooms[Room];
                interior=new GameObject(d.label);interior.transform.position=new Vector3(Town.InteriorX/P,0,0);
                Town.Walls(interior.transform);
                Furnish(Room);
                void Flame(int dx,int y,float reach)
                {
                    var lamp=Instantiate(point,interior.transform);
                    lamp.transform.localPosition=new Vector3(dx,y,-1)/P;
                    lamp.pointLightInnerRadius=.28f;lamp.pointLightOuterRadius=reach/P;
                    lamp.color=new Color(1,.58f,.24f);lamp.shadowIntensity=.45f;
                    roomLights.Add(lamp);
                    var bloom=Paint("Halo",1,flat,interior.transform);
                    bloom.transform.localScale=Vector3.one*(reach/90);
                    Pin(bloom,Town.InteriorX+dx,y-reach*58/90);embers.Add(bloom);
                }
                if(Room==0){Flame(104,10,72);Flame(28,28,54);Flame(-54,52,69);}
                else if(Room==2){Forge();Flame(104,11,91);Flame(45,17,63);Flame(-62,44,73);}
                else{PrepareShop();Flame(-87,46,78);Flame(54,46,82);}
                // Short casters at the feet of the counter and cabinets.
                foreach(int offset in Room==0?new[]{-53,20,60}:new[]{-78,-22,80}){
                    var occluder=new GameObject("Furniture foot");
                    occluder.transform.SetParent(interior.transform,false);
                    occluder.transform.localPosition=new Vector3(offset,3,0)/P;
                    occluder.transform.localScale=new Vector3(.22f,.4f,1);
                    occluder.AddComponent<ShadowCaster2D>();
                }
                Player.Warp(new Vector2(Town.InteriorX+d.exit,.6f),true);
            }else{
                Customers.Suspend();interior.SetActive(false);Destroy(interior);roomLights.Clear();embers.Clear();roomGlow.Clear();
                Player.Warp(Entrance(City.rooms[passage.Door],Map),false);
            }
            Physics2D.SyncTransforms();
            View.ShopView=Room==1;
            View.ChangeRoom(Inside,Player.Pixel);
        }
        Sprite[] finds,coals;
        internal Sprite[] FindSprites=>finds??=MineTerrain.Frames("SFind",8);
        SpriteRenderer smith,furnace;
        int hammer=-1;
        void Forge(){
            var root=interior.transform;
            Pin(Paint("SDisplay",1,lit,root),Town.InteriorX-28,22);
            Pin(Paint("SBars",1,lit,root),Town.InteriorX+76,21);
            smith=new GameObject("Bento").AddComponent<SpriteRenderer>();
            smith.transform.SetParent(root,false);smith.sharedMaterial=lit;smith.sortingOrder=18;
            Pin(smith,Town.InteriorX+34,0);
            coals??=MineTerrain.Frames("DFire",6);
            furnace=new GameObject("Fornalha").AddComponent<SpriteRenderer>();
            furnace.transform.SetParent(root,false);furnace.sharedMaterial=flat;furnace.sortingOrder=2;
            Pin(furnace,Town.InteriorX+105,4);hammer=-1;
        }
        void StepForge(){
            int f=depths.UI.Talking?6+(int)(age*3)%2:(int)(age*5)%6;
            if(f==4&&hammer!=4){
                depths.Sound("anvil");fx.Smolder(Town.InteriorX+46,14);
            }
            hammer=f;smith.sprite=gestures[f];furnace.sprite=coals[(int)(age*9)%6];
        }
        void IndoorLight()
        {
            if(Room==2)StepForge();
            sunLight.color=Color.Lerp(new Color(.58f,.48f,.54f),new Color(.92f,.84f,.82f),Light);
            sunLight.intensity=1;
            View.Shade(new Color(.028f,.017f,.058f),new Color(.105f,.062f,.088f),Color.black,0);
            int q=(int)Settings.quality;
            for(int i=0;i<roomLights.Count;i++){
                var l=roomLights[i];
                l.enabled=i<=1+q&&!MineTerrain.SoftwareGL;l.shadowsEnabled=i==0&&q>0;
                l.intensity=(i==2?.46f:.86f)+.054f*Mathf.Sin(age*8+i)+.047f*Mathf.Sin(age*17-i);
            }
            foreach(var s in roomGlow)s.color=new Color(1,1,1,.88f+.09f*Mathf.Sin(age*8));
            for(int i=0;i<embers.Count;i++)
                embers[i].color=new Color(1,.52f,.12f,(i>=2?.08f:.23f)+.03f*Mathf.Sin(age*7+i));
        }
        void Interact(float dt)
        {
            if(!passage.Changing&&(nearby>=0||depths.UI.Talking)){
                door=-1;input.actionVisible=!depths.UI.Talking;return;
            }
            if(!passage.Changing&&depths.UI.Open){input.actionVisible=false;door=-1;return;}
            if(!passage.Changing&&!Inside&&depths.CanCollect){
                door=-1;input.actionVisible=true;
                if(input.interact)depths.Collect();
                return;
            }
            if(!passage.Changing){
                door=Inside?Room:City.Near(Player.Pixel,Map);
                input.actionVisible=door>=0;
                if(!input.interact)return;
                if(AtCounter){
                    input.actionVisible=false;door=-1;depths.UI.Counter();return;
                }
                if(!passage.Begin(door))return;
                input.actionVisible=false;
                Player.Locked=true;sounds.Door();
            }
            input.axis=0;input.pressed=false;input.hold=false;
            if(passage.Advance(dt))SwapRoom();
            if(!passage.Changing){Player.Locked=false;door=-1;}
        }
        void OnGUI()
        {
            float fade=passage.Fade;
            if(depths!=null&&Event.current.type==EventType.Repaint&&!passage.Changing){
                if(depths.UI.Talking){DrawSpeech();return;}
                depths.UI.Draw();
                if(!depths.UI.Open)depths.Fauna.Draw();
            }
            if(!veil||Event.current.type!=EventType.Repaint)return;
            int old=GUI.depth;GUI.depth=-20;
            if(!passage.Changing&&(door>=0||nearby>=0||depths.CanCollect)){
                Rect rect=input.ActionRect();rect.y=Screen.height-rect.yMax;
                if(label==null)label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
                label.fontSize=Mathf.RoundToInt(rect.height*.37f);
                GUI.color=new Color(.97f,.75f,.43f,.83f);GUI.DrawTexture(rect,veil);
                GUI.color=new Color(.105f,.065f,.11f,.96f);GUI.DrawTexture(new Rect(rect.x+2,rect.y+2,rect.width-4,rect.height-4),veil);
                GUI.color=new Color(1,.9f,.69f);
                GUI.Label(rect,(input.mobile?"":"[E]  ")+(nearby>=0?"Conversar":depths.CanCollect?"Recolher":AtCounter?(Customers.Request!=null?"Atender":"Balcão"):Inside?"Sair":City.rooms[door].label+"  ·  Entrar"),label);
            }
            if(fade>0){GUI.color=new Color(.035f,.021f,.063f,fade);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),veil);}
            GUI.color=Color.white;GUI.depth=old;
        }
    }
}
