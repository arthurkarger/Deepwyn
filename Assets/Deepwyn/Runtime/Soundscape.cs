using UnityEngine;
namespace Deepwyn
{
    public sealed class Soundscape:MonoBehaviour
    {
        static readonly string[] Tracks={"wind","foliage","birds","night","lake","rain","depths","soil","gravel",
            "door","bell","creak","fire","cloth","timber","cobbles","stream","room"};
        readonly AudioSource[] channels=new AudioSource[Tracks.Length];
        ValleyScene scene;
        float bell=5,creak=2;
        readonly AudioClip[] calls=new AudioClip[60];
        readonly AudioSource[] near=new AudioSource[8];
        int channel;
        public void CreatureCue(Kind type,Call cue,float x,float y)
        {
            Vector2 delta=new Vector2(x,y)-scene.Player.Pixel;
            float volume=Mathf.SmoothStep(1,0,delta.magnitude/310);
            if(scene.Inside||volume<.01f)return;
            int id=(int)type*6+(int)cue;
            var s=near[channel++%near.Length];
            s.panStereo=Mathf.Clamp(delta.x/172,-.9f,.9f);s.pitch=Random.Range(.93f,1.06f);
            s.clip=calls[id];s.volume=volume*(cue==Call.Step?.24f:cue==Call.Notice?.52f:.61f);
            s.Play();
        }
        public void Init(ValleyScene world)
        {
            scene=world;
            for(int n=0;n<calls.Length;n++)calls[n]=Resources.Load<AudioClip>("Deepwyn/Audio/den"+(n/6)+"_"+(n%6));
            for(int n=0;n<near.Length;n++){
                var s=near[n]=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=0;
            }
            for(int i=0;i<channels.Length;i++){
                var s=channels[i]=gameObject.AddComponent<AudioSource>();
                s.playOnAwake=false;s.spatialBlend=0;s.clip=Resources.Load<AudioClip>("Deepwyn/Audio/"+Tracks[i]);
                s.loop=i<7||i==12||i==13||i==16||i==17;
                if(s.loop){s.volume=0;s.time=Random.value*s.clip.length*.9f;s.Play();}
            }
            scene.Player.footfall=stone=>{
                float x=scene.Player.Pixel.x;
                bool wood=scene.Inside||Town.Bridge(x);
                Play(wood?14:stone?(scene.Soil?7:8):x< -966&&x> -11956?15:7,Random.Range(.32f,.48f));
            };
        }
        void Play(int index,float gain)
        {
            var s=channels[index];s.pitch=Random.Range(.92f,1.08f);s.PlayOneShot(s.clip,gain);
        }
        public void Door()=>Play(9,.58f);
        // Source falloff and stereo placement follow horizontal distance, independent of camera damping.
        float Local(int channel,float source,float reach)
        {
            float delta=source-scene.Player.Pixel.x;
            channels[channel].panStereo=Mathf.Clamp(delta/250,-.86f,.86f);
            return Mathf.SmoothStep(1,0,Mathf.Abs(delta)/reach);
        }
        public void Tick(float dt,float torchGain)
        {
            float x=scene.Player.Pixel.x;
            bool inside=scene.Inside;
            float outside=inside?0:1-scene.Cave,light=scene.Light;
            float forest=1-Mathf.Clamp01(Mathf.Abs(x-1150)/430);
            float dry=outside*(1-scene.Rain*.77f);
            Mix(0,outside*(.16f+scene.Wind*.24f),dt);
            Mix(1,dry*(.12f+forest*.44f),dt);
            Mix(2,dry*light*.32f,dt);Mix(3,dry*(1-light)*.45f,dt);
            Mix(4,Local(4,675,610)*.56f+scene.Cave*.12f,dt);
            Mix(5,scene.Rain*(inside?.065f:.45f-.36f*scene.Cave),dt);Mix(6,scene.Cave*.6f,dt);
            Mix(17,inside?.47f:0,dt);
            float flame=inside?Town.InteriorX+(scene.Room==0?104:54):Mathf.Abs(x+1953)<Mathf.Abs(x+4110)?-1953:-4110;
            Mix(12,Mathf.Max(torchGain*.3f,Local(12,flame,inside?330:154)*(scene.Room==1?.18f:.48f)),dt);
            float flag=x< -9460?-11996:x< -5990?-6918:x< -2800?-5179:-490;
            Mix(13,Local(13,flag,410)*scene.Wind*.42f,dt);
            Mix(16,Local(16,x< -2600?-4952:-286,274)*.46f,dt);
            float distance=Local(10,-6918,1650);
            channels[10].volume=inside?.035f:distance*.4f;
            bell-=dt;
            if(bell<0&&distance>.08f&&!inside){Play(10,.66f);bell=Random.Range(26f,46f);}
            creak-=dt;
            if(creak<0){
                float volume=inside?.24f:Mathf.Max(Local(11,-286,220)*.57f,x< -410&&x> -11950?.16f:0);
                if(volume>.01f){if(inside)channels[11].panStereo=0;Play(11,volume);}
                creak=Random.Range(6f,14f);
            }
        }
        void Mix(int i,float value,float dt)
        {
            var a=channels[i];a.volume=Mathf.Lerp(a.volume,value,dt*3.2f);
        }
    }
}
