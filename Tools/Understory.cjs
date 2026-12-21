// Valley's bark, alder and fern ramps at the same 1:1 authoring grid.
const {Pix,dir,mix,rgba}=require('./Pixels.cjs');
const bark=['221e2c','302333','49313a','724640','9a6547','be8553'];
const fern=['102637','133c42','285949','49854a','94ac4c','d8c869'];
const shale=['191c2b','222639','2b3145','373e50','494e5d','5f6066','79756f','a1937b','d6b17c'];
const clay=['241f2c','302533','40303a','51393b','68463e','855740','a9714a','cc914e','ecc06f'];
const mod=(x,n)=>(x%n+n)%n, {sin,cos,round,floor,abs,min,max}=Math;
function rng(seed){return ()=>((seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296)}
// Grow a bark ridge in tapered strokes with a discontinuous, sunward rim.
function root(p,x,y,dx,dy,w,levels,seed,pal=bark,foliage=false){
 let r=rng(seed),k=dx>0?1:-1;
 function branch(x,y,dx,dy,w,n){
  let len=max(4,round(Math.hypot(dx,dy))),last=[x,y],off=r()*4;
  let fork=n>0?.32+r()*.28:2;
  for(let i=1;i<=len;i++){
   let t=i/len,f=t*(1-t),z=(sin(t*8+off)*.27+cos(t*17+off)*.065)*len*f;
   let X=x+t*dx+dy/len*z,Y=y+t*dy-dx/len*z;
   let h=max(1,round(w*(1-t*.85))),a=dy/len*h*.3,b=-dx/len*h*.3;
   p.line(...last,X,Y,pal[1],h);
   if(h>=3)p.line(X,Y,X+a,Y+b,pal[2],round(.45*h));
   if(h>=2&&sin(t*23+off)>.05)p.dot(X+a,Y+b,pal[h>4?4:3]);
   if(t>=fork){
    let s=dx>=0?-1:1;branch(X,Y,dx*.19+s*dy*.41,dy*(.2+r()*.4),w*.44,n-1);fork+=.39
   }
   last=[X,Y]
  }
  if(foliage&&w>1)frond(p,...last,5,4,seed+len,Array.isArray(foliage)?foliage:fern);
 }
 branch(x,y,dx,dy,w,levels)
}
function frond(p,x,y,w,h,seed,c=fern){
 const r=rng(seed);
 for(let j=0;j<=w*2;j++){
  let u=x-w+j,fall=abs(j/w-1),a=round(y-h*(1-fall)*(.8+r()*.5));
  p.line(u,y,u,a,c[1],2);p.line(u,a,u+2,a-1,c[2]);
  if(r()>.55)p.line(u-1,a-1,u+1,a-2,c[3]);
  if(r()>.8)p.dot(u+1,a-2,c[4])
 }
}
function tuft(p,x,y,w,h,seed,c=fern){
 let r=rng(seed);
 frond(p,x,y,w,h*.4,seed,c);
 for(let i=0;i<w*1.2;i++){
  let a=x+w*(r()*2-1),u=a+round((r()-.5)*w*.9),v=y-round(h*(.25+r()*.8));
  p.line(a,y,u,v,c[2]);if(i%2)p.line(u,v,u-1,v+2,c[4]);
  for(let j=1;j<5;j++){let k=j/5,t=a+(u-a)*k,b=y+(v-y)*k;p.line(t,b,t+(j%2?1:-1)*2,b-2,c[1+(j>>1)])}
 }
}
// The strata wrap in both directions. Fractures thin out inside the shadow;
// no outlines enclose individual stones or cells.
function bed(soil){
 const c=soil?clay:shale,p=new Pix(256,128),r=rng(58),tau=2*Math.PI;
 const row=[0,9,14,32,37,51,72,79,102,114,123,128];
 for(let x=0;x<256;x++){
  let u=tau*x/256;
  for(let y=0;y<128;y++){
   let v=y*tau/128;
   let slope=sin(2*u+sin(v)*.34)*4+cos(u)*6+sin(5*u+v)*2+sin(11*u-v)*1.35+sin(u*39+v*3)*.46;
   let i=mod(round(y+slope),128),j=row.findIndex(t=>t>i)-1,h=i-row[j],H=row[j+1]-row[j];
   let cut=sin(3*u+1.3*j)+.74*sin(7*u+2*j)+.2*cos(18*u+v);
   let tone=2+(cut>.52?1:cut<-.76?-1:0);
   if(h<=H*.23&&cut>-.37)tone++;
   if(h>H*.7&&tone>1)tone--;
   if(h===0&&cut>.45)tone=4+(cut>1.2?1:0);
   if(h===H-1&&cut<.43)tone=1;
   if(sin(u*2+v*3)+cos(5*u-v*2)>1.46&&tone<4)tone++;
   p.dot(x,y,c[tone])
  }
 }
 function stroke(a,z,w=1){
  for(let sx of [-256,0,256])for(let sy of [-128,0,128])p.chain(a.map((v,k)=>v+(k%2?sy:sx)),z,w)
 }
 for(let a of [[6,-4,13,11,11,15,14,20,17,21,22,30,19,37,7,39], [17,21,26,18,30,22,41,20],[45,53,53,49,74,49,82,44,86,37,91,34,95,25],[74,49,76,53,85,58,83,62],[117,67,132,63,140,64,152,59,154,52,158,49,157,44,170,27,180,24],[149,61,155,68,164,69,178,76],[203,56,199,63,205,71,205,80,211,83,218,96,211,103,213,117],[205,80,191,82,180,90],[32,84,24,90,19,99,24,106,14,116,6,124],[89,94,94,109,103,115,114,114,117,118,125,117],[103,115,96,124,100,131,95,139,95,153],[252,112,256,108,267,108,275,99]]){
  stroke(a,c[1],2);stroke(a.slice(0,8),c[0]);stroke(a.slice(2,6).map((v,k)=>v+(k%2?0:2)),c[4])
 }
 for(let j=0;j<48;j++){
  let x=floor(r()*256),y=floor(r()*128),dir=r()>.4?1:-1;
  for(let k=0;k<3;k++){
   let u=x+round(r()*10),v=y+round(r()*3),w=round(2+r()*5);
   stroke([u,v+1,u+w,v+dir+1],c[1],2);
   stroke([u,v,u+w-1,v+dir],c[k?3:4])
  }
 }
 if(soil)for(let [x,y,d,h] of [[19,20,23,36],[141,71,-37,33],[179,7,21,25],[70,79,9,17]])root(p,x,y,d,h,4,2,x)
 return p
}
module.exports={bed,root,tuft,frond,clay,shale,fern,bark,rng};
