const {PNG}=require('pngjs'),fs=require('fs'),assert=require('node:assert/strict');
const art=__dirname+'/../Assets/Deepwyn/Resources/Deepwyn/Art/';
const load=id=>PNG.sync.read(fs.readFileSync(art+id+'.png'));
const pixel=(im,x,y)=>im.data.readUInt32BE((x+im.width*y)*4);
for(const id of ['Explorer','TTrim','DSwing','DBlade','DPeople','DWild','DVeins']){
 const a=load(id),n=load(id+'_N');
 assert.equal(a.width,n.width);assert.equal(a.height,n.height);
 let bevels=0;
 for(let i=0;i<a.data.length;i+=4){
  const v=n.data.readUInt32BE(i);
  if(a.data[i+3]===0)assert.equal(v,0x8080ffff,id+' normal outside silhouette');
  else if(v!==0x8080ffff)bevels++;
  assert(n.data[i+2]>184&&n.data[i+3]===255,id+' invalid normal');
 }
 assert(bevels>100,id+' missing normals')
}
const ore=load('DVeins'),mask=load('DFacet'),chips=load('DChip');
assert.deepEqual([ore.width,ore.height,mask.width,mask.height],[320,112,320,80]);
for(let k=0;k<7;k++)for(let j=0;j<20;j++){
 let shine=0,count=0;
 for(let y=0;y<16;y++)for(let x=0;x<16;x++){
  let u=j*16+x,v=k*16+y,ink=pixel(ore,u,v)&255;
  if(ink)count++;
  if(k>0&&k!==4&&(pixel(mask,u,v-(k>4?32:16))&255)){assert(ink,'detached reflection');shine++}
 }
 assert(count>=28&&count<180,'vein coverage');
 if(k>0&&k!==4)assert(shine>0&&shine<15,'facet coverage');
 if(j>=16)continue;
 for(const [bit,x,y] of [[1,8,0],[2,15,7],[4,8,15],[8,0,7]])
  if(j&bit)assert(pixel(ore,j*16+x,k*16+y)&255,'cut vein at seam');
}
let prev=0;
for(let i=0;i<4;i++){
 let n=0;
 for(let y=0;y<16;y++)for(let x=0;x<16;x++)if(pixel(chips,i*16+x,y)&255)n++;
 assert(n>prev,'fracture must grow');prev=n
}
const eyes=load('DEyes'),actors=load('DWild');
assert.deepEqual([eyes.width,eyes.height],[1280,512]);
let gleams=0;
for(let y=0;y<eyes.height;y++)for(let x=0;x<eyes.width;x++){
 if(pixel(eyes,x,y)&255){assert.equal(pixel(actors,x,y+2048),0xb9f4e1ff);gleams++}
}
assert(gleams>100&&gleams<=256);
console.log('7 normal sheets, 140 veins, 100 facet masks, 4 cracks and 128 eye frames OK');
