using System;
using System.Collections.Generic;
using static Deepwyn.MineGrid;

namespace Deepwyn
{
    // Soft, overlapping basins measured in cells. No change to the authored excavation maps.
    public readonly struct Regions
    {
        public readonly float Mine,Wet,Forest,Gems;
        public float Rock=>1-Mine-Wet-Forest-Gems;
        public float Channel(int n)=>n switch{0=>Mine,1=>Wet,2=>Forest,_=>Gems};
        public Regions(float x,float y)
        {
            // Distort the basins in world coordinates so passages cross at different depths.
            x+=1.45f*(float)Math.Sin(.17*y+.037*x);
            y+=1.18f*(float)Math.Sin(.14*x-.063*y);
            float Basin(float u,float v,float w,float h)
            {
                float a=(x-u)/w,b=(y-v)/h;
                float t=Math.Max(0,Math.Min(1,1.34f-a*a-b*b));
                return t*t*(3-2*t);
            }
            float mine=Math.Max(Basin(64,17,37,14),Basin(126,16,33,11));
            float wet=Math.Max(Basin(23,34,26,13),Math.Max(Basin(92,39,34,15),Basin(139,35,24,14)));
            float forest=Math.Max(Basin(32,54,32,15),Basin(136,59,25,16));
            float gems=Math.Max(Basin(66,64,28,13),Math.Max(Basin(58,85,68,19),Basin(136,85,45,16)));
            float total=Math.Max(1,mine+wet+forest+gems);
            Mine=mine/total;Wet=wet/total;Forest=forest/total;Gems=gems/total;
        }
        public static Regions Sample(float px,float py)=>new((px-Left)/16,(Top-py)/16);
    }
    public enum Relic { Root, Rift, Scree, Arch, Beam, Rail, Cart, Chain, Sealed, Axe,
        Pool, Falls, Moss, Drip, Grove, Cap, Tendril, Prism, Teeth, Geode, Lip,
        Stub, Dome, Flute, Broken, Cascade, Cluster, Column, Lichen, Boulder, Taproot, Ladder, Gravel }

    public readonly struct Footprint
    {
        public readonly int Seat,Feet;
        readonly int a,b,c,d,e;
        public Footprint(int seat,int feet,int a,int b,int c,int d,int e)
        {
            Seat=seat;Feet=feet;this.a=a;this.b=b;this.c=c;this.d=d;this.e=e;
        }
        public int Band(int n)=>n switch{0=>a,1=>b,2=>c,3=>d,_=>e};
        public int Height=>e!=0?5:d!=0?4:c!=0?3:b!=0?2:1;
    }

