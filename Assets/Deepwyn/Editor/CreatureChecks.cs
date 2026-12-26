using System;
using System.IO;
using static Deepwyn.MineGrid;

namespace Deepwyn.Editor
{
    // Exercised on import validation as well as in the standalone model suite.
    public static class CreatureChecks
    {
        static void Check(bool ok,string detail)
        {
            if(!ok)throw new InvalidDataException("Creatures • "+detail);
        }
        const float Dt=1f/60f;
        const int Floor=Top-20*16;
        static MineGrid Room()
        {
            var g=new MineGrid(new string('0',Size));
            for(int x=3;x<Width;x++){
                g.Stone[Index(x,16)]=g.Stone[Index(x,20)]=g.Stone[Index(x,24)]=2;
            }
            return g;
        }
        static Creature Spawn(Kind k)=>new(new Nest(k,Index(20,k==Kind.Bat?17:19)));
        static void Encounter(Kind k,bool dodge)
        {
            var g=Room();var a=Spawn(k);var b=new Blade();var hero=new Vitality();
            Check(a.Nest.Fits(g),"missing clearance "+k);
            float player=a.X+16;
            int warnings=0,hits=0,active=0;
            bool sawAlert=false,settled=false,rolling=false;
            for(int i=0;i<240;i++){
                if(a.State==Intent.Alert)sawAlert=true;
                if(a.State==Intent.AttackWindup)warnings++;
                bool roll=dodge&&!rolling&&a.State==Intent.Attack&&a.Frame==0;
                rolling|=roll;
                b.Tick(Dt,true,-1,false,false,roll,false,false);hero.Tick(Dt);
                if(a.Tick(g,Dt,player,Floor,b,hero)){
                    Check(a.Active&&warnings>15,"contact without telegraph "+k);
                    hits++;
                }
                if(a.Active)active++;
                Check(a.Art>=64*(int)k&&a.Art<64*((int)k+1),"index "+k);
                if(a.State==Intent.Recovery){settled=true;break;}
            }
            Check(sawAlert&&settled&&active>0,"attack cycle "+k);
            Check(hits==(dodge?0:1)&&hero.Health==100-(dodge?0:a.Spec.Damage),"strike or roll "+k+" "+dodge);
        }
        static void BladeTest(Kind k)
        {
            var g=Room();var a=Spawn(k);var sword=new Blade();var hero=new Vitality();
            for(int n=0;n<480&&!a.Finished;n++){
                sword.Tick(Dt,true,1,n%14==0,false,false,false,false);
                float x=a.X-15,y=a.Y;
                int before=a.Health;
                if(a.Hit(g,sword,x,y)){
                    Check(a.Health==Math.Max(0,before-1-sword.Force)&&a.Flash&&sword.Frozen,"hitstop "+k);
                    Check(!a.Hit(g,sword,x,y),"double strike "+k);
                }
                a.Tick(g,Dt,x,y,sword,hero);
            }
            Check(a.Finished&&a.State==Intent.Dead&&a.Health==0,"death "+k);
        }
        static void Mining()
        {
            var g=Room();var a=Spawn(Kind.Miner);var bat=Spawn(Kind.Bat);
            var b=new Blade();var h=new Vitality();var bag=new Satchel(90);
            for(int j=17;j<=19;j++)g.Stone[Index(21,j)]=2;
            Check(!a.Visible(g,a.X+32,Floor),"sight through stone");
            for(int j=17;j<=19;j++)g.Hit(Index(21,j),bag,100,100,null);
            Check(a.Visible(g,a.X+32,Floor),"blocked after excavation");
            g.Hit(Index(20,20),bag,100,100,null);
            g.Hit(Index(20,16),bag,100,100,null);
            Check(!a.Nest.Fits(g)&&!bat.Nest.Fits(g),"missing supports");
            for(int t=0;t<80;t++){
                bat.Tick(g,Dt,Left,Floor,b,h);a.Tick(g,Dt,Left,Floor,b,h);
                if(t==0)Check(!bat.Resting,"floating bat");
            }
            Check(a.Y==Floor-64&&bat.Resting&&bat.X!=bat.Nest.Px,"find new supports");
        }
        // Vary the simulation step and reverse the pursuit over real topology.
        // This includes a toad landing just below an integer in seed 1.
        static void Traverse(MineGrid g,Nest n)
        {
            var a=new Creature(n);var b=new Blade();var h=new Vitality();
            int dx=(n.CellId%2==1?1:-1)*27;
            for(int j=0;j<520;j++){
                float dt=1f/(j%5==0?30:j%7==0?24:60);
                h.Tick(dt);b.Tick(dt,true,1,false,false,false,false,false);
                float x=j<150?a.X+dx:j<355?n.Px-dx:Left;
                float y=j<350?n.Py-(a.Type==Kind.Bat?19:0):Top-24;
                a.Tick(g,dt,x,y,b,h);
                if(!Nest.Clear(g,a.X,a.Y,a.Spec.Half,a.Spec.Height))
                    throw new InvalidDataException($"Inside stone {a.Type} {n.Key} {a.X} {a.Y} at {j}");
            }
        }
        static void Journal()
        {
            string file=Path.GetTempFileName();
            try{
                var g=Room();var bag=new Satchel(73);var save=new ExpeditionSave(file);
                save.Save(g,bag);
                var copy=new ExpeditionSave(file);
                Check(copy.Load(g,bag)&&copy.Health==100&&copy.Wounds.Count==0,"legacy snapshot");
                int dead=Spawn(Kind.Bones).Nest.Key,injured=Spawn(Kind.Golem).Nest.Key;
                copy.Health=57;copy.Wounds[dead]=0;copy.Wounds[injured]=3;
                bag.Add(3,1);g.Hit(Index(20,20),bag,100,100,null);copy.Save(g,bag);
                var again=new ExpeditionSave(file);g=Room();bag=new Satchel(73);
                Check(again.Load(g,bag)&&again.Wounds[dead]==0&&again.Wounds[injured]==3&&again.Health==57
                    &&!g.Solid(Index(20,20))&&bag.Count(3)==1,"reward or terrain changed on reload");
                var hero=new Vitality();var sword=new Blade();
                Check(hero.Damage(sword,100,-1)&&hero.Down,"lethal strike");
                hero.Revive();sword.Clear();
                Check(!hero.Down&&hero.Health==100&&!hero.Damage(sword,20,1),"respawn protection");
            }finally{File.Delete(file);}
        }
        public static void Run(int seeds=8)
        {
            for(int i=0;i<10;i++){
                Encounter((Kind)i,false);Encounter((Kind)i,true);BladeTest((Kind)i);
            }
            Mining();Journal();
            for(int seed=1;seed<=seeds;seed++){
                var g=new Karst(seed).Generate();var marks=Landmark.Place(g,true);
                var a=Nest.Populate(g,marks,seed);var b=Nest.Populate(g,marks,seed);
                Check(a.Length==b.Length&&a.Length<=30,"density "+seed);
                int kinds=0;
                for(int j=0;j<a.Length;j++){
                    Nest n=a[j];kinds|=1<<(int)n.Type;Traverse(g,n);
                    Check(n.Fits(g)&&n.Key==b[j].Key&&Nest.Habitat(n.CellId)==(int)n.Type/2,"habitat "+seed);
                    for(int k=0;k<j;k++){
                        int dx=a[k].Px-n.Px,dy=a[k].Py-n.Py;
                        Check(dx*dx+dy*dy>=140*140,"crowding "+seed);
                    }
                }
                Check(kinds==1023,"species "+seed);
            }
        }
    }
}
