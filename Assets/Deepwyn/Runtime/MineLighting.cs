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
        readonly Queue<int> queue=new(2048);
        readonly MineGrid grid;
        public MineLighting(MineGrid model){grid=model;Refresh(-1);}
        // Visibility travels through air only. Opaque faces receive a value but never
        // pass it on. Revisit this bounded area only on a cell change or a new opening.
        public readonly byte[] Sight=new byte[MineGrid.Size];
        // Rind carries no visibility or light. It only reveals sediment within
        // the first five layers of *solid* stone behind a visible face.
        public readonly byte[] Rind=new byte[MineGrid.Size];
        readonly Queue<int> faces=new(512);
        int origin=-2;
        public int Origin=>origin;
        public bool Visit(int cell,bool force=false)
        {
            if(!force&&cell==origin)return false;
            if(origin>=0){
                int x=origin%MineGrid.Width,y=origin/MineGrid.Width;
                int lo=Math.Max(x-35,0),hi=Math.Min(x+35,MineGrid.Width-1);
                for(int v=Math.Max(0,y-35);v<=Math.Min(y+35,MineGrid.Height-1);v++){
                    Array.Clear(Sight,MineGrid.Index(lo,v),hi-lo+1);
                    Array.Clear(Rind,MineGrid.Index(lo,v),hi-lo+1);
                }
            }
            origin=cell;
            if(cell<0)return true;
            Sight[cell]=31;queue.Enqueue(cell);
            while(queue.Count!=0){
                int i=queue.Dequeue();
                if(grid.Solid(i)){
                    if(Sight[i]>=5){Rind[i]=6;faces.Enqueue(i);}
                    continue;
                }
                if(Sight[i]<=1)continue;
                foreach(int step in MineGrid.Directions){
                    int j=MineGrid.Neighbor(i,step);
                    if(j<0||Sight[j]!=0)continue;
                    Sight[j]=(byte)(Sight[i]-1);queue.Enqueue(j);
                }
            }
            while(faces.Count>0){
                int i=faces.Dequeue();
                if(Rind[i]<2)continue;
                foreach(int step in MineGrid.Directions){
                    int j=MineGrid.Neighbor(i,step);
                    if(!grid.Solid(j)||Rind[j]!=0)continue;
                    Rind[j]=(byte)(Rind[i]-1);faces.Enqueue(j);
                }
            }
            return true;
        }
        // Restrict the visible light disc to its own chamber. The softer
        // propagated field beyond it follows open routes around corners.
        public float Radius(int i)
        {
            float r=6.3f;
            for(int dy=-7;dy<=7;dy++)for(int dx=-7;dx<=7;dx++){
                int square=dx*dx+dy*dy;
                if(square<2||square>(r+1)*(r+1))continue;
                int j=MineGrid.Index(i%MineGrid.Width+dx,i/MineGrid.Width+dy);
                if(j<0||grid.Solid(j)||grid.Reach(MineGrid.X(i),MineGrid.Y(i),j,180))continue;
                r=Math.Min(r,Math.Max(.7f,(float)Math.Sqrt(square)-.75f));
            }
            return r;
        }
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
                    // A crystal emits its own light, but cannot relay a stronger torch through rock.
                    int level=(grid.Solid(i)?7:work[i])-1;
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
