using System;
using System.IO;
using static Deepwyn.MineGrid;
namespace Deepwyn.Editor
{
    // These checks need neither a scene nor a user's save. Run on both base maps.
    public static class GeologyChecks
    {
        static void Check(bool condition,string why)
        {
            if(!condition)throw new InvalidDataException("Underground art: "+why);
        }
        static void Neighbors()
        {
            var g=new MineGrid(new string('0',Size));
            int at=Index(15,15);
            int[] offsets={-Width,1,Width,-1,1-Width,1+Width,Width-1,-Width-1};
            g.Stone[at]=2;
            for(int mask=0;mask<256;mask++){
                for(int n=0;n<8;n++)g.Stone[at+offsets[n]]=(byte)((mask&(1<<n))==0?1+n%2:0);
                Check(RockFace.Open(g,at)==mask,"eight-way exposure "+mask);
                // The four owners are in four different sectors.
                for(int corner=0;corner<4;corner++){
                    int x=15+(corner&1),y=15+(corner>>1);
                    RockFace.Vertex(g,x,y,out int solid,out int earth);
                    int first=Index(x-1,y-1);
                    for(int k=0;k<4;k++){
                        int cell=first+(k&1)+(k>>1)*Width;
                        Check(((solid>>k)&1)==(g.Solid(cell)?1:0),"border occupancy");
                        Check(((earth>>k)&1)==(g.Stone[cell]==1?1:0),"clay edge");
                    }
                    Check((solid&(8>>corner))!=0,"vertex missed center");
                }
            }
        }
        static void Light()
        {
            var g=new MineGrid(new string('2',Size));
            var bag=new Satchel(480);bag.Slots[0]=new StackSlot(83,1);
            int torch=Index(14,16),wall=torch+2;
            for(int i=0;i<=10;i++)if(i!=2)g.Stone[torch+i]=0;
            g.Torches.Add(torch,torch+Width);
            var light=new MineLighting(g);
            light.Visit(torch);
            Check(light.Field[wall]>0&&light.Sight[wall]>0&&light.Rind[wall]>0,"face missing");
            Check(light.Field[wall+1]==0&&light.Sight[wall+1]==0&&light.Rind[wall+1]==0,"sealed light leak");
            Check(light.Radius(torch)<3,"lamp across wall");
            Check(Sector(wall)!=Sector(torch)&&g.Hit(wall,bag,8,5,null)==2,"border excavation");
            light.Refresh(wall);light.Visit(torch,true);
            Check(light.Field[wall+1]==7&&light.Sight[wall+1]>0&&light.Radius(torch)>5,"new opening");
            Check((RockFace.Open(g,wall-Width)&4)!=0,"new ceiling");
            g.Stone[wall]=7;light.Refresh(wall);
            Check(light.Field[wall+1]==6,"crystal relayed a brighter source");
            light.Visit(Index(129,80));Check(light.Sight[torch]==0&&light.Rind[wall]==0,"stale distant mask");
        }
        static void Map(string text)
        {
            var g=new MineGrid(text);
            var sites=Landmark.Place(g);
            var occupied=new bool[Size];
            var types=new bool[Enum.GetValues(typeof(Relic)).Length];
            int over=-1,under=-1,side=-1,borders=0;
            foreach(var site in sites){
                types[(int)site.Kind]=true;
                Check(site.Fits(g,occupied,true),"overlap or missing support "+site.Kind);
                Check(!site.Fits(g,occupied),"duplicate "+site.Kind);
                int i=site.Cell,dir=site.Ceiling?1:-1;
                Check((site.SeatY-Y(i))*dir-8==site.Shape.Seat&&site.Shape.Seat>=1&&site.Shape.Seat<=4,"insert");
                for(int bit=0;bit<7;bit++){
                    if((site.Shape.Feet&(1<<bit))==0)continue;
                    int j=site.Foot(bit);
                    byte old=g.Stone[j];g.Stone[j]=0;
                    Check(!site.Supported(g),"unsupported "+site.Kind);
                    g.Stone[j]=old;
                    if(Sector(i)!=Sector(j))borders++;
                    if(old==8)continue;
                    if(site.Ceiling)over=j;else under=j;
                    if(bit!=3&&site.Shape.Height>=3)side=j;
                }
                for(int band=0;band<site.Shape.Height;band++)for(int bit=0;bit<7;bit++){
                    if((site.Shape.Band(band)&(1<<bit))==0)continue;
                    int j=site.Foot(bit)+dir*(band+1)*Width;
                    if(site.Kind==Relic.Column&&band==3){
                        byte old=g.Stone[j];g.Stone[j]=0;
                        Check(!site.Supported(g),"column cap");g.Stone[j]=old;continue;
                    }
                    Check(!g.Solid(j)&&occupied[j],"clearance");
                    g.Stone[j]=2;Check(!site.Fits(g),"opposite face");g.Stone[j]=0;
                }
            }
            Check(Array.IndexOf(types,false)<0&&over>=0&&under>=0&&side>=0&&borders>0,"missing fixtures");
            RockFace.Vertex(g,0,4,out int roof,out int soil);
            Check(roof==3&&soil==roof,"roof seam");
            RockFace.Vertex(g,0,10,out int floor,out soil);
            Check(floor==12&&floor==soil,"bank seam");
            var bag=new Satchel(480);bag.Slots[0]=new StackSlot(83,1);
            string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".sav");
            try {
                var journal=new ExpeditionSave(path);
                journal.Save(g,bag);
                foreach(int j in new[]{over,under,side}){
                    if(!g.Solid(j))continue;
                    Check(g.Hit(j,bag,10,5,null)>0&&!g.Solid(j),"support hit");
                    journal.Save(g,bag);
                }
                var back=new MineGrid(text);
                var copy=Landmark.Place(back);
                Check(new ExpeditionSave(path).Load(back,new Satchel(480)),"restore");
                Check(copy.Length==sites.Length,"changed layout");
                int lost=0;
                for(int k=0;k<sites.Length;k++){
                    Check(sites[k].Kind==copy[k].Kind&&sites[k].Cell==copy[k].Cell,"relocated");
                    Check(sites[k].Supported(g)==copy[k].Supported(back),"resurrected");
                    if(!copy[k].Supported(back))lost++;
                }
                Check(lost>=2,"ceiling or ground prop survived");
            }finally{if(File.Exists(path))File.Delete(path);}
        }
        public static void Run(string legacy,string current){Neighbors();Light();Map(legacy);Map(current);}
    }
}
