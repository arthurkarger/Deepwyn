// Validate the exact image layout consumed by Wardrobe and SatchelHud.
const assert=require('node:assert/strict'),{PNG}=require('pngjs'),fs=require('node:fs');
const root=__dirname+'/../Assets/Deepwyn/Resources/Deepwyn/';
const load=id=>PNG.sync.read(fs.readFileSync(root+'Art/'+id+'.png'));
function cells(id,w,h,columns,rows){
 const p=load(id);assert.deepEqual([p.width,p.height],[w*columns,h*rows],id);
 return n=>{
  const hits=[];
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const i=(n%columns*w+x+(Math.floor(n/columns)*h+y)*p.width)*4;
   if(p.data[i+3])hits.push([x,y,p.data.readUInt32BE(i)]);
  }
  return hits;
 }
}
for(const [sheet,sz] of [['SItems',24],['SDrops',12]]){
 const icon=cells(sheet,sz,sz,12,8),unique=new Set();
 for(let i=1;i<94;i++)if(i!==8){
  let v=icon(i);assert(v.length>3,sheet+' missing '+i);unique.add(JSON.stringify(v))
 }
 assert.equal(unique.size,92,sheet+' duplicated item');
}
const clips=JSON.parse(fs.readFileSync(root+'Valley.json')).clips,poses=[];
for(const c of clips)for(let n=0;n<c.count;n++)poses.push(c.row*12+n);
for(let i=84;i<212;i++)poses.push(i);
for(let i=0;i<5;i++){
 const plate=cells('SSuit'+i,32,32,16,53);
 for(let n of poses)for(let k=0;k<4;k++)assert(plate(n*4+k).length>1,'Missing armour '+[i,n,k]);
 const hand=cells('SArms'+i,96,72,16,i===0?28:22);
 for(let n=0;n<(i===0?440:352);n++)assert(hand(n).length>70,'Missing stance '+[i,n]);
}
const pick=cells('SPicks',80,64,16,13);
for(let i=0;i<200;i++)assert(pick(i).length>70,'Pick '+i);
const belt=cells('SBelt',32,32,16,40);
for(let n of poses)if(n<174||n>177)for(let i=0;i<3;i++)assert(belt(n*3+i).length>0,'Lamp '+n);
const finds=cells('SFind',24,24,8,1);
for(let i=0;i<7;i++)assert(finds(i).some(([x,y])=>y===23),'floating pickup '+i);
console.log('92 icons and drops, '+poses.length+' poses × 20 armour pieces, 1848 combat and 200 mining frames, belt and floor contacts OK');
