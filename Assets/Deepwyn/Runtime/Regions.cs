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
        Pool, Falls, Moss, Drip, Grove, Cap, Tendril, Prism, Teeth, Geode, Lip }
    public readonly struct Landmark
    {
        public readonly Relic Kind;
        public readonly int Cell,Support;
        public bool Ceiling=>Support<Cell;
        public bool Shines=>Kind==Relic.Prism||Kind==Relic.Grove||Kind==Relic.Geode||Kind==Relic.Cap;
        Landmark(Relic type,int index,int anchor){Kind=type;Cell=index;Support=anchor;}
        // Fit before journal deltas are loaded. An excavated footing must stay missing after reload.
        public static Landmark[] Place(MineGrid grid)
        {
            var sites=new List<Landmark>();
            void Set(Relic type,params int[] points)
            {
                int step=type==Relic.Root||type==Relic.Falls||type==Relic.Chain||type==Relic.Drip||
                    type==Relic.Tendril||type==Relic.Teeth?-Width:Width;
                for(int p=0;p<points.Length;p+=2){
                    int best=-1,score=int.MaxValue;
                    int high=type==Relic.Arch||type==Relic.Beam||type==Relic.Sealed||type==Relic.Falls?5:
                        type==Relic.Lip||type==Relic.Rail||type==Relic.Pool?1:3;
                    for(int dx=-2;dx<=2;dx++)for(int dy=-7;dy<=7;dy++){
                        int i=Index(points[p]+dx,points[p+1]+dy);
                        if(i<0||grid.Solid(i)||!grid.Solid(Neighbor(i,step)))continue;
                        int cost=Math.Abs(dx)*4+Math.Abs(dy)*2;
                        for(int j=1;j<high;j++)if(grid.Solid(i-j*step))cost+=13;
                        for(int j=-2;j<=2;j++)if(!grid.Solid(i+step+j))cost+=2;
                        foreach(var other in sites)if(other.Cell==i)cost+=100;
                        if(cost<score){score=cost;best=i;}
                    }
                    if(best>=0&&score<60)sites.Add(new Landmark(type,best,best+step));
                }
            }
            Set(Relic.Root,5,4,18,7,29,4,42,10,68,7,117,7,145,14,15,26);
            Set(Relic.Rift,9,9,22,13,36,14,46,18,88,20,104,19,62,36,51,44,82,62);
            Set(Relic.Scree,3,9,26,13,41,15,70,20,95,21,134,19,60,40,49,60,106,64,22,87);
            Set(Relic.Arch,30,14,58,22,116,20,20,36,53,41,92,44,139,40,36,58,83,68,39,84,74,89,140,89);
            Set(Relic.Beam,49,19,55,20,67,22,76,23,99,20,112,20,125,20,146,22,54,41);
            Set(Relic.Rail,46,19,52,20,59,22,65,22,80,23,94,20,107,20,118,20,130,20,141,22,57,41);
            Set(Relic.Cart,62,22,101,20,139,20,50,42);
            Set(Relic.Chain,44,12,57,11,72,7,86,15,106,12,120,7,133,13,150,19,49,34);
            Set(Relic.Sealed,69,12,82,22,122,13,151,22,64,38);
            Set(Relic.Axe,38,13,54,20,72,23,89,22,114,20,136,20,44,38,113,43,18,78);
            Set(Relic.Pool,17,36,29,36,58,42,85,43,94,45,112,42,138,41,145,42,99,62,23,57,132,64);
            Set(Relic.Falls,14,28,31,34,86,33,108,34,142,33,133,53,58,55);
            Set(Relic.Moss,11,35,23,36,34,36,52,42,78,42,90,43,107,42,130,42,147,41,29,56,43,57,120,63,145,66);
            Set(Relic.Drip,20,27,40,27,51,36,75,34,91,31,116,31,138,29,149,36,68,56);
            Set(Relic.Grove,15,55,35,57,43,57,119,63,133,65,148,64);
            Set(Relic.Cap,11,52,20,56,26,58,32,54,40,59,47,56,86,67,114,63,126,63,137,66,144,65,151,63);
            Set(Relic.Tendril,16,51,29,48,38,47,49,50,120,52,134,51,142,50,150,56);
            Set(Relic.Prism,56,63,73,64,90,65,16,86,32,85,54,89,76,90,92,87,121,86,135,89,150,87);
            Set(Relic.Teeth,57,56,83,55,102,59,25,74,43,79,62,79,80,78,102,80,127,76,140,78);
            Set(Relic.Geode,64,63,79,65,109,62,13,83,40,85,65,89,87,88,125,88,142,88);
            Set(Relic.Lip,12,10,33,13,56,21,78,22,108,20,147,22,25,37,66,41,96,44,121,40,23,56,39,59,71,65,129,63,36,86,81,89,139,88);
            return sites.ToArray();
        }
    }
}
