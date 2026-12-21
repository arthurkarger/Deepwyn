// Source-pixel lithography shared by the stationary hillside and cut faces.
// h and v are always measured from the first dual-grid vertex, even inside the porch.
const {Pix,dir}=require('./Pixels.cjs');
const {PNG}=require('pngjs'),fs=require('fs');
const {bed,clay,shale,fern:moss}=require('./Understory.cjs');
const chalk=['272531','40394b','514b5b','6b6670','8c8483','afa399','cebc9d','efd6a8'];
const mod=(x,w)=>(x%w+w)%w;
function pixel(p,x,y){
 let o=(mod(x,p.w)+mod(y,p.h)*p.w)*4;
 return Array.from(p.im.data.subarray(o,o+4))
}
const beds=[bed(false),bed(true)];
// A chipped lip, fine lamination and occasional mineral deposits. Shared contact depth <=2px.
const rim=[0,0,0,-1,-1,-1,0,1,1,1,0,0,0,0,-1,0,1,1,1,0,0,-1,-1,-1,-1,0,0,1,0,0,0,0];
function floorEdge(x){return rim[mod(x,32)]}
function edge(c,d,x,top,seed){
 let u=mod(x,64),drift=(u+seed*9)%19;
 if(d<0)return;
 if(!top){
  if(!d)return c[1];
  if(d===1||d===2)return c[2];
  if(d<=4&&drift<10)return c[3];
  if(d===5&&drift<7)return c[4];
  return
 }
 if(d===0)return c[drift<4?7:drift<10?6:5];
 if(d===1)return c[drift<7?5:4];
 if(d<4&&drift>14)return c[2];
 if(d===3&&u%14<7)return c[5];
 if(d===4&&u%14<9)return c[1];
 if(d<=6&&drift<5)return c[3]
}
// The masks repeat many scanlines. Store matching bytes literally for Deflate.
function pack(p,name){
 fs.writeFileSync(dir+'Art/'+name+'.png',PNG.sync.write(p.im,{filterType:0,deflateLevel:9,deflateStrategy:0}))
}
function normal(p,name,cell=0){
 let a=new Pix(p.w,p.h);
 function light(x,y,i,j){
  if(cell){i=Math.min(cell-1-x%cell,Math.max(-x%cell,i));j=Math.min(cell-1-y%cell,Math.max(-y%cell,j))}
  let n=4*((y+j)*p.w+x+i),v=p.im.data;
  return v[n+3]?(v[n]+v[n+1])/2:0
 }
 for(let y=0;y<p.h;y++)for(let x=0;x<p.w;x++){
  let dx=light(x,y,-1,0)-light(x,y,1,0),dy=light(x,y,0,1)-light(x,y,0,-1),v=126/Math.hypot(dx,dy,142);
  a.dot(x,y,[128+dx*v,128+dy*v,128+142*v])
 }
 pack(a,name+'_N')
}
function cut(){
 let solid=new Pix(256,256);
 for(let soil=0;soil<2;soil++){
  const c=soil?clay:shale,atlas=new Pix(256,2048);
  solid.paste(beds[soil],0,soil*128);
  for(let phase=0;phase<128;phase++)for(let mask=1;mask<=15;mask++){
   const nw=mask&1,ne=(mask>>1)&1,sw=(mask>>2)&1,se=mask>>3;
   for(let y=0;y<16;y++)for(let x=0;x<16;x++){
    let X=16*(phase%16)+x,Y=16*(phase>>4)+y;
    let u=(x+.5-floorEdge(Y+11))/16,v=(y+.5-floorEdge(X))/16;
    u=Math.max(0,Math.min(1,u));v=Math.max(0,Math.min(1,v));
    let l=nw*(1-v)+sw*v,r=ne*(1-v)+se*v;
    let t=l+(r-l)*u;
    if(t<(mask===6||mask===9?.535:.5))continue;
    let dx=r-l,dy=(sw-nw)*(1-u)+(se-ne)*u,vertical=Math.abs(dx)>Math.abs(dy);
    let d=Math.floor((t-.5)*16+.001);
    let col=pixel(beds[soil],X,Y);
    if(mask!==15){
     if(vertical&&d<4)col=c[dx>0?4-d:1+(d===3?1:0)];
     else col=edge(c,d,X,dy>0,0)||col;
     if(soil&&mask!==15&&dy>.5&&d<3&&X%64>18&&X%64<31)col=moss[d===0?3:1]
    }
    atlas.dot(16*mask+x,16*phase+y,col)
   }
  }
  let key=soil?'DEdge':'DStone';pack(atlas,key);normal(atlas,key,16);
 }
 solid.save('DBeds');normal(solid,'DBeds',16)
}
// Variations in the bedding are drawn across a whole ledge. The broken rim
// shares the direction of the highlights on the cut wall behind it.
function slab(p,x,y,w,h,c=shale,mirror=false){
 const {sin,cos,round,max,min,floor}=Math;
 const shape=[[0,2,4,4,8,12,14,14,17,18,22,23,22,24,21,16,16,12,7,5,0],
  [0,6,9,14,15,15,18,22,24,23,21,19,14,15,12,10,11,8,6,2,0],
  [0,4,7,9,14,14,15,18,22,24,23,24,21,18,19,14,10,8,7,6,0]][(w+h)%3];
 let prev=0;
 for(let u=0;u<=w;u++){
  let t=20*u/w,k=min(19,floor(t)),z=mirror?w-u:u,X=x+z;
  let crown=(shape[k]+(shape[k+1]-shape[k])*(t-k))*h/24;
  let height=max(1,min(h,round(crown+.038*h*sin(u*.43)+.58*cos(u*1.1))));
  let band=sin(z*.16)+.54*cos(z*.37)+sin(z*.055)*1.7;
  for(let j=0;j<height;j++){
   let top=height-j-1,drift=z-.24*j+1.6*sin(j*.29);
   let fold=j+band+sin(j*.21+z*.08)*1.7;
   let phase=fold+sin(fold*.28)*1.6,grain=mod(floor(phase),12);
   let ridge=cos(drift*.22)+.54*sin(drift*.45)-z/w;
   let light=1+(ridge>.05)+(ridge>.59)+(j>height*.69);
   if(grain>9&&ridge>-.42)light++;
   if(grain<2&&ridge<.35)light--;
   if(top<=2&&ridge>-.86)light=4;
   if(top===0)light=band>1.1?6:ridge>-.5?5:3;
   if(j<height*.14)light--;
   if(top>2&&j>height*.21&&absGap(drift,w,j)<1.07)light=0;
   p.dot(X,y-j,c[max(0,min(6,light))])
  }
  if(height>prev+2&&!mirror)p.line(X,y-height+1,X,y-height+min(4,height-prev),c[5]);
  prev=height
 }
 function absGap(d,w,j){return Math.abs(d-w*.44+2.6*sin(.24*j)+.58*cos(j))}
}
function beard(p,x,y,w,h){
 for(let j=0;j<w;j+=3){
  let z=(j*13+3)%7,t=y+Math.round(2*Math.sin(j*.27)),a=2+Math.round(h*(1+Math.cos(j*.43))/3);
  p.box(x+j,t,4,a,moss[1]);p.line(x+j,t+1,x+j+1,t+a+z,moss[1]);
  p.box(x+j,t-1,4,2,moss[2]);p.box(x+j+1,t-2,3,1,moss[z<3?4:3])
 }
}
module.exports={Pix,dir,slab,beard,normal,pixel,beds,shale,clay,moss,chalk,edge,floorEdge,cut};
