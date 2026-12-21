// Independent checks of the authored PNGs. No simulated frames or user saves.
const {PNG}=require('pngjs'),fs=require('fs'),assert=require('node:assert/strict');
const root=__dirname+'/../Assets/Deepwyn/',art=root+'Resources/Deepwyn/Art/';
const png=name=>PNG.sync.read(fs.readFileSync(art+name+'.png'));
const alpha=(p,x,y)=>p.data[(x+y*p.width)*4+3];
const rgba=(p,x,y)=>p.data.readUInt32BE((x+y*p.width)*4);
function detached(w,h,ink,seat){
 let labels=new Uint8Array(w*h),loose=[];
 for(let i=0;i<w*h;i++){
  if(labels[i]||!ink(i%w,Math.floor(i/w)))continue;
  let q=[i],attached=false;labels[i]=1;
  for(let j=0;j<q.length;j++){
   let k=q[j],x=k%w,y=Math.floor(k/w);attached||=seat(x,y);
   for(let b=Math.max(0,y-1);b<=Math.min(h-1,y+1);b++)
    for(let a=Math.max(0,x-1);a<=Math.min(w-1,x+1);a++){
     let m=a+b*w;
     if(!labels[m]&&ink(a,b)){labels[m]=1;q.push(m)}
    }
  }
  if(!attached)loose.push([i%w,Math.floor(i/w),q.length])
 }
 return loose
}
for(const [name,w] of [['CaveFar',960],['CaveArch',1088],['CaveShelf',816],['CaveSpurs',944]]){
 const p=png(name);assert.deepEqual([p.width,p.height],[w,512]);
 for(let y=0;y<512;y++)assert.equal(rgba(p,0,y),rgba(p,w-1,y),name+' vertical edge');
 for(let x=0;x<w;x++)assert.equal(rgba(p,x,0),rgba(p,x,511),name+' horizontal edge');
 assert.deepEqual(detached(w,512,(x,y)=>alpha(p,x,y),(_,y)=>y===0||y===511),[],name);
}
const inner=png('CaveShelf');
for(let name of ['OldRoad','Rill','OldGrowth','Lodes']){
 const z=png(name);
 const loose=detached(816,512,(x,y)=>alpha(inner,x,y)||alpha(z,x,y),(_,y)=>y===0||y===511);
 assert.deepEqual(loose,[],name+' unsupported backdrop')
}
const p=png('DGalleries'),r=png('DRelief');
const table=fs.readFileSync(root+'Runtime/Regions.cs','utf8').split('BEGIN FOOTPRINTS')[1].split('END FOOTPRINTS')[0];
const masks=Array.from(table.matchAll(/new\(([^)]+)\)/g),m=>m[1].split(',').map(Number));
assert.equal(masks.length,33);
for(let i=0;i<33;i++){
 let small=i>=21,w=small?48:96,h=small?64:80;
 let [seat]=masks[i],foot=[seat,0,0,0,0,0,0];
 for(let f=0;f<(small?1:4);f++){
  let ink=(x,y)=>small?alpha(r,(i-21)*w+x,y):alpha(p,f*w+x,i*h+y);
  let pieces=detached(w,h,ink,(x,y)=>y>=h-seat);
  // Single glints, spores and falling drops are intentionally airborne.
  let problems=pieces.filter(([x,y,n])=>!(i===11&&n<26||i===13&&n===3||i>=14&&i<=18&&n<=3));
  assert.deepEqual(problems,[],'detached sprite '+i+' frame '+f);
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   if(!ink(x,y))continue;
   const above=h-y-1-seat,band=Math.floor(above/16);
   for(let sign of [1,-1]){
    const logical=Math.floor(((x+.5-w/2)*sign+8)/16)*sign;
    const mask=1<<(logical+3);
    if(above<=2||((i===5||i===10)&&band===0))foot[1]|=mask;
    if(band>=0)foot[band+2]|=mask;
   }
  }
 }
 assert.ok(foot[1]>0&&seat>=1&&seat<=4);
 assert.deepEqual(foot,masks[i],'anchor '+i)
}
const bank=png('Bank'),vault=png('Vault'),bed=png('DBeds'),scar=png('DScarp');
for(let x=1504;x<2104;x++){
 let y=0;while(y<184&&!alpha(bank,x,y))y++;
 assert.ok(y<=57);for(;y<184;y++)assert.equal(alpha(bank,x,y),255,'floor gap '+x);
}
for(let y=0;y<184;y++)for(let x=2104;x<2112;x++)assert.equal(alpha(bank,x,y),0);
for(let mask=0;mask<=255;mask++){
 let n=0;
 for(let y=0;y<16;y++)for(let x=0;x<16;x++)if(alpha(scar,16*(mask%16)+x,16*(mask>>4)+y))n++;
 assert.equal(n>0,mask!==0,'occlusion '+mask)
}
for(let name of ['Vault','Caprock','Quartz','Quartz1','Quartz2','Quartz3','DStone','DEdge','DVeins','DBeds']){
 let a=png(name),b=png(name+'_N');assert.deepEqual([a.width,a.height],[b.width,b.height],name);
}
for(let soil of [0,1]){
 const faces=png(soil?'DEdge':'DStone');
 assert.deepEqual([faces.width,faces.height],[256,2048]);
 for(let layer=0;layer<128;layer++){
  for(let y=0;y<16;y++)for(let x=0;x<16;x++){
   let u=16*(layer%16)+x,v=16*(layer>>4)+y;
   assert.equal(alpha(bed,u,v+128*soil),255);
   assert.equal(rgba(faces,240+x,layer*16+y),rgba(bed,u,v+128*soil),'sediment phase');
  }
  for(let m=0;m<16;m++)for(let k=0;k<4;k++){
   let x=16*m+(k%2?13:2),y=16*layer+(k>=2?13:2);
   assert.equal(alpha(faces,x,y)>0,!!(m&(1<<k)),'corner '+m)
  }
 }
}
// The last eight fixed pixels meet the first vertex at (2104,140).
for(let y=0;y<200;y++)assert.equal(rgba(vault,664,y),rgba(bed,255,128+((y-138+256)%128)));
for(let y=66;y<184;y++)assert.equal(rgba(bank,2103,y),rgba(bed,255,128+((y+112)%128)));
console.log('Geology: 96 frames, 4 parallax planes, 256 borders, 4096 contour frames and fixed seam OK');
// Entrance changes start at pixel 1504. Protect the original RGBA data west of it.
const hash=require('node:crypto').createHash('sha256');
for(let y=0;y<bank.height;y++)hash.update(bank.data.subarray(y*bank.width*4,(y*bank.width+1504)*4));
assert.equal(hash.digest('hex'),'7e2e24ac317f450b9483e76167c14a6ca00206ad7af2bf4409f6798e05c3274a');
for(let [name,w,h,cols,rows] of [['DTarn',144,16,4,1],['DVerge',16,40,8,6]]){
 const atlas=png(name);
 assert.deepEqual([atlas.width,atlas.height],[w*cols,h*rows]);
 for(let j=0;j<rows;j++)for(let i=0;i<cols;i++){
  let contact=0;
  for(let x=0;x<w;x++)if(alpha(atlas,i*w+x,j*h+(name==='DTarn'?14:j<4?13:26)))contact++;
  assert(contact>0,name+' detached at '+i+','+j)
 }
}
console.log('Water, vegetation contacts and original surface pixels OK');
