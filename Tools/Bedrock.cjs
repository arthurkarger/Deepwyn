// Source-pixel lithography shared by the stationary hillside and cut faces.
// h and v are always measured from the first dual-grid vertex, even inside the porch.
const {Pix,dir}=require('./Pixels.cjs');
const {PNG}=require('pngjs'),fs=require('fs');
const shale=['1e1c2a','292635','363241','494454','605b65','78747a','9e9382','d2b691','f8d597'];
const clay=['271f29','392a32','493339','60413d','795344','997055','c99565','edc07c','ffdb89'];
const chalk=['272531','40394b','514b5b','6b6670','8c8483','afa399','cebc9d','efd6a8'];
const moss=['263237','34443b','536042','838246','aea154'];
const mod=(x,w)=>(x%w+w)%w;
function pixel(p,x,y){
 let o=(mod(x,p.w)+mod(y,p.h)*p.w)*4;
 return Array.from(p.im.data.subarray(o,o+4))
}
// Discontinuous fracture lines crossing intact beds, drawn in a single 256 x 128 field.
function field(soil){
 let p=new Pix(256,128),c=soil?clay:shale;
 let levels=[0,7,23,47,53,70,95,108,128];
 const cuts=[[11,44,81,161,183],[34,51,103,139,198,217],[27,84,113,142,205,226],[9,46,53,88,142,171,234],[6,42,132,164,204],[21,54,108,129,181,231],[23,101,149,189,246],[7,36,66,121,150,192,237]];
 const folds=[2,5,6,6,7,4,3,1,0,-3,-7,-8,-9,-7,-5,1,2];
 let slope=(x,j)=>{
  let k=x>>4,t=x%16/16;
  return Math.round(levels[j]+folds[k]+(folds[k+1]-folds[k])*t+1.4*Math.cos(x*Math.PI/32+j%8*.75))
 };
 for(let x=0;x<256;x++)for(let j=0;j<8;j++){
  let y=slope(x,j),e=slope(x,j+1),r=cuts[j],k=r.findLastIndex(t=>t<=x);
  if(k<0)k=r.length-1;
  let a=mod(x-r[k],256),w=mod(r[(k+1)%r.length]-r[k],256),f=(k+3*j)%5;
  for(let t=0;t<e-y;t++){
   let i=f===1?1:f===3&&t<7?3:2;
   if(t<2&&a>3&&a<w-4)i=3+(f===2?1:0);
   if(t>e-y-4)i=1;
   if(t===0&&f!==4)i=1;
   if(a>4&&a<w*.43&&t===2)i=4;
   p.dot(x,mod(y+t,128),c[i]);
  }
 }
 function stroke(a,z,w=1){
  for(let sx of [-256,0,256])for(let sy of [-128,0,128])
   p.chain(a.map((v,k)=>v+(k%2?sy:sx)),z,w)
 }
 for(let [j,row] of cuts.entries())for(let [k,u] of row.entries()){
  let y=slope(u,j),h=slope(u,j+1)-y,d=k%3===1?-1:1;
  let a=[u+3*d,y-1,u,y+4,u+2*d,y+h*.53,u-4*d,y+h];
  stroke(a,c[1],3);stroke(a.map((v,i)=>v+(i%2?0:2)),c[3]);
  if(k%3===1)stroke(a,c[0]);
 }
 for(let a of [[13,1,17,13,25,18,22,29,35,39,36,46,51,47],[82,23,71,35,72,46,62,51,52,64,54,76],[135,72,142,67,147,53,145,50,159,32,171,31,177,24],[215,57,210,67,221,78,222,95,232,103,225,118,227,128],[222,90,209,92,206,97,184,101],[241,25,252,31,259,29,265,40],[83,114,91,118,89,128,101,141]]){
  stroke(a.map((v,k)=>v+(k%2?0:2)),c[3],2);stroke(a,c[0],2);
  stroke(a.slice(0,6).map((v,k)=>v+(k%2?0:-1)),c[4])
 }
 for(let [x,y,w,h,d] of [[-8,26,41,12,0],[42,10,31,18,1],[63,52,43,12,1],[112,36,34,19,0],[143,89,55,18,1],[183,34,42,17,0],[79,105,35,11,1],[209,114,55,14,1],[12,88,28,18,0],[126,121,24,13,0]]){
  for(let dx of [-256,0,256])slab(p,x+dx,y,w,h,[c[1],c[1],c[2],c[2],c[3],c[3],c[4]],d)
 }
 if(soil){
  for(let [x,y,g] of [[7,21,1],[56,72,-1],[103,36,1],[178,88,1],[227,12,-1]]){
   let a=[x,y,x+g*3,y+9,x+g*12,y+15,x+g*9,y+23,x+g*14,y+37];
   stroke(a,c[0],3);stroke(a,c[4]);stroke([x+g*10,y+21,x+g*3,y+26,x+g*2,y+31],c[0]);
   stroke([x+g*4,y+10,x+g*10,y+11,x+g*16,y+8],c[5])
  }
 }
 return p
}
const beds=[field(false),field(true)];
// A chipped lip, fine lamination and occasional mineral deposits. Shared contact depth <=2px.
const rim=[0,0,0,-1,-1,-1,0,1,1,1,0,0,0,0,-1,0,1,1,1,0,0,-1,-1,-1,-1,0,0,1,0,0,0,0];
function floorEdge(x){return rim[mod(x,32)]}
function edge(c,d,x,top,seed){
 let u=mod(x,64),drift=(u+seed*9)%19;
 if(d<0)return;
 if(!top){
  if(!d)return c[0];
  if(d===1||d===2)return c[1];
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
// Three linked facets with worn shoulders, chipped brows and a deep undercut.
function slab(p,x,y,w,h,c=shale,mirror=false){
 function path(a){return a.map((v,k)=>k%2?y-Math.round(h*v/24):x+Math.round(w*(mirror?40-v:v)/40))}
 const poly=(a,i)=>p.poly(path(a),c[i]),line=(a,i)=>p.chain(path(a),c[i]);
 poly([0,0,2,6,7,9,9,16,14,18,17,23,26,24,31,20,31,16,36,14,40,4,36,-1],0);
 poly([1,2,4,6,9,9,10,15,15,18,18,23,24,24,21,15,17,13,18,9,13,5],3);
 poly([12,4,18,11,21,16,25,24,31,20,30,15,27,13,26,6,21,2],2);
 poly([22,2,29,12,32,15,36,13,40,5,31,6],1);
 poly([8,9,10,15,17,18,24,17,21,14,12,13],4);
 poly([16,20,18,23,26,24,30,20,24,21,22,19],5);
 line([3,6,9,9,10,15,16,18],5);line([18,23,25,24],6);
 line([18,10,28,13,30,16,35,14],0);line([30,10,33,12,35,11],3);
 line([8,5,11,10,15,12],2);line([3,3,8,4],4)
}
function beard(p,x,y,w,h){
 for(let j=0;j<w;j+=3){
  let z=(j*13+3)%7,t=y+Math.round(2*Math.sin(j*.27)),a=2+Math.round(h*(1+Math.cos(j*.43))/3);
  p.box(x+j,t,4,a,moss[1]);p.line(x+j,t+1,x+j+1,t+a+z,moss[1]);
  p.box(x+j,t-1,4,2,moss[2]);p.box(x+j+1,t-2,3,1,moss[z<3?4:3])
 }
}
module.exports={Pix,dir,slab,beard,normal,pixel,beds,shale,clay,moss,chalk,edge,floorEdge,cut};
