using System;
using System.Collections.Generic;

namespace Deepwyn
{
    // A source reaches at most ten cells. Rebuild a padded rectangle so that
    // opening a wall also admits light from sources outside the edited chunk.
    public sealed class MineLighting
    {
        public readonly byte[] Field=new byte[MineGrid.Size];
        readonly byte[] work=new byte[MineGrid.Size];
        readonly Queue<int> queue=new(1024);
        readonly MineGrid grid;
        public MineLighting(MineGrid model){grid=model;Refresh(-1);}
        public void Refresh(int edit)
        {
            int cx=edit%MineGrid.Width,cy=edit/MineGrid.Width;
            int radius=edit<0?MineGrid.Width:20;
            int left=Math.Max(0,cx-radius),right=Math.Min(MineGrid.Width-1,cx+radius);
            int up=Math.Max(0,cy-radius),down=Math.Min(MineGrid.Height-1,cy+radius);
            for(int y=up;y<=down;y++)for(int x=left;x<=right;x++){
                int i=MineGrid.Index(x,y);
                work[i]=(byte)(grid.Torches.ContainsKey(i)?10:grid.Stone[i]==7?7:x==0&&grid.Stone[i]==0?9:0);
                if(work[i]!=0)queue.Enqueue(i);
            }
            while(queue.Count>0){
                int i=queue.Dequeue();
                if(grid.Solid(i)&&grid.Stone[i]!=7)continue;
                foreach(int dir in MineGrid.Directions){
                    int j=MineGrid.Neighbor(i,dir);
                    if(j<0||j%MineGrid.Width<left||j%MineGrid.Width>right||j/MineGrid.Width<up||j/MineGrid.Width>down)continue;
                    int level=work[i]-1;
                    if(level<=work[j])continue;
                    work[j]=(byte)level;queue.Enqueue(j);
                }
            }
            int d=edit<0?radius:10;
            for(int y=Math.Max(up,cy-d);y<=Math.Min(down,cy+d);y++){
                int a=Math.Max(left,cx-d),b=Math.Min(right,cx+d);
                Array.Copy(work,MineGrid.Index(a,y),Field,MineGrid.Index(a,y),b-a+1);
            }
        }
    }
}
