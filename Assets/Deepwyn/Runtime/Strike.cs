using UnityEngine;
namespace Deepwyn
{
    // Only the frame making contact needs a variable distance. Keep the hand keyed
    // in the body sheet and rasterise a native-pixel handle to the actual rock lip.
    sealed class Strike
    {
        readonly SpriteRenderer view;
        readonly Texture2D texture;
        readonly Color32[] pixels=new Color32[112*112];
        static readonly Vector2[] Grips={new(10,15),new(4,23),new(7,7),new(7,22),new(10,8)};
        static readonly Color32 Ink=new(24,18,34,255),Oak=new(181,96,49,255),Edge=new(249,194,112,255),
            Steel=new(135,153,177,255),Flash=new(255,238,192,255);
        public Strike(Transform parent,Material material)
        {
            texture=new Texture2D(112,112,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            view=new GameObject("Pick contact").AddComponent<SpriteRenderer>();
            view.transform.SetParent(parent,false);view.sharedMaterial=material;view.sortingOrder=19;
            view.sprite=Sprite.Create(texture,new Rect(0,0,112,112),new Vector2(.5f,.5f),16,0,SpriteMeshType.FullRect);
            view.enabled=false;
        }
        void Line(Vector2 a,Vector2 b,Color32 c,int radius=0)
        {
            int n=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude*2));
            for(int i=0;i<=n;i++){
                var p=Vector2.Lerp(a,b,(float)i/n);
                int x=56+Mathf.RoundToInt(p.x),y=56+Mathf.RoundToInt(p.y);
                for(int u=-radius;u<=radius;u++)for(int v=-radius;v<=radius;v++)
                    if((uint)(x+u)<112&&(uint)(y+v)<112)pixels[x+u+(y+v)*112]=c;
            }
        }
        public void Illuminate(Color tint)=>view.color=tint;
        public void Hide()=>view.enabled=false;
        public void Paint(int pose,bool left,Vector2 lip,int tier)
        {
            if(view.enabled)return;
            System.Array.Clear(pixels,0,pixels.Length);
            Vector2 hand=Grips[pose];if(left)hand.x=-hand.x;
            Vector2 d=(lip-hand).normalized;
            if(d.sqrMagnitude<.1f)d=Vector2.down;
            Vector2 side=new Vector2(-d.y,d.x),end=lip-d;
            Line(hand-5*d,end,Ink,1);Line(hand-5*d,end,Oak);Line(hand-4*d+side,end+side,Edge);
            Color32 metal=tier switch{
                1=>new Color32(220,113,55,255),3=>new Color32(81,89,115,255),
                4=>new Color32(114,217,197,255),_=>Steel};
            for(int sign=-1;sign<=1;sign+=2){
                var bend=end+side*(sign*5)-d;var tip=end+side*(sign*(7+tier*.7f))-4*d;
                Line(end,bend,Ink,1);Line(bend,tip,Ink,1);
                Line(end,bend,metal);Line(bend,tip,metal);Line(end+d,bend+d,Flash);
            }
            Line(hand,hand+d,Edge,1);
            texture.SetPixels32(pixels);texture.Apply(false);view.enabled=true;
        }
        public void Dispose(){if(view)Object.Destroy(view.sprite);Object.Destroy(texture);}
    }
}
