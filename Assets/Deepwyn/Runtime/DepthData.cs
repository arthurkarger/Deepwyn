using System;
using System.Collections.Generic;
using System.IO;

namespace Deepwyn
{
    public readonly struct ItemInfo
    {
        public readonly string Name, Description, Category;
        public readonly int Resistance, Life, RequiredTool, Reward, Texture, Limit;
        public bool Solid=>Life>0;
        public ItemInfo(int id,string name,string note,int resistance=0,int life=0)
        {
            Name=name; Description=note; Resistance=resistance; Life=life; Texture=id;
            Category=id==9?"Ferramenta":id==10?"Iluminação":id==8?"Limite":"Recurso";
            RequiredTool=life>0?9:0; Reward=id>0&&id<8?id:0; Limit=id==9?1:99;
        }
        public static readonly ItemInfo[] All={
            new(0,"Vazio","Arraste um item até aqui."),
            new(1,"Terra","Solo solto das galerias rasas.",1,1),
            new(2,"Pedra","Rocha sedimentar do vale.",2,2),
            new(3,"Carvão","Veio escuro e quebradiço.",2,2),
            new(4,"Cobre","Metal de reflexos avermelhados.",3,3),
            new(5,"Ferro","Minério denso de brilho frio.",3,4),
            new(6,"Ouro","Metal raro das camadas profundas.",4,5),
            new(7,"Cristal","Fragmento de luz das cavidades.",4,6),
            new(8,"Rocha matriz","Limite da escavação.",255,255),
            new(9,"Picareta de ferro","Gasta pelo uso. Recupere na loja da família."),
            new(10,"Tocha","Fixe sobre pedra ou terra. Toque novamente para retirar.")
        };
    }

    [Serializable] public struct StackSlot
    {
        public int id,count,wear;
        public StackSlot(int type,int n,int durability=0){id=type;count=n;wear=durability;}
        public ItemInfo Info=>ItemInfo.All[id];
    }

    public sealed class Satchel
    {
        public const int Pick=9,Torch=10;
        public readonly StackSlot[] Slots=new StackSlot[20];
        public int Selected;
        public StackSlot Equipped=>Slots[Selected];
        public Satchel(int durability)
        {
            Slots[0]=new StackSlot(Pick,1,durability); Slots[1]=new StackSlot(Torch,30);
        }
        public int Count(int type)
        {
            int n=0;
            foreach(var s in Slots)if(s.id==type)n+=s.count;
            return n;
        }
        public int Locate(int type)
        {
            if(Equipped.id==type)return Selected;
            for(int i=0;i<Slots.Length;i++)if(Slots[i].id==type)return i;
            return -1;
        }
        // Callers keep any remainder. An overflowing stack is never silently consumed.
        public int Add(int type,int count,int wear=0)
        {
            if(type<=0||type==8||type>=ItemInfo.All.Length)return count;
            for(int pass=0;pass<2;pass++)
                for(int i=0;i<Slots.Length&&count>0;i++){
                    ref var s=ref Slots[i];
                    if(pass==0?s.id!=type:s.id!=0)continue;
                    int n=Math.Min(count,ItemInfo.All[type].Limit-s.count);
                    if(n<=0)continue;
                    s=new StackSlot(type,s.count+n,wear);count-=n;
                }
            return count;
        }
        public void Take(int index,int n)
        {
            ref var s=ref Slots[index];s.count-=n;if(s.count<=0)s=default;
        }
        public bool Move(int from,int to,bool split=false)
        {
            if(from==to||from<0||to<0||from>=20||to>=20)return false;
            var a=Slots[from];var b=Slots[to];
            if(a.id==0||(split&&a.count<2))return false;
            if(b.id!=0&&a.id!=b.id){
                if(split)return false;
                Slots[from]=b;Slots[to]=a;return true;
            }
            int n=Math.Min(split?a.count/2:a.count,a.Info.Limit-b.count);
            if(n<=0)return false;
            Slots[to]=new StackSlot(a.id,b.count+n,a.wear);Take(from,n);return true;
        }
        public int Equip(int index)
        {
            if(index>=5)Move(index,Selected);
            else Selected=index;
            return Selected;
        }
        public bool Service(int max)
        {
            int slot=Locate(Pick);
            if(slot>=0)Slots[slot].wear=max;
            int need=Math.Max(0,30-Count(Torch));
            return Add(Torch,need)==0;
        }
    }

