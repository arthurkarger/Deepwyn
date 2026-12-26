using System;

namespace Deepwyn
{
    public enum Visit { Approach,Entering,Walking,Waiting,Request,Buying,Refusing,Leaving }
    public enum Deal { Stale,Counter,Rejected,Sold,SaveFailed }
    public sealed class Shopper
    {
        public Visit State;
        public int Role,Look,Product,Quantity,Limit,RefusedPrice,Voice,Ticket;
        public float X,Clock,Walk,Patience;
        public static readonly string[] Jobs={"Morador","Minerador","Aventureiro","Artesão","Mercador","Guarda"};
        public static readonly string[] Names={"Elisa","Tomé","Ivo","Mara","Lia","Dário","Nilo","Inês","Rui","Ágata","Cora","Gil"};
        public bool Waiting=>State==Visit.Request;
        public bool Moving=>State==Visit.Walking||State==Visit.Leaving||State==Visit.Approach;
        internal void Go(Visit next){State=next;Clock=0;}
        public string Greeting(){
            string product=ItemInfo.All[Product].Name.ToLowerInvariant();
            string opening=(Role,Voice%2) switch{
                (0,0)=>"Passei antes de ir para casa.",(0,_)=>"Vim de lá do moinho.",
                (1,0)=>"Desço à mina amanhã cedo.",(1,_)=>"A galeria nova é bem funda.",
                (2,0)=>"A trilha ao norte é longa.",(2,_)=>"Parto antes do amanhecer.",
                (3,0)=>"Tenho trabalho até a noite.",(3,_)=>"Isto vai me servir na oficina.",
                (4,0)=>"Minha carroça parte ao cair da tarde.",(4,_)=>"Venho do outro lado do rio.",
                (_,0)=>"Logo começa a ronda.",_=>"Vou assumir a guarda da ponte."};
            string ask=(Voice/2) switch{
                0=>"Quanto você pede por "+product+"?",
                1=>"Estou procurando "+product+". Ainda tem?",
                _=>"Vi que vende "+product+". Posso levar?"};
            return opening+" "+ask;
        }
        public string Reaction(int price){
            if(price>Limit)return RefusedPrice==0?"Está caro para mim…":"Só posso pagar "+Limit+" por unidade.";
            if(price*5<=ItemInfo.All[Product].Value*4)return Voice%2==0?"Que achado! Vou levar.":"Um ótimo preço!";
            return Voice%2==0?"Parece justo.":"Por esse preço, sim.";
        }
        public int Frame{
            get{
                if(Moving)return (int)(Walk/2.3f)%8;
                if(State==Visit.Buying)return Clock<.32f?11:12;
                if(State==Visit.Refusing)return Clock<.42f?13:14;
                if(RefusedPrice>0)return 13;
                if(Waiting&&Clock%2.6f<.55f)return 10;
                return (int)(Clock*2.2f)%5==1?9:8;
            }
        }
    }

