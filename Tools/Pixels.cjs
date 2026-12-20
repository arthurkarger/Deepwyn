// Integer raster tools for the sprite bake. All layout coordinates are in source pixels.
const fs=require('fs'), {PNG}=require('pngjs');
const dir=__dirname+'/../Assets/Deepwyn/Resources/Deepwyn/';
let seed=26611;
const r=()=> (seed=(Math.imul(seed,1664525)+1013904223)>>>0)/4294967296;
const ir=(a,b)=>Math.floor(a+r()*(b-a+1)), pick=a=>a[ir(0,a.length-1)];
let cache={};
function rgba(c){if(Array.isArray(c))return c;return cache[c]??=c.match(/../g).map(s=>parseInt(s,16))}
const mix=(a,b,t)=>rgba(a).map((v,i)=>Math.round(v+(rgba(b)[i]-v)*Math.min(1,Math.max(t,0))));
class Pix {
 constructor(w,h){this.w=w;this.h=h;this.im=new PNG({width:w,height:h});this.im.data.fill(0)}
 dot(x,y,c){x=Math.round(x);y=Math.round(y);if(x<0||x>=this.w||y<0||y>=this.h)return;
 let i=4*(y*this.w+x),b=this.im.data; c=rgba(c);b[i]=c[0];b[i+1]=c[1];b[i+2]=c[2];b[i+3]=c[3]??255}
 box(x,y,w,h,c){for(let j=0;j<h;j++)for(let i=0;i<w;i++)this.dot(x+i,y+j,c)}
 line(x,y,X,Y,c,w=1){let n=Math.max(1,Math.ceil(Math.max(Math.abs(X-x),Math.abs(Y-y))));for(let i=0;i<=n;i++)this.box(x+(X-x)*i/n-(w-1)/2,y+(Y-y)*i/n-(w-1)/2,w,w,c)}
 chain(p,c,w=1){for(let i=2;i<p.length;i+=2)this.line(p[i-2],p[i-1],p[i],p[i+1],c,w)}
 oval(x,y,a,b,c){for(let i=-Math.floor(b);i<=b;i++){let l=Math.round(a*Math.sqrt(1-i*i/(b*b)));this.box(x-l,y+i,l*2+1,1,c)}}
 poly(p,c){let ys=p.filter((_,i)=>i%2);for(let y=Math.max(0,Math.round(Math.min(...ys)));y<=Math.min(this.h-1,Math.max(...ys));y++){
 let xs=[];for(let i=0,j=p.length-2;i<p.length;j=i,i+=2)if((p[i+1]>y)!=(p[j+1]>y))xs.push(Math.round(p[i]+(p[j]-p[i])*(y-p[i+1])/(p[j+1]-p[i+1])));
 xs.sort((a,b)=>a-b);for(let i=0;i<xs.length;i+=2)this.box(xs[i],y,1+xs[i+1]-xs[i],1,c)}}
 paste(o,x,y){let d=o.im.data;for(let j=0;j<o.h;j++)for(let i=0;i<o.w;i++){let k=4*(o.w*j+i);if(d[k+3])this.dot(x+i,y+j,[d[k],d[k+1],d[k+2],d[k+3]])}}
 save(n){fs.writeFileSync(dir+'Art/'+n+'.png',PNG.sync.write(this.im,{deflateLevel:9}))}
}
module.exports={Pix,dir,mix,rgba,ir,r,pick};
