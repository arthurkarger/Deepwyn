using System;
using System.IO;
using System.Collections.Generic;
using static Deepwyn.MineGrid;
namespace Deepwyn.Editor
{
    public static class SteelChecks
    {
        static void Check(bool yes,string why){
            if(!yes)throw new InvalidDataException("Steel & Stone / "+why);
        }
        static void Recipes(){
            var products=new HashSet<int>();
            var costs=new HashSet<int>();
            var keys=new HashSet<string>();
            var sections=new int[11];
            foreach(var r in Smithing.Recipes){
                Check(keys.Add(r.Key)&&products.Add(r.Output)&&r.Quantity>=1,"duplicate "+r.Key);
                sections[(int)r.Station]++;
                var b=new Satchel(0);Array.Clear(b.Slots,0,b.Slots.Length);
                Check(!b.Craft(r,1,true,out _),"free "+r.Key);
                foreach(var x in r.Cost){
                    costs.Add(x.id);Check(x.count>0&&b.Add(x.id,x.count*3)==0,"cost "+r.Key);
                }
                if(r.Station!=Bench.Mochila)Check(!b.Craft(r,1,false,out _),"mobile forge "+r.Key);
                Check(!b.Craft(r,0,true,out _)&&!b.Craft(r,100,true,out _),"batch limits");
                Check(b.Craft(r,1,r.Station!=Bench.Mochila,out _)&&b.Count(r.Output)==r.Quantity,r.Key);
                Check(b.Craft(r,2,true,out _)&&b.Count(r.Output)==3*r.Quantity,"batch "+r.Key);
                foreach(var x in r.Cost)Check(b.Count(x.id)==0,"residue "+r.Key);
                Check(!b.Craft(r,1,true,out _),"duplicate "+r.Key);
            }
            foreach(int n in sections)Check(n>0&&n<=20,"UI bounds");
            for(int i=1;i<Smithing.Count;i++){
                if(i==8)continue;
                Check(!string.IsNullOrEmpty(ItemInfo.All[i].Description)&&ItemInfo.All[i].Texture==i,"item "+i);
                if(i>39)Check(products.Contains(i),"missing recipe "+i);
                if(i<=35&&i!=9)Check(costs.Contains(i),"unused "+i);
            }
            var full=new Satchel(0);
            for(int i=0;i<60;i++)full.Slots[i]=new StackSlot(2,99);
            full.Slots[46]=new StackSlot(13,3);
            Recipe arrow=Smithing.Recipes.Find(r=>r.Output==36);
            Check(!full.Craft(arrow,1,false,out _)&&full.Count(13)==3&&full.Count(2)==59*99,"full rollback");
            full.Take(46,1);Check(full.Craft(arrow,1,false,out _)&&full.Count(36)==10,"net free slot");
            full.Slots[13]=new StackSlot(36,90);full.Sort();
            Check(full.Count(36)==100&&full.Count(2)==59*99-100,"sort loss");
        }
        static void Equipment(){
            for(int set=0;set<5;set++){
                var b=new Satchel(0);
                for(int i=0;i<4;i++){
                    int id=60+set*4+i;b.Add(id,1);
                    Check(b.Wear(b.Locate(id))&&b.Worn[i]==id&&b.Count(id)==0,"armour "+id);
                }
                Check(b.Suit==set&&b.Defense==new[]{4,9,16,22,32}[set]&&b.Haste==new[]{13,-2,-5,-10,8}[set],"suit "+set);
                int other=60+((set+1)%5)*4;
                b.Add(other,1);Check(b.Wear(b.Locate(other))&&b.Suit<0&&b.Count(set*4+60)==1,"mixed");
                Check(b.Remove(0)&&!b.Remove(0)&&b.Count(other)==1,"unequip");
            }
            for(int i=84;i<=93;i++){
                if(i==90)continue;
                var b=new Satchel(0);b.Add(i,2);
                Check(b.Wear(b.Locate(i))&&!b.Wear(b.Locate(i)),"duplicate accessory "+i);
                if(i<90){
                    int next=i==89?84:i+1;
                    b.Add(next,1);Check(b.Wear(b.Locate(next))&&b.Has(i)&&b.Has(next),"accessory pair");
                }else Check(b.Worn[7]==i&&Smithing.Radius(i)>0,"lamp");
            }
            for(int i=39;i<=59;i++){
                var b=new Satchel(0);var blade=new Blade{Gear=b};
                if(i>39){b.Add(i,1);Check(b.Wear(b.Locate(i))&&b.Count(39)==1,"heirloom");}
                bool bow=blade.Form==Style.Bow;
                b.Add(36,5);
                bool hit=false;int shots=0;
                for(int frame=0;frame<90;frame++){
                    blade.Held=frame<40;blade.Tick(1/60f,true,1,frame==0,false,false,false,false);
                    if(blade.Released)shots++;
                    if(blade.Active&&!hit){
                        Check(!blade.Hit(-22,0)&&!blade.Hit(blade.Profile.Reach+10,0),"range");
                        hit=blade.Hit(15,0);
                        Check(hit&&blade.RollDamage(0)==2*blade.RollDamage(99),"damage");
                        Check(blade.Hit(12,0)==blade.Sweep,"cleave");
                    }
                }
                Check(bow?!hit&&shots==1&&b.Count(36)==4:hit&&shots==0&&b.Count(36)==5,"attack "+i);
            }
        }
        static void World(){
            for(int seed=1;seed<=32;seed++){
                var g=new Karst(seed).Generate();
                var spots=Find.Salvage(g,Landmark.Place(g,true));
                Check(spots.Count>0,"empty mine "+seed);
                var snapshot=(byte[])g.Stone.Clone();
                Smithing.Deposit(g,seed);
                int deep=0,mid=0;
                for(int i=0;i<Size;i++)if(snapshot[i]!=g.Stone[i]){
                    Check(snapshot[i]==2,"altered cave");
                    if(g.Stone[i]==12){Check(i/Width>58,"early mithril");deep++;}
                    if(g.Stone[i]==11)mid++;
                }
                Check(mid>15&&deep>15,"scarcity");
                var save=new ExpeditionSave("");var b=new Satchel(0);
                foreach(var spot in spots){
                    Check(spot.Exists(g,save)&&spot.Collect(g,save,b)&&!spot.Collect(g,save,b),"renewed supply");
                    g.Stone[spot.Key+Width]=0;
                    Check(!spot.Exists(g,new ExpeditionSave("")),"floating supply");
                }
            }
            var map=new MineGrid(new string('0',Size));
            var bag=new Satchel(0);
            foreach(int id in new[]{9,80,81,82,83}){
                bag.Slots[0]=new StackSlot(id,1);
                foreach(int ore in new[]{1,2,3,4,5,6,7,11,12}){
                    map.Stone[41]=(byte)ore;
                    bool allow=Smithing.Tier(id)>=Smithing.Required(ore);
                    int drops=0;
                    for(int n=0;n<10;n++)if(map.Hit(41,bag,Smithing.Power(id),4,null)==ore)drops++;
                    Check(drops==(allow?1:0)&&map.Solid(41)!=allow,"mining "+id+" vs "+ore);
                }
            }
            string path=Path.GetTempFileName();
            try{
                var save=new ExpeditionSave(path){Room=2,Journey=40};
                var branch=new Find(0,0,0,-4);
                Check(branch.Collect(map,save,bag)&&!branch.Collect(map,save,bag),"branch");
                map.Stone[600]=2;map.Dirty[Sector(600)]=true;
                var supply=new Find(0,0,4,600-Width);
                Check(supply.Collect(map,save,bag),"crate");
                bag.Slots[59]=new StackSlot(83,1);bag.Worn[6]=59;bag.Worn[5]=84;bag.Worn[0]=76;bag.Worn[7]=93;
                bag.Slots[0]=new StackSlot(90,1);
                Check(map.SetTorch(601,bag)&&map.Reinforced.Contains(601),"reinforced torch");
                save.Save(map,bag);save.Save(map,bag);
                var j=new ExpeditionSave(path);var restored=new Satchel(0);
                var grid=new MineGrid(new string('0',Size));
                Check(j.Load(grid,restored)&&j.Room==2&&grid.Reinforced.Contains(601)&&restored.Has(84)
                    &&restored.WeaponId==59&&restored.Worn[7]==93&&restored.Worn[0]==76&&restored.Slots[59].id==83,"restore");
                Check(!supply.Collect(grid,j,restored)&&!branch.Collect(grid,j,restored),"reload duplicate");
                j.Journey+=151;Check(branch.Collect(grid,j,restored)&&!supply.Collect(grid,j,restored),"cooldown");
            }finally{File.Delete(path);}
        }
        static void PriorJourney(){
            var path=Path.GetTempFileName();
            try{
                // Independent 0.6 layout with the retired wear field, 20 slots and creature extension.
                using(var w=new BinaryWriter(File.Create(path))){
                    w.Write(0x44573301);w.Write(0);w.Write(12f);w.Write(-7f);w.Write(-1);w.Write(0);
                    for(int i=0;i<20;i++){
                        w.Write(i==0?9:i==1?10:0);
                        w.Write(i==0?1:i==1?30:0);
                        w.Write(i==0?27:0);
                    }
                    w.Write(0);w.Write(0);
                    w.Write((byte)255);w.Write((byte)68);w.Write((ushort)1);w.Write(129);w.Write((byte)0);
                    int n=(int)w.BaseStream.Position-8;
                    w.Write(~n);w.BaseStream.Position=4;w.Write(n);
                }
                for(int pass=0;pass<2;pass++){
                    var journal=new ExpeditionSave(path);
                    var grid=new Karst(79).Generate();
                    var bag=new Satchel(0);
                    Check(journal.Load(grid,bag)&&journal.Health==68&&journal.Wounds[129]==0&&journal.X==12f
                        &&bag.WeaponId==39&&bag.Count(9)==1&&bag.Count(10)==30,"old journal");
                    Smithing.Deposit(grid,79);
                    if(pass==0)journal.Save(grid,bag);
                }
            }finally{File.Delete(path);}
        }
        static void Lanterns(){
            var grid=new MineGrid(new string('0',Size));
            int a=Index(20,85);
            var light=new MineLighting(grid);
            for(int id=91;id<=93;id++){
                Check(light.Carry(a,id,false)&&light.Energy[a].Total>.2f&&light.Energy[a+10].Total==0,"lantern radius");
                light.Carry(-1,0,false);
                Check(light.Energy[a].Total==0,"stale portable light");
            }
        }
        public static void Run(){
            Recipes();Equipment();World();PriorJourney();Lanterns();
            UnityEngine.Debug.Log("Steel & Stone: "+Smithing.Recipes.Count+" recipes, 21 weapons, 5 sets, 5 picks, 32 worlds and journal OK");
        }
    }
}
