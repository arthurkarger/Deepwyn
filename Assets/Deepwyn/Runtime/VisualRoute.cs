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
        IEnumerator CaptureRoute()
        {
            Application.runInBackground=true;
            Directory.CreateDirectory("Frames");
            var keyboard=InputSystem.AddDevice<Keyboard>();
            void KeyPress(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            IEnumerator Snap(string name)
            {
                for(int k=0;k<6;k++)yield return null;
                yield return new WaitForEndOfFrame();
                var shot=ScreenCapture.CaptureScreenshotAsTexture();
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
                ("Pass",1468,.43f),("Vault",1788,.46f),("Seam",2100,.49f)}){
                Hour=p.Item3;
                var pos=new Vector2(p.Item2,Map.Height(p.Item2)+.6f);
                Player.Warp(pos,false);View.ChangeRoom(false,pos);yield return Snap(p.Item1);
            }
            var grid=new MineGrid(Resources.Load<TextAsset>("Deepwyn/Depths").text);
            foreach(var p in new[]{("Roots",16,10),("Middle",81,39),("Deep",85,82)}){
                int row=p.Item3;
                while(!grid.Solid(MineGrid.Index(p.Item2,row)))row++;
                var pos=new Vector2(MineGrid.Left+8+p.Item2*16,MineGrid.Top-row*16+.8f);
                Player.Warp(pos,false);View.ChangeRoom(false,pos);
                yield return new WaitForSeconds(.7f);yield return Snap(p.Item1);
            }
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
