using UnityEngine;
using static Deepwyn.MineGrid;

namespace Deepwyn
{
    public sealed partial class Encounters
    {
        struct Flight{
            public SpriteRenderer body;
            public Vector2 position,speed;
            public float range;
            public int damage;
        }
        readonly Flight[] shots=new Flight[8];
        int quiver,lastRelease=-1;
        void PrepareArrows(Transform parent,Material lit){
            var art=Resources.Load<Sprite>("Deepwyn/Art/SArrow");
            for(int k=0;k<shots.Length;k++){
                var v=new GameObject("Flecha").AddComponent<SpriteRenderer>();
                v.transform.SetParent(parent,false);v.sprite=art;v.sortingOrder=20;v.sharedMaterial=lit;v.enabled=false;
                shots[k].body=v;
            }
        }
        void Record(Creature actor){
            save.Wounds[actor.Nest.Key]=actor.Health;
            world.View.Impact();
            if(actor.Alive)return;
            void Drop(int id)=>drops.Spawn(new LooseItem{id=id,count=1,x=actor.X,y=actor.Y+5,room=-1});
            Drop(actor.Spec.Reward);Drop(Smithing.Trophy[(int)actor.Type]);
        }
        void Shoot(float dt,Explorer hero){
            var sword=hero.Sword;
            if(!world.Inside&&sword.Released&&lastRelease!=sword.Serial){
                lastRelease=sword.Serial;
                ref var f=ref shots[quiver++%shots.Length];
                f.position=hero.Pixel+new Vector2(0,17);
                f.damage=sword.RollDamage(Random.Range(0,100));
                f.range=sword.Profile.Reach*(.58f+.42f*sword.Charge);
                f.speed=new Vector2(sword.Face*(180+f.range*.78f),16+24*sword.Charge);
            }
            for(int j=0;j<shots.Length;j++){
                ref var f=ref shots[j];
                if(world.Inside)f.range=0;
                if(f.range<=0){f.body.enabled=false;continue;}
                f.speed.y-=dt*169;
                int n=Mathf.Max(1,Mathf.CeilToInt(f.speed.magnitude*dt/2));
                var delta=f.speed*(dt/n);
                for(int k=0;k<n&&f.range>0;k++){
                    f.position+=delta;f.range-=delta.magnitude;
                    var p=f.position;
                    if(grid.Solid(Cell(p.x,p.y))||p.x<Left&&p.y<world.Map.Height(p.x)){f.range=0;break;}
                    if(Mathf.Abs(p.x-Voices.Post)<6&&p.y>world.Map.Height(Voices.Post)&&p.y<world.Map.Height(Voices.Post)+30){
                        world.TargetHit();f.range=0;break;
                    }
                    foreach(var den in active){
                        var a=den?.Actor;
                        if(a==null||!a.Alive||Mathf.Abs(a.X-p.x)>a.Spec.Half||p.y<a.Y||p.y>a.Y+a.BodyHeight)continue;
                        if(a.Receive(f.damage,1,f.speed.x<0?-1:1))Record(a);
                        f.range=0;break;
                    }
                }
                f.body.enabled=f.range>0;
                f.body.transform.position=new Vector3(Mathf.Round(f.position.x),Mathf.Round(f.position.y),0)/16;
                f.body.transform.rotation=Quaternion.Euler(0,0,Mathf.Round(Mathf.Atan2(f.speed.y,f.speed.x)*Mathf.Rad2Deg/5)*5);
            }
        }
    }
}
