using System;
using System.IO;
using System.Collections.Generic;
namespace Deepwyn
{
    public struct LooseItem
    {
        public int id,count,room;
        public float x,y;
    }
    public sealed class ExpeditionSave
    {
        // Append one coherent snapshot: avatar, bag, props and only the 16x16 sectors
        // touched since the last flush. A truncated last write is ignored on restart.
        const int Magic=0x44573301;
        readonly string path;
        long committed;
        readonly bool[] altered=new bool[MineGrid.Size/256];
        // Sector numbers are 0..59. The optional 255 tail belongs to the
        // same committed snapshot as the rewards, preventing double drops.
        public int Health=100;
        // Negative keys are surface patches with a game-time cooldown.
        // Nonnegative keys are unique spent salvage supports.
        public readonly Dictionary<int,float> Harvest=new();
        public float Journey;
        public bool Extended {get;private set;}
        static void ReadKit(BinaryReader r,Satchel bag,MineGrid grid,Dictionary<int,float> harvest){
            int count=r.ReadByte();
            for(int j=0;j<count;j++){
                int slot=r.ReadByte(),id=r.ReadByte(),qty=r.ReadByte();
                if(slot<20||slot>=bag.Slots.Length||id>=Smithing.Count||qty<1||qty>ItemInfo.All[id].Limit)
                    throw new InvalidDataException("Extra inventory");
                bag.Slots[slot]=new StackSlot(id,qty);
            }
            for(int j=0;j<bag.Worn.Length;j++){
                int id=r.ReadByte(),slot=Smithing.Slot(id);
                if(id==0?j==6:slot!=j&&!(slot==4&&j==5))throw new InvalidDataException("Equipment");
                bag.Worn[j]=id;
            }
            for(int j=r.ReadUInt16();j>0;j--)harvest.Add(r.ReadInt32(),r.ReadSingle());
            for(int j=r.ReadUInt16();j>0;j--){
                int cell=r.ReadUInt16();
                if(!grid.Torches.ContainsKey(cell))throw new InvalidDataException("Torch");
                grid.Reinforced.Add(cell);
            }
        }
        public readonly Dictionary<int,int> Wounds=new();
        public float X,Y;
        public int Room=-1;
        public readonly List<LooseItem> Loose=new();
        public ExpeditionSave(string file){path=file;}
        public bool Load(MineGrid grid,Satchel bag)
        {
            committed=0;
            if(!File.Exists(path)&&File.Exists(path+".bak"))File.Move(path+".bak",path);
            if(!File.Exists(path))return false;
            using var f=File.OpenRead(path);
            using var r=new BinaryReader(f);
            while(f.Length-f.Position>=12){
                if(r.ReadInt32()!=Magic)break;
                int n=r.ReadInt32();
                long start=f.Position,end=start+n;
                if(n<260||end+4>f.Length)break;
                f.Position=end;if(r.ReadInt32()!=~n)break;
                f.Position=start;
                Health=100;Wounds.Clear();bag.Shop.Reset();
                X=r.ReadSingle();Y=r.ReadSingle();Room=r.ReadInt32();bag.Selected=r.ReadInt32();
                Array.Clear(bag.Slots,0,bag.Slots.Length);
                Array.Clear(bag.Worn,0,bag.Worn.Length);bag.Worn[6]=Smithing.Heirloom;
                grid.Reinforced.Clear();Harvest.Clear();Journey=0;Extended=false;
                for(int i=0;i<20;i++){
                    bag.Slots[i]=new StackSlot(r.ReadInt32(),r.ReadInt32());
                    r.ReadInt32(); // retired durability field
                }
                grid.Torches.Clear();
                for(int k=r.ReadInt32();k>0;k--)grid.Torches.Add(r.ReadInt32(),r.ReadInt32());
                Loose.Clear();
                for(int k=r.ReadInt32();k>0;k--)Loose.Add(new LooseItem{id=r.ReadInt32(),count=r.ReadInt32(),room=r.ReadInt32(),x=r.ReadSingle(),y=r.ReadSingle()});
                bool shopRecord=false;
                while(f.Position<end){
                    int s=r.ReadByte();
                    if(s==253){bag.Shop.Read(r);shopRecord=true;continue;}
                    if(s==254){
                        Extended=true;Journey=r.ReadSingle();ReadKit(r,bag,grid,Harvest);continue;
                    }
                    if(s==255){
                        Health=r.ReadByte();Wounds.Clear();
                        int count=r.ReadUInt16();
                        if(Health<1||Health>100||f.Position+5*count!=end)throw new InvalidDataException("Creature record");
                        for(int i=0;i<count;i++)Wounds[r.ReadInt32()]=r.ReadByte();
                        break;
                    }
                    altered[s]=true;
                    int at=MineGrid.Start(s);
                    for(int j=0;j<16;j++,at+=MineGrid.Width){
                        if(r.Read(grid.Stone,at,16)!=16||r.Read(grid.Damage,at,16)!=16)throw new EndOfStreamException();
                    }
                }
                if(!shopRecord)bag.Shop.LegacyTorches();
                f.Position=committed=end+4;
            }
            return committed>0;
        }
        public void Save(MineGrid grid,Satchel bag)
        {
            bool compact=committed>1024*1024;
            string file=compact?path+".tmp":path;
            long size;
            using(var f=new FileStream(file,FileMode.OpenOrCreate,FileAccess.Write,FileShare.None))
            using(var w=new BinaryWriter(f)){
                f.SetLength(compact?0:committed);f.Position=f.Length;
                w.Write(Magic);w.Write(0);long start=f.Position;
                w.Write(X);w.Write(Y);w.Write(Room);w.Write(bag.Selected);
                for(int i=0;i<20;i++){var s=bag.Slots[i];w.Write(s.id);w.Write(s.count);w.Write(0);}
                w.Write(grid.Torches.Count);foreach(var t in grid.Torches){w.Write(t.Key);w.Write(t.Value);}
                w.Write(Loose.Count);foreach(var d in Loose){w.Write(d.id);w.Write(d.count);w.Write(d.room);w.Write(d.x);w.Write(d.y);}
                for(int s=0;s<grid.Dirty.Length;s++){
                    if(!grid.Dirty[s]&&!(compact&&altered[s]))continue;
                    altered[s]=true;w.Write((byte)s);
                    int at=MineGrid.Start(s);
                    for(int j=0;j<16;j++,at+=MineGrid.Width){w.Write(grid.Stone,at,16);w.Write(grid.Damage,at,16);}
                }
                w.Write((byte)254);w.Write(Journey);
                byte extra=0;
                for(int j=20;j<bag.Slots.Length;j++)if(bag.Slots[j].id>0)extra++;
                w.Write(extra);
                for(int j=20;j<bag.Slots.Length;j++){
                    var s=bag.Slots[j];if(s.id==0)continue;
                    w.Write((byte)j);w.Write((byte)s.id);w.Write((byte)s.count);
                }
                foreach(int id in bag.Worn)w.Write((byte)id);
                w.Write((ushort)Harvest.Count);foreach(var a in Harvest){w.Write(a.Key);w.Write(a.Value);}
                w.Write((ushort)grid.Reinforced.Count);foreach(int i in grid.Reinforced)w.Write((ushort)i);
                w.Write((byte)253);bag.Shop.Write(w);
                if(Health!=100||Wounds.Count!=0){
                    w.Write((byte)255);w.Write((byte)Health);w.Write((ushort)Wounds.Count);
                    foreach(var a in Wounds){w.Write(a.Key);w.Write((byte)a.Value);}
                }
                int n=(int)(f.Position-start);w.Write(~n);size=f.Position;
                f.Position=start-4;w.Write(n);w.Flush();f.Flush(true);
            }
            if(compact){
                string backup=path+".bak";
                if(File.Exists(backup))File.Delete(backup);
                File.Move(path,backup);
                try{File.Move(file,path);}catch{File.Move(backup,path);throw;}
            }
            committed=size;
            Array.Clear(grid.Dirty,0,grid.Dirty.Length);
        }
    }
}
