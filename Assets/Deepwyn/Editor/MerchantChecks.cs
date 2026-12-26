using System;
using System.IO;
using System.Collections.Generic;

namespace Deepwyn.Editor
{
    public static class MerchantChecks
    {
        static void Test(bool ok,string what){
            if(!ok)throw new InvalidDataException("Merchant / "+what);
        }
        static Shopper Wait(ShopFloor floor){
            for(int i=0;i<800&&floor.Request==null;i++)floor.Step(.1f,false,true);
            Test(floor.Request!=null,"no request");return floor.Request;
        }
        static void Inventory(){
            var bag=new Satchel(0);var b=bag.Shop;
            Test(!b.Start()&&!b.Offer(8,1,1)&&!b.Offer(9,1,5)&&!b.Offer(10,1,2),"initial kit");
            bag.Add(40,1);bag.Add(80,1);
            Test(bag.Wear(bag.Locate(40))&&!b.Offer(39,1,1)&&!b.Offer(40,1,1),"equipped and heirloom");
            bag.Selected=bag.Locate(80);
            Test(!b.Offer(80,1,35),"held pick");
            bag.Take(1,8);bag.Add(10,8);bag.Add(10,8);
            Test(b.Available(10)==0,"free refill after recovering placed torches");
            bag.Add(13,1);bag.Add(3,1);
            Test(bag.Craft(Smithing.Recipes.Find(r=>r.Output==10),1,false,out _),"torch production");
            Test(b.Available(10)==5&&b.Offer(10,5,1)&&!b.Offer(10,6,1),"free torches");
            Test(!b.Offer(4,1,-1)&&!b.Offer(4,1,100000),"prices");
            bag.Add(4,105);Test(b.Offer(4,105,8)&&bag.Count(4)==105,"stock reservation");
            int at=bag.Locate(4);bag.Move(at,59,true);bag.Sort();
            Test(b.Stock(4)==105,"split");
            bag.Take(bag.Locate(4),10);Test(b.Stock(4)==95,"discard");
            Test(bag.Craft(Smithing.Recipes.Find(r=>r.Output==29),3,true,out _)&&b.Stock(4)==89,"forge stock");
            Test(b.Offer(29,3,20)&&b.Offer(29,0,20)&&bag.Count(29)==3,"unlist");
            for(int i=1;i<Smithing.Count;i++)if(i!=8&&i!=9&&i!=39)
                Test(ItemInfo.All[i].Value>0&&Ledger.Allowed(i),"missing price "+i);
            foreach(var r in Smithing.Recipes){
                int cost=0;foreach(var part in r.Cost)cost+=ItemInfo.All[part.id].Value*part.count;
                Test(cost>0&&r.Quantity>0,"free goods");
            }
        }
        static void Visitors(){
            var roles=new HashSet<int>();
            for(int seed=0;seed<48;seed++){
                var bag=new Satchel(0);var b=bag.Shop;var floor=new ShopFloor(b,seed);
                floor.Enter();Test(!floor.Open(),"empty");
                bag.Add(4,15);b.Offer(4,15,8);Test(floor.Open(),"open");
                Test(floor.Next>=10&&floor.Next<=30,"spacing");
                floor.Step(9,false,true);Test(floor.Count==0,"early");
                for(int i=0;i<500;i++)floor.Step(.1f,false,false);
                Test(floor.Count==0,"doorway occupied");
                var c=Wait(floor);
                Test(c.Product==4&&c.Quantity>=1&&c.Quantity<=5,"selection");roles.Add(c.Role);
                for(int i=0;i<700;i++){
                    floor.Step(.1f,true,true);
                    for(int j=1;j<floor.Count;j++)
                        Test(floor.At(j).X-floor.At(j-1).X>=20,"overlap");
                }
                Test(floor.Count==3,"capacity");
                int token=c.Ticket;
                var price=c.Limit+1;
                Test(floor.Confirm(token,price,()=>true)==Deal.Counter,"negotiation");
                Test(floor.Confirm(token,price,()=>true)==Deal.Rejected&&b.Declines==1,"expensive");
                Test(bag.Count(4)==15&&b.Gold==0,"rejected transfer");
                var next=Wait(floor);
                Test(floor.Confirm(token,1,()=>true)==Deal.Stale&&floor.Reject(next.Ticket),"stale offer");
                var last=Wait(floor);
                int current=last.Ticket;
                for(int k=0;k<720;k++)floor.Step(.1f,false,true);
                Test(b.Declines>=3&&floor.Request?.Ticket!=current,"timeout");
                floor.Close();for(int k=0;k<150;k++)floor.Step(.1f,false,true);
                Test(!b.Open&&floor.Count==0,"closing");
                Test(floor.Open(),"reopen");
                var ask=Wait(floor);int key=ask.Ticket;
                bag.Take(bag.Locate(4),15);
                Test(floor.Confirm(key,1,()=>true)==Deal.Stale,"consumed offer");
                floor.Step(.1f,false,true);Test(floor.Request==null,"stale request");
                floor.Suspend();bag.Add(4,30);b.Offer(4,30,8);
                for(int k=0;k<60;k++)floor.Step(1,false,true);
                Test(floor.Count==0,"away");
            }
            Test(roles.Count==6,"missing profile");
        }
        static void Journal(){
            var file=Path.GetTempFileName();
            try{
                var g=new MineGrid(new string('0',MineGrid.Size));
                var bag=new Satchel(0);
                var b=bag.Shop;bag.Add(4,103);b.Offer(4,103,8);
                var save=new ExpeditionSave(file){Room=1};
                var floor=new ShopFloor(b,512,2,2);floor.Enter();floor.Open();
                bool Commit(){save.Save(g,bag);return true;}
                Commit();int units=0;long sum=0;
                for(int k=0;k<18;k++){
                    var c=Wait(floor);int ticket=c.Ticket;int n=c.Quantity;
                    Test(floor.Confirm(ticket,8,()=>false)==Deal.SaveFailed&&b.Gold==sum&&b.Sales==k
                        &&bag.Count(4)==103-units&&b.Stock(4)==103-units,"rollback");
                    Test(floor.Confirm(ticket,c.Limit+1,Commit)==Deal.Counter,"no transfer yet");
                    int price=k%2==0?8:5;
                    Test(floor.Confirm(ticket,price,Commit)==Deal.Sold,"confirm");
                    units+=n;sum+=price*n;
                    Test(b.Gold==sum&&b.History(0).Total==n*price&&b.Price(4)==8,"receipt");
                    Test(floor.Confirm(ticket,price,Commit)==Deal.Stale&&!floor.Reject(ticket),"double tap");
                }
                Test(units>18&&b.Sales==18&&b.Best==4&&b.HistoryCount==12,"summary");
                using(var w=new BinaryWriter(File.Open(file,FileMode.Append))){
                    w.Write(0x44573301);w.Write(450);w.Write(14f);
                }
                for(int pass=0;pass<2;pass++){
                    var fresh=new Satchel(0);var old=new ExpeditionSave(file);
                    Test(old.Load(g,fresh)&&fresh.Count(4)==103-units&&fresh.Shop.Gold==sum&&fresh.Shop.Stock(4)==103-units
                        &&fresh.Shop.HistoryCount==12&&fresh.Shop.Revenue==sum&&fresh.Shop.History(11).Total==b.History(11).Total
                        &&fresh.Shop.Sales==18&&fresh.Shop.Open&&fresh.Shop.Best==4,"restart");
                    var reboot=new ShopFloor(fresh.Shop,512);reboot.Enter();
                    Test(reboot.Count==0&&reboot.Request==null,"replay");
                    old.Save(g,fresh);
                }
            }finally{File.Delete(file);}
        }
        public static void Run(){
            Inventory();Visitors();Journal();
            UnityEngine.Debug.Log("Merchant: 48 queues, 6 profiles, rollback, 18 transactions, stock, pricing and journal OK");
        }
    }
}
