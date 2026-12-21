using System;
using System.IO;
using static Deepwyn.MineGrid;
namespace Deepwyn
{
    // A journal always replays against the exact rock it was cut from. Keep a
    // small immutable base beside the new journal. Old journals use their own text maps.
    public static class CaveWorld
    {
        public static bool Exists(string file)=>File.Exists(file)||File.Exists(file+".bak");
        public static MineGrid Open(string journal,int seed,out int selected)
        {
            string file=journal+".world";
            if(!File.Exists(file)){
                if(Exists(journal))throw new InvalidDataException("Missing cave base. Journal preserved.");
                int actual=seed==0?Guid.NewGuid().GetHashCode():seed;
                var created=new Karst(actual).Generate();
                using(var w=new BinaryWriter(File.Create(file+".tmp"))){
                    w.Write(0x44573141);w.Write(actual);w.Write(created.Stone);
                    w.Flush();((FileStream)w.BaseStream).Flush(true);
                }
                File.Move(file+".tmp",file);
            }
            using var r=new BinaryReader(File.OpenRead(file));
            if(r.BaseStream.Length!=8+Size||r.ReadInt32()!=0x44573141)throw new InvalidDataException("Invalid cave base");
            selected=r.ReadInt32();
            var g=new MineGrid(new string('0',Size));
            if(r.Read(g.Stone,0,Size)!=Size||Array.Exists(g.Stone,b=>b>8))
                throw new InvalidDataException("Corrupt rock data");
            return g;
        }
    }

    // All coordinates are existing 16-pixel cells, positive Y down. Only run at world creation.
    public sealed class Karst
    {
        readonly MineGrid map=new(new string('2',Size));
        readonly float[] density=new float[Size];
        readonly Regions[] zones=new Regions[Size];
        readonly bool[] path=new bool[Size],floor=new bool[Size];
        readonly int[] queue=new int[Size];
        readonly int seed;
        uint state;
        byte[] Rock=>map.Stone;
        public Karst(int seed){this.seed=seed;state=unchecked((uint)seed);}
        int Roll(int n){state=unchecked(state*1664525u+1013904223u);return (int)((state>>8)%(uint)n);}
        float Knot(int x,int y)
        {
            unchecked{
                uint v=(uint)seed+(uint)x*2654435761u+(uint)y*2246822519u;
                v^=v>>16;v*=0x7feb352d;v^=v>>15;v*=0x846ca68b;v^=v>>16;
                return (v&65535)/32768f-1;
            }
        }
        static float Blend(float a,float b,float u)=>a+(b-a)*u*u*(3-2*u);
        float Noise(float x,float y)
        {
            int u=(int)Math.Floor(x),v=(int)Math.Floor(y);
            float dx=x-u;
            return Blend(Blend(Knot(u,v),Knot(u+1,v),dx),Blend(Knot(u,v+1),Knot(u+1,v+1),dx),y-v);
        }
        static bool Inner(int x,int y)=>x>0&&x<Width-1&&y>0&&y<Height-1;
        void Mass()
        {
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
                int i=Index(x,y);
                float u=x+7*Noise(x/29f,y/18f),v=y+3*Noise(y/15f,x/21f);
                zones[i]=new Regions(x,y);
                density[i]=Noise(u/10,v/6)+.43f*Noise(u/4,v/3)+.15f*Noise(x*.78f,y*.59f);
                Rock[i]=(byte)(!Inner(x,y)?8:y<13+4*density[i]?1:2);
            }
            for(int y=4;y<10;y++)Rock[Index(0,y)]=0;
        }