    public sealed class MineGrid
    {
        public const int Width=160,Height=96,Size=Width*Height,Left=2112,Top=132,Right=Left+16*Width,Bottom=Top-16*Height;
        public readonly byte[] Stone=new byte[Size],Damage=new byte[Size];
        public readonly bool[] Dirty=new bool[Size/256];
        public readonly Dictionary<int,int> Torches=new(); // open cell -> supporting solid cell
        public readonly static int[] Directions={Width,1,-1,-Width};
        public MineGrid(string text)
        {
            int index=0;
            foreach(char c in text)if(c>='0'&&c<='8')Stone[index++]=(byte)(c-'0');
            if(index!=Size)throw new InvalidDataException("Depths size");
        }
        public static int Index(int x,int y)=>x<0||x>=Width||y<0||y>=Height?-1:x+Width*y;
        public static int Cell(float x,float y)=>Index((int)Math.Floor((x-Left)/16),(int)Math.Floor((Top-y)/16));
        public static int X(int i)=>Left+8+i%Width*16;
        public static int Y(int i)=>Top-8-i/Width*16;
        public static int Sector(int i)=>i%Width/16+i/Width/16*(Width/16);
        public static int Start(int sector)=>sector%(Width/16)*16+sector/(Width/16)*Width*16;
        public static int Neighbor(int i,int dir)
        {
            if(i<0||dir==1&&i%Width==Width-1||dir==-1&&i%Width==0)return -1;
            int j=i+dir;return j>=0&&j<Size?j:-1;
        }
        public bool Solid(int i)=>i>=0&&i<Size&&Stone[i]!=0;
        public bool Reach(float ox,float oy,int i,float range)
        {
            if(i<0||i>=Size)return false;
            float dx=X(i)-ox,dy=Y(i)-oy;
            if(dx*dx+dy*dy>range*range)return false;
            int n=(int)Math.Ceiling(Math.Max(Math.Abs(dx),Math.Abs(dy))/2);
            for(int s=1;s<n;s++){
                float px=ox+dx*s/n,py=oy+dy*s/n;
                if((px-Left)%16==0&&(Top-py)%16==0)continue;
                int j=Cell(px,py);
                if(j!=i&&Solid(j))return false;
            }
            return true;
        }
        public int Support(int i)
        {
            if(i<0||Solid(i))return -1;
            foreach(int d in Directions){int j=Neighbor(i,d);if(Solid(j))return j;}
            return -1;
        }
        public bool SetTorch(int i,Satchel bag)
        {
            int support=Support(i),slot=bag.Locate(Satchel.Torch);
            if(slot<0||support<0||Torches.ContainsKey(i))return false;
            Torches.Add(i,support);bag.Take(slot,1);return true;
        }
        public bool CanHit(int i,Satchel bag,int strength)
        {
            if(!Solid(i)||Stone[i]==8)return false;
            var def=ItemInfo.All[Stone[i]];
            return def.RequiredTool==bag.Equipped.id&&bag.Equipped.wear>0&&strength>=def.Resistance;
        }
        // -1 = miss, 0 = struck, positive = exactly one drop.
        public int Hit(int i,Satchel bag,int power,int strength,Action<int> dislodged)
        {
            if(!CanHit(i,bag,strength)||power<=0)return -1;
            var def=ItemInfo.All[Stone[i]];
            bag.Slots[bag.Selected].wear--;
            Dirty[Sector(i)]=true;
            if(Damage[i]+power<def.Life){Damage[i]+=(byte)power;return 0;}
            Damage[i]=Stone[i]=0;
            foreach(int d in Directions){
                int j=Neighbor(i,d);
                if(Torches.TryGetValue(j,out int support)&&support==i){
                    Torches.Remove(j);dislodged?.Invoke(j);
                }
            }
            return def.Reward;
        }
    }
}
