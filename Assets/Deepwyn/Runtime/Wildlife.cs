using System;
using System.Collections.Generic;
using static Deepwyn.MineGrid;
using static System.Math;

namespace Deepwyn
{
    // Rows correspond to the eight native clips per species in DWild.
    public enum Kind { Slime, Bat, Miner, Bones, Toad, Drowned, Wanderer, Keeper, Scout, Golem }
    public enum Intent { Idle, Patrol, Alert, Chase, AttackWindup, Attack, Recovery, Hurt, Dead, Return }
    public enum Call { Step, Notice, Strike, Impact, Wound, Death }

    public sealed class Species
    {
        public readonly int Half,Height,Life,Damage,Speed,Range,Sense,Reach,Reward;
        public readonly float Telegraph,Strike,Rest,Interval;
        Species(int half,int height,int hp,int damage,int speed,int sense,int range,int reach,
                float lead,float swing,float rest,float interval,int reward)
        {
            Half=half;Height=height;Life=hp;Damage=damage;Speed=speed;Sense=sense;Range=range;Reach=reach;
            Telegraph=lead;Strike=swing;Rest=rest;Interval=interval;Reward=reward;
        }
        public static readonly Species[] Book={
            new(7,10,3,6,36,90,29,11,.55f,.44f,.48f,1.08f,1),
            new(5,13,3,7,71,134,52,10,.42f,.44f,.46f,1.13f,3),
            new(5,29,7,15,32,124,30,31,.68f,.34f,.59f,1.28f,4),
            new(5,27,4,9,49,130,27,29,.35f,.26f,.42f,.92f,3),
            new(8,13,6,12,48,116,39,13,.46f,.5f,.49f,1.03f,4),
            new(6,28,9,16,29,134,21,23,.63f,.36f,.56f,1.22f,5),
            new(6,30,8,13,45,139,19,19,.4f,.29f,.43f,.93f,5),
            new(9,36,12,20,28,138,26,27,.7f,.43f,.61f,1.25f,5),
            new(6,30,10,16,57,155,22,24,.34f,.25f,.39f,.83f,6),
            new(10,44,16,25,31,148,28,30,.76f,.46f,.69f,1.33f,7)
        };
    }

