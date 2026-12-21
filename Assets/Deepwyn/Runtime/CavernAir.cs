using UnityEngine;
using static Deepwyn.MineGrid;
namespace Deepwyn
{
    // Local acoustics and inexpensive ceiling events, in the same occlusion field as the walls.
    sealed class CavernAir
    {
        readonly AudioSource air;
        readonly AudioSource[] beds=new AudioSource[4];
        readonly AudioClip chain,whistle;
        float rare=7;
        readonly AudioEchoFilter echo;
        readonly AudioReverbFilter reverb;
        readonly MineGrid map;
        readonly Expedition game;
        readonly SpriteRenderer[] motes=new SpriteRenderer[14];
        readonly int[] anchors=new int[14];
        readonly float[] life=new float[14],speed=new float[14];
        readonly Sprite[] atlas;
        readonly ValleyScene scene;
        int next,last=-2;
        float timer=1,volume;
        public CavernAir(Expedition owner,ValleyScene world,MineGrid grid,Transform outside,Material mat,Sprite[] atlas,AudioSource sounds)
        {
            scene=world;game=owner;map=grid;this.atlas=atlas;
            var go=new GameObject("Cave draft");go.transform.SetParent(outside,false);
            air=go.AddComponent<AudioSource>();air.clip=Resources.Load<AudioClip>("Deepwyn/Audio/draft");air.loop=true;air.volume=0;
            chain=Resources.Load<AudioClip>("Deepwyn/Audio/links");
            whistle=Resources.Load<AudioClip>("Deepwyn/Audio/whistle");
            var names=new[]{"shoring","rill","mycelium","quartz"};
            for(int i=0;i<4;i++){
                var track=beds[i]=go.AddComponent<AudioSource>();track.playOnAwake=false;
                track.clip=Resources.Load<AudioClip>("Deepwyn/Audio/"+names[i]);track.loop=true;track.volume=0;
            }
            echo=sounds.gameObject.AddComponent<AudioEchoFilter>();echo.decayRatio=.22f;echo.dryMix=1;echo.enabled=false;
            reverb=sounds.gameObject.AddComponent<AudioReverbFilter>();reverb.reverbPreset=AudioReverbPreset.Cave;
            reverb.reverbPreset=AudioReverbPreset.User;reverb.dryLevel=0;reverb.enabled=false;
            for(int i=0;i<motes.Length;i++){
                var s=motes[i]=new GameObject("Condensation").AddComponent<SpriteRenderer>();
                s.transform.SetParent(outside,false);s.sharedMaterial=mat;s.sortingOrder=15;s.enabled=false;
            }
        }
        public void Tick(float dt)
        {
            var p=scene.Player.Pixel;
            float mix=Mathf.SmoothStep(0,1,Mathf.InverseLerp(Left-190,Left+48,p.x));
            int center=scene.Inside||mix<=0?-1:Cell(Mathf.Max(Left+2,p.x),p.x<Left?-14:p.y+14);
            if(center!=last){
                last=center;bool active=center>=0;
                echo.enabled=reverb.enabled=active;
                if(active){
                    int space=0;
                    foreach(int step in Directions){
                        int at=center;
                        for(int n=0;n<9;n++){
                            at=Neighbor(at,step);if(at<0||map.Solid(at))break;space++;
                        }
                    }
                    volume=space/36f;
                    if(!air.isPlaying)air.Play();
                }else{
                    air.Stop();air.volume=0;foreach(var track in beds){track.Stop();track.volume=0;}
                    for(int i=0;i<motes.Length;i++){motes[i].enabled=false;life[i]=0;}
                }
            }
            if(center<0)return;
            var region=Regions.Sample(p.x,p.y);
            echo.wetMix=mix*(.032f+volume*.092f);
            reverb.room=Mathf.Lerp(-8000,-2450+volume*1230,mix);
            echo.delay=Mathf.Lerp(echo.delay,51+volume*121+region.Gems*30,dt*3);
            reverb.decayTime=Mathf.Lerp(reverb.decayTime,.35f+volume*1.6f+.52f*region.Wet+.85f*region.Gems,dt*2);
            air.volume=Mathf.Lerp(air.volume,mix*(.11f+volume*.19f+region.Rock*.12f),dt*2);
            for(int i=0;i<4;i++){
                var track=beds[i];
                track.volume=Mathf.MoveTowards(track.volume,mix*region.Channel(i)*.32f,dt*.21f);
                if(track.volume>0&&!track.isPlaying)track.Play();
                if(track.volume==0&&track.isPlaying)track.Stop();
            }
            if((rare-=dt)<=0){
                rare=Random.Range(11,25);
                air.PlayOneShot(region.Mine>.4f?chain:whistle,.54f);
            }
            if(p.x>=Left&&(timer-=dt)<=0){
                timer=Random.Range(1.2f,3.6f)*(1-.58f*region.Wet);
                bool slide=Random.value<.24f;
                int x=center%Width+Random.Range(-7,8),y=center/Width;
                for(int k=0;k<8;k++){
                    int i=Index(x,y-k);
                    if(i<0||map.Solid(i))break;
                    if(!map.Solid(Neighbor(i,-Width)))continue;
                    if(!map.Reach(p.x,p.y+14,i,180))break;
                    game.Sound(slide?"slip":"seep");
                    for(int m=0;m<(slide?4:1);m++){
                        int j=next++%motes.Length;var s=motes[j];
                        s.enabled=true;s.sprite=atlas[slide?1:11];
                        s.transform.localScale=Vector3.one*(slide?.53f:.47f);
                        s.transform.position=new Vector3(X(i)+Random.Range(-6,7),Y(i)+5,0)/16;
                        anchors[j]=Neighbor(i,-Width);
                        speed[j]=Random.value;life[j]=1;
                    }
                    break;
                }
            }
            for(int i=0;i<motes.Length;i++)if(life[i]>0){
                var s=motes[i];speed[i]+=dt*17;s.transform.position+=Vector3.down*Mathf.Min(.8f,speed[i]*dt);
                var v=s.transform.position*16;
                int at=Cell(v.x,v.y);
                if((life[i]-=dt)<=0||at<0||!map.Solid(anchors[i])||map.Solid(at)){s.enabled=false;life[i]=0;}
            }
        }
    }
}
