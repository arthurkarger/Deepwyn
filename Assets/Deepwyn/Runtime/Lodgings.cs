using System;
using System.Collections.Generic;
using UnityEngine;

namespace Deepwyn
{
    [Serializable] public sealed class Lodgings
    {
        [Serializable] public class Piece {public string id;public int x,y,w,h;}
        [Serializable] public class RoomPlan {public Valley.Element[] items;}
        public Piece[] pieces;
        public RoomPlan[] rooms;
    }

    public sealed partial class ValleyScene
    {
        Lodgings lodgings;
        void Furnish(int index)
        {
            if(lodgings==null){
                lodgings=JsonUtility.FromJson<Lodgings>(Resources.Load<TextAsset>(Root+"Rooms").text);
                foreach(var sprite in Resources.LoadAll<Sprite>(Root+"Art/Fittings"))
                    images[sprite.name]=sprite;
            }
            foreach(var part in lodgings.rooms[index].items){
                string key="Fit_"+part.id;
                var art=Paint(key,part.order,lit,interior.transform);
                art.flipX=part.flip;
                Pin(art,Town.InteriorX+part.x,part.y);
                if(!images.ContainsKey(key+"Glow"))continue;
                var glow=Paint(key+"Glow",part.order+1,flat,interior.transform);
                glow.flipX=part.flip;Pin(glow,Town.InteriorX+part.x,part.y);
                roomGlow.Add(glow);
            }
        }
        readonly List<SpriteRenderer> roomGlow=new();
    }
}
