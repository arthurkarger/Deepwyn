using UnityEngine;
using System.Collections.Generic;
namespace Deepwyn
{
    // Runtime pages share their source texture and are sliced only for poses
    // actually used. Mirroring happens around the same foot pivot on every page.
    public sealed partial class Explorer
    {
        sealed class Page
        {
            readonly Texture2D source;
            readonly int w,h;
            readonly float foot;
            readonly Sprite[] frames;
            public Page(string id,int width,int height,int offset){
                source=Resources.Load<Texture2D>("Deepwyn/Art/"+id);
                w=width;h=height;foot=(float)offset/h;frames=new Sprite[source.width/w*(source.height/h)];
            }
            public Sprite Frame(int i){
                if(!frames[i]){
                    int n=source.width/w;
                    frames[i]=Sprite.Create(source,new Rect(i%n*w,source.height-h*(1+i/n),w,h),
                        new Vector2(.5f,foot),16,0,SpriteMeshType.FullRect);
                }
                return frames[i];
            }
            public void Clear(){foreach(var s in frames)if(s)Object.Destroy(s);}
        }
        readonly SpriteRenderer[] mail=new SpriteRenderer[4];
        readonly Page[] suits=new Page[5],arms=new Page[5];
        Page picks,lamps;
        SpriteRenderer belt;
        int exposure;
        void Clothes(Material lit){
            belt=new GameObject("Lampião").AddComponent<SpriteRenderer>();
            belt.transform.SetParent(view.transform,false);belt.sharedMaterial=lit;belt.sortingOrder=21;belt.enabled=false;
            for(int i=0;i<4;i++){
                var s=mail[i]=new GameObject(Smithing.Slots[i]).AddComponent<SpriteRenderer>();
                s.transform.SetParent(view.transform,false);s.sharedMaterial=lit;s.sortingOrder=i==0?21:20;
                s.enabled=false;
            }
        }
        void Layer(){
            var bag=Sword.Gear;
            if(bag==null)return;
            int pose=exposure;
            if(Swing>=0){
                pose=84+Swing;picks??=new Page("SPicks",80,64,16);
                view.sprite=picks.Frame(Mathf.Max(0,Smithing.Tier(bag.Equipped.id))*40+Swing);
            }else if(Sword.State!=Move.Free){
                int frame=(int)Sword.State*8+Sword.Frame;
                pose=124+frame;
                int k=(int)Sword.Form,variant=bag.WeaponId==39?4:(bag.WeaponId-40)%4;
                arms[k]??=new Page("SArms"+k,96,72,18);
                view.sprite=arms[k].Frame(variant*88+frame);
            }
            int lamp=bag.Worn[7];
            belt.enabled=lamp>=91;
            if(belt.enabled){
                lamps??=new Page("SBelt",32,32,0);
                belt.sprite=lamps.Frame(pose*3+lamp-91);belt.flipX=view.flipX;belt.color=view.color;
            }
            for(int i=0;i<4;i++){
                var s=mail[i];int id=bag.Worn[i];s.enabled=id!=0;
                if(!s.enabled)continue;
                int t=(id-60)/4;
                suits[t]??=new Page("SSuit"+t,32,32,0);
                s.sprite=suits[t].Frame(pose*4+i);s.flipX=view.flipX;s.color=view.color;
            }
        }
        void ClearOutfit(){foreach(var page in suits)page?.Clear();foreach(var page in arms)page?.Clear();picks?.Clear();lamps?.Clear();}
    }
}
