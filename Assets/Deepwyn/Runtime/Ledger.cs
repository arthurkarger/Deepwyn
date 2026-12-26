using System;
using System.IO;

namespace Deepwyn
{
    // Price is part of the catalog. Account for batch yields, including intermediate materials.
    public static class GuildRates
    {
        public static void Apply(ItemInfo[] items,System.Collections.Generic.List<Recipe> plans)
        {
            int[] raw={0,1,1,4,8,15,36,45,0,0,2,24,84,2,2,9,2,4,4,5,6,8,10,11,32};
            int[] bars={20,35,56,82,60,185};
            int[] swords={120,220,400,850};
            int[] value=new int[items.Length];
            Array.Copy(raw,value,raw.Length);
            foreach(var recipe in plans){
                int cost=0,id=recipe.Output;
                foreach(var component in recipe.Cost){
                    if(value[component.id]<1)throw new InvalidDataException("Missing input price "+component.id);
                    cost+=component.count*value[component.id];
                }
                int premium=recipe.Station==Bench.Mochila?106:recipe.Station==Bench.Fundição?110:127;
                int price=(cost*premium+50*recipe.Quantity)/(100*recipe.Quantity);
                if(id>=29&&id<=34)price=bars[id-29];
                if(id>=40&&id<=43)price=swords[id-40];
                value[id]=Math.Max(value[id],Math.Max(1,price));
            }
            for(int i=1;i<items.Length;i++){
                var old=items[i];
                items[i]=new ItemInfo(i,old.Name,old.Description,old.Category,old.Rarity,value[i],old.Resistance,old.Life);
            }
        }
    }

    public readonly struct Receipt
    {
        public readonly int Buyer,Product,Units,Price;
        public int Total=>Units*Price;
        public Receipt(int buyer,int product,int units,int price){
            Buyer=buyer;Product=product;Units=units;Price=price;
        }
    }

