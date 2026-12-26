// Run with node Tools/Explorer.cjs --steel. All pivots use the existing
// anatomically keyed feet, knees, hip, shoulder, wrist and pick trajectories.
const {Pix,dir}=require('./Pixels.cjs'),{PNG}=require('pngjs'),fs=require('fs');
const P=[
 ['3d2430','704036','a7633d','da9450','fed476'],
 ['432534','873f32','bb6837','ea944b','ffe49a'],
 ['27263b','494a5e','7e7e89','b7b8b5','fcf0c9'],
 ['1d1d31','343445','4f5468','8e99a4','f7dfaa'],
 ['192938','24505c','488989','93cabe','e1ffec']
],gold='f4bf62',oak='824231',skin='f7aa62',dark='201928';
const suits=P.map(()=>new Pix(16*32,53*32)),belts=new Pix(16*32,40*32),weapons=P.map((_,i)=>new Pix(16*96,(i?22:28)*72)),picks=new Pix(16*80,13*64);
function tile(sheet,p,id,cols=16){sheet.paste(p,(id%cols)*p.w,Math.floor(id/cols)*p.h)}
function plate(p,t,k,pose,y,roll){
 let [h,x,a,b,c,d,e,f,g,i,j,l]=pose,hip=12+h,z=P[t];
 const B=(u,v,w,h,c)=>p.box(16+u,32-v-h,w,h,c),L=(u,v,w,h,c,n=1)=>p.line(16+u,31-v,16+w,31-h,c,n);
 if(roll>=0){
  const [cx,cy,hx,hy,kx,ky,fx,fy]=[[9,8,-4,7,-3,8,-10,6],[5,4,-5,9,-6,13,-5,18],[-2,4,1,12,4,16,10,14],[-8,9,4,9,7,9,12,3]][roll];
  if(k===0){B(cx-3,cy,7,3,z[1]);B(cx-2,cy+2,5,2,z[2]);B(cx-1,cy+3,3,1,z[4]);B(cx-4,cy,8,1,z[3]);}
  if(k===1){L(hx,hy,cx*.65,cy+1,z[1],5);L(hx,hy+1,cx*.65,cy+2,z[3],2);B(hx,hy,2,1,gold)}
  if(k===2){L(hx,hy,kx,ky,z[1],3);L(kx,ky,fx,fy,z[2],2);B(kx-1,ky,3,1,z[3])}
  if(k===3){L(fx,fy,fx+3,fy-1,z[1],3);L(fx,fy+1,fx+2,fy,z[3])}
  return
 }
 if(k===0){
  B(x-4,y+5,8,3,z[0]);B(x-3,y+7,6,3,z[1]);B(x-2,y+8,5,2,z[2]);
  B(x-3,y+6,7,2,z[2]);B(x-4,y+5,9,1,z[3]);B(x-2,y+9,4,1,z[3]);B(x+1,y+8,2,1,z[4]);
  B(x-3,y+2,2,4,z[1]);B(x-2,y+3,1,2,z[3]);
  if(t===0){B(x-4,y+4,3,2,oak);B(x-2,y+5,1,1,gold);B(x-3,y+7,1,1,z[4]);}
  if(t===1){L(x-3,y+5,x+2,y+9,z[3]);B(x+1,y+6,1,4,gold);B(x+4,y+3,1,3,z[3])}
  if(t===2){B(x-4,y+1,2,5,z[1]);B(x-4,y+2,1,1,z[3]);B(x+3,y+3,1,3,z[3]);B(x-1,y+5,5,1,z[4])}
  if(t===3){B(x-4,y+2,3,3,z[2]);B(x-2,y+2,6,1,z[2]);B(x+4,y+3,1,3,z[3]);B(x+1,y+6,2,4,z[3]);B(x+2,y+8,1,1,z[4]);B(x-1,y+5,1,1,gold)}
  if(t===4){L(x-5,y+10,x,y+6,z[2],2);L(x-5,y+11,x,y+7,z[4]);L(x-2,y+10,x+3,y+6,z[3]);B(x+1,y+5,2,2,z[4]);B(x+2,y+6,1,1,'509b91')}
 }
 if(k===1){
  L(0,hip+2,x,y-2,z[0],6);L(1,hip+2,x+1,y-2,z[2],5);L(2,hip+3,x+2,y-2,z[3],2);
  B(-3,hip,7,2,z[1]);B(-3,hip+1,6,1,z[3]);B(1,hip,2,2,gold);
  if(t===0){L(x-2,y-1,2,hip+2,z[1],2);B(0,hip+4,1,1,z[4]);B(x+2,y-2,1,1,z[4])}
  if(t===1||t===3)for(let q=2;q<=4;q+=2){B(-2,hip+q,5,1,z[1]);B(1,hip+q,2,1,z[4])}
  if(t===2)for(let q=2;q<6;q++)for(let v=-2;v<3;v+=2)B(v+q%2,hip+q,1,1,q%2?z[1]:z[3]);
  if(t===4){L(x-2,y-1,1,hip+3,z[4]);L(1,hip+3,x+3,y-1,z[3]);B(1,hip+4,1,2,gold)}
  let w=t===3?7:t===0?4:5;
  B(x-3,y-3,w,3,z[1]);B(x-2,y-2,w-1,2,z[2]);B(x-2,y-1,w-2,1,z[4]);B(x-2,y-3,1,1,gold);
  if(t===3||t===4)B(x-4,y-4,4,1,z[3]);
 }
 for(const [u,v,m,n,near] of [[e,f,g,i,0],[a,b,c,d,1]]){
  if(k===2){
   L(0,hip-1,u,v,z[0],3);L(u,v,m,n+2,z[1],2);L(0,hip-1,u,v,z[near+1],2);
   B(u-1,v,3,t>1?2:1,z[near+2]);if(t>=2)B(u,v+1,1,1,z[4]);
   if(t===3)B(u-2,v+2,4,1,z[2]);if(t===4)L(u+1,v,1,hip-1,z[3])
  }
  if(k===3){
   let ankle=(m+u)/2;
   L(m,n+1,ankle,n+4,z[0],3);B(m-1,n,5,1,z[0]);B(m,n+1,4,1,z[near+1]);
   L(m,n+2,ankle,n+4,z[near+1],2);B(ankle-1,n+4,t===3?4:3,1,z[3]);B(m+2,n+1,1,1,z[4]);
   if(t===0||t===1)B(m,n+2,1,1,gold);if(t===4)L(m+1,n+1,m+4,n+2,z[3]);
  }
 }
}
// Grip-centred weapons. Tier changes length, forgings, guard and edge profiles.
function weapon(p,k,t,x,y,angle,n,pose,scale=1){
 const z=k===0&&t===0?[dark,"57404a","8a6860","b39883","e3cfaa"]:P[t],a=angle*Math.PI/180,u=Math.cos(a)*scale,v=Math.sin(a)*scale;
 const point=(r,s)=>[x+u*r-v*s,y-v*r-u*s];
 const l=(r,s,o,q,c,w=1)=>p.line(...point(r,s),...point(o,q),c,w);
 const tip=(s,e,w)=>{l(s,0,e-2,0,z[0],w+2);l(s,0,e-2,0,z[2],w);l(s,1,e,0,z[4]);l(s,-1,e-2,0,z[3])};
 if(k===4){
  let length=10+t,draw=pose===0?2+n:pose===1&&n===0?6:2;
  for(let side of [-1,1]){
   let h=length*side;
   l(0,0,-1,h*.58,dark,3);l(0,h*.5,-4,h,oak,2);l(0,0,0,h*.55,'d49252',2);
   l(0,h*.55,-4,h,'f0c07b');l(-4,h,-4-draw,0,'c9aaa0');
   if(t>1)l(0,h*.28,-1,h*.54,z[3],2);
   if(t>2)l(-4,h,-2,h+side,z[4],2);
   if(t===4)l(0,h*.5,2,h*.72,z[3]);
  }
  if(pose===0){l(-4-draw,0,6,0,'e1ab63');l(4,-1,7,0,z[4]);l(-3-draw,-1,-1-draw,0,'a34a2c')}
  l(-1,-2,0,2,oak,2);return
 }
 let long=6+(k===0?10:k===1?1:k===2?12:k===3?22:10)+t;
 if(k===5)long=16;
 const rear=k===3?-12:k>=2?-5:-3;
 l(rear,0,long,0,dark,3);l(rear,0,long,0,oak,2);l(rear,1,long,1,'dc9856');
 if(k<2){
  tip(3,long,k===1?1:t>=3?4:2);
  let h=k===1?2:3+(t%2);
  l(3,-h,3,h,'98422e',2);l(3,-h,3,h,gold);
  if(t===2||t===4){l(3,h,5,h+1,z[3]);l(3,-h,5,-h-1,z[3])}
  if(t>2)l(5,0,long-5,0,z[1]);
  if(t===0){l(8,1,9,0,'69544d');l(12,-1,13,-1,'3b3439')}
  l(-3,0,-2,0,z[4],2)
 }else if(k===2){
  let h=4+t;
  l(long-3,-2,long-3,h-2,z[0],5);
  for(let d=-3;d<=h;d++){
   let edge=long+Math.round(2.5*(1-((d-2)/h)**2));
   l(long-4-Math.max(0,d-3),d,edge,d,z[d<1?1:2]);l(edge-1,d,edge,d,z[4])
  }
  l(long-3,-3,long-6,-5,z[3],2);l(long-4,0,long-2,0,gold);
  if(t>2)l(long-6,h-1,long-1,h,z[3]);if(t===4)l(long-4,3,long-1,1,z[4])
 }else if(k===3){
  tip(long-5-t,long+2,t>=3?3:2);l(long-7,0,long-6,0,gold,3);
  if(t>1)l(long-7,-2,long-5,2,z[3]);if(t===4)l(long-5,-1,long-1,-4,z[3])
 }else{
  for(const d of [-1,1]){
   l(16,0,15,d*4,z[0],4);l(15,d*4,12,d*(7+t*.7),z[0],2);
   l(16,0,15,d*4,z[2],2);l(15,d*4,12,d*(7+t*.7),z[3]);l(17,0,16,d*4,z[4])
  }
  l(15,0,17,0,gold,2);if(t===0){l(16,-3,15,-2,'7d4635');l(4,0,6,0,'513331')}
  if(t>=3)l(13,-3,14,3,z[1],2);
 }
 if(k>1&&t>1)l(3,0,6,0,z[2],2);
 if(t===4)l(3,0,4,0,'a8f3d5',2);
 l(0,0,1,0,skin,2)
}
function frame(r,n,pose,y,figure,tools,blade){
 let index=r<7?r*12+n:84+(r-7)*8+n;
 for(let t=0;t<5;t++)for(let k=0;k<4;k++){
  let p=new Pix(32,32);
  plate(p,t,k,pose,y,r===18&&n>=2&&n<=5?n-2:-1);
  tile(suits[t],p,index*4+k)
 }
 // Belt loop follows the back hip. Fold it behind the pack during the roll.
 for(let j=0;j<3;j++){
  const p=new Pix(32,32),x=12+Math.round(pose[1]*.38),v=20-pose[0];
  if(r!==18||n<2||n>5){
   const c=['eda744','ffbf5d','81d3c3'][j],z=P[j===0?0:j===1?2:4];
   p.line(x+1,v-1,x,v+1,gold);p.box(x-2,v+1,5,5,z[0]);p.box(x-1,v+2,3,3,c);
   p.line(x-2,v+1,x+2,v+1,z[3]);p.box(x,v+2,1,2,'fff4c0');
   if(j>0)p.line(x-2,v+5,x+2,v+5,z[3]);if(j===2)p.dot(x+1,v+3,z[2]);
  }
  tile(belts,p,index*3+j)
 }
 if(r<7)return;
 if(r<12){
  const [x,dy,u,v]=tools[r-7][n];
  for(let t=0;t<=4;t++){
   let p=new Pix(80,64);p.paste(figure(pose),24,16);
   if(n!==4)weapon(p,5,t,40+x,47-dy,Math.atan2(v,u)*180/Math.PI,n,r);
   tile(picks,p,t*40+(r-7)*8+n)
  }
  return
 }
 const row=r-12;
 for(let k=0;k<5;k++)for(let t=k===0?0:1;t<=4;t++){
  let p=new Pix(96,72),a=pose.slice(),[,,,,,x,v,angle]=blade.rows[row][n];
  if(row===6&&n>=2&&n<=5){let q=new Pix(80,64);blade.tuck(q,n);p.paste(q,8,6)}
  else{
   if(k===3&&row===1){x=[3,1,4,12,13,10,7,5][n];v=15+a[0];angle=[22,14,4,0,-2,0,9,16][n];a[10]=x;a[11]=v;a[12]=x-6;a[13]=v-1}
   if(k===4&&row!==6){x=10+a[1];v=17+a[0];angle=0;a[12]=x;a[13]=v;a[10]=x-6-(row===0?n:0);a[11]=v}
   if(k===2&&row===3){a[12]=x-2;a[13]=v-1}
   p.paste(figure(a),32,22);
  }
  if(row!==6){
   if(k<3&&row>0&&row<6&&(n===3||n===4)){
    let [,,,,,u,b,g]=blade.rows[row][n-1],size=[16,7,18][k]+t;
    for(let h=0;h<42;h++){
     let f=h/42,d=(g+(angle-g)*f)*Math.PI/180;
     let tx=48+u+(x-u)*f,ty=53-b-(v-b)*f;
     p.line(tx+Math.cos(d)*(size-2),ty-Math.sin(d)*(size-2),tx+Math.cos(d)*size,ty-Math.sin(d)*size,[233,208,164,Math.round(f*135)])
    }
   }
   weapon(p,k,t,48+x,53-v,angle,n,row)
  }
  tile(weapons[k],p,(t===0?4:t-1)*88+row*8+n)
 }
}
function save(){belts.save("SBelt");for(let i=0;i<5;i++){suits[i].save('SSuit'+i);weapons[i].save('SArms'+i)}picks.save('SPicks')}
module.exports={frame,save,weapon,P,plate};
