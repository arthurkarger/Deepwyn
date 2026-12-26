using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

namespace Deepwyn
{
    public sealed class LooseItems
    {
        sealed class Drop
        {
            public Rigidbody2D body;
            public CircleCollider2D hit;
            public SpriteRenderer sprite;
            public LooseItem item;
            public float cooldown;
            public bool discarded;
        }
        readonly List<Drop> active=new();
        readonly ObjectPool<Drop> pool;
        readonly Sprite[] art=MineTerrain.Frames("SDrops",96);
        readonly PhysicsMaterial2D bounce=new("Shards"){friction=.58f,bounciness=.28f};
        readonly ValleyScene world;
        readonly Expedition owner;
        readonly Material flat;
        readonly Collider2D player;
        readonly Transform root;
        public LooseItems(Expedition game,ValleyScene scene,Material mat)
        {
            owner=game;world=scene;flat=mat;player=scene.Player.GetComponent<Collider2D>();
            root=new GameObject("Loose resources").transform;root.SetParent(scene.transform);
            Physics2D.IgnoreLayerCollision(9,9,true);
            pool=new ObjectPool<Drop>(Create,null,d=>d.body.gameObject.SetActive(false),
                d=>Object.Destroy(d.body.gameObject),true,16,128);
        }
        Drop Create()
        {
            var go=new GameObject("Drop"){layer=9};go.transform.SetParent(root);
            var d=new Drop{body=go.AddComponent<Rigidbody2D>(),hit=go.AddComponent<CircleCollider2D>()};
            d.body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            d.body.freezeRotation=true;d.body.gravityScale=1.95f;d.hit.radius=.237f;d.hit.sharedMaterial=bounce;
            d.sprite=new GameObject("Sprite").AddComponent<SpriteRenderer>();d.sprite.transform.SetParent(go.transform,false);
            d.sprite.sortingOrder=17;d.sprite.sharedMaterial=flat;
            return d;
        }
        void Wake(Drop d)
        {
            d.body.gameObject.SetActive(true);d.body.simulated=true;
            Physics2D.IgnoreCollision(player,d.hit,true);
        }
        public void Spawn(LooseItem item,bool tossed=false,bool restoring=false)
        {
            var d=pool.Get();d.item=item;active.Add(d);
            d.cooldown=restoring?0:.23f;d.discarded=tossed;
            d.sprite.sprite=art[item.id];d.sprite.transform.localPosition=Vector3.zero;
            Wake(d);d.body.position=new Vector2(item.x,item.y)/16;
            d.body.linearVelocity=restoring?Vector2.zero:new Vector2(tossed?world.Player.Facing*3.5f:Random.Range(-1.6f,1.6f),Random.Range(1.6f,3.6f));
            if(item.room!=world.Room||Mathf.Abs(world.Player.Pixel.x-item.x)>440)d.body.gameObject.SetActive(false);
        }
        public void Snapshot(List<LooseItem> list)
        {
            list.Clear();
            foreach(var d in active){
                if(d.body.gameObject.activeSelf){d.item.x=d.body.position.x*16;d.item.y=d.body.position.y*16;}
                list.Add(d.item);
            }
        }
        public void Tick(float dt)
        {
            var p=world.Player.Pixel+Vector2.up*12;
            for(int j=active.Count-1;j>=0;j--){
                var d=active[j];var rb=d.body;
                bool running=rb.gameObject.activeSelf;
                if(running){d.item.x=rb.position.x*16;d.item.y=rb.position.y*16;}
                Vector2 delta=p-new Vector2(d.item.x,d.item.y);
                float dist=delta.sqrMagnitude;
                bool nearby=d.item.room==world.Room&&Mathf.Abs(delta.x)<world.View.size.x*.5f+38&&Mathf.Abs(delta.y)<world.View.size.y*.5f+52;
                if(!nearby){if(running)rb.gameObject.SetActive(false);d.discarded=false;continue;}
                if(!running){Wake(d);rb.position=new Vector2(d.item.x,d.item.y)/16;rb.linearVelocity=Vector2.zero;}
                d.cooldown-=dt;
                if(dist>56*56)d.discarded=false;
                if(dist<41*41&&!d.discarded&&d.cooldown<=0){
                    if(dist<=14*14){
                        int left=owner.Bag.Add(d.item.id,d.item.count);
                        if(left<d.item.count){owner.Sound("gather");owner.UI.Collected(d.item.id,d.item.count-left);}
                        if(left==0){
                            pool.Release(d);active[j]=active[active.Count-1];active.RemoveAt(active.Count-1);continue;
                        }
                        d.item.count=left;d.cooldown=.72f;
                        owner.UI.Message("Mochila cheia");
                    }else rb.linearVelocity=Vector2.Lerp(rb.linearVelocity,delta.normalized*7,dt*17);
                }
                d.sprite.transform.localPosition=Vector3.up*(Mathf.Round(Mathf.Sin(Time.time*3+j)*1.25f)+2)/16;
            }
        }
        public void Dispose(){pool.Dispose();Object.Destroy(bounce);}
    }
}
