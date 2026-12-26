using UnityEngine;
namespace Deepwyn
{
    public sealed partial class Explorer : MonoBehaviour
    {
        const float P=16;
        Rigidbody2D body;
        CapsuleCollider2D capsule;
        Foundation cfg;
        Controls input;
        ContactFilter2D terrain;
        readonly RaycastHit2D[] hits=new RaycastHit2D[5];
        SpriteRenderer view,shadow,embroidery;
        public readonly Blade Sword=new();
        public bool Grounded=>grounded;
        internal Sprite CurrentPose=>view.sprite;
        internal bool LookingLeft=>view.flipX;
        Sprite[] bladeFrames;
        public float HurtFlash;
        public bool Locked {get;set;}
        public int Facing=>face;
        public int Swing=-1;
        public bool SwingLeft;
        Sprite[] swings;
        Strike contact;
        public Vector2 Lip;
        bool indoors;
        Sprite[][] frames,trim;
        Valley.Cycle[] clips;
        Valley route;
        float grace,queued,lockGround,landTime,turnTime,age,stride,lastX;
        bool grounded;
        int face=1,active=-1,step=-1;
        public System.Action<bool> footfall;
        public float Speed => body.linearVelocity.x;
        public Vector2 Pixel => (Vector2)transform.position*P;
        public void Init(Foundation config,Controls controls,Valley map,Material material)
        {
            bladeFrames=MineTerrain.Frames("DBlade",88);
            swings=MineTerrain.Frames("DSwing",40);
            cfg=config;input=controls;route=map;
            body=gameObject.AddComponent<Rigidbody2D>();
            body.freezeRotation=true;body.gravityScale=0;
            body.interpolation=RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            capsule=gameObject.AddComponent<CapsuleCollider2D>();
            capsule.size=new Vector2(.59f,1.67f); capsule.offset=new Vector2(0,.835f);
            capsule.sharedMaterial=new PhysicsMaterial2D("Suede"){friction=0,bounciness=0};
            terrain=new ContactFilter2D{useTriggers=false}; terrain.SetLayerMask(1<<8);
            clips=map.clips;
            frames=new Sprite[clips.Length][];trim=new Sprite[clips.Length][];
            var extra=Resources.LoadAll<Sprite>("Deepwyn/Art/TTrim");
            var all=Resources.LoadAll<Sprite>("Deepwyn/Art/Explorer");
            for(int i=0;i<clips.Length;i++) {
                frames[i]=new Sprite[clips[i].count];trim[i]=new Sprite[clips[i].count];
                for(int j=0;j<frames[i].Length;j++){
                    string id=clips[i].name+"_"+j;
                    frames[i][j]=System.Array.Find(all,s=>s.name==id);
                    trim[i][j]=System.Array.Find(extra,s=>s.name=="trim_"+id);
                    if(!frames[i][j]||!trim[i][j])throw new System.Exception("Missing frame "+id);
                }
            }
            view=new GameObject("Pose").AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform,false); view.sharedMaterial=material; view.sortingOrder=18;
            contact=new Strike(view.transform,material);Clothes(material);
            embroidery=new GameObject("Seams").AddComponent<SpriteRenderer>();
            embroidery.transform.SetParent(view.transform,false);embroidery.sharedMaterial=material;embroidery.sortingOrder=19;
            shadow=new GameObject("Contact").AddComponent<SpriteRenderer>();
            shadow.sharedMaterial=material;shadow.sprite=Resources.Load<Sprite>("Deepwyn/Art/Shadow");shadow.sortingOrder=16;
            lastX=Pixel.x;
        }
        public void Warp(Vector2 pixel,bool inRoom)
        {
            Sword.Clear();indoors=inRoom;
            body.linearVelocity=Vector2.zero;body.position=pixel/P;transform.position=pixel/P;
            grace=queued=landTime=turnTime=lockGround=stride=0; grounded=true;lastX=pixel.x;
        }
        public void Sample()
        {
            if(input.pressed){queued=cfg.buffer;input.pressed=false;}
        }
        void FixedUpdate()
        {
            if(Locked){body.linearVelocity=Vector2.zero;return;}
            float dt=Time.fixedDeltaTime;
            Vector2 v=body.linearVelocity;
            bool was=grounded;
            grounded=false;lockGround-=dt;
            Vector2 normal=Vector2.up;
            if(lockGround<=0 && v.y<2f) {
                int n=capsule.Cast(Vector2.down,terrain,hits,.09f);
                for(int i=0;i<n;i++)if(hits[i].normal.y>.78f){
                    grounded=true;normal=hits[i].normal;break;
                }
            }
            if(grounded){
                grace=cfg.coyote;
                if(!was&&v.y<1)landTime=.145f;
            } else grace-=dt;
            float target=input.axis*(input.run?cfg.run:cfg.walk)*(1+(Sword.Gear?.Haste??0)*.01f);
            float rate=Mathf.Abs(target)<.02f?cfg.brake:cfg.acceleration;
            v.x=Mathf.MoveTowards(v.x,target,dt*rate*(grounded?1:cfg.steering));
            if(Sword.Frozen){body.linearVelocity=Vector2.zero;return;}
            if(Sword.Busy&&(grounded||Sword.State==Move.Dodge||Sword.State==Move.Hurt))v.x=Sword.Speed+(Sword.Strike&&Sword.Form==Style.Knife?target*.62f:0);
            if(Sword.State==Move.Dive&&!grounded&&Sword.Frame>=2)v.y=Mathf.Min(-13,v.y);
            if(queued>0 && grace>0 && (!Sword.Busy||Sword.Strike&&Sword.Frame>=5)){
                Sword.Clear();
                queued=grace=landTime=0; lockGround=.11f;
                grounded=false;v.y=cfg.jumpSpeed;
            } else if(grounded)v.y=-normal.x/normal.y*v.x-.48f;
            else v.y=Mathf.Max(-23,v.y-dt*cfg.gravity*(v.y<0?1.38f:input.hold?1:2.5f));
            queued-=dt;body.linearVelocity=v;
        }
        internal void Illuminate(Color tint)
        {
            view.color*=tint;embroidery.color=tint;contact.Illuminate(tint);Layer();
        }
        public void Animate(float dt)
        {
            view.color=HurtFlash>.63f?new Color(1.5f,.59f,.5f):HurtFlash>.02f&&HurtFlash<.63f&&(int)(HurtFlash*17)%2==0?new Color(1,1,1,.62f):Color.white;
            var pos=Pixel;
            view.transform.position=new Vector3(Mathf.Round(pos.x),Mathf.Round(pos.y),0)/P;
            shadow.transform.position=new Vector3(Mathf.Round(pos.x),Mathf.Round(indoors?0:route.Height(pos.x))-3,0)/P;
            shadow.enabled=pos.x<MineGrid.Left;
            embroidery.enabled=Swing<0&&Sword.State==Move.Free;
            if(Sword.State!=Move.Free&&Swing<0){
                contact.Hide();embroidery.enabled=false;
                view.sprite=bladeFrames[(int)Sword.State*8+Sword.Frame];
                face=Sword.Face;view.flipX=face<0;lastX=pos.x;turnTime=landTime=0;return;
            }
            if(Swing>=0&&Swing%8==4)contact.Paint(Swing/8,SwingLeft,Lip-pos,Mathf.Max(0,Smithing.Tier(Sword.Gear.Equipped.id)));
            else contact.Hide();
            if(Swing>=0){view.sprite=swings[Swing];view.flipX=SwingLeft;face=SwingLeft?-1:1;lastX=pos.x;return;}
            if(Mathf.Abs(input.axis)>.2f&&input.axis*face<0){face=-face;turnTime=.135f;}
            landTime-=dt;turnTime-=dt;
            float speed=Mathf.Abs(Speed);
            int mode=!grounded?(body.linearVelocity.y>0?3:4):landTime>0?5:turnTime>0?6:speed<.17f?0:speed>4.25f?2:1;
            if(mode!=active){active=mode;age=0;step=-1;}
            age+=dt;
            var cycle=clips[mode];
            int frame=(int)(age*cycle.fps);
            if(mode==1||mode==2){
                stride=Mathf.Repeat(stride+Mathf.Abs(pos.x-lastX)/(mode==1?32:48),1);
                frame=(int)(stride*cycle.count);
                int half=frame*2/cycle.count;
                if(step!=half){footfall?.Invoke(pos.x>1450);step=half;}
            } else if(mode==0||mode==4)frame%=cycle.count;
            else frame=Mathf.Min(cycle.count-1,frame);
            lastX=pos.x;
            exposure=mode*12+frame;view.sprite=frames[mode][frame];embroidery.sprite=trim[mode][frame];view.flipX=embroidery.flipX=face<0;
        }
        void OnDestroy(){ClearOutfit();contact?.Dispose();if(capsule)Destroy(capsule.sharedMaterial);if(shadow)Destroy(shadow.gameObject);}
    }
}
