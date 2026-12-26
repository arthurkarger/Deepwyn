using System;
using UnityEngine;
namespace Deepwyn
{
    public enum Detail { Low, Medium, High, Ultra }

    [CreateAssetMenu(menuName="Deepwyn/Visual Foundation")]
    public sealed class Foundation : ScriptableObject
    {
        [Header("Display")]
        public Detail quality = Detail.High;
        [Range(224,352)] public int height = 288;
        [Range(0,1)] public float clock = .677f;
        [Min(20)] public float daySeconds = 240;
        [Range(0,1)] public float rain;
        public bool showers = true, showControls;
        [Header("Locomotion • units of 16 px")]
        public float walk = 3.25f, run = 6.35f, acceleration = 28, brake = 35;
        public float jumpSpeed = 11.8f, gravity = 25, coyote = .105f, buffer = .135f;
        [Range(0,1)] public float steering = .58f;
        [Tooltip("New caves only. 0 selects a seed once and stores the base with the save.")]
        public int caveSeed;
        [Header("Family pickaxe")]
        [Min(1)] public int power=1, maxDurability=480, strength=4;
        [Range(.18f,1.2f)] public float swingPeriod=.39f;
        [Range(26,80)] public float reach=48;
        public bool haptics=false;
        [Header("Loja • intervalo entre clientes em segundos")]
        [Min(1)] public float arrivalMin=10,arrivalMax=30;
        [Header("Lake")]
        public float amplitude = 1.36f, frequency = .72f, distortion = 1, specular = .46f;
        [Range(0,1)] public float opacity = .28f, attenuation = .35f;
        [Header("Atmosphere")]
        public Gradient zenith, horizon, illumination, water;
        public AnimationCurve daylight, wind;
        static Gradient Ramp(params string[] colors)
        {
            var gradient = new Gradient();
            var keys = new GradientColorKey[colors.Length];
            float[] hours = {0,.21f,.267f,.39f,.57f,.72f,.8f,1};
            for (int i=0; i<keys.Length; i++) {
                ColorUtility.TryParseHtmlString("#"+colors[i],out var c);
                keys[i]=new GradientColorKey(c,hours[i]);
            }
            gradient.SetKeys(keys,new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(1,1)});
            return gradient;
        }
        public void Defaults()
        {
            zenith=Ramp("0c112d","302146","85587d","508cb3","417fb2","805879","2d2853","0c112d");
            horizon=Ramp("385486","a47485","ffba78","ffe6b0","ffe5ad","ff9746","bc5e69","385486");
            illumination=Ramp("5166a4","73689e","ffa77b","fff2cd","fffada","ffb46b","8c6b9c","5166a4");
            water=Ramp("112744","272345","774758","335966","235365","63364c","322643","112744");
            daylight=new AnimationCurve(new Keyframe(0,0),new Keyframe(.19f,.04f),new Keyframe(.29f,.78f),
                new Keyframe(.5f,1),new Keyframe(.68f,.91f),new Keyframe(.79f,.19f),new Keyframe(.85f,0),new Keyframe(1,0));
            wind=new AnimationCurve(new Keyframe(0,.2f),new Keyframe(.34f,.92f),new Keyframe(.65f,.4f),new Keyframe(1,.2f));
        }
    }

    [Serializable] public class Valley
    {
        [Serializable] public class Element { public string id,kind; public int x,y,order; public float depth; public bool flip; }
        [Serializable] public class Lantern { public int x,y,radius; public string type; }
        [Serializable] public class Cycle { public string name; public int row,count,fps; }
        public Vector2[] ground;
        public Element[] layers;
        public Lantern[] lights;
        public Cycle[] clips;
        public float Height(float x)
        {
            for (int i=1; i<ground.Length; i++) {
                var a=ground[i-1]; var b=ground[i];
                if (x<=b.x) return Mathf.Lerp(a.y,b.y,(x-a.x)/(b.x-a.x));
            }
            return ground[ground.Length-1].y;
        }
    }
}
