using UnityEngine;
using System.Collections.Generic;
using static Deepwyn.MineGrid;
namespace Deepwyn
{
    // Every visible prop shares the existing shade mask, atlas and point light budget.
    sealed class Gallery
    {
        readonly List<Landmark>[] bySector=new List<Landmark>[Size/256];
        readonly MineGrid grid;
        readonly MineLighting light;
        readonly Transform root;
        readonly Material flat,lit;
        readonly SpriteRenderer[] pool;
        SpriteRenderer reflection;
        Sprite[] atlas,relief,tarn;
        int used;
        public Gallery(Landmark[] sites,MineGrid grid,MineLighting light,Transform parent,Material lit,Material flat)
        {
            foreach(var site in sites)(bySector[Sector(site.Cell)]??=new List<Landmark>()).Add(site);
            this.grid=grid;this.light=light;root=parent;
            this.lit=lit;this.flat=flat;pool=new SpriteRenderer[sites.Length];
        }
        public static Color Tint(Regions r)=>Color.white+r.Mine*new Color(.23f,.045f,-.16f,0)
            +r.Forest*new Color(-.18f,.19f,-.06f,0)+r.Wet*new Color(-.19f,.11f,.09f,0)
            +r.Gems*new Color(.08f,-.05f,.18f,0);
        public int Show(bool near,Vector2 center,Vector2 size,Explorer actor,float clock)
        {
            int previous=used;used=0;
            Vector2 player=actor.Pixel;
            if(reflection)reflection.enabled=false;
            int lamp=-1;float best=145*145;
            if(near){
                atlas??=MineTerrain.Frames("DGalleries",84);
                tarn??=MineTerrain.Frames("DTarn",4);
                relief??=MineTerrain.Frames("DRelief",12);
                for(int sector=0;sector<bySector.Length;sector++){
                    var group=bySector[sector];
                    if(group==null)continue;
                    int corner=Start(sector);
                    if(Mathf.Abs(X(corner)+120-center.x)>size.x*.5f+190||
                       Mathf.Abs(Y(corner)-120-center.y)>size.y*.5f+224)continue;
                    foreach(var site in group){
                        int i=site.Cell;int sight=light.Sight[i];
                        if(sight<2||!site.Supported(grid))continue;
                        float x=X(i),y=site.SeatY;
                        if(Mathf.Abs(center.x-x)>size.x*.5f+55||Mathf.Abs(center.y-y)>size.y*.5f+85)continue;
                        var s=pool[used];
                        if(!s){
                            s=pool[used]=new GameObject("Bedding").AddComponent<SpriteRenderer>();
                            s.transform.SetParent(root,false);
                        }
                        used++;
                        bool far=site.Kind==Relic.Arch,front=site.Kind==Relic.Lip;
                        s.enabled=true;
                        s.sortingOrder=front?12:far?-16:-4;
                        s.sharedMaterial=site.Shines||front||far||site.Kind==Relic.Pool||site.Kind==Relic.Falls?flat:lit;
                        s.flipY=site.Ceiling;s.flipX=site.Mirror;
                        s.transform.position=new Vector3(x,y,0)/16;
                        int frame=(i+(int)(clock*(site.Kind==Relic.Falls?8:3)))%4;
                        int kind=(int)site.Kind;
                        s.sprite=site.Tarn?tarn[frame]:kind<21?atlas[kind*4+frame]:relief[kind-21];
                        float a=Mathf.Clamp01((sight-1)*.15f);
                        s.color=far?new Color(.77f,.8f,.9f,.7f*a):new Color(1,1,1,a);
                        if(site.Kind==Relic.Pool||site.Kind==Relic.Falls){
                            var e=light.Energy[i];
                            float ripple=.90f+.10f*Mathf.Sin(clock*3.7f+i);
                            s.color=new Color(1,1,1,a)*Color.Lerp(Color.white,new Color(1.6f,.94f,.56f),
                                Mathf.Clamp01(e.Warm*ripple/(1+e.Cold)));
                        }
                        // A puddle catches the current pose at the walkable lip, without a second camera.
                        int bank=site.Tarn?59:23;
                        if(site.Kind==Relic.Pool&&Mathf.Abs(player.x-x)<bank&&Mathf.Abs(player.y-y)<5){
                            if(!reflection){
                                reflection=new GameObject("Ripple").AddComponent<SpriteRenderer>();
                                reflection.transform.SetParent(root,false);reflection.sharedMaterial=flat;
                                reflection.transform.localScale=new Vector3(.86f,.144f,1);
                                reflection.sortingOrder=-3;reflection.flipY=true;
                            }
                            reflection.sprite=actor.CurrentPose;reflection.flipX=actor.LookingLeft;
                            reflection.enabled=true;
                            reflection.transform.position=new Vector3(Mathf.Round(player.x)+(frame==1?1:0),y+(site.Tarn?11:6),0)/16;
                            reflection.color=s.color*new Color(.53f,.79f,.88f,.55f*Mathf.Clamp01((bank-Mathf.Abs(player.x-x))*.16f));
                        }
                        if(site.Shines&&sight>9&&!grid.Torches.ContainsKey(i)){
                            float d=(MineTerrain.Pixel(i)-player).sqrMagnitude;
                            if(d<best){best=d;lamp=i;}
                        }
                    }
                }
            }
            for(int j=used;j<previous;j++)pool[j].enabled=false;
            return lamp;
        }
    }
}
