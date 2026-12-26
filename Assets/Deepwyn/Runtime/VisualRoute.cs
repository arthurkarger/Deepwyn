#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Deepwyn
{
    public sealed partial class ValleyScene
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartTour()
        {
            var game=Object.FindFirstObjectByType<ValleyScene>();
            if(game==null){Debug.LogError("Missing root");Application.Quit(2);return;}
            game.StartCoroutine(game.CaptureRoute());
        }
        // Feed the queued states to the next gameplay poll, only in capture builds.
        void LateUpdate()=>InputSystem.Update();
        IEnumerator CaptureRoute()
        {
            Application.runInBackground=true;
            // Virtual displays may have no focused window during capture.
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
            Directory.CreateDirectory("Frames");
            var keyboard=InputSystem.AddDevice<Keyboard>();
            keyboard.MakeCurrent();
            void KeyPress(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            bool touch=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-light-touch")>=0;
            bool lighting=touch||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-light")>=0;
            bool gallery=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-dw-creatures")>=0;
            IEnumerator Snap(string name,int wait=6)
            {
                for(int k=0;k<wait;k++)yield return null;
                yield return new WaitForEndOfFrame();
                var shot=gallery||lighting?View.CaptureValley():ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine("Frames",name+".png"),shot.EncodeToPNG());
                Destroy(shot);
                Debug.Log("Deepwyn: captured "+name+" at "+Player.Pixel+" in room "+Room);
            }
            IEnumerator DoorCheck(int expected)
            {
                KeyPress(Key.E);yield return null;yield return null;KeyPress();
                yield return new WaitForSeconds(.8f);
                if(Room!=expected)Debug.LogError("Unexpected room "+Room+" instead of "+expected);
            }
            yield return new WaitForSeconds(.4f);
            RainOverride=0;Hour=.43f;
            // Opt-in gallery. Isolated QA map, regular sector activation and actors.
            if(lighting){
                Time.captureDeltaTime=.05f;
                depths.Fauna.Hero.Shelter(90);
                var pointer=InputSystem.AddDevice<Mouse>();pointer.MakeCurrent();
                void Press(int index,int button){
                    var delta=MineTerrain.Pixel(index)-View.center;
                    var state=new MouseState{position=new Vector2(Screen.width,Screen.height)*.5f+delta*(Screen.height/View.size.y)};
                    if(button>=0)state=state.WithButton((MouseButton)button);
                    InputSystem.QueueStateEvent(pointer,state);
                }
                IEnumerator Stand(int x,float y){
                    var pos=new Vector2(x,y+.6f);
                    depths.PrepareFrame(pos);Player.Warp(pos,false);View.ChangeRoom(false,pos);
                    Physics2D.SyncTransforms();for(int k=0;k<8;k++)yield return null;
                }
                yield return Stand(600,Map.Height(600));yield return Snap("Valley");
                KeyPress(Key.D);yield return new WaitForSeconds(.35f);KeyPress();
                if(Player.Pixel.x<=601)Debug.LogError("Failed surface walk");
                if(touch){
                    var screen=InputSystem.AddDevice<Touchscreen>();screen.MakeCurrent();
                    void Finger(int id,Vector2 pos,UnityEngine.InputSystem.TouchPhase phase)=>
                        InputSystem.QueueStateEvent(screen,new TouchState{touchId=id,position=pos,phase=phase});
                    IEnumerator Tap(int id,Vector2 pos){
                        Finger(id,pos,UnityEngine.InputSystem.TouchPhase.Began);
                        yield return null;yield return null;
                        Finger(id,pos,UnityEngine.InputSystem.TouchPhase.Ended);
                        yield return null;yield return null;
                    }
                    yield return Stand(2696,-1356);
                    float bar=Mathf.Clamp(Screen.safeArea.height*.081f,30,94);
                    Vector2 Tool(int n)=>new Vector2(Screen.safeArea.center.x+(n-2)*bar,
                        Screen.safeArea.yMax-Screen.safeArea.height*.019f-bar*.5f);
                    Vector2 Point(int i)=>new Vector2(Screen.width,Screen.height)*.5f+
                        (MineTerrain.Pixel(i)-View.center)*(Screen.height/View.size.y);
                    yield return Tap(1,Tool(1));
                    int count=depths.Bag.Count(Satchel.Torch);
                    yield return Tap(2,Point(14757));
                    yield return Snap("Touch");
                    if(depths.Bag.Count(Satchel.Torch)!=count-1)Debug.LogError("Failed torch tap");
                    yield return Tap(3,Tool(0));
                    int durability=depths.Bag.Equipped.wear;
                    Finger(4,Point(14598),UnityEngine.InputSystem.TouchPhase.Began);
                    yield return new WaitForSeconds(.94f);
                    Finger(4,Point(14598),UnityEngine.InputSystem.TouchPhase.Ended);
                    yield return null;yield return null;
                    if(depths.Bag.Equipped.wear>=durability)Debug.LogError("Failed dig tap");
                    Debug.Log("Deepwyn: touch torches "+count+" -> "+depths.Bag.Count(Satchel.Torch)+
                        " wear "+durability+" -> "+depths.Bag.Equipped.wear);
                    InputSystem.RemoveDevice(screen);InputSystem.RemoveDevice(pointer);InputSystem.RemoveDevice(keyboard);
                    Application.Quit();yield break;
                }
                yield return Stand(2040,Map.Height(2040));yield return Snap("Threshold");
                foreach(var site in new[]{
                    ("Gold",2696,-1356,14757),("Copper",2520,-652,7707),("Iron",2456,-988,11063),
                    ("Coal",4296,-380,5098),("Crystal",2648,-1212,13315)}){
                    yield return Stand(site.Item2,site.Item3);
                    yield return Snap(site.Item1+"Before");
                    int before=depths.Bag.Count(Satchel.Torch);
                    Press(site.Item4,1);yield return null;yield return null;Press(site.Item4,-1);
                    yield return Snap(site.Item1+"After");
                    if(depths.Bag.Count(Satchel.Torch)!=before-1)Debug.LogError("Missed torch "+site.Item1);
                    if(site.Item1!="Gold")continue;
                    int wear=depths.Bag.Equipped.wear;
                    const int ore=14598;
                    Press(ore,0);
                    bool recorded=false;
                    for(int f=0;f<90&&wear-depths.Bag.Equipped.wear<5;f++){
                        yield return null;
                        if(!recorded&&wear-depths.Bag.Equipped.wear==2){recorded=true;yield return Snap("Fracture",0);}
                    }
                    Press(ore,-1);yield return Snap("Mined",4);
                    if(wear-depths.Bag.Equipped.wear<5||Physics2D.OverlapPoint(MineTerrain.Pixel(ore)/16,1<<8))
                        Debug.LogError("Gold excavation or collider failed");
                }
                InputSystem.RemoveDevice(pointer);InputSystem.RemoveDevice(keyboard);
                Application.Quit();yield break;
            }
            if(gallery){
                Time.captureDeltaTime=.05f;Hour=.46f;
                foreach(var mark in new[]{
                    ("Slime",2728,20),("Bat",2248,-28),("Miner",4168,-236),("Bones",3128,-172),
                    ("Toad",3416,-540),("Drowned",4040,-572),("Wanderer",2936,-844),
                    ("Keeper",2472,-988),("Scout",3800,-1148),("Golem",2648,-1212)}){
                    var pos=new Vector2(mark.Item2,mark.Item3+.6f);
                    depths.PrepareFrame(pos);Player.Warp(pos,false);View.ChangeRoom(false,pos);
                    Physics2D.SyncTransforms();yield return Snap(mark.Item1,7);
                }
                InputSystem.RemoveDevice(keyboard);Application.Quit();yield break;
            }
            // Keep the original gallery/torch collision regression independent of attacks.
            depths.Fauna.Hero.Shelter(90);
            for(int i=0;i<2;i++){
                var entrance=Entrance(City.rooms[i],Map);
                Player.Warp(entrance,false);View.ChangeRoom(false,entrance);
                yield return Snap(i==0?"Home":"Shop");
                yield return DoorCheck(i);
                yield return Snap(i==0?"HouseInside":"ShopInside");
                yield return DoorCheck(-1);
                if(Vector2.Distance(Player.Pixel,entrance)>3)Debug.LogError("Door return "+i);
            }
            foreach(var p in new[]{("Morning",-1013,.32f),("Night",-940,.88f),("Forge",-1968,.03f),
                ("Shops",-2785,.55f),("Copse",-2475,.49f),("Road",-780,.64f),("Bakery",-4102,.5f),
                ("Square",-5201,.68f),("Church",-6918,.42f),("Inn",-4720,.79f),("West",-11996,.4f),
                ("Bridge",-371,.64f),("Cottage",255,.48f),("Lake",662,.58f),("Wood",1194,.43f),
                ("Pass",1468,.43f),("Vault",1788,.46f),("VaultNight",1750,.07f),("Seam",2100,.49f)}){
                Hour=p.Item3;
                var pos=new Vector2(p.Item2,Map.Height(p.Item2)+.6f);
                Player.Warp(pos,false);View.ChangeRoom(false,pos);yield return Snap(p.Item1);
            }

            IEnumerator Visit(int col,int row)
            {
                var pos=new Vector2(MineGrid.Left+8+col*16,MineGrid.Top-row*16+.6f);
                depths.PrepareFrame(pos);
                Player.Warp(pos,false);View.ChangeRoom(false,pos);
                Physics2D.SyncTransforms();yield return new WaitForSeconds(.45f);
            }
            // Row is the supporting floor in the isolated seed 2 world.
            foreach(var p in new[]{("Roots",17,16),("Mine",63,19),("Fissure",135,25),
                ("Water",87,42),("Rill",109,40),("Grove",127,66),("Lodes",55,84),("Deep",95,79)}){
                yield return Visit(p.Item2,p.Item3);yield return Snap(p.Item1);
            }
            // Queue real mouse events through the regular inventory and simulation.
            var mouse=InputSystem.AddDevice<Mouse>();
            mouse.MakeCurrent();
            void MouseAt(int i,int button){
                Vector2 delta=MineTerrain.Pixel(i)-View.center;
                var state=new MouseState{position=new Vector2(Screen.width*.5f,Screen.height*.5f)+delta*(Screen.height/View.size.y)};
                if(button>=0)state=state.WithButton((MouseButton)button);
                InputSystem.QueueStateEvent(mouse,state);
            }
            IEnumerator Cut(int i,string name)
            {
                int before=depths.Bag.Equipped.wear;
                MouseAt(i,0);
                for(int f=0;f<100&&before==depths.Bag.Equipped.wear;f++)yield return null;
                MouseAt(i,-1);
                yield return Snap(name,0);
                yield return new WaitForSeconds(.45f);
                if(before==depths.Bag.Equipped.wear)Debug.LogError("Missed strike "+name);
            }
            yield return Visit(63,19);
            int stone=MineGrid.Index(64,19);
            MouseAt(stone-2-MineGrid.Width,1);yield return null;yield return null;MouseAt(stone-2-MineGrid.Width,-1);
            yield return Snap("Lantern");
            bool Contact(int i)=>Physics2D.OverlapPoint(MineTerrain.Pixel(i)/16,1<<8)!=null;
            if(!Contact(stone))Debug.LogError("Missing contact before mining");
            yield return Cut(stone,"Diagonal");
            yield return Snap("Crack");
            yield return Cut(stone,"Break");
            Physics2D.SyncTransforms();
            if(Contact(stone)||!Contact(stone-1))Debug.LogError("Invalid contact across sector boundary");
            yield return Snap("Excavated");
            yield return Cut(stone-1,"Vertical");
            yield return Cut(stone-1,"Pickup");
            yield return Snap("After");
            InputSystem.RemoveDevice(mouse);
            var start=new Vector2(-1544,Map.Height(-1544)+1);
            Player.Warp(start,false);View.ChangeRoom(false,start);Hour=.38f;RainOverride=1;
            KeyPress(Key.D,Key.LeftShift);yield return new WaitForSeconds(1.2f);
            if(Player.Pixel.x<=start.x+18)Debug.LogError("No movement");
            KeyPress(Key.D,Key.Space);yield return new WaitForSeconds(.27f);yield return Snap("RainJump");
            KeyPress();yield return new WaitForSeconds(1.4f);yield return Snap("Rain");
            InputSystem.RemoveDevice(keyboard);Application.Quit();
        }
    }
}
#endif