        // Cut a tilted chamber with shoulders of differing thickness and occasional
        // blind alcoves. The protected spring line is applied after erosion.
        void Hollow(int x,int y,int w,int h,int tilt,bool blind=false)
        {
            for(int dx=-w-2;dx<=w+2;dx++)for(int dy=-h-3;dy<=h+3;dy++){
                int u=x+dx,v=y+dy;
                if(!Inner(u,v)||u<5||v<2||v>=93)continue;
                int i=Index(u,v);
                float a=dx/(float)w,b=(dy-a*tilt)/(float)h;
                var r=zones[i];
                float d=a*a+b*b;
                d+=r.Gems*.29f*(Math.Abs(a)+Math.Abs(b)-d);
                d-=r.Forest*.18f*(1-Math.Abs(b));
                d+=density[i]*(blind?.19f:.32f)*(1-.53f*r.Wet);
                if(d<1)Rock[i]=0;
            }
        }
        void Drift(int x,int y,int dx,int dy,int radius)
        {
            int n=Math.Max(Math.Abs(dx),Math.Abs(dy));
            for(int t=0;t<=n;t++){
                float f=(float)t/n;
                int a=x+(int)Math.Round(f*dx+Math.Sin(f*Math.PI)*Noise(x/5f,t*.17f)*1.8);
                int b=y+(int)Math.Round(f*dy+Math.Sin(f*Math.PI)*Noise(y/6f,t*.21f)*1.3);
                Hollow(a,b,radius,Math.Max(1,radius-1),0,true);
            }
        }
        // Four drainage levels. Their turns, gradients, pockets and old workings
        // vary with the seed. Adjacent turns have a two-cell step and free headroom.
        void Traverse(int level,int from,int to,int enter,int exit)
        {
            int step=to<from?-1:1,n=Math.Abs(to-from),prev=enter;
            int nextRoom=level==0?18:12+Roll(14);
            int nextFault=21+Roll(21);
            for(int t=0;t<=n;t++){
                int x=from+t*step,remain=n-t;
                float wave=Noise(x/24f,level+2.3f)*6.4f+Noise(x/7f,level+5.4f)*2.4f;
                float bed=level==0?Math.Min(22,10+t*.21f):level==1?39:level==2?60:84;
                var r=zones[Index(x,(int)bed)];
                float desired=bed+wave*(1-.72f*r.Mine)+density[Index(x,(int)bed)]*.82f;
                if(r.Mine>.65f&&x>42&&remain>20&&t>20)desired=21+(int)Math.Floor(Noise(x/27f,level)*1.9);
                // A level sink in the water table, reached along two worn banks.
                // The centre varies with the seed and the west bank rejoins the gallery.
                int sink=86+(int)(Knot(72,86)*4);
                if(level==1&&Math.Abs(x-sink)<16){
                    float bank=Math.Max(0,Math.Abs(x-sink)-5)/11f;
                    desired=Blend(42,desired,bank);
                }
                if(level==0&&x<32&&x>12)desired=15+(int)Math.Round(1.8*Noise(x/8f,1));
                if(t<16)desired=Blend(enter,desired,t/16f);
                if(remain<19)desired=Blend(exit,desired,remain/19f);
                int y=Math.Max(prev-1,Math.Min(prev+1,(int)Math.Round(desired)));
                y=Math.Max(exit-remain,Math.Min(exit+remain,y));
                if(level==0&&x<7)y=10;
                if(level>0&&t<=7)y=enter+Math.Min(2,(t+1)/2);
                if(level<3&&remain<=7)y=exit-Math.Min(2,remain/3);
                if(t==0)y=enter;
                prev=y;
                int i=Index(x,y);
                floor[i]=true;
                int clear=4+(int)Math.Max(0,1.4+2*density[i]+1.4*r.Forest);
                if(r.Mine>.62f)clear=5;
                if(t<8||remain<9)clear=4;
                if(x<6&&level==0)clear=6;
                for(int j=1;j<=clear&&y-j>=2;j++)Rock[i-j*Width]=0;
                for(int j=1;j<=4;j++)path[i-j*Width]=true;
                if(t==nextRoom&&remain>13){
                    int w=6+Roll(7),h=4+Roll(3)+(int)(2*r.Forest);
                    Hollow(x,y-h+1,w,h,Roll(7)-3);
                    if(r.Forest>.35f||r.Gems>.4f)Hollow(x+4,y-h-2,6,4,1);
                    nextRoom+=18+Roll(19);
                }
                if(t==nextFault&&remain>12){
                    Drift(x,y-3,Roll(15)-7,-6-Roll(8),1+Roll(2));
                    if(r.Wet>.35f||Roll(2)==0)Drift(x,y-7,step*(7+Roll(11)),-3,2);
                    nextFault+=26+Roll(24);
                }
            }
        }
        void Turn(int x,int y,int dir)
        {
            // The return jump uses an outcrop on the opposite wall. Leave
            // two cells clear for the shaft and a run-up on the outside bank.
            for(int u=1;u<=8;u++){
                int h=y+(u==1?5:u==2?4:2);
                for(int j=y-6;j<h;j++)path[Index(x+dir*u,j)]=true;
                floor[Index(x+dir*u,h)]=true;
            }
        }
        void Network()
        {
            int a=99+Roll(48),b=12+Roll(35),c=108+Roll(39);
            int k=24+Roll(5),m=44+Roll(5),n=67+Roll(5);
            Traverse(0,1,a,10,k);
            Traverse(1,a+2,b,k+4,m);
            Traverse(2,b-2,c,m+4,n);
            Traverse(3,c+2,8+Roll(17),n+4,82+Roll(6));
            // A small turning bay at each end of the descent.
            Hollow(a+4,k-2,4,4,-1);Hollow(b-4,m-2,4,4,1);Hollow(c+4,n-2,4,4,-1);
            Turn(a,k,1);Turn(b,m,-1);Turn(c,n,1);
            // Off-axis limbs branch from bends. They frequently leave a thin wall
            // to the next passage, a shortcut the player can break through.
            for(int j=0;j<3;j++){
                int sign=j==1?-1:1;
                int x=(j==0?a:j==1?b:c)+sign*5;
                int y=(j==0?k:j==1?m:n)-2;
                int end=sign<0?6+Roll(4):150+Roll(5);
                int rise=4+Roll(8);
                Drift(x,y,end-x,-rise,2+Roll(2));
                Hollow(end,y-rise,5+Roll(5),4+Roll(3),sign);
                if(Math.Abs(end-x)>17)Drift(end,y-rise,-sign*(9+Roll(14)),-7,2);
            }
            // Tributaries in the side walls. Cut a rising passage, a narrow
            // flue and a second sloping arm rather than a row of level rooms.
            int west=13+Roll(13);
            Drift(west,11,-4,9,2);
            Hollow(west-2,21,6,4,2);
            Drift(west,22,11,6,2);
            int spur=37+Roll(34);
            Drift(spur,78,8,-9,2);
            Hollow(spur+10,68,5,5,-2);
            Drift(spur+10,68,10+Roll(11),-3,2);
            // Outlying faults and chambers remain discoverable by tunnelling.
            for(int j=0;j<26;j++){
                int x=9+Roll(145),y=6+Roll(85);
                if(map.Solid(Index(x,y)))Hollow(x,y,2+Roll(5),2+Roll(3),Roll(5)-2,true);
            }
        }
        void Erode()
        {
            var next=(byte[])Rock.Clone();
            for(int y=2;y<Height-2;y++)for(int x=6;x<Width-2;x++){
                int i=Index(x,y),count=0;
                for(int v=-1;v<=1;v++)for(int u=-1;u<=1;u++)if(map.Solid(i+v*Width+u))count++;
                if(count<=3)next[i]=0;
                if(count>=7)next[i]=(byte)(y<12?1:2);
            }
            for(int i=0;i<Size;i++){
                if(path[i])Rock[i]=0;
                else if(floor[i])Rock[i]=(byte)(i/Width<14?1:2);
                else Rock[i]=next[i];
            }
            // Preserve the connected spine between galleries. Thin freestanding
            // strips below rooms are filled back into the parent bed.
            for(int x=1;x<Width-1;x++)for(int y=1;y<Height-5;y++){
                int i=Index(x,y);
                if(!floor[i])continue;
                int apron=3+(int)Math.Round(1.25*density[i]);
                for(int v=1;v<=apron&&y+v<Height-1;v++){
                    if(path[i+v*Width])break;
                    Rock[i+v*Width]=(byte)(y+v<14?1:2);
                }
            }
            // Flood rock from the rim, not from the air. No unsupported islands.
            var seen=new bool[Size];int tail=1;seen[0]=true;
            for(int head=0;head<tail;head++)foreach(int step in Directions){
                int j=Neighbor(queue[head],step);
                if(j>=0&&!seen[j]&&map.Solid(j)){seen[j]=true;queue[tail++]=j;}
            }
            for(int i=0;i<Size;i++)if(!seen[i])Rock[i]=0;
        }
        void Ore()
        {
            // Coal, copper, iron, gold and quartz. Branching short veins follow
            // the density field. Only replace intact, mineable host rock.
            int[] count={65,55,46,26,17},top={6,9,22,55,48},bottom={36,54,78,94,94};
            for(int t=0;t<5;t++)for(int v=0;v<count[t];v++){
                int x=8+Roll(150),y=top[t]+Roll(bottom[t]-top[t]),d=Roll(2)*2-1;
                if(t==4&&zones[Index(x,y)].Gems<.22f){y=80+Roll(13);}
                int length=3+Roll(6)-(t>=3?1:0);
                for(int k=0;k<length&&Inner(x,y);k++){
                    int i=Index(x,y);
                    if(Rock[i]==1||Rock[i]==2)Rock[i]=(byte)(t+3);
                    if(k%3==1&&Rock[i+Width]==2)Rock[i+Width]=(byte)(t+3);
                    if(Roll(4)!=0)x+=d;
                    y+=Roll(3)-1;
                }
            }
        }
        // Validate clear headroom and a supporting floor on the way back, too.
        public static int Reachable(MineGrid g,out int biomes)
        {
            var seen=new bool[Size];var q=new int[Size];int n=1;
            q[0]=Index(0,10);seen[q[0]]=true;biomes=0;
            for(int head=0;head<n;head++){
                int at=q[head],x=at%Width,y=at/Width;var r=new Regions(x,y);
                if(r.Rock>.55f)biomes|=16;
                for(int k=0;k<4;k++)if(r.Channel(k)>.55f)biomes|=1<<k;
                for(int sign=-1;sign<=1;sign+=2)for(int distance=1;distance<=3;distance++)for(int d=-2;d<=2;d++){
                    int j=Index(x+sign*distance,y+d);
                    if(j<0||seen[j]||!g.Solid(j))continue;
                    bool free=true;
                    for(int h=Math.Min(y,y+d)-2;h<Math.Max(y,y+d);h++){
                        if(h<y&&g.Solid(Index(x,h))||h<y+d&&g.Solid(Index(x+sign*distance,h)))free=false;
                    }
                    for(int v=1;v<distance;v++)for(int h=Math.Min(y,y+d)-3;h<Math.Min(y,y+d);h++)
                        if(g.Solid(Index(x+sign*v,h)))free=false;
                    if(free){seen[j]=true;q[n++]=j;}
                }
            }
            return n;
        }
        MineGrid generated;
        public MineGrid Generate()
        {
            if(generated!=null)return generated;
            // Retry a different deterministic carving when the ground flood
            // takes out a return ledge. No validation runs during mining.
            for(int pass=0;pass<16;pass++){
                var candidate=pass==0?this:new Karst(unchecked(seed+pass*104729));
                candidate.Mass();candidate.Network();candidate.Erode();candidate.Ore();
                int count=Reachable(candidate.map,out int mask);
                if(mask==31&&count>375)return generated=candidate.map;
            }
            throw new InvalidDataException("No connected cave for seed "+seed);
        }
    }
}
