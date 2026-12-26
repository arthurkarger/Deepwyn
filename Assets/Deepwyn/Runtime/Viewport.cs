using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Rendering.Universal;
namespace Deepwyn
{
    public sealed class Viewport : MonoBehaviour
    {
        public Vector2 center {get;private set;}
        public Vector2 size {get;private set;}
        Foundation settings;
        Camera source,output;
        PixelPerfectCamera grid;
        CinemachineCamera rig;
        Material sky,lake;
        Transform backdrop,screen;
        RenderTexture buffer;
        int width,height;
        bool indoors;
        public bool ShopView {get;set;}
        int Resolution=>indoors?(ShopView?Mathf.Max(164,2*Mathf.CeilToInt(133f/Mathf.Clamp((float)Screen.width/Mathf.Max(1,Screen.height),1.28f,2.42f))):164):settings.height/2*2;
        float look,shake;
        public void Impact()=>shake=.07f;
        Vector2 follow=new Vector2(286,48);
        const int OutputLayer=5;
        const float P=16;
        Transform Plane(Material material,int order,int layer)
        {
            var go=new GameObject(material.name){layer=layer};
            go.transform.SetParent(transform);
            var mesh=new Mesh {name=material.name};
            mesh.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(-.5f,.5f,0),new Vector3(.5f,.5f,0),new Vector3(.5f,-.5f,0)};
            mesh.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
            mesh.triangles=new[]{0,1,2,0,2,3};
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.sortingOrder=order;
            return go.transform;
        }
        static Camera Lens(string title,int mask,float depth)
        {
            var cam=new GameObject(title).AddComponent<Camera>();
            cam.transform.position=new Vector3(0,0,-10);
            cam.orthographic=true;cam.allowHDR=false;cam.allowMSAA=false;
            cam.cullingMask=mask;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
            cam.depth=depth;cam.GetUniversalAdditionalCameraData().renderPostProcessing=false;
            return cam;
        }
        public void Init(Foundation cfg)
        {
            settings=cfg;
            source=Lens("Valley • pixel grid",~(1<<OutputLayer),-5);
            source.tag="MainCamera";source.gameObject.AddComponent<AudioListener>();
            grid=source.gameObject.AddComponent<PixelPerfectCamera>();grid.assetsPPU=16;
            grid.gridSnapping=PixelPerfectCamera.GridSnapping.PixelSnapping;
            source.gameObject.AddComponent<CinemachineBrain>();
            rig=new GameObject("Deepwyn • tracking").AddComponent<CinemachineCamera>();
            rig.Lens.ModeOverride=LensSettings.OverrideModes.Orthographic;
            output=Lens("Lake • composite",1<<OutputLayer,1);output.orthographicSize=.5f;
            sky=new Material(Resources.Load<Shader>("Deepwyn/Shaders/Dawn"));
            lake=new Material(Resources.Load<Shader>("Deepwyn/Shaders/Glasswater"));
            backdrop=Plane(sky,-120,0); screen=Plane(lake,0,OutputLayer);Resize();
        }
        public void ChangeRoom(bool inside,Vector2 start)
        {
            if(indoors!=inside){indoors=inside;Resize();}
            look=0;
            follow=new Vector2(start.x,inside?34:start.y+size.y*.167f);
        }
        void Resize()
        {
            width=Screen.width;height=Screen.height;
            float aspect=Mathf.Clamp((float)width/Mathf.Max(height,1),1.28f,2.42f);
            int h=Resolution,w=Mathf.RoundToInt(h*aspect/2)*2;size=new Vector2(w,h);
            if(buffer){source.targetTexture=null;buffer.Release();Destroy(buffer);}
            buffer=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){name="Valley",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            buffer.Create();source.targetTexture=buffer;source.aspect=(float)w/h;
            grid.refResolutionX=w;grid.refResolutionY=h;
            source.orthographicSize=rig.Lens.OrthographicSize=h/(2*P);
            lake.mainTexture=buffer;
            float a=(float)width/Mathf.Max(height,1),scale=Mathf.Min(1,a*h/w);
            screen.localScale=new Vector3((float)w/h*scale,scale,1);
            backdrop.localScale=new Vector3(w/P,h/P,1);
        }
        public void Track(Explorer player,Valley map,float dt)
        {
            if(width!=Screen.width||height!=Screen.height||Resolution!=size.y)Resize();
            var pos=player.Pixel;
            look=Mathf.Lerp(look,player.Speed*6,1-Mathf.Exp(-dt*3.8f));
            float x=pos.x+look;
            float dx=x-follow.x;
            float target=x-Mathf.Clamp(dx,-19,19);
            float margin=size.x*.5f;
            follow.x=Mathf.Clamp(Mathf.Lerp(follow.x,target,1-Mathf.Exp(-dt*5.7f)),Town.West+margin,MineGrid.Right-margin);
            float y=map.Height(pos.x)+size.y*.167f+Mathf.Max(0,pos.y-map.Height(pos.x)-27)*.2f;
            float descent=Mathf.SmoothStep(0,1,Mathf.InverseLerp(MineGrid.Left-164,MineGrid.Left+36,pos.x));
            if(descent>0){
                y=Mathf.Lerp(y,Mathf.Max(MineGrid.Bottom+size.y*.5f,pos.y+size.y*.086f),descent);
                follow.y=Mathf.Clamp(Mathf.Lerp(follow.y,y,1-Mathf.Exp(-dt*Mathf.Lerp(3.2f,8,descent))),pos.y-size.y*.28f,pos.y+size.y*.28f);
            }else follow.y=Mathf.Lerp(follow.y,y,1-Mathf.Exp(-dt*3.2f));
            if(indoors){
                float range=Mathf.Max(0,132-margin);
                follow=new Vector2(Mathf.Clamp(pos.x,Town.InteriorX-range,Town.InteriorX+range),34);
            }
            center=new Vector2(Mathf.Round(follow.x),Mathf.Round(follow.y));
            if(shake>0){center+=Vector2.up*(shake>.035f?1:-1);shake-=dt;}
            rig.transform.position=new Vector3(center.x/P,center.y/P,-10);
            backdrop.position=center/P;
        }
        public void Shade(Color top,Color horizon,Color water,float rain)
        {
            sky.SetColor("_SkyTop",top);sky.SetColor("_SkyLow",horizon);
            lake.SetColor("_Tint",water);
            lake.SetVector("_View",new Vector4(center.x,center.y,size.x,size.y));
            lake.SetVector("_Waves",new Vector4(settings.amplitude,settings.frequency,settings.distortion,settings.specular));
            int q=(int)settings.quality;
            lake.SetVector("_Surface",new Vector4(settings.opacity,settings.attenuation,q==0?3:q==1?2:1,rain));
            lake.SetFloat("_Shore",indoors?0:1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1472,1588,center.x)));
            lake.SetFloat("_Bloom",q<2?0:q==2?.14f:.24f);
        }
#if DEEPWYN_VISUAL_CHECK && !UNITY_EDITOR
        // Windowless QA players may have no readable swapchain. Capture the same
        // two cameras at integer magnification before the OnGUI pass.
        public Texture2D CaptureValley()
        {
            int w=buffer.width*2,h=buffer.height*2;
            var old=output.targetTexture;
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(w,h,24);
            try{
                output.targetTexture=target;
                source.Render();output.Render();
                RenderTexture.active=target;
                var shot=new Texture2D(w,h,TextureFormat.RGB24,false);
                shot.ReadPixels(new Rect(0,0,w,h),0,0);shot.Apply();return shot;
            }finally{
                output.targetTexture=old;RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }
#endif
        void OnDestroy()
        {
            if(source)source.targetTexture=null;
            if(buffer){buffer.Release();Destroy(buffer);}
            if(backdrop)Destroy(backdrop.GetComponent<MeshFilter>().sharedMesh);
            if(screen)Destroy(screen.GetComponent<MeshFilter>().sharedMesh);
            Destroy(sky);Destroy(lake);
        }
    }
}
