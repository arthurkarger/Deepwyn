using System;
using System.Collections;
using System.IO;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Deepwyn.Editor
{
    // Opt-in Play Mode run. Replays input events through the same device API as the controller.
    public static class NativeChecks
    {
        static bool busy;
        [MenuItem("Deepwyn/QA/Walk and capture (Play Mode)")]
        public static void Start()
        {
            var valley=UnityEngine.Object.FindFirstObjectByType<ValleyScene>();
            if(!Application.isPlaying||!valley||valley.Inside||busy){Debug.LogWarning("Open Valley in Play Mode and wait for the previous run to finish.");return;}
            valley.StartCoroutine(Check(valley));
        }
        static void Keys(Keyboard keyboard,params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
        static IEnumerator Check(ValleyScene game)
        {
            busy=true;
            string dir=Path.GetFullPath("Builds/QA");
            Directory.CreateDirectory(dir);
            var body=game.Player.GetComponent<Rigidbody2D>();
            var initial=body.position;
            float hour=game.Hour,weather=game.RainOverride;
            var keyboard=InputSystem.AddDevice<Keyboard>();
            using var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",120);
            using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",120);
            try{
                yield return new WaitForSeconds(.3f);
                Keys(keyboard,Key.D);yield return new WaitForSeconds(.8f);
                float walk=game.Player.Pixel.x-initial.x*16;
                if(walk<16)throw new Exception("No forward movement");
                Keys(keyboard,Key.D,Key.LeftShift,Key.Space);
                yield return new WaitForSeconds(.32f);
                var p=game.Player.Pixel;
                if(p.y-game.Map.Height(p.x)<14)throw new Exception("Jump failed");
                Keys(keyboard,Key.D,Key.LeftShift);yield return new WaitForSeconds(1);
                if(game.Player.Speed<=game.Settings.walk)throw new Exception("Sprint failed");
                Keys(keyboard);yield return new WaitForSeconds(.5f);p=game.Player.Pixel;
                if(Mathf.Abs(p.y-game.Map.Height(p.x))>2)throw new Exception("Landing failed");
                for(int i=0;i<game.City.rooms.Length;i++){
                    var d=game.City.rooms[i];
                    game.Player.Warp(ValleyScene.Entrance(d,game.Map),false);
                    yield return new WaitForSeconds(.4f);
                    foreach(int target in new[]{i,-1}){
                        Keys(keyboard,Key.E);yield return new WaitForSeconds(.08f);
                        Keys(keyboard);yield return new WaitForSeconds(.72f);
                        if(game.Room!=target||game.Player.Locked)throw new Exception("Passage failed: "+d.label);
                        p=game.Player.Pixel;
                        var expected=target<0?ValleyScene.Entrance(d,game.Map):new Vector2(Town.InteriorX+d.exit,0);
                        if(Vector2.Distance(p,expected)>2)throw new Exception("Spawn failed: "+d.label);
                        if(target>=0)ScreenCapture.CaptureScreenshot(Path.Combine(dir,d.art+".png"));
                    }
                }
                foreach(var sample in new[]{("Home",-954,.682f,0f),("Outfit",-1544,.02f,.6f),
                         ("Bridge",-286,.08f,.7f),("Market",-5200,.3f,0f),("Church",-6918,.7f,.2f),
                         ("Gate",-11996,.49f,0f),("Hearth",286,.685f,0f),("Night",304,.02f,.5f),("Lake",675,.32f,0f),
                         ("Wood",1130,.48f,.8f),("Pass",1498,.37f,0f),("Vault",1840,.04f,0f)}){
                    body.position=new Vector2(sample.Item2,game.Map.Height(sample.Item2)+1)/16;
                    body.linearVelocity=Vector2.zero;game.RainOverride=sample.Item4;
                    game.Hour=sample.Item3-3/game.Settings.daySeconds;
                    yield return new WaitForSeconds(3);
                    yield return new WaitForEndOfFrame();
                    p=game.Player.Pixel;
                    if(Mathf.Abs(p.y-game.Map.Height(p.x))>2)throw new Exception("Ground gap at "+sample.Item1);
                    ScreenCapture.CaptureScreenshot(Path.Combine(dir,sample.Item1+".png"));
                    if(cpu.Valid&&gc.Valid)Debug.Log($"{sample.Item1} | last main thread sample {cpu.LastValue/1e6:F2} ms | GC {gc.LastValue} B");
                }
                Debug.Log("Deepwyn QA finished. Review the captures and profile on target hardware.");
            }finally{
                if(keyboard.added)InputSystem.RemoveDevice(keyboard);
                body.position=initial;body.linearVelocity=Vector2.zero;game.Hour=hour;game.RainOverride=weather;busy=false;
            }
        }
    }
}
