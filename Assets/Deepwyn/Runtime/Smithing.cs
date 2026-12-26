using System;
using System.Collections.Generic;

namespace Deepwyn
{
    public enum Grade { Comum, Incomum, Raro, Épico, Lendário, Mítico }
    public enum Bench { Mochila, Fundição, Espadas, Adagas, Machados, Lanças, Arcos, Armaduras, Ferramentas, Acessórios, Iluminação }
    public enum Style { Sword, Knife, Axe, Spear, Bow }
    public readonly struct Weapon
    {
        public readonly Style Style;
        public readonly int Damage,Reach,Crit,Impact;
        public readonly float Speed,Recovery;
        public Weapon(Style style,int damage,int reach,float speed,float recover,int critical,int impact){
            Style=style;Damage=damage;Reach=reach;Speed=speed;Recovery=recover;Crit=critical;Impact=impact;
        }
    }
    public sealed class Recipe
    {
        public readonly int Output,Quantity;
        public readonly string Key;
        public readonly Bench Station;
        public readonly (int id,int count)[] Cost;
        public Recipe(int output,int n,Bench station,params (int,int)[] cost){
            Output=output;Quantity=n;Station=station;Cost=cost;Key="smith-"+output;
        }
        public int Fee=>0;
    }
    public static class Smithing
    {
        public const int Silver=11,Mithril=12,Wood=13,Fibre=14,Hide=15,Clay=16,Resin=17,Herb=18,
            Mushroom=19,Bone=20,Fang=21,Claw=22,Shell=23,Essence=24,Board=25,Rope=26,Cloth=27,
            Leather=28,CopperBar=29,IronBar=30,SilverBar=31,GoldBar=32,Steel=33,MithrilBar=34,
            Parts=35,Arrow=36,Salve=37,Oil=38,Heirloom=39,FirstWeapon=40,FirstSuit=60,
            FirstPick=80,FirstCharm=84,StrongTorch=90,OilLamp=91,MetalLamp=92,Beacon=93,Count=94;
        public static readonly string[] Metals={"cobre","ferro","aço","mithril"};
        public static readonly string[] Slots={"Cabeça","Tronco","Pernas","Pés","Acessório I","Acessório II","Arma","Luz"};
        public static readonly string[] Bonuses={"Passo leve +3%","Guarda +1","Guarda +2","Impacto −40%","Guarda +2 · Passo +3%"};
        public static readonly int[] Stock={Wood,Clay,Fibre,Resin};
        public static readonly int[] Trophy={Shell,Fang,Parts,Bone,Hide,Hide,Mushroom,Claw,Essence,Essence};
        public static readonly Weapon[] Weapons=new Weapon[21];
        public static readonly List<Recipe> Recipes=new();
        public static readonly ItemInfo[] Items=Build();
        public static bool IsPick(int id)=>id==9||id>=80&&id<=83;
        public static int Tier(int id)=>id==9?0:id>=80&&id<=83?id-79:-1;
        public static int Power(int id)=>Tier(id) switch{1=>2,2=>2,3=>3,4=>5,_=>1};
        public static float MiningTime(int id)=>1-.106f*Math.Max(0,Tier(id));
        public static int Required(int ore)=>ore switch{5=>1,6 or 7 or 11=>2,12=>3,_=>0};
        public static bool IsWeapon(int id)=>id>=39&&id<60;
        public static bool Torch(int id)=>id==10||id==90;
        public static int Slot(int id)=>id switch{
            >=60 and <80=>(id-60)%4,>=84 and <90=>4,>=39 and <60=>6,>=91 and <=93=>7,_=>-1};
        public static int Defence(int id){
            if(id==86)return 2;
            if(id==84)return 1;
            if(id<60||id>=80)return 0;
            int n=(id-60)/4;
            return (n==0?1:n==1?2:n==2?3:n==3?5:7)+(n>1&&(id%4==1||id%4==2)?1:0);
        }
        public static int Mobility(int id)=>id switch{
            >=60 and <64=>id%2==0?2:3,64 or 67=>-1,>=68 and <72=>id==69?-2:-1,
            >=72 and <76=>id%2==0?-2:-3,>=76 and <80=>id==79?2:1,87=>6,_=>0};
        public static float Radius(int id)=>id switch{90=>11,91=>3.8f,92=>5.1f,93=>6.5f,10=>9,_=>0};
        public static float Brightness(int id)=>id switch{90=>1.17f,91=>.48f,92=>.65f,93=>.82f,10=>1.06f,_=>0};
        static ItemInfo[] Build()
        {
            var a=new ItemInfo[Count];
            void I(int id,string name,string desc,string category="Natural",int rarity=0,int value=1,int strength=0,int life=0)
                =>a[id]=new ItemInfo(id,name,desc,category,(Grade)rarity,value,strength,life);
            void R(int id,int n,Bench b,params (int,int)[] cost)=>Recipes.Add(new Recipe(id,n,b,cost));
            I(0,"Vazio","Arraste um item até aqui.","",0,0);
            I(1,"Terra","Solo úmido. Peneire para obter argila.","Natural",0,1,1,1);
            I(2,"Pedra","Lasque para talhar pontas de flecha.","Natural",0,1,2,2);
            I(3,"Carvão","Alimenta tochas e a fornalha.","Minério",0,2,2,2);
            I(4,"Cobre","Sob o verde há metal avermelhado.","Minério",0,3,3,3);
            I(5,"Ferro","Exige picareta de cobre.","Minério",1,5,3,4);
            I(6,"Ouro","Veios profundos para ourivesaria.","Minério",2,12,4,5);
            I(7,"Cristal","Concentra a luz da galeria.","Minério",2,13,4,6);
            I(8,"Rocha matriz","Limite da escavação.","Limite",0,0,255,255);
            I(9,"Picareta antiga","O cabo de seu pai ainda tem marcas de fuligem.","Ferramenta",0,0);
            I(10,"Tocha","Fixe em pedra ou terra. Toque para retirar.","Iluminação");
            I(11,"Prata","Metal claro. Exige picareta de ferro.","Minério",1,9,4,5);
            I(12,"Mithril","Veio profundo. Exige picareta de aço.","Minério",3,22,4,8);
            string[] names={"Madeira","Fibras vegetais","Couro","Argila","Resina","Erva medicinal","Cogumelo","Ossos","Presas","Garras","Carapaça","Essência subterrânea",
                "Madeira preparada","Corda","Tecido","Couro tratado","Lingote de cobre","Lingote de ferro","Lingote de prata","Lingote de ouro","Lingote de aço","Lingote de mithril","Componentes","Flecha simples","Bálsamo","Óleo de resina"};
            string[] notes={"Galho seco para cabos, arcos e fogo.","Torça em corda ou teça na ferraria.","Pele de criaturas. Trate com resina.","Veda a cuba de óleo.","Cola natural de madeira caída.","Misture com cogumelos para curar feridas.","Espécie medicinal das galerias.","O miolo rígido reforça amuletos.","Dentes finos para joalheria.","Curvatura ideal para o talismã.","Placas resistentes a impacto.","Luz retida em restos de cristal.",
                "Cerne seco, próprio para arcos.","Fibra torcida para arcos e amarrações.","Forro de couro e placas.","Flexível mesmo depois de molhado.","Metal macio para a primeira forja.","Base de ferramentas e aço.","Metal frio para anéis.","Ouro para engastes delicados.","Ferro temperado em carvão.","Liga rara das galerias profundas.","Pregos e rebites de oficina.","Munição para qualquer arco.","Use na mochila para recuperar 30 de vida.","Combustível selado para lanternas."};
            for(int i=13;i<=38;i++)I(i,names[i-13],notes[i-13],i<=19?"Natural":i<=24?"Criatura":i>=29&&i<=34?"Lingote":i==36||i==37?"Consumível":"Processado",
                i==24||i==34?3:i==32||i==33?2:i>=20&&i!=36?1:0,i==34?52:i>=29&&i<=33?14:3);
            R(10,5,Bench.Mochila,(Wood,1),(3,1));R(Rope,2,Bench.Mochila,(Fibre,2));
            R(Arrow,10,Bench.Mochila,(Wood,2),(2,1));R(Board,2,Bench.Mochila,(Wood,1));
            R(Clay,2,Bench.Mochila,(1,3));R(Salve,1,Bench.Mochila,(Herb,1),(Mushroom,1));
            R(Cloth,2,Bench.Fundição,(Fibre,3));R(Leather,2,Bench.Fundição,(Hide,1),(Resin,1));
            R(29,1,Bench.Fundição,(4,2));R(30,1,Bench.Fundição,(5,2));R(31,1,Bench.Fundição,(11,2));
            R(32,1,Bench.Fundição,(6,2));R(33,1,Bench.Fundição,(30,1),(3,2));R(34,1,Bench.Fundição,(12,2),(3,1));
            R(Parts,4,Bench.Mochila,(4,1),(2,1));R(Oil,2,Bench.Fundição,(Clay,1),(Resin,1));
            I(39,"Espada desgastada","Seu pai gravou as iniciais sob a guarda.","Espada",0,0);
            Weapons[0]=new Weapon(Style.Sword,2,29,1,.13f,3,1);
            string[] types={"Espada","Adaga","Machado","Lança","Arco"};
            // The existing creatures have 3–16 HP. Keep a reason to charge,
            // chain a cut or risk a slow axe even in the last two regions.
            int[] bars={29,30,33,34},damage={3,5,7,10,2,3,5,7,4,7,10,15,3,4,6,9,2,4,6,8};
            string[] bow={"Arco simples","Arco reforçado","Arco longo","Arco de mithril"};
            string[] desc={"Encadeia três cortes.","Ataque rápido e crítico.","Varre o arco inteiro e atordoa.","Estocada de longo alcance.","Segure e solte para disparar."};
            for(int t=0;t<4;t++){
                for(int k=0;k<5;k++){
                    int id=40+k*4+t,bar=bars[t];
                    I(id,k==4?bow[t]:types[k]+" de "+Metals[t],desc[k],types[k],t,16+18*t);
                    var station=(Bench)(k+2);
                    if(k==4){
                        if(t==0)R(id,1,station,(Board,4),(Rope,2));
                        else R(id,1,station,(Board,4+t),(Rope,2),(bar,t+1),(Parts,1));
                    }else R(id,1,station,(bar,k==1?2:k==2?5:k==3?3:4),(Board,1));
                    Weapons[id-39]=new Weapon((Style)k,damage[k*4+t],new[]{30,19,34,44,154+32*t}[k],
                        new[]{1f,1.46f,.72f,.94f,.92f}[k]+t*.035f,new[]{.12f,.07f,.26f,.16f,.32f}[k],
                        new[]{5,18,4,7,9}[k]+t,new[]{1,0,3,2,1}[k]);
                }
                I(80+t,"Picareta de "+Metals[t],new[]{"Extrai ferro.","Extrai ouro, prata e cristal.","Abre veios de mithril.","Potência máxima."}[t],"Ferramenta",t,16+t*20);
                R(80+t,1,Bench.Ferramentas,(bars[t],3+t),(Board,2));
            }
            for(int n=0;n<5;n++)for(int k=0;k<4;k++){
                int id=60+n*4+k;
                I(id,new[]{"Elmo","Peitoral","Calças","Botas"}[k]+" de "+(n==0?"couro":Metals[n-1]),
                    new[]{"Couro costurado","Placas batidas","Malha de ferro","Chapas reforçadas","Escamas do abismo"}[n],"Armadura",Math.Max(0,n-1),8+n*12);
                R(id,1,Bench.Armaduras,(n==0?Leather:bars[n-1],(k==1?3:k==2?2:1)+(n==0?0:1)),(n==0?Cloth:Parts,1));
            }
            string[] trinkets={"Anel de prata","Anel de ouro","Amuleto de proteção","Botas de exploração","Pingente luminoso","Talismã de resistência"};
            string[] effects={"+1 defesa","+4% de crítico","+2 defesa","+6% de movimento","Luz fraca ao redor","−18% de recuo"};
            for(int i=0;i<6;i++)I(i+84,trinkets[i],effects[i],"Acessório",i>3?2:1,23+4*i);
            R(84,1,Bench.Acessórios,(31,2),(Parts,1));R(85,1,Bench.Acessórios,(32,2),(Fang,1));
            R(86,1,Bench.Acessórios,(Bone,1),(Shell,1),(Rope,1));R(87,1,Bench.Acessórios,(Leather,2),(Cloth,1));
            R(88,1,Bench.Acessórios,(31,1),(7,1),(Essence,1));R(89,1,Bench.Acessórios,(Claw,1),(Shell,1),(Parts,2));
            I(90,"Tocha reforçada","Chama âmbar de maior alcance.","Iluminação",1,6);
            I(91,"Lanterna de óleo","Luz portátil de pavio curto.","Iluminação",1,22);
            I(92,"Lanterna metálica","Refletor de ferro polido.","Iluminação",2,35);
            I(93,"Lanterna avançada","Prisma frio com aro de mithril.","Iluminação",3,75);
            R(90,3,Bench.Iluminação,(10,3),(Resin,1),(Rope,1));R(91,1,Bench.Iluminação,(Oil,1),(Parts,2),(29,1));
            R(92,1,Bench.Iluminação,(91,1),(30,2),(31,1));R(93,1,Bench.Iluminação,(92,1),(34,2),(7,2),(Essence,1));
            GuildRates.Apply(a,Recipes);
            return a;
        }
        public static void Deposit(MineGrid g,int seed)
        {
            // Unchanged topology and seed. Only undamaged common stone is eligible.
            // The location mask never depends on mining order or the journal.
            unchecked{
                uint n=(uint)seed^0x5aca87u;
                int Next(int m){n=n*1664525u+1013904223u;return (int)((n>>8)%(uint)m);}
                for(int j=0;j<94;j++){
                    bool deep=j>=58;
                    int x=4+Next(151),y=deep?66+Next(26):31+Next(34);
                    int length=deep?5+Next(4):6+Next(6);
                    for(int k=0;k<length;k++){
                        int i=MineGrid.Index(x,y);
                        if(i>=0&&y<94&&y>27&&g.Stone[i]==2&&g.Damage[i]==0)g.Stone[i]=(byte)(deep?12:11);
                        if(Next(3)==0)y+=Next(2)*2-1;else x+=j%2==0?1:-1;
                    }
                }
            }
        }
    }
}
