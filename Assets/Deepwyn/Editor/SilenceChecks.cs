using System;
using System.IO;

namespace Deepwyn.Editor
{
    public static class SilenceChecks
    {
        static void Require(bool ok,string detail)
        {
            if(!ok)throw new InvalidDataException("Beneath the Silence / "+detail);
        }
        static void Combo(float dt,int face)
        {
            var blade=new Blade();
            int hits=0,whiffs=0;
            bool queue=true;
            for(int n=0;n<3/dt;n++){
                blade.Tick(dt,true,face,queue,false,false,false,false);
                queue=false;
                if(blade.StartSound)whiffs++;
                Require(!blade.Hit(-face*22,0)&&!blade.Hit(face*40,0)&&!blade.Hit(face*20,48),"outside arc");
                if(!blade.Hit(face*23,0))continue;
                hits++;
                Require(blade.Active&&blade.Frozen&&blade.Force==hits&&!blade.Hit(face*23,0),"duplicate or mistimed contact");
                queue=hits<3;
            }
            Require(hits==3&&whiffs==3&&blade.State==Move.Free,"combo / "+dt+" hits "+hits);
        }
        static void Actions()
        {
            foreach(bool dive in new[]{true,false}){
                var blade=new Blade();int hits=0;
                for(int i=0;i<35;i++){
                    blade.Tick(.016f,false,1,i==0,dive,false,false,false);
                    if(blade.Hit(dive?0:21,dive?-36:0))hits++;
                }
                Require(hits==1,"air vs plunge");
            }
            var b=new Blade();
            void Step(bool cut=false,bool roll=false,bool mine=false)=>b.Tick(.01f,true,-1,cut,false,roll,false,mine);
            Step(true);
            for(int i=0;i<40&&!b.Active;i++)Step();
            Require(b.Active,"strike");
            Step(roll:true);
            Require(b.Active&&!b.Invulnerable,"cancelled active hit");
            for(int i=0;i<19&&!b.Invulnerable;i++)Step();
            Require(b.State==Move.Dodge&&b.Speed<0&&!b.TryHurt(1),"dodge direction / immunity");
            for(int i=0;i<27;i++)Step();
            Step(roll:true);Require(!b.Invulnerable&&b.State!=Move.Dodge,"dodge cooldown");
            Require(b.TryHurt(-1)&&b.State==Move.Hurt,"damage window");
            for(int i=0;i<17;i++)Step();
            Require(b.State==Move.Recover,"recovery");
            for(int i=0;i<30;i++)Step();
            Step(mine:true);Require(b.State==Move.Free,"mining after guard");
            Step(true,false,true);Require(b.State==Move.Draw,"attack interrupts mining");
            for(int i=0;i<32;i++)Step(mine:true);
            Require(!b.Busy,"return to mining");
        }
        static void Map(string text)
        {
            var g=new MineGrid(text);
            var before=(byte[])g.Stone.Clone();
            var props=Landmark.Place(g);
            var counts=new int[Enum.GetValues(typeof(Relic)).Length];
            foreach(var p in props){
                Require(!g.Solid(p.Cell)&&g.Solid(p.Support)&&Math.Abs(p.Cell-p.Support)==MineGrid.Width,"prop anchor");
                counts[(int)p.Kind]++;
            }
            for(int k=0;k<counts.Length;k++)Require(counts[k]>0,"missing "+(Relic)k);
            var peak=new float[5];
            for(int i=0;i<MineGrid.Size;i++){
                Require(g.Stone[i]==before[i],"terrain changed");
                if(g.Solid(i))continue;
                int x=MineGrid.X(i),y=MineGrid.Y(i);
                var r=Regions.Sample(x,y);
                var next=Regions.Sample(x,y-1);
                float sum=r.Rock;
                peak[4]=Math.Max(peak[4],r.Rock);
                for(int k=0;k<4;k++){
                    peak[k]=Math.Max(peak[k],r.Channel(k));sum+=r.Channel(k);
                    Require(Math.Abs(r.Channel(k)-next.Channel(k))<.03f,"hard boundary");
                }
                Require(Math.Abs(sum-1)<.0001f&&r.Rock>=-.0001f,"blend weights");
            }
            foreach(float value in peak)Require(value>.9f,"missing biome");
        }
        public static void Run(string oldMap,string newMap)
        {
            foreach(int hz in new[]{30,60,90,120})foreach(int face in new[]{-1,1})Combo(1f/hz,face);
            Actions();Map(oldMap);Map(newMap);
            for(int i=0;i<6;i++){
                var bag=new Satchel(480);
                string basic=Voices.Line(i,1,bag);
                if(i==3)bag.Take(1,29);else bag.Add(new[]{5,4,7,0,6,7}[i],1);
                Require(basic!=Voices.Line(i,1,bag)&&Voices.Line(i,0,bag).Length>0,"dialogue "+i);
            }
        }
    }
}
