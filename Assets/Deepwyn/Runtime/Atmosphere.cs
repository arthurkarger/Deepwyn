using UnityEngine;
using UnityEngine.Pool;
namespace Deepwyn
{
    public sealed class Atmosphere:MonoBehaviour
    {
        ValleyScene scene;
        ParticleSystem leaves,dust,drops,smoke,fireflies,cinders;
        readonly Material[] materials=new Material[6];
        int slot;
        ObjectPool<SpriteRenderer> pool;
        readonly SpriteRenderer[] ripples=new SpriteRenderer[36];
        readonly float[] life=new float[36];
        Sprite fleck;
        float time;
        ParticleSystem Emitter(string sprite,int limit,float lifetime,float pixels,Color color,Vector2 drift,float noise)
        {
            var go=new GameObject(sprite+" particles");go.transform.SetParent(transform);
            var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.maxParticles=limit;main.startLifetime=lifetime;main.startSize=pixels/16;
            main.startColor=color;main.startSpeed=0;main.simulationSpace=ParticleSystemSimulationSpace.World;
            var shape=ps.shape;shape.enabled=false;var emission=ps.emission;emission.enabled=false;
            var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.x=drift.x;velocity.y=drift.y;
            var wiggle=ps.noise;wiggle.enabled=noise>0;
            if(noise>0){wiggle.strength=noise;wiggle.frequency=.46f;wiggle.quality=ParticleSystemNoiseQuality.Low;wiggle.scrollSpeed=.3f;}
            var roll=ps.rotationOverLifetime;
            if(sprite=="Leaf"){roll.enabled=true;roll.z=2.1f;}
            var fade=ps.colorOverLifetime;fade.enabled=true;
            var ramp=new Gradient();ramp.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.13f),new GradientAlphaKey(.85f,.65f),new GradientAlphaKey(0,1)});
            fade.color=ramp;
            var renderer=go.GetComponent<ParticleSystemRenderer>();
            var mat=new Material(Resources.Load<Shader>("Deepwyn/Shaders/Motes"));
            mat.mainTexture=Resources.Load<Texture2D>("Deepwyn/Art/"+sprite);
            materials[slot++]=mat;
            renderer.sharedMaterial=mat;renderer.sortingOrder=22;ps.Play();
            return ps;
        }
        public void Init(ValleyScene world)
        {
            scene=world;
            leaves=Emitter("Leaf",28,6,5,new Color(1,.85f,.65f),new Vector2(.9f,-1.66f),.81f);
            dust=Emitter("Spark",70,4,6,new Color(1,.91f,.77f,.5f),new Vector2(.13f,.21f),.12f);
            fireflies=Emitter("Spark",52,4,9,new Color(.96f,1,.27f),new Vector2(.06f,.21f),.48f);
            drops=Emitter("Drop",490,.65f,10,new Color(.78f,.88f,1,.74f),new Vector2(-5,-29),0);
            smoke=Emitter("Halo",22,3,26,new Color(.79f,.76f,.8f,.42f),new Vector2(.72f,1.57f),.23f);
            cinders=Emitter("Spark",34,1,7,new Color(1,.72f,.22f),new Vector2(.09f,1.43f),.24f);
            fleck=Resources.Load<Sprite>("Deepwyn/Art/Spark");
            pool=new ObjectPool<SpriteRenderer>(NewRipple,s=>s.enabled=true,s=>s.enabled=false,s=>Destroy(s.gameObject),true,12,36);
        }
        SpriteRenderer NewRipple()
        {
            var s=new GameObject("Raindrop").AddComponent<SpriteRenderer>();
            s.transform.SetParent(transform);s.sprite=fleck;s.sortingOrder=23;return s;
        }
        MineGrid rock;
        readonly ParticleSystem.Particle[] scratch=new ParticleSystem.Particle[70];
        public void BindRock(MineGrid grid)=>rock=grid;
        bool Blocked(float x,float y)
        {
            if(x<MineGrid.Left||rock==null)return false;
            int i=MineGrid.Cell(x,y);
            return i<0||rock.Solid(i);
        }
        void Clip(ParticleSystem ps)
        {
            int n=ps.GetParticles(scratch);
            bool dirty=false;
            for(int i=0;i<n;i++){
                var at=scratch[i].position*16;
                if(!Blocked(at.x,at.y))continue;
                scratch[i].remainingLifetime=-1;dirty=true;
            }
            if(dirty)ps.SetParticles(scratch,n);
        }
        void Emit(ParticleSystem ps,float x,float y)
        {
            if(Blocked(x,y))return;
            var e=new ParticleSystem.EmitParams{position=new Vector3(x/16,y/16,0)};
            ps.Emit(e,1);
        }
        public void Smolder(float x,float y){Emit(smoke,x,y);Emit(cinders,x,y);}
        public void Impact(float x,float y){for(int i=0;i<3;i++)Emit(dust,x+Random.Range(-5,6),y+Random.Range(-5,6));}
        public void ClearWeather()
        {
            leaves.Clear();dust.Clear();drops.Clear();smoke.Clear();fireflies.Clear();cinders.Clear();
            for(int i=0;i<life.Length;i++)if(life[i]>0){life[i]=0;pool.Release(ripples[i]);}
        }
        public void Tick(float dt)
        {
            var c=scene.View.center;float w=scene.View.size.x,h=scene.View.size.y;
            if(c.x+w*.5f>=MineGrid.Left-20){Clip(smoke);Clip(cinders);Clip(dust);}
            float q=.32f+(int)scene.Settings.quality*.28f;
            time+=Mathf.Min(.1f,dt);
            while(time>=.025f){
                time-=.025f;
                float x=c.x+Random.Range(-w*.5f,w*.5f);
                bool outside=x<1500;
                if(outside&&Random.value<.1f*q*scene.Wind)Emit(leaves,x,c.y+Random.Range(17,106));
                if(Random.value<q*.35f)Emit(dust,x,x>=MineGrid.Left?c.y+Random.Range(-120,120):scene.Map.Height(x)+Random.Range(3, outside?22:132));
                if(outside&&Random.value<q*.27f*(1-scene.Light))Emit(fireflies,x,Random.Range(9,59));
                if(Mathf.Abs(c.x-284)<w*.5f+31&&Random.value<.15f*q)Emit(smoke,284,107);
                if(c.x<w*.5f){
                    foreach(var stack in scene.City.smoke)
                        if(Mathf.Abs(c.x-stack.x)<w*.5f+25&&Random.value<q*.14f)Emit(smoke,stack.x,stack.y);
                }
                if(Random.value<.8f*q){
                    var l=scene.Map.lights[Random.Range(0,scene.Map.lights.Length)];
                    if(l.type=="fire"&&Mathf.Abs(l.x-c.x)<w*.5f)Emit(cinders,l.x,l.y);
                }
                if(scene.Rain<.01f||c.x-w*.5f>1500)continue;
                int n=(int)(scene.Rain*q*16+Random.value);
                for(int i=0;i<n;i++){
                    float u=c.x+Random.Range(-w*.5f,w*.5f+48);
                    if(u<1505)Emit(drops,u,c.y+h*.57f);
                }
                if(c.x<1550&&Town.RiverOrLake(x)&&Random.value<scene.Rain*q){
                    for(int j=0;j<life.Length;j++)if(life[j]<=0){
                        life[j]=.28f;var s=ripples[j]=pool.Get();s.transform.position=new Vector3(x,-14,0)/16;break;
                    }
                }
            }
            for(int i=0;i<life.Length;i++)if(life[i]>0){
                life[i]=c.x>=1588?0:life[i]-dt;var s=ripples[i];
                if(life[i]<=0){pool.Release(s);continue;}
                float k=life[i]/.28f;var pos=s.transform.position;
                pos.y=(-14+6*Mathf.Sin(k*Mathf.PI))/16;s.transform.position=pos;
                s.color=new Color(.72f,.84f,1,k);s.transform.localScale=new Vector3(1+(1-k)*4,1,1);
            }
        }
        void OnDestroy(){pool?.Dispose();foreach(var mat in materials)Destroy(mat);}
    }
}
