using static Deepwyn.MineGrid;

namespace Deepwyn
{
    // Positions are global. The vertex at a sector border belongs to the
    // sector below and to its right, even when the other views are unloaded.
    public static class RockFace
    {
        static readonly int[] Dx={0,1,0,-1,1,1,-1,-1};
        static readonly int[] Dy={-1,0,1,0,-1,1,1,-1};
        public static int Material(MineGrid g,int x,int y)
        {
            // One visual sample under the static overhang. No collision or ore changes.
            if(y==-1&&x>=-1&&x<Width)return 1;
            if(x==-1&&y>=0&&y<Height)return y>=4&&y<10?0:y<16?1:2;
            int i=Index(x,y);
            if(i<0)return 0;
            return (y==0||x==0)&&g.Stone[i]==8&&y<16?1:g.Stone[i];
        }
        public static int Open(MineGrid grid,int i)
        {
            int mask=0;
            for(int k=0;k<8;k++)
                if(Material(grid,i%Width+Dx[k],i/Width+Dy[k])==0)mask|=1<<k;
            return mask;
        }
        public static void Vertex(MineGrid grid,int x,int y,out int mask,out int soil)
        {
            mask=soil=0;
            for(int k=0;k<4;k++){
                int m=Material(grid,x-1+(k&1),y-1+(k>>1));
                if(m>0)mask|=1<<k;
                if(m==1)soil|=1<<k;
            }
        }
    }
}
