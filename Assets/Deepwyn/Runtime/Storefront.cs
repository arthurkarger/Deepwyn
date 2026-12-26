using UnityEngine;

namespace Deepwyn
{
    public sealed partial class ValleyScene
    {
        public ShopFloor Customers {get;private set;}
        bool AtCounter=>Room==1&&Player.Pixel.x>=Town.InteriorX-94&&Player.Pixel.x<=Town.InteriorX-11&&Player.Grounded;
        Sprite[] guests,wares;
        readonly SpriteRenderer[] visitors=new SpriteRenderer[ShopFloor.Capacity];
        readonly SpriteRenderer[] feet=new SpriteRenderer[ShopFloor.Capacity];
        SpriteRenderer wish,threshold,placard;
        int lastArrival=-1,lastDeparture=-1;
        void PrepareShop(){
            guests??=MineTerrain.Frames("MGuests",180);
            wares??=MineTerrain.Frames("SDrops",96);
            var root=interior.transform;
            Pin(Paint("MArcade",-4,lit,root),Town.InteriorX+ShopFloor.Entrance,0);
            Pin(Paint("MDrape",14,lit,root),Town.InteriorX+103,0);
            threshold=Paint("MThreshold",-4,lit,root);
            Pin(threshold,Town.InteriorX+ShopFloor.Exit,0);threshold.enabled=false;
            placard=Paint("MOpen",3,lit,root);Pin(placard,Town.InteriorX-66,23);
            for(int i=0;i<visitors.Length;i++){
                var s=visitors[i]=new GameObject("Freguês").AddComponent<SpriteRenderer>();
                s.transform.SetParent(root,false);s.enabled=false;s.sharedMaterial=lit;s.sortingOrder=10;
                feet[i]=Paint("Shadow",5,lit,root);feet[i].enabled=false;
            }
            wish=new GameObject("Pedido").AddComponent<SpriteRenderer>();
            wish.transform.SetParent(root,false);wish.sharedMaterial=lit;wish.sortingOrder=22;wish.enabled=false;
            Customers.Enter();
            depths.UI.Message("Balcão à esquerda  ·  Loja da família");
        }
        void ShopTick(float dt){
            float x=Player.Pixel.x-Town.InteriorX;
            Customers.Step(dt,depths.UI.Open,Mathf.Abs(x-ShopFloor.Entrance)>22);
            placard.enabled=depths.Bag.Shop.Open;
            bool leaving=false;
            for(int i=0;i<visitors.Length;i++){
                var s=visitors[i];var shadow=feet[i];
                s.enabled=shadow.enabled=i<Customers.Count;
                if(!s.enabled)continue;
                var c=Customers.At(i);
                bool exit=c.State==Visit.Leaving;
                if(exit){
                    leaving=true;
                    if(c.X>=13&&lastDeparture!=c.Ticket){lastDeparture=c.Ticket;sounds.Door();}
                }
                if(c.State==Visit.Entering&&lastArrival!=c.Ticket){lastArrival=c.Ticket;sounds.Door();}
                float alpha=exit?Mathf.Clamp01((1.1f-c.Clock)*2):c.State==Visit.Approach?Mathf.Clamp01((105-c.X)/9):1;
                s.sprite=guests[c.Look*15+c.Frame];s.flipX=!exit&&(depths.Bag.Shop.Open||c.X>ShopFloor.Exit||c.State!=Visit.Walking);
                s.color=new Color(1,1,1,alpha);shadow.color=new Color(1,1,1,alpha*.55f);
                Pin(s,Town.InteriorX+c.X,0);Pin(shadow,Town.InteriorX+c.X,-1);
            }
            threshold.enabled=leaving;
            var order=Customers.Request;
            wish.enabled=order!=null;
            if(wish.enabled){wish.sprite=wares[order.Product];Pin(wish,Town.InteriorX+order.X,38+Mathf.Sin(age*3));}
        }
    }
}
