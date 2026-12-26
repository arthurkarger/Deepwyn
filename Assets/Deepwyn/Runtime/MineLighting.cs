using System;
using System.Collections.Generic;

namespace Deepwyn
{
    // A source reaches at most ten cells. Rebuild a padded rectangle so that
    // opening a wall also admits light from sources outside the edited chunk.
    public sealed class MineLighting
    {
        public readonly byte[] Field=new byte[MineGrid.Size];
        readonly Queue<int> queue=new(2048);
        readonly MineGrid grid;
        public MineLighting(MineGrid model,Landmark[] sites=null)
        {
            grid=model;
            if(sites!=null)foreach(var site in sites)if(site.Shines)luminous[site.Cell]=site;
            Refresh(-1);
        }
        // A cell carries irradiance in three spectral bands and the incident
        // direction for metal facets. Sight is a visibility limit, never a lamp.
        public struct Incident
        {
            public float Warm,Cold,Green,Horizontal,Vertical;
            public float Total=>Warm+Cold+Green;
            public float Specular(float nx,float ny)
            {
                float d=Math.Max(0,Horizontal*nx+Vertical*ny);
                return Math.Min(1,d*d*1.4f);
            }
            public static Incident Mix(Incident a,Incident b,float t)=>new Incident{
                Warm=a.Warm+t*(b.Warm-a.Warm),Cold=a.Cold+t*(b.Cold-a.Cold),
                Green=a.Green+t*(b.Green-a.Green),Horizontal=a.Horizontal+t*(b.Horizontal-a.Horizontal),
                Vertical=a.Vertical+t*(b.Vertical-a.Vertical)};
        }
        public readonly Incident[] Energy=new Incident[MineGrid.Size];
        // Only the cutaway rock can receive this penumbra. It never becomes
        // an emitter, changes sight, or contributes to characters behind a wall.
        public readonly Incident[] Bedding=new Incident[MineGrid.Size];
        readonly Incident[] bounce=new Incident[MineGrid.Size],scatter=new Incident[MineGrid.Size];
        public readonly float[] Ambient=new float[MineGrid.Size];
        readonly Dictionary<int,Landmark> luminous=new();
        readonly int[] frontier=new int[512],visited=new int[MineGrid.Size];
        readonly byte[] steps=new byte[MineGrid.Size];
        int stamp;
        int device;
        bool pendant;
        public int Portable {get;private set;}=-1;
        public bool Carry(int cell,int lamp,bool charm){
            int next=lamp==0&&!charm||grid.Solid(cell)?-1:cell;
            if(next==Portable&&device==lamp&&charm==pendant)return false;
            int before=Portable;Portable=next;device=lamp;pendant=charm;
            if(next>=0)Refresh(next);
            if(before>=0&&(next<0||Math.Abs(before%MineGrid.Width-next%MineGrid.Width)>5||
                Math.Abs(before/MineGrid.Width-next/MineGrid.Width)>5))Refresh(before);
            return true;
        }
        static float Ease(float value)
        {
            float t=Math.Max(0,Math.Min(1,value));return t*t*(3-2*t);
        }
        public static float BaseLight(float row)
        {
            // Below the mouth, relative to the daylight reference.
            return .15f-.08f*Ease((row-12)/23)-.05f*Ease((row-35)/27)-.015f*Ease((row-62)/22);
        }
        public float Sky(int i,float day)
        {
            int x=i%MineGrid.Width,y=i/MineGrid.Width;
            float mouth=(1-Ease(x/15f))*(1-Ease((y-12)/11f));
            return Ambient[i]+mouth*(.045f+.155f*day);
        }
        public Incident Sample(float px,float py)
        {
            float u=(px-MineGrid.Left)/16-.5f,v=(MineGrid.Top-py)/16-.5f;
            int x=(int)Math.Floor(u),y=(int)Math.Floor(v);
            int home=MineGrid.Cell(px,py);
            if(home<0)return default;
            // Do not borrow a lit wall's front surface on its far side.
            Incident At(int col,int row){
                int i=MineGrid.Index(col,row);
                if(i<0||grid.Solid(i)||col!=home%MineGrid.Width&&row!=home/MineGrid.Width&&
                    grid.Solid(MineGrid.Index(col,home/MineGrid.Width))&&grid.Solid(MineGrid.Index(home%MineGrid.Width,row)))
                    return Energy[home];
                return Energy[i];
            }
            return Incident.Mix(Incident.Mix(At(x,y),At(x+1,y),u-x),
                Incident.Mix(At(x,y+1),At(x+1,y+1),u-x),v-y);
        }
        // Short-range direct rays plus a faint bounce around corners. Each
        // source only visits its own footprint. A wall ends the flood.
        void Cast(int source,int band,int reach,float power,int x0,int y0,int x1,int y1)
        {
            int tail=1;frontier[0]=source;steps[source]=0;
            if(++stamp==int.MaxValue){Array.Clear(visited,0,visited.Length);stamp=1;}
            visited[source]=stamp;
            for(int h=0;h<tail;h++){
                int i=frontier[h],col=i%MineGrid.Width,row=i/MineGrid.Width;
                int dx=col-source%MineGrid.Width,dy=row-source/MineGrid.Width;
                int path=steps[i];
                if(col>=x0&&col<=x1&&row>=y0&&row<=y1){
                    float radius=(float)Math.Sqrt(dx*dx+dy*dy);
                    bool direct=path<=1||grid.Reach(MineGrid.X(source),MineGrid.Y(source),i,reach*16+1);
                    float d=direct?radius*.84f+path*.16f:path;
                    float value=power*(1-Ease(d/(band==1?Math.Min(4,reach)+.25f:reach+.25f)))*(direct?1:.085f);
                    int range=band==0?10:band==1?7:3;
                    if(range-path>Field[i])Field[i]=(byte)(range-path);
                    ref Incident e=ref Energy[i];
                    if(band==0)e.Warm=Math.Min(1.18f,e.Warm+value*(1-Math.Min(1,e.Warm)*.74f));
                    else if(band==1||band==3)e.Cold=Math.Max(e.Cold,value);
                    else e.Green=Math.Max(e.Green,value);
                    if(direct&&radius>0){
                        e.Horizontal-=dx*value/radius;
                        e.Vertical+=dy*value/radius;
                    }
                }
                if(path>=reach||i!=source&&grid.Solid(i))continue;
                foreach(int dir in MineGrid.Directions){
                    int j=MineGrid.Neighbor(i,dir);
                    if(j<0||visited[j]==stamp)continue;
                    visited[j]=stamp;steps[j]=(byte)(path+1);frontier[tail++]=j;
                }
            }
        }
        void Illuminate(int edit)
        {
            const int w=MineGrid.Width,h=MineGrid.Height;
            // A broken support can extinguish a lamp in the adjacent cell.
            int x0=edit<0?0:Math.Max(0,edit%w-12),x1=edit<0?w-1:Math.Min(w-1,edit%w+12);
            int y0=edit<0?0:Math.Max(0,edit/w-12),y1=edit<0?h-1:Math.Min(h-1,edit/w+12);
            for(int y=y0;y<=y1;y++){
                Array.Clear(Energy,y*w+x0,x1-x0+1);Array.Clear(Field,y*w+x0,x1-x0+1);
                for(int x=x0;x<=x1;x++){
                    int i=y*w+x,contacts=0;
                    foreach(int dir in MineGrid.Directions)if(grid.Solid(MineGrid.Neighbor(i,dir)))contacts++;
                    var zone=new Regions(x,y);
                    Ambient[i]=BaseLight(y)*(1-contacts*.056f)*(1+.06f*zone.Wet-.07f*zone.Mine+.025f*zone.Gems);
                }
            }
            for(int y=Math.Max(0,y0-11);y<=Math.Min(h-1,y1+11);y++)
            for(int x=Math.Max(0,x0-11);x<=Math.Min(w-1,x1+11);x++){
                int i=y*w+x;
                if(grid.Torches.ContainsKey(i)){
                    int id=grid.Reinforced.Contains(i)?90:10;
                    Cast(i,0,(int)Smithing.Radius(id),Smithing.Brightness(id),x0,y0,x1,y1);
                }
                if(i==Portable){
                    if(device!=0)Cast(i,device==93?3:0,(int)Math.Ceiling(Smithing.Radius(device)),Smithing.Brightness(device),x0,y0,x1,y1);
                    if(pendant)Cast(i,2,2,.23f,x0,y0,x1,y1);
                }
                if(grid.Stone[i]==7){
                    foreach(int dir in MineGrid.Directions){
                        int j=MineGrid.Neighbor(i,dir);
                        if(j<0||grid.Solid(j))continue;
                        Cast(i,1,6,.52f,x0,y0,x1,y1);break;
                    }
                }else if(luminous.TryGetValue(i,out var mark)&&mark.Supported(grid)){
                    bool living=mark.Kind==Relic.Grove||mark.Kind==Relic.Cap;
                    Cast(i,living?2:1,3,living?.27f:.36f,x0,y0,x1,y1);
                }
            }
            // Three Jacobi passes on solid cells only. Shrink the work rectangle
            // at each pass to keep its halo outside the affected output.
            const int spread=3;
            for(int n=1;n<=spread;n++){
                int pad=spread*2-n;
                // Intermediate passes extend into the halo. Never overwrite
                // neighbouring sectors with an unfinished first pass.
                var from=n==1?Energy:n==2?bounce:scatter;
                var into=n==1?bounce:n==2?scatter:Bedding;
                for(int y=Math.Max(0,y0-pad);y<=Math.Min(h-1,y1+pad);y++)
                for(int x=Math.Max(0,x0-pad);x<=Math.Min(w-1,x1+pad);x++){
                    int i=y*w+x;
                    if(!grid.Solid(i)){into[i]=default;continue;}
                    var face=Energy[i];
                    foreach(int dir in MineGrid.Directions){
                        int other=MineGrid.Neighbor(i,dir);
                        if(!grid.Solid(other))continue;
                        var d=from[other];
                        face.Warm=Math.Max(face.Warm,.49f*d.Warm);
                        face.Cold=Math.Max(face.Cold,.49f*d.Cold);
                        face.Green=Math.Max(face.Green,.49f*d.Green);
                    }
                    into[i]=face;
                }
            }
        }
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
        public void Refresh(int edit)=>Illuminate(edit);
    }
}
