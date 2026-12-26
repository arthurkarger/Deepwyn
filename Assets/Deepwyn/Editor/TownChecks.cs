using System.IO;
using UnityEngine;

namespace Deepwyn.Editor
{
    // Uses the same geometry and fade state machine as the player, including in batch builds.
    public static class TownChecks
    {
        static void Require(bool value,string message)
        {
            if(!value)throw new InvalidDataException("Town: "+message);
        }

        public static void Run(Town city,Valley map)
        {
            city.Join(map);
            Require(city.rooms.Length==3,"room count");
            for(int i=1;i<map.ground.Length;i++)
                Require(map.ground[i].x>map.ground[i-1].x,"ground order");
            var lane=ValleyScene.BuildLane(map);
            var room=new GameObject("Interior QA");
            int samples=0;
            try{
                room.transform.position=new Vector3(Town.InteriorX,0,0)/16;
                Town.Walls(room.transform);
                room.SetActive(false);
                Physics2D.SyncTransforms();
                void Floor(float x,float y)
                {
                    var hit=Physics2D.Raycast(new Vector2(x,y+32)/16,Vector2.down,3,1<<8);
                    Require(hit.collider&&Mathf.Abs(hit.point.y*16-y)<.2f,"floor at "+x);
                    samples++;
                }
                for(int x=Town.West+7;x<2106;x+=13)Floor(x,map.Height(x));
                foreach(var e in city.objects){
                    if(e.kind!="facade")continue;
                    Floor(e.x,map.Height(e.x));
                    if(e.id!="THome"&&e.id!="TOutfit"&&e.id!="TForge")
                        Require(city.Near(new Vector2(e.x,map.Height(e.x)),map)<0,"decorative door "+e.id);
                }
                Floor(-286,8);
                lane.SetActive(false);room.SetActive(true);Physics2D.SyncTransforms();
                foreach(float side in new[]{-1f,1f}){
                    var hit=Physics2D.Raycast(new Vector2(Town.InteriorX,15)/16,Vector2.right*side,12,1<<8);
                    Require(hit.collider&&Mathf.Abs(hit.distance*16-Town.HalfRoom)<.2f,"side wall");
                }
                for(int i=0;i<city.rooms.Length;i++){
                    var d=city.rooms[i];
                    var entrance=ValleyScene.Entrance(d,map);
                    var state=new Passage();
                    Require(!state.Begin(-1)&&city.Near(entrance+Vector2.up*7,map)==-1,"interaction outside door");
                    room.SetActive(false);lane.SetActive(true);Physics2D.SyncTransforms();
                    Floor(entrance.x,map.Height(entrance.x));
                    lane.SetActive(false);room.SetActive(true);Physics2D.SyncTransforms();
                    Floor(Town.InteriorX+d.exit,0);
                    foreach(int target in new[]{i,-1}){
                        Require(state.Begin(target==i?city.Near(entrance,map):-1)&&!state.Begin(i),"duplicate entry");
                        int changes=0;
                        for(int f=0;f<45;f++)if(state.Advance(1f/60)){
                            Require(state.Fade==1,"transition before fully covered");
                            changes++;
                        }
                        Require(!state.Changing&&state.Room==target&&state.Door==i&&state.Fade==0&&changes==1,"return "+d.label);
                    }
                }
                foreach(var area in new[]{new Rect(0,0,1920,1080),new Rect(86,10,2870,1416),new Rect(0,0,1024,768)}){
                    var action=Controls.ActionRect(area);
                    Require(area.Contains(action.min)&&area.Contains(action.max)&&action.xMax<area.xMax-area.height*.46f,"touch overlap");
                }
                Debug.Log($"Deepwyn: {samples} floor contacts, both walls, three door round trips and 3 safe areas OK.");
            }finally{Object.DestroyImmediate(lane);Object.DestroyImmediate(room);}
        }
    }
}
