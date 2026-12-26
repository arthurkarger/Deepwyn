using System;
using System.IO;
using System.Linq;
using static Deepwyn.MineGrid;

namespace Deepwyn.Editor
{
    public static class RebirthChecks
    {
        static void Check(bool result,string reason)
        {
            if(!result)throw new InvalidDataException("Underground Rebirth • "+reason);
        }
        static void TestMap(int seed,MineGrid g)
        {
            int n=Karst.Reachable(g,out int regions);
            Check(n>375&&regions==31,"unreachable gallery "+seed);
            for(int row=0;row<Height;row++)
                Check(g.Solid(Index(0,row))==(row<4||row>=10),"entrance "+seed);
            for(byte type=1;type<=7;type++)Check(Array.IndexOf(g.Stone,type)>=0,"material "+type);
            var q=new int[Size];int tail=1;
            var solid=new bool[Size];solid[0]=true;
            for(int head=0;head<tail;head++)foreach(int dir in Directions){
                int j=Neighbor(q[head],dir);
                if(g.Solid(j)&&!solid[j]){solid[j]=true;q[tail++]=j;}
            }
            for(int i=0;i<Size;i++)Check(g.Solid(i)==solid[i],"rock island");
            var taken=new bool[Size];
            var marks=Landmark.Place(g,true);
            foreach(var s in marks){
                Check(s.Fits(g,taken)&&s.Fits(g,taken,true),"overlap "+s.Kind);
                if(s.Tarn){
                    int bank=s.Support+4;byte tip=g.Stone[bank];
                    g.Stone[bank]=0;Check(!s.Supported(g),"floating lake");g.Stone[bank]=tip;
                }
                for(int k=0;k<7;k++){
                    if((s.Shape.Feet&(1<<k))==0)continue;
                    int i=s.Foot(k);byte original=g.Stone[i];
                    g.Stone[i]=0;Check(!s.Supported(g),"lost foot "+s.Kind);g.Stone[i]=original;
                }
            }
        }
        static void RoundTrip()
        {
            string dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Deepwyn-"+Guid.NewGuid().ToString("N"))).FullName;
            try{
                string file=Path.Combine(dir,"test.sav");
                var map=CaveWorld.Open(file,2,out int first);
                var points=Landmark.Place(map,true);
                var bag=new Satchel(480);bag.Slots[0]=new StackSlot(83,1);
                var save=new ExpeditionSave(file);
                save.Save(map,bag);
                int digs=0;
                foreach(var site in points){
                    int i=site.Support;
                    if(!map.CanHit(i,bag,4))continue;
                    Check(map.Hit(i,bag,10,4,null)>0&&!site.Supported(map),"support survived");
                    if(++digs==20)break;
                }
                Check(digs==20,"not enough anchors");
                save.Save(map,bag);
                var back=CaveWorld.Open(file,932,out int reopened);
                var old=Landmark.Place(back,true);
                var restored=new Satchel(480);
                Check(first==2&&first==reopened&&old.Length==points.Length,"seed changed");
                Check(new ExpeditionSave(file).Load(back,restored)&&back.Stone.SequenceEqual(map.Stone)
                    &&bag.Equipped.id==restored.Equipped.id,"journal drift");
                for(int k=0;k<old.Length;k++)
                    Check(old[k].Cell==points[k].Cell&&old[k].Supported(back)==points[k].Supported(map),"resurrected prop");
                File.Move(file+".world",file+".missing");
                bool refused=false;
                try{CaveWorld.Open(file,3,out _);}catch(InvalidDataException){refused=true;}
                Check(refused&&!File.Exists(file+".world"),"rebased a live journal");
            }finally{Directory.Delete(dir,true);}
        }
        public static void Run(int seeds=12)
        {
            byte[] last=null;
            for(int j=1;j<=seeds;j++){
                int seed=j==4?int.MinValue:j==8?int.MaxValue:j==9?-37:j;
                var g=new Karst(seed).Generate();
                TestMap(seed,g);
                if(j<=4)Check(g.Stone.SequenceEqual(new Karst(seed).Generate().Stone),"non-deterministic seed");
                if(last!=null)Check(!g.Stone.SequenceEqual(last),"identical worlds");
                last=g.Stone;
            }
            RoundTrip();
        }
    }
}
