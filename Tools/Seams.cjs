// A 64 px continuous rock drawing cut on the dual lattice. Each vertex reads
// NW, NE, SW and SE occupancy. Outlines live on the vertex, not on a block.
const {Pix,dir}=require('./Pixels.cjs'),fs=require('fs'),{PNG}=require('pngjs');
const shale=['241e35','343045','443d53','514b62','655f75','79768a','a59e9b','e7d1aa'];
const clay=['342032','553035','794037','934e3c','ac6344','c5814f','e2a461','ffcd87'];
function bedding(c,soil){
 let p=new Pix(64,64);
 p.box(0,0,64,64,c[2]);
 const beds=[[-9,4,32,11,1],[23,2,29,9,2],[46,-4,24,11,3],[2,14,19,8,3],[18,10,44,13,3],
 [-6,23,36,14,1],[29,24,16,9,3],[43,20,26,16,2],[9,36,27,10,3],[37,37,31,9,3],
 [-6,46,24,8,2],[17,45,38,10,2],[51,47,28,12,1],[4,54,18,9,3],[23,54,26,8,2]];
 for(let [a,b,w,h,k] of beds)for(let u of [-64,0,64])for(let v of [-64,0,64]){
  let x=a+u,y=b+v;
  if(x>64||y>66||x+w<0||y+h<0)continue;
  p.poly([x,y+2,x+6,y,x+w-5,y-2,x+w,y+1,x+w-3,y+h-3,x+4,y+h,x+1,y+h-3],c[1]);
  p.poly([x+1,y+2,x+5,y,x+w-6,y-2,x+w-2,y+1,x+w-6,y+h-5,x+5,y+h-3],c[k]);
  p.chain([x+3,y+2,x+8,y+1,x+w-7,y-1],c[k+1],2);
  if(k===1||w>27){
   p.chain([x+6,y-1,x+3,y+4,x+5,y+6,x+3,y+h],c[0]);
   p.line(x+w-11,y+2,x+w-6,y+1,c[4])
  }
 }
 if(soil){
  for(let [x,y,d] of [[7,-2,1],[41,15,-1],[58,29,-1],[25,39,1]]){
   p.chain([x,y,x+3*d,y+7,x-2*d,y+14,x,y+20,x+6*d,y+23],c[0],2);
   p.chain([x,y,x+3*d,y+6,x-2*d,y+13],c[5]);
   p.chain([x-2*d,y+14,x-8*d,y+17,x-9*d,y+21],c[1])
  }
  for(let [x,y] of [[16,26],[38,6],[46,36],[4,55],[32,47]]){
   p.poly([x,y+1,x+4,y-1,x+7,y+2,x+2,y+4],shale[1]);p.box(x+1,y,4,2,shale[4])
  }
 }
 return p.im.data
}
for(let soil=0;soil<=1;soil++){
 const c=soil?clay:shale,base=bedding(c,soil),sheet=new Pix(256,256);
 for(let n=0;n<16;n++)for(let m=1;m<16;m++){
  let a=m&1,b=(m>>1)&1,d=(m>>2)&1,e=m>>3;
  let xx=n%4*16,yy=(n>>2)*16;
  function field(x,y){
   let X=x+xx,Y=y+yy;
   let u=(x+.5+(1.4*Math.sin(Y*.393)+.78*Math.sin(Y*.883+1)))/16;
   let v=(y+.5+1.25*Math.sin(X*.295+1)+.74*Math.sin(X*.785))/16;
   u=Math.max(0,Math.min(1,u));v=Math.max(0,Math.min(1,v));
   return (a*(1-u)+b*u)*(1-v)+(d*(1-u)+e*u)*v
  }
  for(let y=0;y<16;y++)for(let x=0;x<16;x++){
   const t=field(x,y);
   if(t<(m===6||m===9?.525:.466))continue;
   let X=xx+x,Y=yy+y,i=(X+64*Y)*4,color=Array.from(base.subarray(i,i+4));
   const top=field(x,y+1)>field(x,y-1)+.018;
   let patch=(Math.floor(X/4)+Math.floor(Y/3))%5;
   if(t<.525)color=c[top?patch===2?7:6:1];
   else if(t<.62)color=c[top?patch===1?6:5:3];
   else if(t<.72&&top)color=c[4];
   else if(t<.79&&patch<3)color=c[1];
   if(top&&t<.6&&soil&&X>=17&&X<27)color=t<.51?'bfac61':'717042';
   sheet.dot(m*16+x,n*16+y,color)
  }
 }
 sheet.save(soil?'DEdge':'DStone');
 // normal derived from the drawn facets for torch relief
 let normal=new Pix(256,256);
 for(let y=0;y<256;y++)for(let x=0;x<256;x++){
  function z(i,j){let px=x+Math.min(15-x%16,Math.max(-x%16,i)),py=y+Math.min(15-y%16,Math.max(-y%16,j));return sheet.im.data[(px+py*256)*4]}
  const u=z(-1,0)-z(1,0),v=z(0,1)-z(0,-1),k=126/Math.hypot(u,v,105);
  normal.dot(x,y,[Math.round(128+u*k),Math.round(128+v*k),Math.round(128+105*k)])
 }
 normal.save((soil?'DEdge':'DStone')+'_N');
}
const veins=new Pix(320,80);
const hues=[
 ['181526','292435','3b3645','80737a'],['633332','a75038','dc8149','ffc37c'],
 ['494452','857a7c','b6afa6','f8dcad'],['844128','ca7422','f3b53c','fff5a3'],['15455b','238c98','36d3c9','b1ffeb']];
