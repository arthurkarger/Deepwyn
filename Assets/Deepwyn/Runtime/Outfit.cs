using System;
namespace Deepwyn
{
    public sealed partial class Satchel
    {
        // Equipped items live here, never as a second copy in the bag.
        public readonly int[] Worn={0,0,0,0,0,0,Smithing.Heirloom,0};
        public int Strikes;
        public int WeaponId=>Worn[6];
        public int BestPick{
            get {
                if(Smithing.IsPick(Equipped.id))return Selected;
                for(int id=83;id>=80;id--){int at=Locate(id);if(at>=0)return at;}
                return Locate(Pick);
            }
        }
        public bool Has(int id)=>Worn[4]==id||Worn[5]==id;
        public int Suit{
            get{
                if(Worn[0]==0)return -1;
                for(int i=1;i<4;i++)if(Worn[i]!=Worn[0]+i)return -1;
                return (Worn[0]-60)/4;
            }
        }
        public int Defense{
            get{
                int n=Suit switch{1=>1,2 or 4=>2,_=>0};
                foreach(int id in Worn)n+=Smithing.Defence(id);
                return n;
            }
        }
        public int Haste{
            get{
                int n=Suit==0||Suit==4?3:0;
                foreach(int id in Worn)n+=Smithing.Mobility(id);
                return n;
            }
        }
        public float Stability=>(Suit==3?.6f:1)*(Has(89)?.82f:1);
        public int Mitigate(int damage)=>Math.Max(1,(damage*40+20)/(40+Defense));
        public int CompareSlot(int id){
            int slot=Smithing.Slot(id);
            if(slot==4&&Worn[4]!=id&&(Worn[5]==id||Worn[4]!=0&&Worn[5]==0))return 5;
            return slot;
        }
        public bool Wear(int index){
            if((uint)index>=Slots.Length)return false;
            int id=Slots[index].id,slot=CompareSlot(id);
            if(slot<0||Worn[slot]==id||(slot==4||slot==5)&&Has(id))return false;
            Notify();int prior=Worn[slot];Worn[slot]=id;
            Slots[index]=prior==0?default:new StackSlot(prior,1);
            return true;
        }
        public bool Remove(int slot){
            if(slot<0||slot>=Worn.Length||slot==6||Worn[slot]==0||Add(Worn[slot],1)!=0)return false;
            Worn[slot]=0;return true;
        }
        public void Sort(){
            // Keep the five shortcuts pinned. Merge partial stacks before sorting.
            for(int i=5;i<Slots.Length;i++){
                for(int j=i+1;j<Slots.Length;j++){
                    if(Slots[j].id==0)continue;
                    if(Slots[i].id==Slots[j].id)Move(j,i);
                    else if(Slots[i].id==0||Slots[j].id<Slots[i].id)Move(j,i);
                }
            }
        }
        readonly StackSlot[] prior=new StackSlot[60];
        public bool Craft(Recipe recipe,int amount,bool inForge,out string message){
            message="Receita indisponível";
            if(recipe==null||amount<1||amount>99||!Smithing.Recipes.Contains(recipe))return false;
            if(!inForge&&recipe.Station!=Bench.Mochila){message="Visite a ferraria de Bento";return false;}
            foreach(var part in recipe.Cost)if(Count(part.id)<part.count*amount){
                message="Falta "+ItemInfo.All[part.id].Name;return false;
            }
            Array.Copy(Slots,prior,Slots.Length);
            foreach(var part in recipe.Cost){
                int left=part.count*amount;
                for(int i=Slots.Length-1;i>=0&&left>0;i--)if(Slots[i].id==part.id){
                    int n=Math.Min(left,Slots[i].count);Take(i,n);left-=n;
                }
            }
            int nout=recipe.Quantity*amount;
            if(Add(recipe.Output,nout)!=0){
                Array.Copy(prior,Slots,Slots.Length);
                message="Sem espaço na mochila";return false;
            }
            if(recipe.Output==Torch)Shop.CraftTorches(nout);
            foreach(var input in recipe.Cost)if(input.id==Torch)Shop.CraftTorches(-input.count*amount);
            message="+"+nout+" "+ItemInfo.All[recipe.Output].Name;return true;
        }
    }
}
