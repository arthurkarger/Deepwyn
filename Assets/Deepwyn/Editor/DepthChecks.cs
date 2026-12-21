using System;
using System.IO;
using static Deepwyn.MineGrid;
namespace Deepwyn.Editor
{
    public static class DepthChecks
    {
        static void Check(bool ok,string issue){if(!ok)throw new InvalidDataException("Depths: "+issue);}
        static void CheckGuidance()
        {
            var grid=new MineGrid(new string('2',Size));
            var bag=new Satchel(480);
            int start=Index(90,45);
            for(int h=0;h<3;h++)grid.Stone[start-h*Width]=0;
            foreach(int dir in new[]{1,-1})for(int x=0;x<32;x++){
                int cur=start+x*dir;
                for(int hit=0;hit<4;hit++){
                    int i=grid.Guide(X(cur),Y(cur)-7.6f,dir,.11f,48);
                    Check(i==cur+dir||i==cur+dir-Width,"tunnel face");
                    Check(grid.Hit(i,bag,1,4,null)>=0,"guide miss");
                }
                Check(!grid.Solid(cur+dir)&&!grid.Solid(cur+dir-Width)&&grid.Solid(cur+dir+Width),"clearance");
            }
            Check(bag.Equipped.wear==224,"one charge per strike");
            for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){
                if(dx==0&&dy==0)continue;
                for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)grid.Stone[start+y*Width+x]=0;
                int focus=start+dy*Width+dx;
                grid.Stone[focus]=2;
                Check(grid.Guide(X(start),Y(start)-14,dx,-dy,48)==focus,"guided bearing");
            }
            var light=new MineLighting(grid);
            for(int y=-2;y<=2;y++)for(int x=-2;x<=2;x++)
                grid.Stone[start+y*Width+x]=(byte)(x==0&&y==0?0:2);
            light.Visit(start);
            Check(light.Sight[start+3]==0,"sealed chamber");
            grid.Stone[start+1]=grid.Stone[start+2]=grid.Stone[start+3]=0;
            light.Visit(start,true);
            Check(light.Sight[start+3]==28,"opening admits light");
        }

        public static void Run(string map)
        {
            CheckGuidance();
            var grid=new MineGrid(map);
            var bag=new Satchel(480);
            Check(!grid.Solid(Index(0,9))&&Y(Index(0,10))+8==-28,"entrance seam");
            Check(grid.Hit(0,bag,1,255,null)==-1&&grid.Hit(-1,bag,1,4,null)==-1&&bag.Equipped.wear==480,"bedrock");
            for(int id=1;id<=7;id++){
                int i=Array.IndexOf(grid.Stone,(byte)id);
                Check(i>=0,"missing material "+id);
                int hits=ItemInfo.All[id].Life;
                for(int n=0;n<hits;n++){
                    int drop=grid.Hit(i,bag,1,4,null);
                    Check(drop==(n==hits-1?id:0),"drop timing");
                    if(drop>0)Check(bag.Add(drop,1)==0,"pickup");
                }
                Check(bag.Count(id)==1&&!grid.Solid(i)&&grid.Hit(i,bag,1,4,null)==-1,"duplicate ore");
            }
            int center=Index(24,40);
            grid.Stone[center]=0;
            grid.Stone[center+1]=grid.Stone[center+Width]=2;
            Check(!grid.Reach(X(center),Y(center),center+Width+1,48),"sealed diagonal");
            for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)grid.Stone[center+y*Width+x]=0;
            for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){
                if(x==0&&y==0)continue;
                int i=center+y*Width+x;
                grid.Stone[center]=0;grid.Stone[i]=2;
                Check(grid.Reach(X(center),Y(center),i,48)&&!grid.Reach(X(center),Y(center),i,8),"reach");
                Check(grid.Hit(i,bag,2,4,null)==2&&!grid.Solid(i),"direction");
            }
            float feet=Y(center)-8;
            grid.Stone[center+1]=grid.Stone[center+1-Width]=2;
            grid.Stone[center+Width]=2;
            int t=grid.Guide(X(center),feet,1,0,48);
            Check(t==center+1,"first row");
            grid.Hit(t,bag,2,4,null);
            Check(grid.Guide(X(center),feet,1,0,48)==center+1-Width,"head clearance");
            Check(grid.Guide(X(center),feet,0,-1,48)==center+Width,"dig down");
            grid.Stone[center-Width]=2;
            Check(grid.Guide(X(center),feet,0,1,48)==center-Width,"dig up");
            int a=Index(31,45);grid.Stone[a]=0;grid.Stone[a+Width]=2;
            Check(grid.SetTorch(a,bag)&&!grid.SetTorch(a,bag)&&bag.Count(10)==29,"double placement");
            Check(grid.Torches.Remove(a)&&bag.Add(10,1)==0&&grid.SetTorch(a,bag),"recover");
            int fallen=0;
            grid.Hit(a+Width,bag,3,4,i=>fallen++);
            Check(fallen==1&&grid.Torches.Count==0,"torch support");
            grid.Stone[a+Width]=2;
            Check(grid.SetTorch(a,bag),"place again");
            var light=new MineLighting(grid);
            Check(light.Field[a]==10,"torch light");
            grid.Stone[a+1]=0;light.Refresh(a+1);
            Check(light.Field[a+1]>=9,"open wall");
            grid.Stone[a+1]=2;grid.Stone[a+2]=1;
            Check(!grid.Reach(X(a),Y(a),a+2,48),"through solid");
            bag.Slots[0].wear=1;
            Check(grid.Hit(a+1,bag,1,4,null)==0&&grid.Hit(a+1,bag,1,4,null)<0&&bag.Equipped.id==9,"broken pick");
            Check(bag.Service(480)&&bag.Equipped.wear==480&&bag.Count(10)==30,"service");
            var inventory=new Satchel(10);
            Check(inventory.Add(1,100)==0&&inventory.Slots[2].count==99&&inventory.Slots[3].count==1,"stack");
            Check(inventory.Move(2,4,true)&&inventory.Slots[4].count==49&&inventory.Count(1)==100,"split");
            Check(inventory.Move(4,3)&&inventory.Move(0,3)&&inventory.Locate(9)==3&&inventory.Count(1)==100,"swap");
            Check(inventory.Add(2,16*99)==0&&inventory.Add(7,1)==1&&inventory.Count(7)==0,"full");
            string name=Path.Combine(Path.GetTempPath(),"Deepwyn-"+Guid.NewGuid().ToString("N")+".sav");
            try{
                var save=new ExpeditionSave(name){X=X(a),Y=Y(a)};
                save.Loose.Add(new LooseItem{id=3,count=4,room=-1,x=54,y=22});
                // The synthetic cells above don't come from the authored level.
                for(int i=0;i<grid.Dirty.Length;i++)grid.Dirty[i]=true;
                bag.Selected=2;save.Save(grid,bag);
                long first=new FileInfo(name).Length;
                bag.Selected=0;grid.Hit(a+2,bag,1,4,null);bag.Selected=3;
                save.Save(grid,bag);
                Check(new FileInfo(name).Length-first<1024,"dirty sectors only");
                using(var f=File.Open(name,FileMode.Append))f.WriteByte(1);
                var restored=new MineGrid(map);var other=new Satchel(1);
                var reload=new ExpeditionSave(name);
                Check(reload.Load(restored,other)&&reload.X==X(a)&&reload.Y==Y(a),"save");
                Check(reload.Loose.Count==1&&reload.Loose[0].count==4&&other.Selected==3&&other.Slots[0].wear==479,"inventory restore");
                Check(restored.Torches[a]==a+Width&&restored.Damage[a+1]==1&&!restored.Solid(a+2),"terrain restore");
                for(int i=0;i<Size;i++)Check(grid.Stone[i]==restored.Stone[i]&&grid.Damage[i]==restored.Damage[i],"regrowth");
            }finally{if(File.Exists(name))File.Delete(name);}
            UnityEngine.Debug.Log("Deepwyn: 8 directions, 7 resources, durability, inventory, torches, lighting and incremental save OK.");
        }
    }
}