    public readonly struct Landmark
    {
        // Generated from every opaque pixel by Tools/Relics.cjs. Bit 3 is the pivot.
        static readonly Footprint[] Layout={
            // BEGIN FOOTPRINTS
            new(3, 28, 28, 127, 111, 103, 3),
            new(3, 62, 62, 30, 28, 0, 0),
            new(3, 62, 28, 0, 0, 0, 0),
            new(3, 119, 119, 119, 119, 63, 30),
            new(3, 55, 50, 50, 62, 127, 127),
            new(2, 62, 62, 0, 0, 0, 0),
            new(3, 60, 28, 28, 28, 0, 0),
            new(3, 14, 14, 14, 12, 4, 0),
            new(3, 62, 62, 62, 62, 56, 0),
            new(3, 28, 28, 24, 0, 0, 0),
            new(2, 62, 62, 0, 0, 0, 0),
            new(3, 28, 28, 28, 28, 24, 0),
            new(3, 28, 28, 28, 0, 0, 0),
            new(3, 28, 28, 12, 8, 8, 0),
            new(3, 28, 28, 62, 28, 24, 0),
            new(3, 28, 28, 28, 28, 0, 0),
            new(3, 28, 60, 124, 63, 59, 0),
            new(3, 28, 30, 28, 12, 0, 0),
            new(3, 28, 28, 4, 0, 0, 0),
            new(3, 28, 28, 12, 0, 0, 0),
            new(2, 60, 28, 0, 0, 0, 0),
            new(3, 28, 28, 0, 0, 0, 0),
            new(3, 28, 28, 8, 0, 0, 0),
            new(3, 28, 28, 24, 8, 0, 0),
            new(3, 28, 28, 8, 0, 0, 0),
            new(3, 28, 28, 28, 8, 0, 0),
            new(3, 28, 28, 0, 0, 0, 0),
            new(3, 28, 28, 24, 28, 28, 0),
            new(3, 28, 28, 8, 0, 0, 0),
            new(3, 28, 28, 8, 0, 0, 0),
            new(3, 28, 12, 28, 28, 0, 0),
            new(3, 28, 28, 28, 24, 0, 0),
            new(2, 28, 8, 0, 0, 0, 0),
            // END FOOTPRINTS
        };
        public readonly Relic Kind;
        public readonly int Cell,Support;
        public readonly bool Tarn;
        public int PoolRadius=>Tarn?4:2;
        public bool Ceiling=>Support<Cell;
        public bool Mirror=>(Cell*31+Cell/Width)%7<3;
        public Footprint Shape=>Layout[(int)Kind];
        public int SeatY=>Y(Cell)+(Ceiling?1:-1)*(8+Shape.Seat);
        public bool Shines=>Kind==Relic.Prism||Kind==Relic.Grove||Kind==Relic.Geode||Kind==Relic.Cap;
        Landmark(Relic type,int index,bool ceiling,bool tarn=false)
        {Tarn=tarn;Kind=type;Cell=index;Support=index+(ceiling?-Width:Width);}
        int Project(int bit,int band)=>Index(Cell%Width+(bit-3)*(Mirror?-1:1),Cell/Width+(Ceiling?band:-band));
        public int Foot(int bit)=>Project(bit,-1);

        // Read the persistent grid, never the lifecycle of the renderer. A wide object
        // is removed intact if any of its load-bearing cells has been mined.
        public bool Supported(MineGrid grid)
        {
            if(grid.Solid(Cell)||!grid.Solid(Support))return false;
            if(Tarn)for(int dx=-4;dx<=4;dx++)
                if(!grid.Solid(Index(Cell%Width+dx,Cell/Width+1)))return false;
            int feet=Shape.Feet;
            for(int k=0;k<7;k++)if((feet&(1<<k))!=0&&!grid.Solid(Foot(k)))return false;
            if(Kind==Relic.Column)
                for(int k=2;k<=4;k++)if(!grid.Solid(Project(k,3)))return false;
            if((Kind==Relic.Prism||Kind==Relic.Teeth||Kind==Relic.Geode)&&grid.Stone[Support]==1)return false;
            return true;
        }
        public bool Fits(MineGrid grid,bool[] taken=null,bool reserve=false)
        {
            if(!Supported(grid))return false;
            if(Tarn){
                for(int dx=-4;dx<=4;dx++){
                    int j=Cell+dx;
                    if(grid.Solid(j)||(taken!=null&&taken[j]))return false;
                }
                if(reserve&&taken!=null)for(int dx=-4;dx<=4;dx++)taken[Cell+dx]=true;
                return true;
            }
            int high=Kind==Relic.Column?3:Shape.Height;
            for(int band=0;band<high;band++){
                int mask=Shape.Band(band);
                for(int bit=0;bit<7;bit++)if((mask&(1<<bit))!=0){
                    int at=Project(bit,band);
                    if(at<0||grid.Solid(at))return false;
                    if(taken==null)continue;
                    if(taken[at])return false;
                    if(reserve)taken[at]=true;
                }
            }
            return true;
        }
        // Fit against the original authored map before loading deltas. Never relocate
        // an invalidated prop to the floor below when a journal is restored.
        public static Landmark[] Place(MineGrid grid,bool generated=false)
        {
            var sites=new List<Landmark>();
            var taken=new bool[Size];
            void Set(Relic type,params int[] points)
            {
                bool hanging=type is Relic.Root or Relic.Falls or Relic.Chain or Relic.Drip or
                    Relic.Tendril or Relic.Teeth or Relic.Stub or Relic.Flute or Relic.Taproot or Relic.Cascade;
                for(int p=0;p<points.Length;p+=2){
                    Landmark best=default;
                    int score=int.MaxValue;
                    int reach=type==Relic.Column?14:(int)type<21?7:4;
                    for(int dx=-reach;dx<=reach;dx++)for(int dy=-9;dy<=9;dy++){
                        int cost=Math.Abs(dx)*4+Math.Abs(dy)*3;
                        bool lake=generated&&type==Relic.Pool;
                        if(cost-(lake?19:0)>=score)continue;
                        int i=Index(points[p]+dx,points[p+1]+dy);
                        if(i<0||grid.Solid(i)||taken[i])continue;
                        var site=new Landmark(type,i,hanging);
                        if(!site.Fits(grid,taken))continue;
                        if(generated){
                            var z=new Regions(i%Width,i/Width);
                            float habitat=type switch{
                                Relic.Beam or Relic.Cart or Relic.Sealed or Relic.Chain or Relic.Axe or Relic.Rail or Relic.Ladder=>z.Mine,
                                Relic.Grove or Relic.Cap or Relic.Tendril=>z.Forest,
                                Relic.Teeth or Relic.Prism or Relic.Geode=>z.Gems,
                                Relic.Falls or Relic.Drip=>z.Wet,
                                Relic.Pool or Relic.Moss=>i/Width<17?z.Rock:Math.Max(z.Forest,z.Wet),
                                Relic.Root or Relic.Taproot=>i/Width<20?z.Rock:z.Forest,
                                _=>1
                            };
                            if(habitat<.12f)continue;
                            if((type==Relic.Beam||type==Relic.Cart)&&sites.Exists(s=>s.Kind==type&&Math.Abs(s.Cell%Width-i%Width)<11
                                &&Math.Abs(s.Cell/Width-i/Width)<7))continue;
                            if(type==Relic.Pool){
                                int l=Index(i%Width-3,i/Width+1),r=Index(i%Width+3,i/Width+1);
                                if(!grid.Solid(l)||!grid.Solid(r))continue;
                                if(grid.Solid(l-Width)||grid.Solid(r-Width))cost-=5;
                                var wide=new Landmark(type,i,false,true);
                                if(z.Wet>.5f&&wide.Fits(grid,taken)){site=wide;cost-=14;}
                            }
                            cost+=(int)(8*(1-habitat));
                        }
                        if(type==Relic.Beam&&!grid.Solid(Index(i%Width,i/Width-5)))cost+=12;
                        if(cost<score){best=site;score=cost;}
                    }
                    if(score==int.MaxValue)continue;
                    best.Fits(grid,taken,true);
                    sites.Add(best);
                }
            }
            if(generated){
                Set(Relic.Pool,88,41,25,38,110,38);
                Set(Relic.Root,19,5,33,6);
                Set(Relic.Moss,16,14,73,34,41,56);
                Set(Relic.Cart,62,20,122,20);
                Set(Relic.Cap,39,58,130,58);
            }
            Set(Relic.Column,97,65);
            Set(Relic.Beam,49,19,55,20,67,22,76,23,99,20,112,20,125,20,146,22,54,41);
            Set(Relic.Sealed,69,12,82,22,122,13,151,22,64,38);
            Set(Relic.Cart,62,22,101,20,139,20,50,42);
            Set(Relic.Ladder,44,14,105,18,125,17);
            Set(Relic.Falls,14,28,86,33,142,33,109,34);
            Set(Relic.Pool,17,36,29,36,58,42,85,43,94,45,112,42,138,41,145,42,99,62,23,57,132,64);
            Set(Relic.Rail,49,18,75,21,106,19,130,20,151,21,57,41);
            Set(Relic.Arch,30,14,58,22,116,20,20,36,53,41,92,44,139,40,36,58,83,68,39,84,74,89,140,89);
            Set(Relic.Taproot,2,4,12,6,23,7,38,8,67,10,100,16,30,29,40,45,117,52);
            Set(Relic.Boulder,3,9,20,13,45,15,76,20,126,17,55,40,83,39,69,62,90,65,38,86,132,88);
            Set(Relic.Chain,44,12,57,11,72,7,86,15,106,12,120,7,133,13,150,19,49,34);
            Set(Relic.Grove,15,55,35,57,43,57,119,63,133,65,148,64);
            Set(Relic.Root,5,4,18,7,29,4,42,10,68,7,117,7,145,14,15,26);
            Set(Relic.Moss,11,35,23,36,34,36,52,42,78,42,90,43,107,42,130,42,147,41,29,56,43,57,120,63,145,66);
            Set(Relic.Prism,56,63,73,64,90,65,16,86,32,85,54,89,76,90,92,87,121,86,135,89,150,87);
            Set(Relic.Tendril,16,51,29,48,38,47,49,50,120,52,134,51,142,50,150,56);
            Set(Relic.Rift,9,9,22,13,36,14,46,18,88,20,104,19,62,36,51,44,82,62);
            Set(Relic.Drip,20,27,40,27,51,36,75,34,91,31,116,31,138,29,149,36,68,56);
            Set(Relic.Cap,11,52,20,56,26,58,32,54,40,59,47,56,86,67,114,63,126,63,137,66,144,65,151,63);
            Set(Relic.Geode,64,63,79,65,109,62,13,83,40,85,65,89,87,88,125,88,142,88);
            Set(Relic.Lichen,3,9,14,11,26,12,40,15,95,19,15,35,38,55,23,57,121,61,141,66);
            Set(Relic.Teeth,57,56,83,55,102,59,25,74,43,79,62,79,80,78,102,80,127,76,140,78);
            Set(Relic.Axe,38,13,54,20,72,23,89,22,114,20,136,20,44,38,113,43,18,78);
            Set(Relic.Scree,3,9,26,13,41,15,70,20,95,21,134,19,60,40,49,60,106,64,22,87);
            Set(Relic.Broken,21,13,51,19,118,18,19,36,93,45,51,60,36,84);
            Set(Relic.Stub,9,4,24,8,40,12,86,16,93,31,15,52,63,56,74,78,97,82);
            Set(Relic.Lip,12,10,33,13,56,21,78,22,108,20,147,22,25,37,66,41,96,44,121,40,23,56,39,59,71,65,129,63,36,86,81,89,139,88);
            Set(Relic.Dome,5,9,19,13,87,21,39,37,79,43,68,63,113,66,105,81);
            Set(Relic.Flute,28,5,116,10,21,26,60,36,141,30,38,74,110,63);
            Set(Relic.Cascade,14,6,62,13,13,31,82,39,139,32,63,80,132,75);
            Set(Relic.Cluster,30,12,86,22,46,44,96,43,48,53,106,65,70,87);
            Set(Relic.Gravel,2,9,17,12,28,14,51,19,81,23,114,42,124,60,75,64,71,89);
            return sites.ToArray();
        }
    }
}
