using UnityEngine;
namespace Deepwyn
{
    public sealed class Soundscape:MonoBehaviour
    {
        static readonly string[] Tracks={"wind","foliage","birds","night","lake","rain","depths","soil","gravel"};
        readonly AudioSource[] channels=new AudioSource[Tracks.Length];
        ValleyScene scene;
        public void Init(ValleyScene world)
        {
            scene=world;
            for(int i=0;i<channels.Length;i++){
                var s=channels[i]=gameObject.AddComponent<AudioSource>();
                s.playOnAwake=false;s.spatialBlend=0;s.clip=Resources.Load<AudioClip>("Deepwyn/Audio/"+Tracks[i]);
                s.loop=i<7;
                if(s.loop){s.volume=0;s.time=Random.value*s.clip.length*.9f;s.Play();}
            }
            scene.Player.footfall=stone=>{
                var s=channels[stone?8:7];s.pitch=Random.Range(.88f,1.14f);
                s.PlayOneShot(s.clip,Random.Range(.32f,.48f));
            };
        }
        public void Tick(float dt)
        {
            float outside=1-scene.Cave,light=scene.Light;
            float forest=1-Mathf.Clamp01(Mathf.Abs(scene.Player.Pixel.x-1150)/430);
            float lake=1-Mathf.Clamp01(Mathf.Abs(scene.Player.Pixel.x-675)/610);
            float dry=outside*(1-scene.Rain*.77f);
            Mix(0,outside*(.16f+scene.Wind*.24f),dt);
            Mix(1,dry*(.12f+forest*.44f),dt);
            Mix(2,dry*light*.32f,dt);Mix(3,dry*(1-light)*.45f,dt);
            Mix(4,lake*.56f+scene.Cave*.12f,dt);
            Mix(5,scene.Rain*(.45f-.36f*scene.Cave),dt);Mix(6,scene.Cave*.6f,dt);
        }
        void Mix(int i,float value,float dt)
        {
            var a=channels[i];
            a.volume=Mathf.Lerp(a.volume,value,dt*2);
        }
    }
}
