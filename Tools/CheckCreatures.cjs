const fs=require('fs'),assert=require('assert'),{PNG}=require('pngjs');
const root='Assets/Deepwyn/Resources/Deepwyn/';
const {data,width,height}=PNG.sync.read(fs.readFileSync(root+'Art/DWild.png'));
assert(width===1280&&height===2560);
const names=['Slime','Bat','Miner','Bones','Toad','Drowned','Wanderer','Keeper','Scout','Golem'];
const voices=new Set();
for(let k=0;k<10;k++){
 const distinct=[];
 for(let clip=0;clip<8;clip++){
  let frames=new Set();
  for(let t=0;t<8;t++){
   const id=k*64+clip*8+t;
   let body='';
   for(let y=0;y<64;y++)for(let x=0;x<80;x++){
    const off=((Math.floor(id/16)*64+y)*width+(id%16)*80+x)*4;
    if(!data[off+3])continue;
    assert(x>0&&x<79&&y>0&&y<63,'clipping '+id);
    body+=String.fromCharCode(x,y,...data.subarray(off,off+4));
   }
   assert(body.length,'empty pose '+id);
   frames.add(body);
  }
  distinct.push(frames.size);
 }
 assert(distinct.every((n,i)=>n>=(i===0?3:6)),names[k]+" insufficient variations");
 for(let i=0;i<6;i++){
  let bytes=fs.readFileSync(root+'Audio/den'+k+'_'+i+'.ogg');
  assert(bytes.toString('ascii',0,4)==='OggS'&&bytes.length>1024);
  voices.add(bytes.toString('base64'));
 }
}
assert.equal(voices.size,60);
console.log('640 indexed exposures, 80 clips, 60 distinct OGG cues');