for(let k=0;k<5;k++)for(let m=0;m<20;m++){
 let p=new Pix(16,16),c=hues[k],u=6+(m*7+k)%5,v=6+(m*3+k)%4;
 let arms=[[8,0,5,4],[15,7,12,8],[8,15,10,12],[0,7,4,6]];
 function flake(x,y,r){
  p.poly([x-r-1,y,x-r+1,y-r,x+1,y-r-1,x+r,y-1,x+r-1,y+2,x-2,y+3],'282032');
  p.poly([x-r,y,x+1,y-r,x+r,y-1,x+1,y+2,x-2,y+1],c[1]);
  p.chain([x-r,y,x,y-r+1,x+r-1,y-1],c[2]);p.line(x-1,y-r+1,x+1,y-r,c[3]);
  if(k===4){p.poly([x-1,y,x-2,y-3,x+1,y-5,x+2,y-3,x+1,y+1],c[2]);p.line(x+1,y-5,x,y,c[3])}
 }
 arms.forEach(([x,y,a,b],j)=>{
   if(m>=16||!(m&(1<<j)))return;
   p.chain([x,y,a,b,u,v],c[0],4);p.chain([x,y,a,b,u,v],c[1],2);
   p.line(a,b-1,u,v-1,c[2]);if((j+m)%3!==1)flake(a,b,2)
 });
 flake(u,v,3);flake(u>7?4:11,v>7?4:11,2);
 p.box(12-(m%4),4,2,1,c[2]);p.dot(3,11,c[3]);veins.paste(p,m*16,k*16)
}
veins.save('DVeins');
const marker=new Pix(16*20,20);
for(let m=0;m<16;m++){
 let p=new Pix(20,20);
 for(let s=0;s<4;s++){
  let edge=(m>>s)&1;
  for(let j=0;j<16;j++){
   let x=j+2,y=edge?1+Math.round(Math.sin((j+3*s)*.51)):3+Math.round(Math.sin((j+4)*.35));
   for(let z=0;z<s;z++)[x,y]=[19-y,x];
   if(edge||j===3||j===4||j===11||j===12)p.dot(x,y,edge?'ffed9c':'f7be59b0');
   if(edge&&(j===3||j===9))p.box(x,y,2,2,'fff3bd')
  }
 }
 if(!m)p.chain([8,10,10,8,12,10,10,12,8,10],'ffeab4');
 marker.paste(p,m*20,0)
}
marker.save('DMark');
const chips=new Pix(64,16),crack=new Pix(16,16);
for(const [i,lines] of [
 [[9,8,6,6,6,3],[7,7,12,6]],[[8,8,7,11,4,13,4,15],[7,8,3,8,1,6]],
 [[9,8,12,10,13,14],[10,7,13,5,13,2]],[[4,8,3,11,0,12],[6,5,3,4,2,1],[11,10,15,9]]
].entries()){
 for(let a of lines){crack.chain(a,'170f22',2);crack.chain(a.map((z,j)=>j%2?z:z-1),'efba84');crack.chain(a,'0e0b17')}
 chips.paste(crack,16*i,0)
}
chips.save('DChip');
let fx=new Pix(12*8,8);
for(let [j,c] of ['ac6d45','ab9f9c','493e4a','e27942','b5c7dc','fcbc21','45ded8','ffbf47','ffebaf','74e2ff','7a6d77','9dc6d0'].entries()){
 let p=new Pix(8,8);
 if(j<7){p.poly([1,4,3,1,6,2,5,6,2,6],'33233a');p.poly([1,3,3,1,6,2,5,4,3,5],c);p.line(2,3,4,2,hues[j-2]?.[3]||'efc091')}
 else if(j===10)p.oval(4,4,3,2,'ada0a495');
 else if(j===11){p.oval(4,4,1,2,c);p.dot(4,5,'f0ffff')}
 else{p.line(2,6,5,1,c);p.box(3,3,2,2,'fff4d9')}
 fx.paste(p,j*8,0)
}
fx.save('DShards');
