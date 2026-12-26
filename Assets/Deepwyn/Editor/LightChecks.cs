using System;
using System.IO;
using static Deepwyn.MineGrid;

namespace Deepwyn.Editor
{
    // No graphics device is required. These run in the Android preflight too.
    public static class LightChecks
    {
        static void Check(bool ok,string label)
        {
            if(!ok)throw new InvalidDataException("Underground light: "+label);
        }
        static bool Near(float a,float b)=>Math.Abs(a-b)<.0001f;
        static bool Same(MineLighting.Incident a,MineLighting.Incident b)=>
            Near(a.Warm,b.Warm)&&Near(a.Cold,b.Cold)&&Near(a.Green,b.Green)
            &&Near(a.Horizontal,b.Horizontal)&&Near(a.Vertical,b.Vertical);
        static void Compare(MineLighting actual,MineLighting full)
        {
            for(int i=0;i<Size;i++){
                if(!Same(actual.Energy[i],full.Energy[i])||!Same(actual.Bedding[i],full.Bedding[i])
                    ||!Near(actual.Ambient[i],full.Ambient[i])||actual.Field[i]!=full.Field[i])
                    throw new InvalidDataException($"Stale cell {i}: E {actual.Energy[i].Total} {full.Energy[i].Total}, bed {actual.Bedding[i].Total} {full.Bedding[i].Total}, F {actual.Field[i]} {full.Field[i]}, hor {actual.Energy[i].Horizontal} {full.Energy[i].Horizontal}");
            }
        }
        static void Profiles()
        {
            var g=new MineGrid(new string('0',Size));var l=new MineLighting(g);
            Check(Near(l.Sky(Index(0,10),1),.35f),"mouth");
            Check(l.Sky(Index(0,10),0)<.2f,"night");
            Check(Near(MineLighting.BaseLight(10),.15f)&&Near(MineLighting.BaseLight(35),.07f)
                &&Near(MineLighting.BaseLight(62),.02f)&&Near(MineLighting.BaseLight(90),.005f),"depth");
            int i=Index(55,89);
            l.Visit(i);
            Check(l.Sky(i,1)<.01f&&l.Energy[i].Total==0,"unlit abyss");
            for(int id=3;id<=6;id++){
                g.Stone[i]=(byte)id;l.Refresh(i);l.Visit(i+1);
                Check(l.Energy[i].Total==0&&l.Energy[i].Specular(1,0)==0,"emissive ore "+id);
            }
            g.Stone[i]=7;l.Refresh(i);
            Check(l.Energy[i+1].Cold>.25f&&l.Energy[i+5].Total<.01f,"crystal falloff");
            g.Stone[i]=0;l.Refresh(i);
            Check(l.Energy[i+1].Cold==0,"mined crystal");
        }
        static void Wall()
        {
            var g=new MineGrid(new string('0',Size));
            int a=Index(14,66),wall=a+2,back=wall+1;
            for(int row=0;row<Height;row++)g.Stone[Index(16,row)]=2;
            g.Stone[a+Width]=2;
            var bag=new Satchel(480);Check(g.SetTorch(a,bag),"placement");
            var l=new MineLighting(g);l.Visit(a);
            Check(l.Energy[wall].Warm>.65f&&l.Energy[back].Warm==0&&l.Bedding[back].Total==0,"sealed wall");
            Check(l.Sample(X(back)-7,Y(back)).Warm==0,"actor behind wall");
            Check(l.Energy[wall].Specular(-1,0)>.2f&&l.Energy[wall].Specular(1,0)==0,"facet direction");
            Check(g.Hit(wall,bag,9,4,null)==2,"dig");
            l.Refresh(wall);l.Visit(a,true);
            Check(l.Energy[back].Warm>.4f&&l.Sight[back]>0,"open passage");
            g.Stone[back+2]=7;l.Refresh(back+2);
            var mixed=l.Sample(X(back),Y(back));
            Check(mixed.Warm>.4f&&mixed.Cold>.1f,"mixed sources");
            Compare(l,new MineLighting(g));
            string path=Path.Combine(Path.GetTempPath(),"Dawn-"+Guid.NewGuid().ToString("N")+".sav");
            try{
                var save=new ExpeditionSave(path){X=X(a),Y=Y(a)};
                for(int j=0;j<g.Dirty.Length;j++)g.Dirty[j]=true;
                save.Save(g,bag);
                var next=new MineGrid(new string('0',Size));
                Check(new ExpeditionSave(path).Load(next,new Satchel(480))&&next.Torches.ContainsKey(a),"saved fire");
                Compare(l,new MineLighting(next));
            }finally{if(File.Exists(path))File.Delete(path);}
            Check(g.Hit(a+Width,bag,9,4,null)==2&&!g.Torches.ContainsKey(a),"lost support");
            l.Refresh(a+Width);
            Check(l.Energy[a].Warm==0&&l.Energy[back].Warm==0,"stray fire");
            Compare(l,new MineLighting(g));
        }
        static void Excavations()
        {
            foreach(int seed in new[]{2,47,6153}){
                var g=new Karst(seed).Generate();var sites=Landmark.Place(g,true);
                var l=new MineLighting(g,sites);var bag=new Satchel(480);bag.Add(10,8);bag.Slots[0]=new StackSlot(83,1);
                int placed=0;
                for(int i=0;i<Size&&placed<12;i++){
                    if(i%Width%16!=15||!g.SetTorch(i,bag))continue;
                    l.Refresh(i);placed++;
                }
                Check(placed>0,"seam sample");Compare(l,new MineLighting(g,sites));
                foreach(var item in sites){
                    if(!item.Shines||!item.Supported(g))continue;
                    int i=item.Support;
                    if(g.Hit(i,bag,12,4,null)>0)l.Refresh(i);
                }
                Compare(l,new MineLighting(g,sites));
            }
        }
        public static void Run(){Profiles();Wall();Excavations();}
    }
}