    public readonly struct Nest
    {
        public readonly Kind Type;
        public readonly int CellId;
        public int Key=>CellId+(int)Type*Size;
        public int Px=>X(CellId);
        public int Py=>Y(CellId)+(Type==Kind.Bat?8-14:-8);
        public Nest(Kind kind,int cell){Type=kind;CellId=cell;}
        public static bool Clear(MineGrid map,float x,float y,int width,int height)
        {
            float left=x-width+.01f,right=x+width-.01f,top=y+height-.01f;
            if(left<Left+48||right>=Right||y<=Bottom||top>=Top)return false;
            int a=Cell(left,top),b=Cell(right,y+.01f);
            for(int j=a/Width;j<=b/Width;j++)for(int i=a%Width;i<=b%Width;i++)
                if(map.Solid(j*Width+i))return false;
            return true;
        }
        public bool Fits(MineGrid map)
        {
            var s=Species.Book[(int)Type];
            if(!Clear(map,Px,Py,s.Half,s.Height))return false;
            if(Type==Kind.Bat)return map.Solid(CellId-Width)&&!map.Solid(CellId+Width);
            for(int x=-s.Half+1;x<s.Half;x+=Min(8,s.Half*2-2))
                if(!map.Solid(Cell(Px+x,Py-1)))return false;
            return map.Solid(Cell(Px+s.Half-1,Py-1));
        }
        public static int Habitat(int i)
        {
            var r=new Regions(i%Width,i/Width);
            float strength=r.Rock;int biome=0;
            for(int k=0;k<4;k++)if(r.Channel(k)>strength){strength=r.Channel(k);biome=k+1;}
            return biome;
        }
        // Before journal replay. Permanent IDs and anchor choices never depend on
        // the player's excavation order. Flood air once to prefer reachable paths.
        public static Nest[] Populate(MineGrid g,Landmark[] marks,int seed)
        {
            bool[] air=new bool[Size];var flood=new int[Size];
            int tail=1;flood[0]=Index(0,7);air[flood[0]]=true;
            for(int h=0;h<tail;h++)foreach(int d in Directions){
                int j=Neighbor(flood[h],d);
                if(j>=0&&!air[j]&&!g.Solid(j)){flood[tail++]=j;air[j]=true;}
            }
            var spots=new List<int>[10];
            for(int k=0;k<10;k++)spots[k]=new List<int>();
            for(int i=Width*2;i<Size-Width;i++){
                if(g.Solid(i)||i%Width<12||i%Width>=Width-2)continue;
                bool floor=g.Solid(i+Width),roof=g.Solid(i-Width);
                if(!floor&&!roof)continue;
                int area=Habitat(i);
                if(area==0&&i/Width>32)continue;
                for(int k=2*area;k<2*area+2;k++){
                    var site=new Nest((Kind)k,i);
                    if((k==1?!roof:!floor)||!site.Fits(g))continue;
                    var s=Species.Book[k];
                    if(!Clear(g,site.Px-9,site.Py,s.Half,s.Height)&&!Clear(g,site.Px+9,site.Py,s.Half,s.Height))continue;
                    spots[k].Add(i);
                }
            }
            var res=new List<Nest>(32);
            int[] order={4,9,1,0,3,2,5,7,6,8};
            for(int pass=0;pass<3;pass++)foreach(int k in order){
                int best=-1,value=int.MinValue;
                foreach(int i in spots[k]){
                    int x=i%Width,y=i/Width;
                    int dist=10000;
                    foreach(var existing in res){
                        int u=x-existing.CellId%Width,v=y-existing.CellId/Width;
                        dist=Min(dist,u*u+v*v);
                    }
                    int spacing=pass==0?9:16;
                    if(dist<spacing*spacing)continue;
                    uint hash=unchecked(((uint)i*2654435761u+(uint)seed*31847u)^((uint)k*22093u));
                    hash=unchecked((hash^(hash>>16))*2246822519u);
                    int score=(int)(hash>>25)+(air[i]?320:0)+Min(60,dist/11);
                    if(k==0&&x<32&&y<19)score+=260;
                    if(k==4){
                        int water=9999;
                        foreach(var mark in marks)if(mark.Kind==Relic.Pool||mark.Kind==Relic.Falls){
                            int dx=x-mark.Cell%Width,dy=y-mark.Cell/Width;
                            water=Min(water,dx*dx+dy*dy*4);
                        }
                        if(water>144&&pass>0)continue;
                        score+=Max(0,280-3*water);
                    }
                    if(k==9||k==7)score+=y;
                    if(score>value){value=score;best=i;}
                }
                if(best>=0)res.Add(new Nest((Kind)k,best));
            }
            return res.ToArray();
        }
    }

    public sealed class Vitality
    {
        public int Health=100;
        public float Grace {get;private set;}
        public bool Down=>Health<=0;
        public void Tick(float dt)=>Grace=Max(0,Grace-dt);
        public void Shelter(float seconds)=>Grace=seconds;
        public bool Damage(Blade blade,int amount,int from)
        {
            amount=blade.Gear?.Mitigate(amount)??amount;
            if(Down||Grace>0||!blade.TryHurt(from,amount))return false;
            Health=Max(0,Health-amount);Grace=.78f;return true;
        }
        public void Revive(){Health=100;Grace=2;}
    }