    public sealed class Ledger
    {
        const int N=Smithing.Count;
        public const int PriceCap=99999,HistorySize=12;
        readonly Satchel bag;
        readonly int[] listed=new int[N],prices=new int[N],sold=new int[N];
        readonly Receipt[] recent=new Receipt[HistorySize];
        readonly StackSlot[] undo=new StackSlot[60];
        int seen=-1,torchCredit;
        public int Revision {get;private set;}
        public long Gold {get;private set;}
        public long LifetimeSales {get;private set;}
        public long LifetimeDeclines {get;private set;}
        public long LifetimeUnits {get;private set;}
        public int Sales {get;private set;}
        public int Declines {get;private set;}
        public int Served=>Sales+Declines;
        public int Units {get;private set;}
        public long Revenue {get;private set;}
        public int Best {get;private set;}
        public bool Open {get;private set;}
        public int Lines {get;private set;}
        public int HistoryCount=>(int)Math.Min(HistorySize,LifetimeSales);
        public Receipt History(int i)=>recent[i];
        public Ledger(Satchel owner){bag=owner;}
        public static bool Allowed(int id)=>id>0&&id<N&&id!=8&&id!=9&&id!=39&&ItemInfo.All[id].Value>0&&ItemInfo.All[id].Category!="Missão";
        public int Price(int id)=>prices[id]>0?prices[id]:ItemInfo.All[id].Value;
        // The shop's original free restock stays available even when torches are on
        // the ground. Only crafting (or a pre-shop surplus) grants resale credit.
        internal void CraftTorches(int delta){
            torchCredit=Math.Min(999999,Math.Max(0,torchCredit+delta));
        }
        internal void LegacyTorches(){torchCredit=Math.Max(0,bag.Count(Satchel.Torch)-8);}
        // Worn gear is already outside Slots. Keep the held pick or torch stack out of checkout.
        public int Available(int id){
            if(!Allowed(id))return 0;
            int n=bag.Count(id);
            if(bag.Equipped.id==id&&(Smithing.Torch(id)||Smithing.IsPick(id)))n-=bag.Equipped.count;
            if(id==Satchel.Torch)n=Math.Min(n,torchCredit);
            return Math.Max(0,n);
        }
        public int Stock(int id){Sync();return listed[id];}
        public void Sync(){
            if(seen==bag.Revision)return;
            seen=bag.Revision;Lines=0;
            for(int i=1;i<N;i++)if(listed[i]>0){
                listed[i]=Math.Min(listed[i],Available(i));
                if(listed[i]>0)Lines++;
            }
            Revision++;
        }
        public bool Offer(int id,int quantity,int unit){
            Sync();
            if(!Allowed(id)||quantity<0||quantity>Available(id)||unit<1||unit>PriceCap)return false;
            if(listed[id]==0&&quantity>0)Lines++;
            if(listed[id]>0&&quantity==0)Lines--;
            prices[id]=unit;listed[id]=quantity;Revision++;return true;
        }
        public bool Start(){
            Sync();
            if(Open||Lines==0)return false;
            Sales=Declines=Units=Best=0;Revenue=0;
            Array.Clear(sold,0,N);Open=true;Revision++;return true;
        }
        internal void Stop(){Open=false;Revision++;}
        internal void Refuse(){Declines++;LifetimeDeclines++;Revision++;}
        // The complete bag, wallet and receipt are persisted together, never in separate files.
        internal bool Checkout(Receipt sale,Func<bool> commit){
            int id=sale.Product;
            if(!Open||!Allowed(id)||sale.Units<1||sale.Units>Stock(id)||sale.Units>Available(id)
                ||sale.Price<1||sale.Price>PriceCap||Gold>long.MaxValue-sale.Total)return false;
            Array.Copy(bag.Slots,undo,undo.Length);
            int left=sale.Units;
            for(int i=bag.Slots.Length-1;i>=0&&left>0;i--){
                if(bag.Slots[i].id!=id||i==bag.Selected&&(Smithing.IsPick(id)||Smithing.Torch(id)))continue;
                int remove=Math.Min(bag.Slots[i].count,left);bag.Take(i,remove);left-=remove;
            }
            if(left!=0){Array.Copy(undo,bag.Slots,undo.Length);return false;}
            int prior=Best;
            var tail=recent[HistorySize-1];
            Array.Copy(recent,0,recent,1,HistorySize-1);recent[0]=sale;
            sold[id]+=sale.Units;listed[id]-=sale.Units;
            if(id==Satchel.Torch)torchCredit-=sale.Units;
            if(sold[id]>sold[Best])Best=id;
            Gold+=sale.Total;Revenue+=sale.Total;Units+=sale.Units;LifetimeUnits+=sale.Units;
            Sales++;LifetimeSales++;Sync();
            if(commit())return true;
            Array.Copy(undo,bag.Slots,undo.Length);bag.Notify();
            Array.Copy(recent,1,recent,0,HistorySize-1);recent[HistorySize-1]=tail;
            if(id==Satchel.Torch)torchCredit+=sale.Units;
            Best=prior;sold[id]-=sale.Units;listed[id]+=sale.Units;
            Gold-=sale.Total;Revenue-=sale.Total;Units-=sale.Units;LifetimeUnits-=sale.Units;
            Sales--;LifetimeSales--;Sync();return false;
        }
        public void Reset(){
            Array.Clear(prices,0,N);Array.Clear(listed,0,N);Array.Clear(sold,0,N);
            Array.Clear(recent,0,recent.Length);
            Open=false;Gold=Revenue=LifetimeSales=LifetimeUnits=LifetimeDeclines=0;
            torchCredit=Best=Sales=Declines=Units=Lines=0;seen=-1;Revision++;
        }
        public void Write(BinaryWriter w){
            Sync();w.Write((byte)1);w.Write(torchCredit);w.Write(Open);w.Write(Gold);w.Write(LifetimeSales);w.Write(LifetimeDeclines);
            w.Write(LifetimeUnits);w.Write(Sales);w.Write(Declines);w.Write(Units);w.Write(Revenue);w.Write((byte)Best);
            for(int i=1;i<N;i++)if(prices[i]!=0||sold[i]!=0){
                w.Write((byte)i);w.Write((ushort)listed[i]);w.Write(prices[i]);w.Write(sold[i]);
            }
            w.Write((byte)0);
            for(int i=0;i<HistoryCount;i++){
                var s=recent[i];w.Write((byte)s.Buyer);w.Write((byte)s.Product);w.Write((byte)s.Units);w.Write(s.Price);
            }
        }
        public void Read(BinaryReader r){
            if(r.ReadByte()!=1)throw new InvalidDataException("Unknown trade journal");
            torchCredit=r.ReadInt32();
            if(torchCredit<0||torchCredit>999999)throw new InvalidDataException("Tradeable torches");
            Open=r.ReadBoolean();Gold=r.ReadInt64();LifetimeSales=r.ReadInt64();LifetimeDeclines=r.ReadInt64();
            LifetimeUnits=r.ReadInt64();Sales=r.ReadInt32();Declines=r.ReadInt32();Units=r.ReadInt32();Revenue=r.ReadInt64();Best=r.ReadByte();
            if(Best>=N||Gold<0||Sales<0||Declines<0||Revenue<0||Units<0||LifetimeSales<Sales||
                LifetimeUnits<Units||LifetimeDeclines<Declines)throw new InvalidDataException("Trade totals");
            for(int id=r.ReadByte();id!=0;id=r.ReadByte()){
                if(!Allowed(id)||prices[id]!=0)throw new InvalidDataException("Unknown product");
                listed[id]=r.ReadUInt16();prices[id]=r.ReadInt32();sold[id]=r.ReadInt32();
                if(prices[id]<1||prices[id]>PriceCap||sold[id]<0)throw new InvalidDataException("Invalid listing");
            }
            for(int i=0;i<HistoryCount;i++){
                var s=new Receipt(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadInt32());
                if(s.Buyer>=6||!Allowed(s.Product)||s.Units<1||s.Price<1||s.Price>PriceCap)
                    throw new InvalidDataException("Invalid receipt");
                recent[i]=s;
            }
            seen=-1;
        }
    }
}
