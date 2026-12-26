using UnityEngine;
namespace Deepwyn
{
    public sealed partial class SatchelHud
    {
        readonly Texture2D ledger=Resources.Load<Texture2D>(Art+"SForge"),goods=Resources.Load<Texture2D>(Art+"SItems"),portrait=Resources.Load<Texture2D>(Art+"Explorer");
        readonly Texture2D[] overlay=new Texture2D[5];
        readonly Recipe[] choices=new Recipe[20];
        static readonly string[] tabs={"Mochila","Traje","Criar","Ferraria"};
        static readonly string[] sections=System.Enum.GetNames(typeof(Bench));
        static readonly Color[] ink={new(.82f,.81f,.74f),new(.62f,.86f,.5f),new(.49f,.76f,1),new(.85f,.62f,.98f),gold,new(1,.51f,.39f)};
        int tab,page,section,choice,length,batch;
        bool stale=true,enough;
        string readout,totalGear,yieldText,details;
        readonly string[] needed=new string[4];
        readonly Color[] status=new Color[4];
        static readonly string[] grades=System.Enum.GetNames(typeof(Grade));
        bool forge;
        public bool AtForge=>Open&&forge&&world.Room==2;
        Rect Tab(int i)=>Panel(10+52*i,7,50,16);
        Rect Page(int i)=>Panel(11+17*i,139,16,15);
        Rect Part(int i)=>Panel(10+i/4*69,29+i%4*30,67,28);
        Rect Category(int i)=>Panel(9,26+12.4f*(i-1),49,12.2f);
        Rect Design(int i)=>Panel(61+20.5f*(i%4),29+20.5f*(i/4),20,20);
        Rect Batch(int i)=>Panel(150+18*i,134,17,16);
        Rect Make=>Panel(204,134,31,16);
        void ArtIcon(Rect r,int i)=>GUI.DrawTextureWithTexCoords(r,goods,new Rect(i%12/12f,1-(i/12+1)/8f,1/12f,1/8f));
        public void OpenForge(){
            if(world.Room!=2)return;
            if(!Open)Toggle();
            forge=true;tab=3;Recipes(1);
        }
        void Recipes(int n){
            stale=true;section=n;length=choice=0;batch=1;
            foreach(var r in Smithing.Recipes)if((int)r.Station==n)choices[length++]=r;
        }
        void Activate(int id){
            stale=true;
            if(Smithing.Slot(id)>=0){
                if(!bag.Wear(focus)){Message("Já equipado");return;}
            }else if(id==Smithing.Salve){
                var hero=game.Fauna.Hero;
                if(hero.Down||hero.Health>=100){Message("Vida cheia");return;}
                hero.Health=Mathf.Min(100,hero.Health+30);bag.Take(focus,1);
            }else {focus=bag.Equip(focus);page=0;}
            game.Sound("shift");game.Flush();
        }
        bool TabHit(Vector2 p){
            stale=true;
            for(int i=0;i<(forge?4:3);i++)if(Tab(i).Contains(p)){
                tab=i;split=trash=false;if(i>=2)Recipes(i==2?0:1);
                game.Sound("shift");return true;
            }
            if(tab==0){
                if(Page(0).Contains(p)||Page(2).Contains(p)){
                    page=(page+(Page(0).Contains(p)?2:1))%3;
                    if(!split)focus=page*20;trash=false;
                }else if(Panel(63,139,28,15).Contains(p)){
                    bag.Sort();trash=split=false;game.Sound("shift");
                }else return false;
            }else if(tab==1){
                for(int i=0;i<8;i++)if(Part(i).Contains(p)&&bag.Worn[i]!=0){
                    if(bag.Remove(i)){game.Sound("shift");game.Flush();}
                    else Message(i==6?"Equipe outra arma na mochila":"Sem espaço");
                }
            }else{
                if(tab==3)for(int i=1;i<=10;i++)if(Category(i).Contains(p)){Recipes(i);return true;}
                for(int i=0;i<length;i++)if(Design(i).Contains(p)){choice=i;batch=1;game.Sound("shift");return true;}
                if(Batch(0).Contains(p))batch=Mathf.Max(1,batch-1);
                if(Batch(2).Contains(p))batch=Mathf.Min(99,batch+1);
                if(Make.Contains(p)){
                    if(bag.Craft(choices[choice],batch,AtForge,out string result)){
                        game.Sound(tab==3?"anvil":"shift");game.Flush();
                    }
                    Message(result);
                }
            }
            return true;
        }
        string Stats(int id){
            int index=bag.CompareSlot(id),old=index<0?0:bag.Worn[index];
            string Delta(int n)=>n==0?"":n>0?" (+"+n+")":" ("+n+")";
            if(Smithing.IsWeapon(id)){
                var w=Smithing.Weapons[id-39];
                return "Dano "+w.Damage+Delta(w.Damage-Smithing.Weapons[old-39].Damage)+" · Crít. "+w.Crit+"%\nAlc. "+w.Reach+" · Ritmo "+w.Speed.ToString("0.00");
            }
            if(Smithing.IsPick(id)){
                int pick=bag.BestPick;
                return "Força "+Smithing.Power(id)+Delta(Smithing.Power(id)-Smithing.Power(pick<0?9:bag.Slots[pick].id))+" · Grau "+Smithing.Tier(id);
            }
            if(index>=0&&index<4)return "Defesa "+Smithing.Defence(id)+Delta(Smithing.Defence(id)-Smithing.Defence(old))+"\nPasso "+Smithing.Mobility(id)+"%";
            if(index==4)return old==0?"Encaixe livre":"Troca "+ItemInfo.All[old].Name;
            if(index==7||Smithing.Torch(id))return "Raio "+Smithing.Radius(id).ToString("0.0")+" · Luz "+Mathf.RoundToInt(Smithing.Brightness(id)*100)+"%";
            return ItemInfo.All[id].Category;
        }
        void Info(int id,bool craft){
            if(id==0)return;
            var info=ItemInfo.All[id];var color=ink[(int)info.Rarity];
            Text(Panel(149,24,88,16),info.Name,7.6f*unit,color,TextAnchor.MiddleCenter,true);
            Text(Panel(149,40,88,8),grades[(int)info.Rarity],6*unit,color);
            Text(Panel(150,48,86,craft?20:21),split?"Escolha o destino da metade.":info.Description,6.45f*unit,paper,TextAnchor.MiddleCenter,true);
            if(stale){readout=Stats(id);stale=false;}
            Text(Panel(149,69,88,15),readout,6.15f*unit,gold,TextAnchor.MiddleCenter,true);
        }
        void DrawMenu(){
            for(int i=0;i<(forge?4:3);i++)Button(Tab(i),tabs[i],i==tab);
            if(!forge)Balance(167,7,50);
            Icon(Close,12);
            if(tab==1){DrawGear();return;}
            if(tab>=2){DrawPlans();return;}
            for(int i=20*page;i<20*(page+1);i++)Cell(Slot(i),i,i==focus);
            var s=bag.Slots[focus];Info(s.id,false);
            Button(Action(0),Smithing.Slot(s.id)>=0?"Equipar":s.id==37?"Usar":focus<5?"Selecionar":"Na barra",s.id>0);
            Button(Action(1),split?"Cancelar":"Dividir",s.count>1);
            Button(Action(2),trash?"Confirmar?":"Descartar",s.id!=9&&s.id!=39&&s.id!=0);
            Button(Page(0),"<");Text(Page(1),counts[page+1],8*unit,gold);Button(Page(2),">");
            Button(Panel(63,139,28,15),"Ordem");
            if(AtMine)Button(Return,"Retornar");
            if(mobile)Button(Vibrate,world.Settings.haptics?"Vibrar · Sim":"Vibrar · Não");
            if(dragging&&drag>=0)ArtIcon(new Rect(last.x-13*unit,last.y-13*unit,26*unit,26*unit),bag.Slots[drag].id);
        }
        void DrawGear(){
            Rect model=Panel(156,25,72,72);
            GUI.DrawTextureWithTexCoords(model,portrait,new Rect(0,6/7f,1/12f,1/7f));
            for(int i=0;i<8;i++){
                int id=bag.Worn[i];
                var r=Part(i);Rect box=new Rect(r.x,r.y,r.height*.89f,r.height*.89f);
                GUI.DrawTexture(box,slot);
                if(id>0)ArtIcon(Inset(box,.08f),id);
                Text(new Rect(box.xMax,r.y,41*unit,9*unit),Smithing.Slots[i],6.3f*unit,gold);
                Text(new Rect(box.xMax,r.y+9*unit,41*unit,18*unit),id==0?"—":ItemInfo.All[id].Name,6*unit,paper,TextAnchor.MiddleCenter,true);
                if(i>=4||id==0)continue;
                int t=(id-60)/4;
                overlay[t]??=Resources.Load<Texture2D>(Art+"SSuit"+t);
                GUI.DrawTextureWithTexCoords(model,overlay[t],new Rect(i/16f,52/53f,1/16f,1/53f));
            }
            if(stale){
                stale=false;
                var w=Smithing.Weapons[bag.WeaponId-39];
                totalGear="Defesa "+bag.Defense+" · Passo "+bag.Haste+"%\nDano "+w.Damage+" · Crít. "+(w.Crit+(bag.Has(85)?4:0))+"%\nFlechas "+bag.Count(36);
            }
            Text(Panel(149,96,88,35),totalGear,7*unit,paper);
            Text(Panel(149,131,88,18),bag.Suit<0?"Sem conjunto":Smithing.Bonuses[bag.Suit],6.5f*unit,gold);
            Text(Panel(10,146,132,8),"Toque na peça para guardar",6*unit,paper);
        }
        void DrawPlans(){
            if(tab==3){for(int i=1;i<=10;i++)Button(Category(i),sections[i],i==section);}
            else Text(Panel(10,26,48,65),"Ofício\nde campo\n\nPara fundir metais, fale com Bento na ferraria.",6.8f*unit,paper,TextAnchor.MiddleCenter,true);
            for(int i=0;i<length;i++){
                var rect=Design(i);GUI.DrawTexture(rect,slot);ArtIcon(Inset(rect,.09f),choices[i].Output);
                if(choice==i){GUI.color=gold;GUI.DrawTexture(new Rect(rect.x,rect.yMax-unit,rect.width,unit),Texture2D.whiteTexture);GUI.color=Color.white;}
            }
            var r=choices[choice];
            if(stale){
                yieldText="Produz × "+(r.Quantity*batch);
                int id=r.Output;
                if(Smithing.IsWeapon(id)){
                    var w=Smithing.Weapons[id-39];var prior=Smithing.Weapons[bag.WeaponId-39];
                    details="Alcance "+prior.Reach+" → "+w.Reach+"\nCrítico "+prior.Crit+" → "+w.Crit+"%\nRecuo "+w.Impact+" · "+w.Recovery.ToString("0.00")+" s";
                }else if(Smithing.IsPick(id))details="Tempo por golpe\n"+Mathf.RoundToInt(Smithing.MiningTime(id)*100)+"% do inicial";
                else if(Smithing.Slot(id)==7)details=bag.Worn[7]==0?"Luz de cintura":"Raio "+Smithing.Radius(bag.Worn[7])+" → "+Smithing.Radius(id);
                else details="Na mochila\n"+bag.Count(id);
                enough=true;
                for(int i=0;i<r.Cost.Length;i++){
                    int n=bag.Count(r.Cost[i].id),need=r.Cost[i].count*batch;
                    enough&=n>=need;status[i]=n<need?ink[5]:ink[1];needed[i]=n+"/"+need;
                }
            }
            Info(r.Output,true);
            if(length<=12){
                ArtIcon(Panel(60,97,22,22),r.Output);
                Text(Panel(83,91,61,36),details,6.1f*unit,paper,TextAnchor.MiddleCenter,true);
            }
            Text(Panel(61,135,81,14),yieldText,7.5f*unit,gold);
            int j=0;
            foreach(var part in r.Cost){
                var color=status[j];float y=85+12*j;
                ArtIcon(Panel(149,y,11,11),part.id);
                Text(Panel(161,y,51,12),ItemInfo.All[part.id].Name,5.55f*unit,color,TextAnchor.MiddleLeft,true);
                Text(Panel(211,y,25,12),needed[j++],6.2f*unit,color,TextAnchor.MiddleRight);
            }
            Button(Batch(0),"−");Text(Batch(1),counts[batch],8*unit,paper);Button(Batch(2),"+");Button(Make,"Fazer",enough);
        }
    }
}