    public sealed class Creature
    {
        public readonly Nest Nest;
        public readonly Species Spec;
        public Kind Type=>Nest.Type;
        public Intent State {get;private set;}
        public int Health,Face=1;
        public float X,Y;
        float homeX,homeY,vx,vy,push,time,stop,nextSense,cooldown,delay,blocked,lost,travel,step,perchTimer;
        bool aware,spent,landed,perched;
        int patrol=1;
        public bool Alive=>Health>0;
        public bool Finished=>!Alive&&time>=Duration;
        public bool Resting=>perched;
        public bool Flash=>stop>0;
        bool Flying=>Type==Kind.Bat;
        bool Hopper=>Type==Kind.Slime||Type==Kind.Toad;
        public int Row=>State switch{
            Intent.Idle=>Flying&&!perched?1:0,Intent.Alert=>2,Intent.AttackWindup=>3,
            Intent.Attack=>4,Intent.Recovery=>5,Intent.Hurt=>6,Intent.Dead=>7,_=>1};
        float Duration=>State switch{
            Intent.Alert=>.32f,Intent.AttackWindup=>Spec.Telegraph,Intent.Attack=>Spec.Strike,
            Intent.Recovery=>Spec.Rest,Intent.Hurt=>stun,Intent.Dead=>.6f,_=>1.24f};
        public int Frame=>Row==1?(Flying?(int)(time*18)%8:Hopper?(landed?0:Min(7,(int)(travel*18))):
            (int)(travel*8/(Spec.Half>=9?34:22))%8):Row==0?(int)(time*6)%8:Min(7,(int)(time*8/Duration));
        public int Art=>(int)Type*64+Row*8+Frame;
        public bool Active=>State==Intent.Attack&&Frame>=(Flying||Hopper?2:3)&&Frame<=(Flying||Hopper?6:5);
        public int BodyHeight=>Hopper&&State==Intent.AttackWindup?Max(5,Spec.Height-Frame):Spec.Height;
        public int Signals {get;private set;}
        public void ClearSignals()=>Signals=0;
        void Signal(Call cue)=>Signals|=1<<(int)cue;
        public Creature(Nest nest)
        {
            Nest=nest;Spec=Species.Book[(int)Type];X=homeX=nest.Px;Y=homeY=nest.Py;
            Health=Spec.Life;perched=Flying;landed=!Flying;
            patrol=(nest.CellId&1)==0?1:-1;Face=patrol;
            time=nest.CellId%17*.05f;nextSense=time*.13f;
        }
        // Discard a stale attack when streaming an encounter in again.
        public void Resume()
        {
            if(State==Intent.Attack||State==Intent.AttackWindup||State==Intent.Chase){
                Enter(Intent.Return);aware=false;nextSense=0;
            }
        }
        void Enter(Intent next)
        {
            State=next;time=0;blocked=0;
            if(next==Intent.Alert)Signal(Call.Notice);
            if(next==Intent.Attack){spent=false;Signal(Call.Strike);}
        }
        bool Clear(MineGrid g,float x,float y)=>Nest.Clear(g,x,y,Spec.Half,Spec.Height);
        public bool Visible(MineGrid g,float x,float y)
        {
            int i=Cell(x,y+12);
            return i>=0&&!g.Solid(i)&&g.Reach(X,Y+BodyHeight*.5f,i,Spec.Sense+70);
        }
        int lastHit=-1;
        float stun=.23f;
        public bool Hit(MineGrid g,Blade sword,float px,float py,int roll=100)
        {
            if(!Alive||lastHit==sword.Serial||!sword.Active||!Visible(g,px,py)||
                !sword.Hit(X-px,Y-py,Spec.Half,0,BodyHeight))return false;
            lastHit=sword.Serial;
            return Receive(sword.RollDamage(roll),sword.Force,sword.Face);
        }
        public bool Receive(int damage,int force,int face){
            if(!Alive)return false;
            stun=force>=3?.42f:force==0?.12f:.23f;
            Health=Max(0,Health-damage);push=face*(31+18*force);perched=false;
            stop=.016f+.012f*force;aware=true;nextSense=0;
            Signal(Call.Wound);if(!Alive)Signal(Call.Death);
            Enter(Alive?Intent.Hurt:Intent.Dead);
            return true;
        }
        // Work in the same grid as the tilemap. Sweep less than one pixel per
        // test so a lunge cannot cross a newly exposed vertical face.
        bool Sweep(MineGrid g,float delta,bool vertical)
        {
            if(delta==0)return true;
            int count=(int)Ceiling(Abs(delta));float h=delta/count;
            for(int i=0;i<count;i++){
                float x=vertical?X:X+h,y=vertical?Y+h:Y;
                if(!Clear(g,x,y))return false;
                X=x;Y=y;
            }
            return true;
        }
        bool DropSafe(MineGrid g,int dir,int extra=0)
        {
            float x=X+dir*(Spec.Half+6+extra);
            for(int j=1;j<=33;j+=8)if(g.Solid(Cell(x,Y-j)))return true;
            return false;
        }
        void Fall(MineGrid g,float dt)
        {
            if(Flying&&Alive)return;
            vy=Max(-206,vy-dt*412);
            if(!Sweep(g,vy*dt,true)){
                if(vy<0){
                    // A swept landing can be a fraction below the contact plane.
                    // Snap to the tile face, never round negative heights into rock.
                    float surface=Top-16f*(float)Round((Top-Y)/16f);
                    if(Clear(g,X,surface))Y=surface;
                    landed=true;
                }
                vy=0;
            }
            landed=!Clear(g,X,Y-.1f);
            if(landed&&vy<=0)vy=0;
        }
        void Jump(float power){vy=power;landed=false;travel=0;Signal(Call.Step);}
        void Walk(MineGrid g,float dt,int dir,float speed)
        {
            Face=dir;
            bool safe=DropSafe(g,dir);
            bool wall=!Clear(g,X+dir*2,Y);
            if(landed){
                if(!safe){blocked+=dt;return;}
                if(wall){
                    if(!Clear(g,X,Y+17)||!Clear(g,X+dir*4,Y+17)){blocked+=dt;return;}
                    Jump(129);
                }else if(Hopper){
                    if(delay>0)return;
                    if(!DropSafe(g,dir,Type==Kind.Slime?9:16)){blocked+=dt;return;}
                    Jump(Type==Kind.Slime?74:91);delay=.62f;
                }
            }
            float before=X;
            if((!landed&&!safe&&vy<=0)||!Sweep(g,dir*speed*dt,false))blocked+=dt;
            else blocked=0;
            if(Hopper){travel+=dt;return;}
            float distance=Abs(X-before);
            step+=distance;travel+=distance;
            if(step>=(Spec.Half>=9?17:11)&&landed){Signal(Call.Step);step=0;}
        }
        void Fly(MineGrid g,float dt,float x,float y)
        {
            float dx=x-X,dy=y-Y,d=Max(.1f,(float)Sqrt(dx*dx+dy*dy));
            if(Abs(dx)>1)Face=Sign(dx);
            float f=Min(1,Spec.Speed*dt/d);
            bool a=Sweep(g,dx*f,false),b=Sweep(g,dy*f,true);
            if(a&&b)blocked=0;else blocked+=dt;
            if((step+=dt)>.43f){step=0;Signal(Call.Step);}
        }
        void FindPerch(MineGrid g)
        {
            perchTimer=.48f;
            int c=Cell(X,Y+6);
            for(int dist=0;dist<=10;dist++)for(int dx=-dist;dx<=dist;dx++){
                int i=Index(c%Width+dx,c/Width-dist+Abs(dx));
                if(i<0||!g.Solid(i-Width))continue;
                var site=new Nest(Type,i);
                if(!site.Fits(g)||!g.Reach(X,Y+6,i,180))continue;
                homeX=site.Px;homeY=site.Py;return;
            }
            homeX=X;homeY=Y;
        }
        void BeginAttack(float dx,float dy)
        {
            Enter(Intent.Attack);
            if(Flying){vx=Face*Min(162,Abs(dx)*3.6f);vy=Max(-149,Min(92,dy*3.5f));}
            else if(Hopper){Jump(Type==Kind.Slime?76:95);vx=Face*Min(119,Abs(dx)*3.3f);}
            else vx=Face*(Type==Kind.Scout?39:18);
        }
        public bool Tick(MineGrid g,float dt,float px,float py,Blade sword,Vitality hero)
        {
            if(stop>0){stop=Max(0,stop-dt);return false;}
            if(Finished)return false;
            dt=Min(.05f,dt);time+=dt;perchTimer-=dt;delay-=dt;cooldown-=dt;
            if(Abs(push)>1){Sweep(g,push*dt,false);push*=Max(0,1-9*dt);}
            Fall(g,dt);
            if(!Alive)return false;
            if(Flying&&perched&&!g.Solid(Cell(X,Y+14.1f))){
                perched=false;FindPerch(g);Enter(Intent.Return);
            }
            float dx=px-X,dy=py+13-(Y+BodyHeight*.5f);
            int toward=Abs(dx)<.5f?Face:Sign(dx);
            if((nextSense-=dt)<=0){
                nextSense=.115f+(Nest.CellId%6)*.009f;
                int radius=Spec.Sense+(aware?38:0);
                aware=px>Left+36&&dx*dx+dy*dy<=radius*radius&&
                    Abs(X-homeX)<215&&Abs(Y-homeY)<160&&Visible(g,px,py);
            }
            lost=aware?0:lost+dt;
            switch(State){
                case Intent.Idle:
                case Intent.Patrol:
                    if(aware){Face=toward;Enter(Intent.Alert);break;}
                    if(Flying||Type==Kind.Golem)break;
                    if(State==Intent.Idle){
                        if(time>1.55f+Nest.CellId%5*.36f)Enter(Intent.Patrol);
                    }else{
                        Walk(g,dt,patrol,Spec.Speed*.48f);
                        if(time>1.46f||Abs(X-homeX)>45||blocked>.14f){
                            patrol=X>homeX?-1:1;Enter(Intent.Idle);
                        }
                    }
                    break;
                case Intent.Alert:
                    if(Flying&&Frame>=4)perched=false;
                    if(time>=Duration)Enter(aware?Intent.Chase:Intent.Return);
                    break;
                case Intent.Chase:
                    if(lost>.58f||blocked>.55f){Enter(Intent.Return);break;}
                    if(!aware)break;
                    Face=toward;
                    if(Abs(dx)<=Spec.Range&&Abs(dy)<(Flying?40:18)&&(Flying||landed)){
                        if(cooldown<=0)Enter(Intent.AttackWindup);
                    }else if(Flying)Fly(g,dt,px-toward*22,py+24);
                    else Walk(g,dt,toward,Spec.Speed);
                    break;
                case Intent.AttackWindup:
                    if(!Flying&&!landed){Enter(Intent.Recovery);break;}
                    if(time>=Duration)BeginAttack(dx,dy);
                    break;
                case Intent.Attack:
                    if(Flying){Sweep(g,vx*dt,false);Sweep(g,vy*dt,true);}
                    else if(Hopper||Frame>=2&&Frame<=4){
                        if(DropSafe(g,Face))Sweep(g,vx*dt,false);
                    }
                    if(time>=Duration){cooldown=Spec.Interval;Enter(Intent.Recovery);break;}
                    float forward=(px-X)*Face;
                    float low=Y+(Flying||Hopper?0:Type==Kind.Golem?6:4);
                    float high=Y+(Flying||Hopper?Spec.Height:Type==Kind.Golem?34:24);
                    if(Active&&!spent&&forward>=-(Flying||Hopper?Spec.Half+5:5)&&forward<=Spec.Reach+5&&
                        py+26>=low&&py<=high&&Visible(g,px,py)){
                        spent=true;
                        if(hero.Damage(sword,Spec.Damage,X<px?-1:1)){
                            Signal(Call.Impact);stop=.041f;return true;
                        }
                    }
                    break;
                case Intent.Hurt:
                case Intent.Recovery:
                    if(Flying&&State==Intent.Recovery)Sweep(g,36*dt,true);
                    if(time>=Duration)Enter(aware?Intent.Chase:Intent.Return);
                    break;
                case Intent.Return:
                    float u=homeX-X,v=homeY-Y;
                    if(Flying){
                        if(perchTimer<=0&&(!g.Solid(Cell(homeX,homeY+14.1f))||blocked>.6f))FindPerch(g);
                        Fly(g,dt,homeX,homeY);
                        if(Abs(X-homeX)<1&&Abs(Y-homeY)<1&&g.Solid(Cell(X,Y+14.1f))){
                            perched=true;Enter(Intent.Idle);
                        }else if(aware&&time>.42f)Enter(Intent.Alert);
                    }else if(Abs(u)<4||blocked>.4f||time>5){
                        if(landed&&Abs(v)>24){homeY=Y;homeX=X;}
                        Enter(Intent.Idle);
                    }else if(aware&&time>.75f&&Abs(X-homeX)<150)Enter(Intent.Alert);
                    else Walk(g,dt,Sign(u),Spec.Speed*.73f);
                    break;
            }
            return false;
        }
    }
}
