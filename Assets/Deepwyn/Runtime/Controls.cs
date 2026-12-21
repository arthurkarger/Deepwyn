using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using FingerTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase = UnityEngine.InputSystem.TouchPhase;

namespace Deepwyn
{
    public sealed class Controls : MonoBehaviour
    {
        public SatchelHud hud;
        public bool mobile, run, hold, pressed,actionVisible,interact;
        public float axis;
        public System.Action<int> option;
        int stick=-1, leap=-1, sprint=-1;
        Vector2 center,knob,jumpButton,runButton;
        float radius;
        UnityEngine.Texture2D ring;
        GUIStyle glyph;
        void OnEnable() => EnhancedTouchSupport.Enable();
        void OnDisable() => EnhancedTouchSupport.Disable();
        void OnApplicationFocus(bool focused) { if (!focused) {hud?.ResetTouches(); stick=leap=sprint=-1; pressed=hold=run=false;axis=0;} }
        void Awake()
        {
            ring=new Texture2D(80,80,TextureFormat.RGBA32,false);
            for(int y=0;y<80;y++) for(int x=0;x<80;x++) {
                float d=Vector2.Distance(new Vector2(x,y),new Vector2(39.5f,39.5f));
                ring.SetPixel(x,y,d>39?Color.clear:d>37?new Color(1,1,.9f,.53f):new Color(.06f,.09f,.13f,.34f));
            }
            ring.Apply();
        }
        void OnDestroy(){ Destroy(ring); }
        public Rect ActionRect()=>ActionRect(Screen.safeArea);
        public static Rect ActionRect(Rect a)
        {
            float h=Mathf.Clamp(a.height*.084f,32,112);
            return new Rect(a.center.x-h*1.94f,a.yMin+a.height*.12f,3.88f*h,h);
        }
        public void Poll()
        {
            hud.Poll();
            if(hud.Open||hud.Talking){stick=leap=sprint=-1;axis=0;run=hold=pressed=interact=false;return;}
            var k=Keyboard.current;interact=k!=null&&k.eKey.wasPressedThisFrame;
            axis=0;run=false;hold=false;
            if(k!=null) {
                axis=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0);
                run=k.leftShiftKey.isPressed||k.rightShiftKey.isPressed;
                hold=k.spaceKey.isPressed;
                pressed|=k.spaceKey.wasPressedThisFrame;
                if(k.rKey.wasPressedThisFrame) option(4);
                if(k.tKey.wasPressedThisFrame) option(5);
                if(k.f1Key.wasPressedThisFrame) option(0);
                if(k.f2Key.wasPressedThisFrame) option(1);
                if(k.f3Key.wasPressedThisFrame) option(2);
                if(k.f4Key.wasPressedThisFrame) option(3);
            }
            if(!mobile)return;
            var safe=Screen.safeArea; radius=Mathf.Min(safe.height,safe.width*.6f)*.092f;
            jumpButton=new Vector2(safe.xMax-radius*1.56f,safe.yMin+radius*1.67f);
            runButton=jumpButton+new Vector2(-2.25f,.55f)*radius;
            foreach(var f in FingerTouch.activeTouches) {
                var p=f.screenPosition; int id=f.touchId;
                if(f.phase==Phase.Ended||f.phase==Phase.Canceled){
                    if(stick==id)stick=-1;
                    if(leap==id)leap=-1;
                    if(sprint==id)sprint=-1;
                    continue;
                }
                if(f.phase==Phase.Began){
                    if(hud.Consumes(p))continue;
                    if(actionVisible&&ActionRect().Contains(p)){interact=true;continue;}
                    if(p.x<safe.center.x && stick<0){stick=id;center=p;}
                    else if(Vector2.Distance(p,jumpButton)<radius*1.28f && leap<0){leap=id;pressed=true;}
                    else if(Vector2.Distance(p,runButton)<radius*1.18f && sprint<0)sprint=id;
                }
                if(stick==id){
                    knob=Vector2.ClampMagnitude(p-center,radius);
                    if(knob.y<-.48f*radius)hud.Dive=true;
                    axis=Mathf.Sign(knob.x)*Mathf.InverseLerp(.12f,1,Mathf.Abs(knob.x)/radius);
                }
            }
            run|=sprint>=0; hold|=leap>=0;
        }
        void Circle(Vector2 p,float size,bool active,string label)
        {
            p.y=Screen.height-p.y;
            Rect rect=new Rect(p.x-size,p.y-size,size*2,size*2);
            GUI.color=new Color(1,1,1,active?1:.65f); GUI.DrawTexture(rect,ring);
            if(label==null)return;
            if(glyph==null)glyph=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter};
            glyph.fontSize=(int)(size*.75f);GUI.Label(rect,label,glyph);
        }
        void OnGUI()
        {
            if(!mobile||hud==null||hud.Open||hud.Talking||Event.current.type!=EventType.Repaint)return;
            var c=stick>=0?center:Screen.safeArea.min+new Vector2(2,1.8f)*radius;
            Circle(c,radius,stick>=0,null);Circle(c+(stick>=0?knob:Vector2.zero),radius*.38f,true,null);
            Circle(jumpButton,radius,leap>=0,"↑");Circle(runButton,radius*.82f,sprint>=0,"»");
            GUI.color=Color.white;
        }
    }
}
