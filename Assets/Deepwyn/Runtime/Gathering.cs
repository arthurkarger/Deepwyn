using System;
using System.Collections.Generic;
using static Deepwyn.MineGrid;
namespace Deepwyn
{
    public readonly struct Find
    {
        public readonly int X,Y,Kind,Key;
        public Find(int x,int y,int kind,int key){X=x;Y=y;Kind=kind;Key=key;}
        public bool Exists(MineGrid grid,ExpeditionSave save){
            if(Key>=0&&(grid.Solid(Key)||!grid.Solid(Key+Width)))return false;
            return !save.Harvest.TryGetValue(Key,out float until)||Key<0&&save.Journey>=until;
        }
        static readonly (int id,int n)[][] Returns={
            new[]{(13,3),(17,1)},new[]{(14,4)},new[]{(18,2),(14,2)},
            new[]{(13,3),(26,1),(15,1)},new[]{(13,2),(35,2)},new[]{(19,2)}
        };
        public bool Collect(MineGrid grid,ExpeditionSave save,Satchel bag){
            if(!Exists(grid,save))return false;
            if(!bag.PutBundle(Returns[Kind]))return false;
            save.Harvest[Key]=Key<0?save.Journey+150:-1;
            return true;
        }
        public int Main=>Returns[Kind][0].id;
        public int Units=>Returns[Kind][0].n;
        // Stable positions on the unmodified map. A missing floor never moves a
        // crate to another key or regenerates salvage after loading a journal.
        public static List<Find> Salvage(MineGrid grid,Landmark[] sites){
            var spots=new List<Find>();
            var occupied=new bool[Size];
            foreach(var l in sites)l.Fits(grid,occupied,true);
            bool Far(int i){
                foreach(var f in spots)if(Math.Abs(f.X-MineGrid.X(i))<92&&Math.Abs(f.Y-MineGrid.Y(i))<61)return false;
                return true;
            }
            foreach(var l in sites){
                bool grove=l.Kind==Relic.Grove||l.Kind==Relic.Cap;
                if(!grove&&l.Kind!=Relic.Cart&&l.Kind!=Relic.Beam&&l.Kind!=Relic.Rail&&l.Kind!=Relic.Axe)continue;
                for(int n=2;n<=11;n++){
                    int i=Index(l.Cell%Width+(n%2==0?1:-1)*(n/2),l.Cell/Width);
                    if(i<Width||occupied[i]||grid.Solid(i)||!grid.Solid(i+Width)||grid.Solid(i-Width)||!Far(i))continue;
                    spots.Add(new Find(MineGrid.X(i),MineGrid.Y(i)-9,grove?5:3+(i%2),i));
                    occupied[i]=true;break;
                }
            }
            return spots;
        }
    }
    public sealed partial class Satchel
    {
        internal bool PutBundle((int id,int n)[] parts){
            Array.Copy(Slots,prior,Slots.Length);
            foreach(var p in parts)if(Add(p.id,p.n)!=0){Array.Copy(prior,Slots,Slots.Length);return false;}
            return true;
        }
    }
}
