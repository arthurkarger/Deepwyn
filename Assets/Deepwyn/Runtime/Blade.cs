using System;

namespace Deepwyn
{
    // Row order is the contract with Tools/Blade.cjs. Positive y points up, in source pixels.
    public enum Move { Draw, Cut, Lift, Cleave, Air, Dive, Dodge, Hurt, Recover, Guard, Lower, Free }
    public sealed class Blade
    {
        static readonly float[] Seconds={.067f,.236f,.265f,.35f,.26f,.32f,.29f,.145f,.16f,.84f,.15f};
        static readonly float[] Roll={5,10,11,11,10,8,5,2};
        float time,stop,attack,dodge,cooldown,recoil;
        public Satchel Gear;
        public Weapon Profile=>Smithing.Weapons[(Gear?.WeaponId??39)-39];
        public Style Form=>Profile.Style;
        public bool Drawing {get;private set;}
        public float Charge {get;private set;}
        public bool Released {get;private set;}
        public bool Held;
        public int Serial {get;private set;}
        public bool Sweep=>Form==Style.Axe;
        float Period{
            get{
                var span=Seconds[(int)State];
                if(!Strike)return span;
                return span/Profile.Speed+(Profile.Recovery-.12f)*.75f;
            }
        }
        public int RollDamage(int roll){
            int amount=Profile.Damage;
            if(Form==Style.Bow)amount=(int)(amount*(.65f+.65f*Charge)+.5f);
            else if(Form==Style.Sword)amount+=Force-1;
            return roll<Profile.Crit+(Gear!=null&&Gear.Has(85)?4:0)?amount*2:amount;
        }
        bool down,contact,airRoll;
        public Move State {get;private set;}=Move.Free;
        public int Face {get;private set;}=1;
        public int Frame=>State==Move.Free?0:Math.Min(7,(int)(time*8/Period));
        public bool Strike=>State>=Move.Cut&&State<=Move.Dive;
        public bool Active=>Strike&&Form!=Style.Bow&&(Frame==3||Frame==4);
        public bool Busy=>State<Move.Guard;
        public bool Frozen=>stop>0;
        public bool Invulnerable=>State==Move.Dodge&&Frame>=1&&Frame<=5;
        public bool StartSound {get;private set;}
        public int Force=>Form!=Style.Sword?Profile.Impact:State==Move.Cleave||State==Move.Dive?3:State==Move.Lift?2:1;
        public float Speed {
            get {
                if(Frozen)return 0;
                if(Strike&&Form==Style.Bow)return 0;
                if(State==Move.Dodge)return Roll[Frame]*Face;
                if(State==Move.Hurt)return -Face*recoil;
                if(Strike&&Frame>=2&&Frame<=4&&State<=Move.Cleave)
                    return Face*(contact?-.82f:State==Move.Lift?1.4f:State==Move.Cleave?4.4f:2.6f);
                return 0;
            }
        }
        void Begin(Move next,int face)
        {
            State=next;Face=face;time=0;contact=false;Drawing=false;if(Strike)Serial++;
        }
        public void Clear()
        {
            Begin(Move.Free,Face);attack=dodge=stop=0;StartSound=Released=false;
        }
        // Enemy impacts use the same cancel and roll windows as the training post.
        public bool TryHurt(int from,int damage=0)
        {
            if(Invulnerable||Frozen||State==Move.Hurt)return false;
            Clear();Begin(Move.Hurt,from<0?-1:1);
            recoil=(damage==0?3.2f:Math.Min(4.6f,1.65f+damage*.117f))*(Gear?.Stability??1);
            if(damage>0)stop=.034f;
            return true;
        }
        public void Tick(float dt,bool grounded,int facing,bool cut,bool dive,bool roll,bool moving,bool mining)
        {
            StartSound=false;Released=false;
            if(Drawing){
                if(roll||mining){Clear();cooldown=0;}
                else if(Held){Charge=Math.Min(1,Charge+dt*Profile.Speed*1.45f);time=.066f*Charge;return;}
                else {
                    int slot=Gear.Locate(Smithing.Arrow);
                    if(slot<0){Clear();return;}
                    Gear.Take(slot,1);Begin(Move.Cut,Face);Released=true;return;
                }
            }
            cooldown=Math.Max(0,cooldown-dt);
            if(grounded)airRoll=false;
            if(cut){attack=State==Move.Draw?.27f:.194f;down=dive;}
            if(roll)dodge=.16f;
            if(Frozen){stop=Math.Max(0,stop-dt);return;}
            if(State!=Move.Free){
                int previous=Frame;
                time+=Strike?Math.Min(dt,Period*.245f):dt;
                StartSound=Strike&&previous<2&&Frame>=2;
            }
            bool cancel=!Busy||Strike&&Frame>=5||State==Move.Recover&&Frame>=4;
            if(dodge>0&&cancel&&cooldown<=0&&(grounded||!airRoll)){
                dodge=attack=0;cooldown=.55f;airRoll=!grounded;Begin(Move.Dodge,facing);return;
            }
            if(attack>0&&(!Busy||Strike&&Frame>=5&&State<=Move.Lift)){
                if(Form==Style.Bow){
                    if(Gear.Count(Smithing.Arrow)>0){Begin(Move.Draw,facing);Drawing=true;Charge=0;}
                    attack=0;return;
                }
                Move next=!grounded?(down?Move.Dive:Move.Air):
                    State==Move.Cut?Move.Lift:State==Move.Lift?Move.Cleave:State==Move.Free?Move.Draw:Move.Cut;
                if(Form==Style.Spear&&next!=Move.Dive)next=Move.Cut;
                if(Form==Style.Axe&&grounded)next=Move.Cleave;
                attack=0;Begin(next,facing);return;
            }
            attack=Math.Max(0,attack-dt);dodge=Math.Max(0,dodge-dt);
            if(cancel&&mining){Clear();return;}
            if(State!=Move.Free&&time>=Period){
                Move next=State switch {
                    Move.Draw=>Move.Cut,Move.Hurt=>Move.Recover,Move.Guard=>Move.Lower,
                    Move.Lower=>Move.Free,_=>Move.Guard
                };
                Begin(next,Face);
            }
            if(!Busy&&(moving||!grounded))Begin(Move.Free,facing);
        }
        // Intersect the two keyed blade sweeps with the padded post. One contact per swing.
        public bool InArc(float x,float y,float half,float low,float high)
        {
            if(!Active||contact&&!Sweep)return false;
            x*=Face;
            float reach=State==Move.Dive?11:Profile.Reach+(Form==Style.Sword&&State==Move.Cleave?3:0);
            float bottom=State==Move.Dive?-14:State==Move.Lift&&Frame==4?14:4;
            float top=State==Move.Dive?9:State==Move.Lift||State==Move.Cleave?32:23;
            if(Form==Style.Spear&&State!=Move.Dive){bottom=11;top=21;}
            if(Form==Style.Knife&&State!=Move.Dive){bottom=7;top=23;}
            if(x+half<(State==Move.Dive?-4:2)||x-half>reach||y+high<bottom||y+low>top)return false;
            return true;
        }
        public bool Hit(float x,float y,float half=6,float low=5,float high=29)
        {
            if(!InArc(x,y,half,low,high))return false;
            contact=true;stop=.016f+.012f*Force;return true;
        }
    }
}
