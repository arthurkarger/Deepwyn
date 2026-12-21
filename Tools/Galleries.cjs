// Profile drawings for the buried river. Contours wrap at 960 px. Different
// scroll rates and offsets separate the rift, arches, gallery and outcrops.
const {Pix}=require('./Pixels.cjs');
const W=960,H=512;
let seed=1053;
function choose(a,b){seed=(Math.imul(1664525,seed)+1013904223)>>>0;return a+(seed>>>12)%(b-a+1)}
const air=['293347','334558','3a5562','436772','527c7e','71948a'];
const mist=['273448','2b4051','334e5f','425f67','577379'];
const arch=['1c273c','213348','2a4053','364e5b','485965'];
const slate=['171b31','1d2539','263346','334453','485b61'];
const lip=['121528','191d31','25283c','35364a','515468'];
const far=new Pix(W,H),pass=new Pix(W,H),mid=new Pix(W,H),front=new Pix(W,H);
// Restrained terraces of colour, uninterrupted by fine noise.
far.box(0,0,W,H,air[0]);
for(let j=1;j<5;j++)for(let x=0;x<W;x+=2){
 let edge=Math.round(Math.sin(x*Math.PI/240)*19+Math.sin(x*Math.PI/80+j)*3);
 far.box(x,22+40*j+edge,2,468-77*j-edge,air[j])
}
function spit(p,x,y,h,r,c,up=1){
 let z=y+up*h,t=x+choose(-3,3),q=Math.floor(r*.53);
 p.poly([x-r,y,x+r,y,t+q,y+up*~~(h*.52),t+1,z,t-1,z,t-q-1,y+up*~~(h*.45)],c[0]);
 p.poly([x-r+1,y,x+1,y,t,z,t-q,y+up*~~(h*.36)],c[1]);
 p.line(x-r+1,y,t-q,y+up*~~(h*.42),c[2])
}
function stone(p,x,y,r,h,c){
 let z=y+h,a=x-r,b=x+r,s=choose(2,7);
 p.poly([a,y+3,a+s,y,b-6,y-3,b,y,b-4,z-5,x+6,z,a+6,z-1,a,z-7],c[0]);
 p.poly([a+2,y+3,a+s,y,b-8,y-2,x+4,y+h*.34,x-5,z-4,a+5,z-3],c[1]);
 p.chain([a+2,y+3,a+s,y,x+2,y-1,b-7,y-2],c[2],3);
 p.line(a+s,y-1,x-1,y-2,c[3]);
 if(r>15)p.chain([x-4,y-1,x-6,y+5,x,y+10,x-2,z-4],c[0])
}
function buttress(p,x,r,bend,c){
 let left=[],right=[],inner=[],shine=[];
 for(let i=0;i<=24;i++){
  let y=Math.floor(i*H/24),m=x+bend*Math.sin(i*Math.PI/24);
  let w=r*(.53+Math.pow(Math.abs(i/12-1),4)*1.6)+choose(-3,4)+Math.sin(i*.79)*3;
  let a=Math.floor(m-w),b=Math.floor(m+w*.85);
  left.push(a,y,a+choose(-3,3),y+6);right.unshift(b,y+6,b-3,y);
  inner.unshift(a+w*.51,y+6,a+w*.6,y);shine.unshift(a+3,y+6,a+8,y)
 }
 p.poly([...left,...right],c[0]);p.poly([...left,...inner],c[1]);p.poly([...left,...shine],c[2]);
 for(let j of [2,5,6,12,17,20,21,22]){
  let a=left[4*j],y=left[4*j+1],z=choose(5,18);
  p.chain([a-2,y+3,a+5,y,a+z,y-2,a+z+7,y-1],c[0],3);
  p.line(a-3,y,a+z,y-3,c[2]);
  p.line(a+z,y-3,a+z+3,y+4,c[0])
 }
}
function bank(p,y,n,c,dir){
 const pts=[];
 for(let x=0;x<W;x+=10){
  let z=y+dir*(Math.sin(x*Math.PI/160)*n+Math.sin(x*Math.PI/48)*n*.31+choose(-4,5));
  pts.push(x,Math.round(z));
 }
 pts.push(W,pts[1]);
 p.poly([0,dir===1?0:H,...pts,W,dir===1?0:H],c[0]);
 for(let j=0;j<pts.length-2;j+=2){
  let x=pts[j],v=pts[j+1],t=choose(8,44);
  spit(p,x,v-10*dir,t,choose(6,16),c,dir);
  if(j%6===0)spit(p,x+3,v-20*dir,choose(31,95),choose(9,23),c,dir)
 }
}
for(let x of [62,170,332,474,533,711,775,917])buttress(far,x,choose(14,35),choose(-33,22),mist);
bank(far,106,59,mist,1);bank(far,391,40,mist,-1);
for(let x of [209,386,581,834]){
 let y=choose(105,194);
 far.poly([x,y,x+10,y,x-35,355,x-72,366],'456c73');
 far.poly([x+16,y,x+18,y,x-26,355,x-36,351],'497176')
}
for(let [x,w,b] of [[92,36,-20],[302,18,26],[536,54,-46],[780,26,18],[897,16,-22]])buttress(pass,x,w,b,arch);
bank(pass,68,44,arch,1);bank(pass,442,30,arch,-1);
for(let [x,r,b] of [[160,46,21],[420,28,-12],[725,57,-9]]){
 buttress(mid,x,r,b,slate);
 for(let j=0;j<5;j++)stone(mid,x+choose(-r,r),choose(90,415),choose(18,31),choose(12,25),slate)
}
for(let [x,y,r] of [[117,192,86],[231,372,78],[417,127,48],[493,314,104],[738,207,65],[783,387,87]]){
 let end=x<350?178:x<640?415:720;
 mid.poly([x-r,y,x+r,y-8,end+9,y+47,end-4,y+69,end-14,y+38],slate[0]);
 for(let a=-r+12;a<r;a+=23){
  stone(mid,x+a,y-5,choose(10,24),choose(14,34),slate);
  if(a%3)spit(mid,x+a,y,choose(17,62),choose(5,9),slate,-1)
 }
}
bank(mid,38,19,slate,1);bank(mid,480,20,slate,-1);
for(let [x,y,s] of [[39,398,-1],[286,143,1],[460,430,-1],[651,112,1],[832,390,-1]]){
 let anchor=s>0?0:H;
 front.poly([x-68,anchor,x-38,y-s*17,x-20,y,x+21,y,x+34,y-s*7,x+54,anchor],lip[0]);
 for(let j=1;j<6;j++)stone(front,x+choose(-12,10),y+(anchor-y)*j/6,choose(13,34),choose(16,33),lip);
 for(let i=-3;i<4;i++){
  let a=x+i*9;
  spit(front,a,y,choose(26,91)-Math.abs(i)*7,choose(5,14),lip,s);
  stone(front,a,y-6,choose(8,21),choose(9,19),lip)
 }
}
// Collapse of the old vault. Cracks follow the load of the arch.
for(let [x,y,u,v] of [[8,236,135,130],[223,350,329,296],[353,180,492,78],[519,251,675,175],[798,302,960,167]]){
 let z=(x+u)/2;
 pass.poly([x,y-15,x+21,y-42,z-14,v,z+35,v+13,u,v+31,u+11,v+65,u-23,v+42,z+7,v+39,z-10,v+43,x+4,y],arch[0]);
 pass.chain([x+4,y-35,z-14,v+1,z+6,v+8],arch[2],4);
 for(let j=0;j<5;j++){
  spit(pass,z-4+j*8,v+31,choose(18,56),choose(4,9),arch);
  stone(pass,z-18+j*11,v+1,choose(9,19),choose(12,32),arch)
 }
}
// A continuous apron covers the bases of the foreground formations.
for(let x=0;x<W;x+=8){
 front.box(x,0,8,choose(7,19),lip[0]);
 front.box(x,489+choose(-4,14),8,32,lip[0])
}
function roots(p,x,y,h){
 for(let j=0;j<4;j++){
  let u=x+choose(-19,19),a=y,b=y+choose(19,h);
  for(;a<b;a+=7){
   let t=u+choose(-5,5);p.line(u,a,t,a+7,'151724',3);
   p.line(u,a,t,a+7,a>y+23?'594032':'735139');
   if(j%2)p.chain([t,a+7,t-5,a+9,t-6,a+16],'483336');
   u=t
  }
 }
}
far.save('CaveFar');pass.save('CaveArch');mid.save('CaveShelf');front.save('CaveSpurs');
// Eroded cap of the old grotto. A stepped rib overlaps the parallax origin.
const mouth=new Pix(720,344),vault=new Pix(780,310);
mouth.poly([73,0,720,0,720,344,0,344,0,197,40,122,41,91,63,42],slate[0]);
for(let i=0;i<13;i++)stone(mouth,choose(75,126),i*29,choose(27,56),choose(19,52),slate);
vault.poly([0,189,15,146,38,128,60,75,94,61,122,12,157,0,780,0,780,50,525,21,220,65,109,103,57,165],lip[0]);
for(let x=10;x<772;x+=19){
 let y=x<143?187-x*1.14:53+Math.cos(x*.026)*21+Math.sin(x*.051)*12;
 stone(vault,x,y-13,choose(19,34),choose(20,37),slate);
 if(x>90)spit(vault,x,y,choose(25,76),choose(6,15),lip);
 if(x<196)for(let a=-8;a<11;a+=3){
  let t=y-14+choose(-1,2);vault.box(x+a,t,6,4,'536039');vault.box(x+a,t-1,4,1,'948445');
  vault.line(x+a,t,x+a-2,t+choose(5,16),'485533')
 }
 if(x>84&&x<460&&x%3===0)roots(vault,x,y+2,108)
}
vault.poly([116,36,212,14,211,123,173,154,184,197,178,243,219,305,123,310,147,223,122,181,135,114],slate[0]);
for(let j=0;j<14;j++){
 let x=148+Math.round(Math.sin(j*.67)*12);
 stone(vault,x,j*22,choose(18,29),35,slate)
}
roots(vault,156,94,118);roots(vault,201,70,122);
for(let x=83;x<780;x+=28){stone(vault,x,choose(271,298),choose(22,42),49,lip);if(x%4===3)spit(vault,x,281,choose(18,65),12,slate,-1)}
mouth.save('Chasm');vault.save('Vault');
// Scattered skylight at the cave mouth, drawn in narrow, stepped planes.
let rays=new Pix(238,215);
for(let [a,w,c] of [[135,21,'ffdd9840'],[165,6,'fbdda929'],[177,37,'ffce8627'],[227,8,'ffd48e26']])
 for(let y=0;y<206;y++){
  let x=Math.round(a-y*.549);
  rays.box(x,y,w+Math.floor(y/21),1,c.slice(0,6)+[c.slice(6),'19','10','09','04'][~~(y/43)])
 }
rays.save("CaveSun");
