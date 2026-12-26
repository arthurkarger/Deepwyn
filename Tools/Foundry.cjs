const {Pix,dir}=require('./Pixels.cjs'),{P,weapon}=require('./Steel.cjs'),fs=require('fs'),{PNG}=require('pngjs');
const png=id=>PNG.sync.read(fs.readFileSync(dir+'Art/'+id+'.png'));
const copy=(im,p,x,y,w,h)=>{for(let i=0;i<w;i++)for(let j=0;j<h;j++){let q=4*(x+i+(y+j)*im.width);if(im.data[q+3])p.dot(i,j,Array.from(im.data.slice(q,q+4)))}};
const items=new Pix(288,192),drops=new Pix(144,96),find=new Pix(192,24),base=png('DItems'),icons=[];
const ink='231b30',leather='71382c',oak='ab5d32',sap='efaa59',flax='ffd286',gold='efab30',iron='737281',mist='b3c2c0',white='fff2bf',moss='618444',leaf='9db952',pine='28534a',teal='57bfa6';
function lantern(p,t,x=12,y=12){
 let z=P[t+1],c=t===3?'83e5d8':'ffb735';
 p.chain([x-3,y-6,x-3,y-9,x,y-11,x+3,y-9,x+3,y-6],z[2],2);
 p.box(x-5,y-5,11,12,ink);p.box(x-3,y-4,7,9,t===3?'3a858a':'b54e25');
 p.box(x-2,y-2,5,6,c);p.line(x-1,y+2,x+1,y-2,white,2);
 for(let s of [-1,1]){
  p.line(x+s*5,y-5,x+s*4,y+5,z[3],2);
  p.line(x+s*(4+t),y-5,x,y-7-t,z[3],2);
  if(t>1)p.line(x,y+3,x+s*4,y-3,z[2])
 }
 p.box(x-5,y+5,11,3,z[1]);p.box(x-5,y+5,10,1,z[4]);p.box(x-6,y-6,12,1,z[4]);
}
function timber(p,x,y,w){
 p.box(x,y,w,5,leather);p.box(x+1,y,w-2,3,oak);p.box(x+1,y,w-3,1,sap);p.box(x,y+1,3,3,flax);p.dot(x+1,y+2,oak);
}
function herb(p,x,y,kind){
 for(let d of [-1,1]){
  p.line(x,y,x+4*d,y-8,pine,2);p.line(x+2*d,y-4,x+7*d,y-6,moss,3);p.line(x+2*d,y-6,x+7*d,y-7,leaf);
  p.line(x+4*d,y-9,x+6*d,y-12,leaf,2);
  if(kind){p.box(x+d*4-2,y-12,4,3,'ab5060');p.box(x+d*4-1,y-13,2,3,'ffae7a');p.dot(x+d*4,y-12,white)}
 }
 p.line(x,y,x+1,y-10,moss,2);p.line(x,y-7,x-2,y-13,leaf)
}
for(let id=0;id<=93;id++){
 let p=new Pix(24,24),b=p.box.bind(p),l=p.line.bind(p),v=p.poly.bind(p),c=p.chain.bind(p),o=p.oval.bind(p);
 if(id<11)copy(base,p,id*24,0,24,24);
 if(id===9){b(13,5,4,4,leather);l(5,18,11,12,'6a3932');b(9,12,2,2,sap);l(19,12,20,14,ink);l(9,4,11,5,iron)}
 if(id===11||id===12){
  let z=id===11?P[2]:P[4];
  for(let [x,y] of [[13,8],[7,13],[15,16]]){
   v([x-6,y+2,x-2,y-3,x+4,y-4,x+5,y+2,x+1,y+4,x-4,y+4],z[0]);l(x-4,y+1,x+2,y-2,z[2],4);
   l(x-3,y,x+2,y-3,z[4]);l(x,y+1,x+3,y,z[3],2);if(id===12)l(x+2,y-2,x+4,y-6,teal,2)
  }
 }
 if(id===13||id===25){
  for(let j=0;j<3;j++)timber(p,3+j%2*3,5+j*5,16);
  if(id===13){l(9,5,10,19,leather,2);l(11,5,12,18,flax)}
  else for(let j=0;j<3;j++)b(3+j%2*3,5+j*5,2,5,flax)
 }
 if(id===14||id===18)herb(p,12,20,id===18);
 if(id===15||id===28||id===27){
  let z=id===27?P[2]:P[0];
  v([3,6,7,3,11,6,17,3,21,7,18,11,21,18,15,21,11,18,6,21,2,17,6,11],z[1]);
  v([5,7,10,7,17,5,16,12,19,17,12,16,6,18,8,12],z[2]);
  if(id!==15)for(let a=6;a<18;a+=3)l(a,7,a-1,16,z[3]);
  b(7,9,8,1,z[3]);if(id===28){b(3,11,17,3,leather);b(11,11,4,3,gold)}
 }
 if([16,17,24].includes(id)){
  let z=id===16?P[0]:id===17?P[1]:P[4];
  for(let [x,y,r] of [[12,10,7],[8,15,5],[17,16,4]]){
   o(x,y,r,r-1,z[1]);o(x-1,y-1,r-2,r-3,z[2]);l(x-2,y-1,x,y-3,z[4],2)
  }
  if(id===24){c([3,10,8,6,6,2,13,6,17,2,18,8],'a58ed1',2);l(12,7,9,15,white)}
 }
 if(id===19){for(let [x,y] of [[10,7],[16,12]]){l(x,y,x-1,20,flax,3);o(x,y,6,4,'763946');o(x-1,y-1,4,2,'c65c49');b(x-3,y-2,3,1,sap)}}
 if(id===20){for(let j of [0,2]){l(5,18-j,17,6+j,flax,4);for(let [x,y] of [[4,16],[7,19],[16,4],[19,7]])o(x,y,2,2,white)}}
 if(id===21||id===22){for(let x of id===21?[9]:[5,10,15]){v([x,4,x+6,6,x+6,13,x+3,18,x-2,21,x+1,12],id===21?flax:iron);c([x+1,5,x+4,10,x+3,15,x,19],white,2);b(x,4,5,2,oak)}}
 if(id===23){for(let j=0;j<3;j++){v([4+j,12-j*3,10,8-j*3,20-j,11-j*3,17,18-j*3,9,21-j*3,4,17-j*3],pine);c([5,14-j*3,10,18-j*3,17,15-j*3],teal,2)}}
 if(id===26){for(let x=7;x<=15;x+=3){o(x,11,5,8,oak);o(x,11,4,7,flax);o(x,11,2,5,leather)}b(4,10,16,3,sap);l(18,12,21,19,flax,2)}
 if(id>=29&&id<=34){
  let z=[P[1],P[2],['213249','506384','98b6cd','c7e8ed','ffffff'],['60301d','aa5425','e59c2b',gold,white],P[3],P[4]][id-29];
  v([2,14,6,8,18,6,22,12,19,17,5,19],z[1]);v([3,14,7,8,18,7,20,12],z[3]);l(4,14,19,12,z[4]);b(7,15,3,1,z[2]);
  for(let k=0;k<id-28;k++)b(9+k*2,10-k%2,1,2,z[1])
 }
 if(id===35){for(let j=0;j<3;j++){l(4+5*j,19,11+4*j,5,iron,3);l(4+5*j,19,10+4*j,5,mist);b(8+4*j,4,5,3,flax)}}
 if(id===36){l(3,20,19,4,sap,2);l(4,17,4,13,'b44f3b',3);l(6,19,10,19,'b44f3b',3);v([13,6,21,2,18,10],mist);l(17,4,21,2,white)}
 if(id===37||id===38){b(9,4,6,8,iron);o(12,15,7,6,iron);o(12,15,5,5,id===37?'ba4740':oak);b(8,3,8,3,flax);b(9,11,3,3,white);b(11,15,6,1,id===37?'ec7e7e':gold)}
 if(id>=39&&id<60||id>=80&&id<=83){
  const k=id===39?0:id>=80?5:(id-40)>>2,t=id===39?0:id>=80?id-79:1+(id-40)%4;
  const [x,y,angle,s]=[[5,19,45,1.1],[6,18,45,1.5],[5,19,47,.9],[8,16,45,.54],[15,12,0,.79],[6,19,48,1]][k];
  weapon(p,k,t,x,y,angle,3,0,s)
 }
 if(id>=60&&id<80){
  let t=(id-60)>>2,z=P[t],k=id%4;
  if(k===0){v([4,15,5,7,8,4,16,4,19,8,20,13,16,12,16,19,11,21,5,18],z[1]);o(12,9,7,5,z[2]);b(5,10,16,2,z[3]);b(12,12,8,3,ink);b(14,14,2,5,z[3]);l(7,7,13,5,z[4]);if(t>1){b(8,13,2,5,z[3]);b(12,4,2,7,z[3])}if(t===4)c([14,10,5,3,2,3,7,9],z[4],2)}
  if(k===1){v([3,6,8,4,12,8,16,4,21,6,18,11,18,20,6,20,6,12],z[1]);for(let s of [-1,1]){
   l(12,10,12+s*5,6,z[2],5);l(12,12,12+s*6,7,z[3],2);b(9+s*7,5,6,3,z[3]);b(10+s*7,5,4,1,z[4]);l(12,15,12+s*5,13,z[3])}
   b(6,17,12,2,leather);b(10,17,4,2,gold);if(t===3)b(2,8,5,4,z[2]);if(t===4)c([7,7,12,15,17,7],z[4])
  }
  if(k===2){b(5,4,14,6,z[2]);for(let s of [-1,1]){l(12+s*3,8,12+s*6,19,z[1],6);l(11+s*3,8,11+s*6,19,z[3],2);b(10+s*5,13,5,3,z[2]);b(10+s*5,13,4,1,z[4])}b(5,4,14,2,oak);b(10,4,3,2,gold)}
  if(k===3||id===87){for(let x of [3,12]){b(x,5,6,14,z[1]);b(x,14,8,6,z[1]);b(x+2,8,4,8,z[2]);b(x-1,4,8,3,z[3]);b(x,4,6,1,z[4]);b(x+6,15,4,3,z[3]);b(x+1,12,5,1,gold)}}
  if(t===0){
   if(k===0){b(3,10,5,10,leather);l(6,10,15,10,sap);b(15,14,2,6,ink)}
   if(k===1){l(7,5,17,17,oak,3);b(12,11,3,2,flax)}
   if(k===2){b(3,9,6,5,leather);b(4,9,5,1,sap)}
   if(k===3){for(let a of [4,13])c([a,6,a+5,10,a,14],sap)}
   for(let j=0;j<3;j++)b(7,8+3*j,1,2,flax)
  }
  if(t===1&&k===2)for(let x of [4,11]){b(x,8,9,4,leather);b(x,8,9,2,z[3])}
  if(t===2&&k===2)for(let x of [5,12])for(let j=6;j<=12;j+=2)b(x+j%3,j,3,1,z[1]);
  if(t===3){
   if(k===0){b(6,12,14,7,z[1]);b(11,12,10,1,z[4]);for(let a of [12,15,18])b(a,14,1,4,z[3]);}
   if(k===1){b(15,6,8,6,z[1]);b(16,6,6,1,z[4]);l(6,11,17,14,z[1],2)}
   if(k===2){b(3,12,7,5,z[3]);b(14,12,7,5,z[3]);b(3,14,17,1,z[1])}
   if(k===3)for(let x of [3,12]){b(x-2,7,10,3,z[2]);b(x-2,7,10,1,z[4]);l(x+5,16,x+8,16,z[4])}
  }
  if(t===4&&k===2)for(let j=6;j<=14;j+=3){c([5,j,12,j+3,18,j],pine,2);c([5,j,12,j+2,18,j],z[3])}
  if(t===4&&k===3)for(let x of [3,12]){l(x+1,10,x-3,4,z[4],2);l(x+3,15,x+8,12,z[3])}
  if(t===1)b(7,10,3,2,gold);
  if(t===2)for(let j=0;j<4;j++)b(8,8+2*j,1,1,z[4]);
  if(t===3)l(5,7,9,9,z[4],2);if(t===4)l(6,12,11,8,z[4],2);
 }
 if(id===84||id===85){let z=id===84?mist:gold;o(12,14,8,7,z);o(12,14,5,5,'00000000');b(8,5,8,4,z);b(10,4,4,4,id===84?teal:'b33449');b(9,5,2,1,white);b(5,12,1,3,white)}
 if(id===86||id===88||id===89){
  c([4,4,6,10,12,14,18,10,20,4],gold,2);v([6,12,12,9,18,12,16,18,12,22,8,18],id===86?iron:id===88?pine:leather);
  c([8,13,12,11,16,13,12,19,8,13],id===88?teal:flax);b(11,13,3,4,id===86?mist:id===88?'94f1d6':gold);b(11,13,2,1,white)
 }
 if(id===86){b(8,13,9,5,iron);b(9,12,7,1,white);l(12,12,12,18,flax);l(10,14,14,14,flax)}
 if(id===89){v([6,10,10,12,12,19,16,11,20,10,16,19,12,22,8,18],leather);c([7,12,12,20,18,11],gold);b(11,13,3,3,flax)}
 if(id===87){for(let x of [2,11]){b(x,6,6,13,leather);b(x,14,10,6,oak);b(x-1,5,8,2,sap);c([x,13,x+7,9,x+5,13,x+7,13,x+3,16],leaf,2);b(x+6,14,4,2,flax)}}
 if(id===90){copy(base,p,240,0,24,24);b(8,11,9,3,iron);b(8,11,9,1,flax);b(9,16,6,2,oak);l(9,7,10,11,sap,2)}
 if(id>=91)lantern(p,id-90);
 icons.push(p);items.paste(p,id%12*24,Math.floor(id/12)*24);
 let chip=new Pix(12,12);
 for(let i=0;i<12;i++)for(let j=0;j<12;j++)copyPixel:for(let [x,y] of [[0,0],[1,0],[1,1],[0,1]]){
  let at=((i*2+x)+(j*2+y)*24)*4;if(p.im.data[at+3]){chip.dot(i,j,Array.from(p.im.data.slice(at,at+4)));break copyPixel}
 }
 drops.paste(chip,id%12*12,Math.floor(id/12)*12)
}
items.save('SItems');drops.save('SDrops');
let arrow=new Pix(16,4);arrow.line(1,2,15,2,sap);arrow.box(12,1,3,2,mist);arrow.dot(15,2,white);arrow.line(0,0,4,2,'d84f36');arrow.line(0,3,4,2,'db9c47');arrow.save('SArrow');
for(let id=0;id<8;id++){
 const p=new Pix(24,24);
 if(id===0){p.chain([2,22,11,20,19,22,22,20],leather,3);p.chain([4,21,11,19,18,20],sap);p.chain([10,20,14,16,18,16],oak,2);p.line(15,16,18,14,moss,2);p.dot(3,21,flax)}
 if(id===1||id===2){herb(p,12,23,id===2);p.box(9,22,7,2,pine)}
 if(id===3||id===4){
  const u=id===3?5:6;
  p.box(u,10,24-2*u,14,ink);for(let i=u+1;i<23-u;i+=3){p.box(i,11,2,12,oak);p.box(i,12,1,10,leather)}
  p.box(u,11,24-2*u,2,id===3?sap:iron);p.box(u,20,24-2*u,2,id===3?oak:iron);
  if(id===3)p.line(7,20,17,12,sap,2);else p.box(8,9,8,2,oak);
  p.box(7,11,2,1,flax);p.box(14,20,3,1,moss);p.dot(17,12,white)
 }
 if(id===5){for(let [x,y] of [[13,15],[8,18],[17,19]]){p.line(x,23,x-1,y,flax,2);p.oval(x-1,y,3,2,'79515a');p.line(x-3,y-1,x,y-2,'db9855')}}
 if(id===6){timber(p,3,19,18);timber(p,5,14,15);timber(p,4,10,12)}
 if(id===7)lantern(p,2,12,15)
 find.paste(p,id*24,0)
}
find.save('SFind');
const smith=new Pix(50,40);
smith.box(7,11,4,29,leather);smith.box(8,11,1,29,oak);smith.line(2,37,16,37,leather,4);
smith.paste(icons[73],0,12);smith.paste(icons[72],0,0);
for(let i=0;i<3;i++)timber(smith,26+i%2*3,35-5*i,18);
smith.paste(icons[43],20,16);smith.save('SDisplay');
const bars=new Pix(33,16);
for(let row=0;row<3;row++)for(let j=0;j<3-row;j++){let x=1+row*5+j*10,y=11-row*4,z=P[1+(row+j)%3];bars.box(x,y,10,5,z[0]);bars.box(x+1,y,8,3,z[2]);bars.box(x+1,y,7,1,z[4])}
bars.save('SBars');
const town=JSON.parse(fs.readFileSync(dir+'Town.json'));
town.rooms[2]={label:'Ferraria',facade:'TForge',art:'Forge',x:-1988,door:-2018,exit:-83};
const rooms=JSON.parse(fs.readFileSync(dir+'Rooms.json')),items3=[];
const add=(id,x,y,order=-10,flip=false)=>items3.push({id,x,y,order,flip});
for(let x=-110;x<=110;x+=44){add('Boards',x,0,-30);add('Masonry',x,0,-28);add('Masonry',x,23,-28);add('OakFloor',x,-8,-1)}
for(let i of [-88,0,88]){add('Roof',i,70,-24);add('Lintel',i,67,-16)}
for(let i of [-128,-56,10,82,128]){
 add('Post',i,0,-20);if(i<128)add('Rafter',i+15,40,-21);if(i>-128)add('Rafter',i-15,40,-21,true)
}
add('Door',-83,0,-12);add('Doormat',-83,-1,-3);add('Window',-28,34,-12);add('Shelf',-114,0,-12);
add('Hearth',105,0,-11);add('Lantern',-64,40,-7);add('Lantern',63,43,-7);add('Tools',28,36,-9);
add('Ironwork',61,12,-11);add('Counter',-28,0,-8);add('Anvil',46,0,17);add('Hammer',-49,22,-6);
add('Barrel',-117,0,-7);add('Crate',76,0,-7);add('Crate',77,13,-7);add('Pitcher',-100,19,-8);
rooms.rooms[2]={items:items3};
fs.writeFileSync(dir+'Town.json',JSON.stringify(town));fs.writeFileSync(dir+'Rooms.json',JSON.stringify(rooms));
// The smith's ledger. Reuse the bag's oak moulding and fit wrought iron
// corner plates, rails, hammered rivets and a copper anvil in the spine.
const panel=new Pix(244,158);copy(png('DPanel'),panel,0,0,244,158);
for(const x of [59,145]){
 panel.box(x,26,2,123,'443441');panel.box(x,28,1,115,'705048');
 for(let y of [25,81,146]){panel.box(x-1,y,4,4,'322331');panel.box(x,y,2,2,'a86238');panel.dot(x,y,flax)}
}
for(const [x,dx] of [[1,1],[242,-1]])for(const [y,dy] of [[1,1],[156,-1]]){
 let edge=(u,v,w,h,c,d=1)=>panel.line(x+dx*u,y+dy*v,x+dx*w,y+dy*h,c,d);
 for(let j=0;j<3;j++){
  edge(0,j,19-j*3,j,['3e3040','929393','54475a'][j],2);
  edge(j,0,j,18-j*3,['3e3040','929393','54475a'][j],2);
 }
 edge(2,6,6,2,'594758',3);edge(3,5,5,3,'af9270');
 for(let i of [2,10]){edge(i,1,i,2,gold,2);edge(1,i,2,i,gold,2);edge(i,1,i,1,flax)}
}
for(let x of [10,62,149]){let w=x===10?46:x===62?79:85;panel.box(x,24,w,1,'664534');panel.box(x,25,w,1,'372530')}
for(let x of [66,137,154,229])panel.dot(x,24,flax);
panel.save('SForge');
