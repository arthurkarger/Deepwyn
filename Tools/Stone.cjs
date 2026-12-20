// Pixel drawings for the ore faces, fractured rims, equipment, drops and HUD.
const {Pix,ir,pick}=require('./Pixels.cjs');
const ink='141325',pale='ffe29f', brass='d39144',steel='b4c9d6';
const ore=[[],['4e2d32','864d38','c67746','f0ac66'],['25213b','504961','786e83','aaa2a2'],
 ['110f22','201c33','373248','686480'],['5c2933','ae4c34','e98942','ffc183'],
 ['383545','6f7183','a7a3ac','f5d9b0'],['753524','ce761a','ffbf32','fff69b'],
 ['164463','228aa2','31e7df','cefffd'],['0f101e','19172a','312941','575272']];
function shard(p,x,y,s,id){
 let c=ore[id],v=id===7?2*s:s,a=ir(-1,1);
 p.poly([x-s-1,y,x+a-1,y-v-1,x+s,y-v+1,x+s+1,y+2,x-1,y+s+1,x-s,y+s],ink);
 p.poly([x-s,y,x+a,y-v,x+s,y-v+1,x+s,y+1,x-1,y+s,x-s,y+s-1],c[0]);
 p.poly([x-s,y,x+a,y-v,x+s,y-v+1,x,y+s-1],c[1]);
 p.poly([x-s,y,x+a,y-v,x+s,y-v+1,x+1,y],c[2]);
 p.line(x+a,y-v,x+Math.min(s-1,a+1),y-v,c[3]);if(s>2)p.line(x+1,y,x,y+s-2,c[2]);
}
let stones=new Pix(128,128);
for(let id=1;id<=8;id++)for(let n=0;n<8;n++){
 const tile=new Pix(16,16),c=ore[id===1?1:id===8?8:2];
 tile.box(0,0,16,16,c[1]);
 for(let k=0;k<4;k++){
  let y=k*5-1,x=ir(-2,11),s=ir(-2,2);
  tile.poly([-1,y+2,x,y+s,x+5,y+2,17,y,17,y+5,-1,y+6],c[0]);
  tile.poly([-1,y+3,x,y+s+1,x+4,y+3,17,y+2,17,y+5,-1,y+6],c[1]);
  tile.line(x-5,y+s+2,x-1,y+s+1,c[2]);tile.line(x,y+s,x-2,y+5,c[0])
 }
 if(id>2&&id<8){
  for(let [x,y,z] of [[4,5,2],[10,10,3],[5,13,1],[12,4,1]])shard(tile,x+ir(-2,1),y+ir(-1,1),z,id)
 }
 if(id===1)tile.chain([0,2,8,7,6,11,11,15],'643332');
 stones.paste(tile,n*16,(id-1)*16)
}
stones.save('DStone');
const rims=new Pix(24*16,24*6);
for(let row=0;row<6;row++)for(let mask=1;mask<16;mask++){
 let p=new Pix(24,24),earth=row>=3,c=earth?['472631','815034','bf7341','efa759']:['201b33','493e59','7a768c','b1adbe'];
 for(let a=0;a<4;a++)if(mask&(1<<a)){
  function dot(x,y,b){for(let k=0;k<a;k++)[x,y]=[23-y,x];p.dot(x,y,b)}
  let depth=2;
  for(let i=3;i<21;i++){
   depth=Math.min(4,Math.max(1,depth+ir(-1,1)));
   if(earth&&i%7===1)depth=1;
   for(let j=depth;j<=6;j++)dot(i,j,c[j===depth?(ir(1,7)===3?3:2):j===6?0:1]);
   if(i%5===0)dot(i,7,c[1])
  }
 }
 rims.paste(p,mask*24,row*24)
}
rims.save('DEdge');
let cracks=new Pix(16*4,16),p=new Pix(16,16);
[[8,7,5,6,4,3],[7,7,10,9,9,12,11,15],[10,9,12,6,14,6,15,3],[7,7,6,10,3,11,0,15]].forEach((a,i)=>{
 p.chain(a.map((v,k)=>k%2?v+1:v),'a6978c');p.chain(a,'131222');cracks.paste(p,i*16,0)
});cracks.save('DChip');
let marks=new Pix(18,18);
for(let x of [0,17])for(let y of [0,17]){
 marks.line(x,y,x===0?4:13,y,'ffdf7e');marks.line(x,y,x,y===0?4:13,'ffdf7e')
}marks.save('DMark');
let drop=new Pix(11*12,12),icons=new Pix(24*14,24);
function pickaxe(p,x,y){
 p.line(x+4,y+19,x+17,y+6,ink,4);p.line(x+4,y+19,x+17,y+6,'915034',2);p.line(x+4,y+18,x+16,y+6,'f2a85b');
 p.poly([x+3,2,x+11,2,x+18,6,x+22,14,x+22,20,x+15,11,x+11,8,x+7,6],ink);
 p.poly([x+4,3,x+11,3,x+17,6,x+21,14,x+21,18,x+15,10,x+10,7],'63718a');
 p.chain([x+4,3,x+10,3,x+17,7,x+20,14,x+21,17],'d7e4dc');
 p.box(x+13,y+6,4,4,'804637');p.box(x+14,y+7,2,1,pale)
}
function torch(p,x,y,f){
 let d=[0,1,2,1,0,-1][f];
 p.box(x-1,y-10,3,11,'5d3030');p.box(x-1,y-8,1,8,brass);
 p.poly([x-3,y-9,x-2,y-15,x+d,y-18-d,x+d,y-22,x+3,y-16,x+3,y-11],'db4e27');
 p.poly([x-2,y-10,x-1,y-14,x+d,y-18,x+2,y-12,x+1,y-10],'ffb729');
 p.box(x-1,y-13,2,4,'fffda6');p.box(x-2,y-10,5,2,'854232');p.box(x-2,y-10,4,1,pale)
}
let fire=new Pix(96,24);
for(let f=0;f<6;f++)torch(fire,f*16+8,23,f);
fire.save('DFire');
for(let id=1;id<=7;id++){
 let d=new Pix(12,12);
 shard(d,6,6,3,id);shard(d,3,8,2,id);drop.paste(d,id*12,0);
 let a=new Pix(24,24);
 shard(a,7,13,5,id);shard(a,14,11,5,id);shard(a,13,17,4,id);shard(a,19,16,2,id);icons.paste(a,id*24,0)
}
pickaxe(icons,216,0);torch(icons,252,23,1);
drop.line(123,10,128,4,'cb814b',2);drop.box(127,1,3,4,'ffad34');drop.dot(128,2,pale);
drop.save('DDrop');
let bag=new Pix(24,24);bag.oval(12,6,5,4,brass);bag.oval(12,6,3,3,ink);
bag.box(2,7,20,14,ink);bag.box(3,6,18,14,'92472c');bag.box(1,12,3,7,'b97440');bag.box(20,12,3,7,'b97440');
bag.box(5,12,14,8,'6e332b');bag.box(4,6,16,6,'c77d3b');bag.box(5,6,14,1,'ffcc6a');bag.box(10,8,4,11,'633026');
bag.box(10,12,4,3,pale);bag.box(11,13,2,1,'6c402f');icons.paste(bag,264,0);
icons.line(294,5,306,18,brass,3);icons.line(294,18,306,5,pale,3);
icons.box(316,10,16,3,steel);icons.box(323,4,3,16,steel);icons.box(323,10,3,3,pale);icons.save('DItems');
function frame(name,w,h,b){
 let f=new Pix(w,h);f.box(0,0,w,h,'100e1c');f.box(1,1,w-2,h-2,'ca8745');f.box(2,2,w-4,h-4,'572c25');
 for(let y=3;y<h-3;y+=4)for(let x=2;x<w-3;x+=ir(6,15))f.box(x,y,Math.min(ir(4,12),w-x-2),ir(1,3),pick(['81432d','9a5832','6b3828']));
 f.box(b-1,b-1,w-2*b+2,h-2*b+2,'362031');f.box(b,b,w-2*b,h-2*b,'1c1723');
 for(let y=b+2;y<h-b;y+=4)f.box(b,y,w-2*b,1,'211a25');
 for(let x of [1,w-5])for(let y of [1,h-5]){
  f.box(x,y,4,4,'a45f2b');f.box(x,y,4,1,'f8cf75');f.box(x,y,1,4,'d89743');f.box(x+1,y+1,2,2,'503136');f.dot(x+1,y+1,pale)
 }
 f.save(name)
}
frame('DPanel',244,158,7);frame('DSlot',32,32,4);frame('DButton',78,22,4);
let relief=new Pix(6*48,64);
for(let n=0;n<6;n++){
 let p=new Pix(48,64);
 if(n<=1){
  for(let i=0;i<8;i++){
   let x=ir(8,36),y=63,l=ir(15,58);
   for(let k=0;k<l;k+=5){
    let dx=x+ir(-4,4);
    p.line(x,y,dx,y-6,'22172b',3);p.line(x+1,y,dx+1,y-6,k>21?'674440':'976344');
    if(ir(0,3)===1)p.chain([x,y,x-4,y-2,x-6,y-8],'623d35');
    x=dx;y-=5
   }
  }
 }else for(let j=0;j<8;j++){
  let x=ir(6,40),w=ir(3,9),h=ir(8,57);
  if(n>=4)h=Math.round(h*.68);
  p.poly([x-w,63,x-w+1,52,x+1,63-h,x+w,63],'1c1e38');
  p.poly([x-w+2,63,x+1,63-h,x,58,x+3,63],'38405c');
  p.line(x-w+1,59,x+1,63-h,'595977')
 }
 relief.paste(p,n*48,0)
}
relief.save('DRelief');
