// Validate the source pixels without re-baking them. Run before importing in Unity.
const {dir}=require('./Pixels.cjs'),{PNG}=require('pngjs'),fs=require('fs'),assert=require('assert');
const dimensions=[
 ['DBlade',80,64,8,11],['DPeople',64,40,8,7],['DGalleries',96,80,4,21],['DGuard',20,20,2,1]
];
function read(name){return PNG.sync.read(fs.readFileSync(dir+'Art/'+name+'.png'))}
function crop(p,x,y,w,h){
 let d=Buffer.alloc(4*w*h);
 for(let j=0;j<h;j++)p.data.copy(d,j*w*4,4*((j+y)*p.width+x),4*((j+y)*p.width+x+w));
 return d
}
function bounds(d,w){
 let lo=1e5,hi=-1,colors=new Set();
 for(let i=0;i<d.length;i+=4)if(d[i+3]){
   let y=Math.floor(i/(4*w));lo=Math.min(lo,y);hi=Math.max(hi,y);colors.add(d.readUInt32BE(i))
 }
 assert(hi>=lo,'empty frame');
 return {height:1+hi-lo,colors}
}
const hero=bounds(crop(read('Explorer'),0,0,32,32),32);
for(let [name,w,h,n,m] of dimensions){
 const image=read(name);
 assert.equal(image.width,w*n);assert.equal(image.height,h*m);
 for(let j=0;j<m;j++){
  let distinct=new Set();
  for(let i=0;i<n;i++){
   let raw=crop(image,i*w,j*h,w,h),frame=bounds(raw,w);
   distinct.add(raw.toString('base64'));
   if(name==='DPeople'&&j!==6){
    if(![0,2].includes(j))assert(Math.abs(hero.height-frame.height)<=4,'NPC height '+j);
    assert([...hero.colors].filter(c=>frame.colors.has(c)).length>=4,'NPC palette '+j)
   }
  }
  if(name==='DPeople'||name==='DBlade')assert(distinct.size>=3,'static row '+j)
 }
 console.log(name,n*m,'cells OK')
}
for(let name of ['swipe','straw','links','whistle','shoring','rill','mycelium','quartz',...Array.from({length:6},(_,i)=>'voice'+i)]){
 const data=fs.readFileSync(dir+'Audio/'+name+'.ogg');
 assert(data.length>3000&&data.toString('ascii',0,4)==='OggS',name)
}