    // Single-file route from the right vestibule to the desk, then out the original door.
    // Returning patrons never need to pass the next person in line.
    public sealed class ShopFloor
    {
        public const int Capacity=3;
        public const float Entrance=92,Exit=15,Desk=-3;
        readonly Shopper[] line={new Shopper(),new Shopper(),new Shopper()};
        readonly Random rng;
        readonly Ledger book;
        public int Count {get;private set;}
        public Shopper At(int i)=>line[i];
        public Shopper Request=>Count>0&&line[0].Waiting?line[0]:null;
        public float Next {get;private set;}
        public bool Present {get;private set;}
        readonly float min,max;
        int ticket;
        public ShopFloor(Ledger ledger,int seed,float first=10,float last=30){
            book=ledger;rng=new Random(seed);min=Math.Max(1,first);max=Math.Max(min,last);Delay();
        }
        void Delay(){Next=min+(float)rng.NextDouble()*(max-min);}
        public void Enter(){Present=true;Count=0;Delay();}
        public void Suspend(){Present=false;Count=0;}
        public bool Open(){
            if(!Present||Count>0||!book.Start())return false;
            Delay();return true;
        }
        public void Close(){
            if(!book.Open)return;
            if(Request!=null)Reject(Request.Ticket);
            book.Stop();
        }
        public static bool Prefers(int role,int id)=>role switch{
            0=>id<4||id>=13&&id<=19||id>=25&&id<=28||id==37,
            1=>Smithing.IsPick(id)||id==10||id>=90,
            2=>Smithing.IsWeapon(id)||id>=60&&id<80||id>=84&&id<90||id==36,
            3=>id>=3&&id<=7||id==11||id==12||id>=25&&id<=35,
            4=>ItemInfo.All[id].Rarity>=Grade.Raro||id is 6 or 7 or 11 or 12 or 24 or 31 or 32 or 34,
            _=>id>=40&&id<=55||id>=64&&id<=79
        };
        void Spawn(){
            int look=rng.Next(12);
            for(int n=0;n<12;n++,look=(look+1)%12){
                bool distinct=true;
                for(int j=0;j<Count;j++)if(line[j].Role==look/2)distinct=false;
                if(distinct)break;
            }
            var c=line[Count++];
            c.Look=look;c.Role=look/2;c.Voice=rng.Next(6);
            c.Ticket=++ticket;c.X=105;c.Walk=0;
            c.Product=c.Quantity=c.Limit=c.RefusedPrice=0;
            c.Patience=rng.Next(46,71);
            c.Go(Visit.Approach);
        }
        bool Choose(Shopper c){
            int total=0,id=0;
            for(int i=1;i<Smithing.Count;i++){
                int available=book.Stock(i);
                if(available==0)continue;
                var item=ItemInfo.All[i];
                int weight=(Prefers(c.Role,i)?7:1)*(8+Math.Min(available,6)+(int)item.Rarity*2);
                weight=Math.Max(1,weight*120/(120+item.Value/2));
                total+=weight;
                if(rng.Next(total)<weight)id=i;
            }
            if(id==0)return false;
            int price=ItemInfo.All[id].Value;
            c.Product=id;
            c.Quantity=rng.Next(1,1+Math.Min(book.Stock(id),price>90?1:price>24?3:5));
            int margin=rng.Next(101,118)+(Prefers(c.Role,id)?17:0);
            c.Limit=Math.Max(1,price*margin/100);
            c.Go(Visit.Request);return true;
        }
        public bool Reject(int token){
            var c=Request;
            if(c==null||c.Ticket!=token)return false;
            c.Go(Visit.Refusing);book.Refuse();return true;
        }
        public Deal Confirm(int token,int price,Func<bool> persist){
            var c=Request;
            if(!Present||!book.Open||c==null||c.Ticket!=token||price<1||price>Ledger.PriceCap||
                c.Quantity>book.Stock(c.Product)||persist==null)return Deal.Stale;
            if(price>c.Limit){
                if(c.RefusedPrice==0){c.RefusedPrice=price;return Deal.Counter;}
                Reject(token);return Deal.Rejected;
            }
            c.Go(Visit.Buying);
            if(book.Checkout(new Receipt(c.Role,c.Product,c.Quantity,price),persist))return Deal.Sold;
            c.Go(Visit.Request);return Deal.SaveFailed;
        }
        static bool Walk(Shopper c,float to,float dt){
            float distance=to-c.X;
            float step=Math.Min(Math.Abs(distance),dt*(c.State==Visit.Approach?14:29+c.Role));
            c.Walk+=step;c.X+=Math.Sign(distance)*step;
            return c.X==to;
        }
        void Release(){
            var first=line[0];Count--;
            for(int k=0;k<Count;k++)line[k]=line[k+1];
            line[Count]=first;
        }
        // Menus never run the patience clock while the player is reading an offer.
        public void Step(float dt,bool pauseService,bool doorwayClear){
            if(!Present)return;
            book.Sync();
            bool ready=book.Open&&book.Lines>0;
            if(ready&&Count<Capacity){
                Next-=dt;
                if(Next<=0&&doorwayClear&&(Count==0||line[Count-1].X<=62)){
                    Spawn();Delay();
                }
            }
            for(int j=0;j<Count;j++){
                var c=line[j];
                c.Clock+=dt;
                switch(c.State){
                    case Visit.Approach:
                        if(Walk(c,Entrance,dt))c.Go(Visit.Entering);
                        break;
                    case Visit.Entering:
                        if(c.Clock>.36f)c.Go(Visit.Walking);
                        break;
                    case Visit.Walking:
                    case Visit.Waiting:
                        // Closing customers walk straight to the threshold instead of first
                        // reaching the counter. Keep the exit clear until the lead shopper fades.
                        float target=j==0?(ready?Desk:Exit):j==1?36:62;
                        if(j>0)target=Math.Max(target,line[j-1].X+21);
                        if(target!=c.X&&c.State==Visit.Waiting)c.Go(Visit.Walking);
                        if(!Walk(c,target,dt))break;
                        if(j>0){
                            if(c.State!=Visit.Waiting)c.Go(Visit.Waiting);
                        }else if(!ready||!Choose(c))c.Go(Visit.Leaving);
                        break;
                    case Visit.Request:
                        if(!ready||book.Stock(c.Product)<c.Quantity||(!pauseService&&(c.Patience-=dt)<=0))
                            Reject(c.Ticket);
                        break;
                    case Visit.Buying:
                    case Visit.Refusing:
                        if(c.Clock>1.45f)c.Go(Visit.Leaving);
                        break;
                    case Visit.Leaving:
                        if(Walk(c,Exit,dt)&&c.Clock>1.1f){Release();return;}
                        break;
                }
            }
        }
    }
}
