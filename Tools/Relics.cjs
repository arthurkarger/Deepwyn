// Silhouettes grow from a contact edge. Ceiling variants are inverted at placement.
const {Pix,slab,beard,shale:stoneTones,normal}=require('./Bedrock.cjs');
const wild=require('./Understory.cjs');
const sheet=new Pix(384,1680);
const ink='21202d',rock='3f3946',shale='544e5e',slate='797678',wet='adb6a3',wood='56303a',oak='95543c',rust='b67343',gold='efa85b',moss='45624f',leaf='82a367';
for(let id=0;id<21;id++)for(let n=0;n<4;n++){
 let p=new Pix(96,80),b=(x,y,w,h,c)=>p.box(x,80-y-h,w,h,c),
 L=(x,y,X,Y,c,w=1)=>p.line(x,79-y,X,79-Y,c,w),
 pts=a=>a.map((v,i)=>i%2?79-v:v),C=(a,c,w=1)=>p.chain(pts(a),c,w),P=(a,c)=>p.poly(pts(a),c);
 function stone(x,y,w,h,deep=false){
  slab(p,x-w,80-y,2*w,h,deep?['171723','1c1d2a','282633','33313e','3b3945','4b4755','5b5158']:stoneTones,x%2);
 }
 function rubble(x,y,deep=false){stone(x,y,12,6,deep);stone(x-11,y,6,4,deep);stone(x+10,y,5,3,deep);b(x+17,y+1,3,1,deep?ink:shale)}
 function plank(x,y,u,v,w=6){
  L(x,y,u,v,ink,w+2);L(x,y,u,v,wood,w);L(x-1,y+1,u-1,v+1,oak,w-2);
  L(x-2,y+2,u-2,v+2,rust);L(x,y,(x+u)/2,(y+v)/2,wood)
 }
 function bolt(x,y){b(x-1,y-1,3,3,ink);b(x-1,y,2,2,slate);b(x,y+1,1,1,wet)}
 function roots(x,y,g,alive){
  const a=alive?'493544':'48313a',h=alive?'876052':'976048';
  for(const [i,arr] of [[0,[0,0,-3,8,-9,12,-8,24,-16,32,-19,44]],[1,[-8,18,-1,23,0,34,4,39]],[2,[0,0,10,11,9,20,17,32,16,39]],[3,[7,7,18,10,24,18,32,22]],[4,[-15,31,-23,34,-26,40]],[5,[18,31,24,34,26,41]]]){
   let v=arr.map((v,k)=>k%2?y+v*g:x+v*g);
   C(v,a,i===0?4:i===2?3:2);C(v.slice(0,-2),h);C(v.slice(-4),h);
   if(alive)for(let k=2;k<v.length;k+=4){let u=v[k],t=v[k+1];L(u,t,u+4,t+2,moss,2);b(u+2,t+2,3,1,leaf)}
  }
 }
 function ice(x,y,h,w,d,blue=true){
  let f=x+d,t=y+h;
  let [a,q,m,u,e]=blue?['2d3044','384361','5d6280','7993a8','bccec9']:[ink,rock,shale,slate,wet];
  P([x-w,y,f-w*.6,t-6,f,t,f+w*.6,t-8,x+w,y],a);
  P([x-w,y,f-w*.6,t-6,f,t,x+1,y],q);
  P([x-w*.45,y,f-w*.6,t-6,f,t,f+1,t-10,x+1,y],m);
  C([x-w,y,f-w*.6,t-6,f,t,f+w*.6,t-8],u);
  if(blue){L(f,t-1,x+1,y,u);L(f,t-1,f-1,t-6,e);L(f-w*.5,t-6,f+1,t-10,e);if(n===1)b(f-1,t+1,1,2,e)}
 }
 function cap(x,y,w,h,d,col){
  let f=x+d,t=y+h,c=col?'2e4440':'443040',m=col?'407467':'82464a',edge=col?'6da18a':'c07858';
  C([x,y,x+d*.25,y+h*.4,f,t-6,f,t],'373149',5);
  C([x-1,y,x-1+d*.25,y+h*.4,f-1,t-6,f-1,t],'97837c',2);
  P([f-w,t-1,f-w*.55,t+w*.53,f-1,t+w*.7,f+w*.52,t+w*.49,f+w,t,f+w*.39,t-3,f-3,t-4],c);
  P([f-w,t-1,f-w*.55,t+w*.53,f-1,t+w*.7,f+w*.52,t+w*.49,f+w,t,f,t+2],m);
  C([f-w,t,f-w*.55,t+w*.53,f-1,t+w*.7,f+w*.42,t+w*.55],edge);
  L(f-w*.85,t,f+w*.82,t,edge);for(let j=-2;j<=2;j++)L(f+j,t-3,f+j*w*.35,t-1,col?'b4ddae':'f2ba8e');
  if(w>8){b(f-w*.42,t+4,3,1,'dceed0');b(f+2,t+3,2,1,edge);b(f-1,t+6,1,1,edge)}
 }
 function drift(x,h,c){
  for(let j=0;j<9;j++){let k=(j*9+n)%32;
   b(x+Math.sin(j*4+k*.25)*5+j*5,k+h,1,1,c);if(k===13)b(x+j*5-2,k+h-1,1,1,'fffbd1')}
 }
 switch(id){
 case 0:
  stone(48,0,20,9);
  wild.root(p,49,79,-17,-55,9,2,327);
  wild.root(p,52,79,28,-42,6,2,73);
  wild.root(p,44,79,-34,-30,5,2,7);
  for(let k=0;k<15;k++){let x=31+k*2;
   let h=6+Math.round(8*Math.sin(k*.47)**2);
   L(x,1,x-2,h,moss,2);L(x,2,x-2,h-1,'285949');
   if(k%4===2)for(let t=0;t<h+10;t++){b(x-2,t,1,1,'285949');if(t%6===1)b(x-3,t,3,1,moss)}
  }
  break;
 case 1:
  P([20,0,29,33,32,38,40,45,46,41,48,36,61,29,59,19,71,0],'181924');
  stone(29,0,16,41);stone(62,0,20,31);stone(40,34,15,16);
  C([19,26,31,32,33,38,44,42,53,38,60,27,63,17],rock,3);
  C([36,36,38,30,35,26,39,20],ink,2);rubble(47,0);break;
 case 3:
  P([6,0,2,24,7,28,9,52,15,58,18,65,53,74,70,68,83,54,81,49,89,36,87,27,95,0,76,0,75,17,67,33,62,47,56,50,50,56,39,52,36,45,30,42,28,26,21,14,24,0],'242331');
  C([8,47,12,52,12,61,22,63,48,68,63,63,77,52,81,41],rock,7);
  C([11,56,24,60,32,59,39,63,62,61,72,55],shale,2);
  C([18,10,22,28,19,34,26,48,41,55,53,58,67,46,72,33,70,29,80,10],ink,5);
  C([48,68,47,61,43,59,42,53],ink,2);C([63,61,69,53,68,43,78,39],ink);
  stone(14,0,17,30,true);stone(80,0,17,22,true);stone(71,0,11,12);break;
 case 2:stone(47,0,16,13);stone(59,0,11,8);rubble(33,0);rubble(61,0);b(47,10,4,2,oak);b(51,8,2,1,rust);break;
 case 4:
  plank(16,1,18,70,8);plank(81,1,76,67,8);plank(17,40,43,64);plank(75,45,60,65);
  plank(8,66,87,64,8);plank(10,70,53,70,4);plank(58,69,83,69,4);bolt(18,66);bolt(76,64);
  for(let j=0;j<3;j++)L(12,17+j*2,20,16+j*2,rust);
  C([38,62,43,51,51,47,62,48,67,57],wood,2);C([38,62,43,51,51,47,62,48,67,57],rust);
  C([72,62,70,55,71,48,70,39],wood,2);L(71,47,70,39,rust);b(70,33,2,7,gold);b(69,34,4,1,rust);rubble(14,0);stone(79,0,12,9);break;
 case 5:
  for(let j of [17,32,43,59,74]){L(j,0,j+4,6,wood,5);L(j,0,j+4,6,oak,2)}
  b(9,2,78,3,ink);b(9,4,78,1,rust);b(10,5,32,1,slate);b(52,5,29,1,slate);rubble(61,0);break;
 case 6:
  for(let x of [36,58]){p.oval(x,73,6,6,ink);p.oval(x,73,4,4,oak);p.oval(x,73,3,3,rock);bolt(x,6)}
  P([24,31,68,28,63,10,31,9],ink);P([27,29,66,27,61,12,33,11],wood);
  for(let j=0;j<3;j++)L(30+j,26-j*6,64-j,24-j*6,oak,4);
  L(25,31,68,28,slate,3);L(26,32,66,29,wet);L(34,11,31,31,rock,3);L(60,11,64,30,rock,3);
  bolt(33,24);bolt(62,22);stone(37,31,7,6);stone(50,30,10,5);L(47,33,59,48,wood,3);L(47,34,59,49,rust);rubble(64,0);break;
 case 7:
  for(let i=0;i<8;i++){let x=48+(i%2);b(x-1,4*i,3,6,ink);L(x-1,4*i,x-1,4*i+3,slate);b(x,4*i+4,1,1,rust)}
  b(47,32,3,5,ink);b(47,33,1,3,rust);b(43,35,11,12,ink);b(42,35,13,2,oak);b(45,38,7,7,'51363a');b(47,39,3,5,shale);b(42,46,13,2,shale);b(48,36,1,10,ink);
  C([24,0,23,22,29,32,30,45,26,51],wood,3);C([24,0,23,22,29,32,30,45,26,51],rust);L(26,49,30,54,rust);break;
 case 8:
  b(25,0,45,45,'151628');plank(23,0,24,46);plank(71,0,69,48);plank(18,46,75,48);
  plank(29,7,68,28,5);plank(27,34,52,20,5);bolt(23,46);bolt(69,47);
  for(let i=0;i<4;i++)L(33+i*3,41,32+i*3,35,rust);L(31,36,44,40,gold);
  stone(57,0,19,27);stone(66,0,18,15);stone(40,0,16,12);rubble(26,0);rubble(56,0);break;
 case 9:
  L(34,1,54,22,wood,3);L(35,1,55,22,rust);C([46,28,54,23,59,15],slate,3);C([46,29,55,24,60,16],wet);
  b(27,1,10,8,oak);b(28,3,8,5,wood);b(26,7,12,2,rust);b(31,5,2,2,slate);rubble(52,0);break;
 case 10:
  P([9,2,10,10,84,10,86,1,52,0,19,0],'244954');b(13,8,71,2,'40706d');b(14,10,69,1,'7d9b87');
  for(let x=0;x<64;x+=4)b(15+x,7,3,1,((x+4*n)%28<9)?'64908a':'3a6160');
  for(let i=0;i<7;i++)b(16+(i*13+n*2)%62,1+i%5,2+i%4,1,i%2?'99b4bd':'426583');
  L(47-n*2,4,50+n*2,4,'c7dce0');stone(19,0,9,5);stone(77,0,8,5);break;
 case 11:
  for(let i=0;i<11;i++){let x=37+i*2;L(x,0,x-i*.24,30+i%6,'47678762',2);
   for(let t=0;t<3;t++){let y=(n*6+i*13+t*25)%47;L(x-1,y,x-1,y+4+i%6,i%2?'70b3bc73':'b4e0d991')}}
  stone(35,0,9,12);stone(58,0,10,9);break;
 case 12:stone(49,0,19,13);for(let i=0;i<8;i++){let x=29+5*i,y=6+Math.sin(.35*i)*5;L(x,y,x+4,y+2,moss,4);L(x,y+1,x+4,y+3,leaf);L(x,y,x-1,y-4-i%4,moss)}
  wild.tuft(p,36,73,11,17,22);wild.tuft(p,51,73,12,11,71);cap(61,10,4,9,2,true);cap(67,6,3,7,1,false);break;
 case 13:
  fan(p,43,80,31,28,1);
  fan(p,57,80,12,15,-1);L(44,34+6*n,44,36+6*n,'86a6a9');break;
 case 18:
  ice(44,0,19,6,-6);ice(52,0,13,5,-3);ice(60,0,9,5,1);
  stone(47,0,20,8);break;
 case 14:case 15:{
  for(let j=0;j<4;j++)C([38+j*5,7,42+j*5,6,52+j*5,8,54+j*5,4],moss);
  if(id===14){cap(57,0,14,43,-5,false);cap(32,0,11,27,-6,true);cap(62,0,8,29,5,true);cap(49,0,8,24,-5,false)}
  else{cap(53,0,10,24,3,true);cap(45,0,7,16,-5,false);cap(63,0,4,13,1,true)}
  cap(35,0,5,11,-3,true);rubble(45,0);beard(p,32,74,23,4);drift(28,18,'a2e7b9ae');break}
 case 16:roots(39,0,1.38,true);roots(59,0,.84,true);drift(36,29,'87cdb080');break;
 case 17:ice(55,0,19,5,6);ice(45,0,26,6,-4);ice(37,0,12,4,-8);ice(51,0,12,4,3);rubble(47,0);drift(23,9,'b0c4eb73');break;
 case 19:stone(47,0,22,21);ice(41,4,16,5,-6);ice(49,4,19,4,2);ice(54,2,13,4,7);rubble(42,0);break;
 case 20:stone(39,0,11,8,true);stone(58,0,14,6,true);rubble(59,0,true);break;
 }
 sheet.paste(p,96*n,id*80)
}
sheet.save('DGalleries')
// Flowstone, drawn growing up. The Renderer flips around the contact edge at the ceiling.
function fan(p,x,y,h,w,dir,broken=false){
 const v=a=>a.map((z,i)=>i%2?y-Math.round(h*z/32):x+dir*Math.round(w*z/32));
 const P=(a,i)=>p.poly(v(a),stoneTones[i]),C=(a,i)=>p.chain(v(a),stoneTones[i]);
 let crown=broken?[-5,24,-6,27,-2,26,4,28,5,25]:[-4,24,-3,30,0,32,2,31,3,29,3,23];
 P([-16,-1,-13,6,-10,8,-8,15,-6,16,...crown,4,20,9,16,8,13,12,5,16,3,16,-1],1);
 P([-15,0,-12,6,-9,9,-7,15,-5,16,...crown,0,17,-2,12,-1,6],3);
 P([-9,1,-4,8,-3,17,-1,22,2,22,0,15,3,11,0,7],2);
 C([-14,4,-10,7,-8,15,-5,16,...crown],4);
 C([-7,13,-4,14,-3,20,-2,24],5);
 C([3,19,7,16,7,10,10,8],3);
 C([-10,8,-6,9,0,8,3,6,10,6],1);
 C([-11,6,-6,7,0,6],4);
 C([-2,12,2,13,6,11],1);
 if(broken)C([-6,27,-3,25,4,28],6);
 else C([-3,29,-1,31,1,31],5);
}
let relief=new Pix(576,64);
for(let i=0;i<12;i++){
 let p=new Pix(48,64);
 switch(i){
  case 0: fan(p,22,64,15,23,1,true);fan(p,31,64,10,14,-1);break;
  case 1: fan(p,24,64,24,27,-1);fan(p,18,64,16,16,1);break;
  case 2: fan(p,26,64,44,22,1);fan(p,18,64,19,13,-1,true);break;
  case 3: fan(p,22,64,24,28,1,true);slab(p,21,64,17,12);break;
  case 4: fan(p,20,64,38,36,-1);fan(p,31,64,29,23,1,true);slab(p,6,64,30,11);break;
  case 5: fan(p,18,64,11,15,1);fan(p,26,64,18,13,-1);fan(p,31,64,9,10,-1);break;
  case 6: // An hourglass column only fits a three-cell opening. Both ends are checked.
   fan(p,25,64,38,38,1);
   p.poly([4,10,39,10,38,14,32,17,31,21,27,24,27,39,21,39,21,22,15,20,13,16,7,15],stoneTones[2]);
   p.chain([5,12,12,16,15,20,21,22,21,39],stoneTones[4],2);
   p.chain([12,14,22,16,33,14],stoneTones[1],3);
   p.chain([17,17,23,19,24,29,20,35],stoneTones[3],2);break;
  case 7: slab(p,4,64,35,22);slab(p,19,64,26,12,stoneTones,true);beard(p,12,48,11,5);break;
  case 8: slab(p,3,64,39,32);slab(p,24,64,23,14,stoneTones,true);slab(p,0,64,19,8);break;
  case 9: // short hanging root
   for(let [a,w] of [[[18,64,21,51,16,45,13,32,17,27,13,18],3],[[20,55,30,46,31,31,37,24],2],[[15,43,24,33,26,23],1]]){
    p.chain(a,'2a212a',w+1);p.chain(a,'774a3a',w);p.chain(a.slice(0,6),'ae7850')
   }
   slab(p,6,64,33,10);break;
  case 10:
   p.line(9,63,26,21,wood,4);p.line(22,63,37,28,oak,3);p.line(8,63,25,21,rust);
   for(let y of [30,37,52,59]){let x=8+(63-y)*.39;p.line(x,y,x+13,y+1,wood,3);p.line(x,y,x+12,y+1,rust)}
   slab(p,14,64,28,13);slab(p,5,64,25,8);break;
  case 11:slab(p,14,64,20,9);slab(p,18,64,10,7);p.line(19,57,24,56,'938578')
 }
 relief.paste(p,i*48,0)
}
relief.save('DRelief');
// Union of occupied cell columns over all animation frames, from the contact edge
// outwards. Column bit 3 is the pivot. Include silhouette overhang, not just the stem.
const fs=require('fs'),runtime=__dirname+'/../Assets/Deepwyn/Runtime/Regions.cs';
const rows=[];
for(let id=0;id<33;id++){
 const small=id>=21,w=small?48:96,h=small?64:80,src=small?relief:sheet;
 const columns=Array(5).fill(0);
 let support=0,seat=[5,10,20,32].includes(id)?2:3;
 for(let f=0;f<(small?1:4);f++)for(let x=0;x<w;x++)for(let y=0;y<h;y++){
  let u=x+(small?id-21:f)*w,v=h-1-y+(small?0:id*h);
  if(!src.im.data[(u+src.w*v)*4+3])continue;
  let mask=1<<Math.floor((x-w/2+8)/16+3);
  if(y<=seat+2)support|=mask;
  if(y>=seat)columns[Math.floor((y-seat)/16)]|=mask
 }
 if(id===10||id===5)support|=columns[0];
 rows.push('            new('+[seat,support,...columns].join(', ')+'),')
}
const start='// BEGIN FOOTPRINTS',end='// END FOOTPRINTS',source=fs.readFileSync(runtime,'utf8');
if(!source.includes(start))throw Error('No contact table');
fs.writeFileSync(runtime,source.slice(0,source.indexOf(start))+start+'\n'+rows.join('\n')+'\n            '+source.slice(source.indexOf(end)))

// A flooded shelf has a dark reflected bank, a shallow amber margin and
// horizontal bands of broken light. Keep all four poses on the same shoreline.
const tarn=new Pix(576,16);
for(let frame=0;frame<4;frame++){
 let a=new Pix(144,16);
 for(let x=0;x<144;x++){
  const depth=Math.min(14,2+Math.min(x,143-x)*.48);
  for(let j=0;j<depth;j++){
   let u=x+Math.round((j%3+.25)*Math.sin(j*.9+frame*1.57+x*.1));
   const v=Math.cos(u*.095)+Math.sin(u*.21)*.49+Math.cos(u*.43)*.16;
   let c=v>.41?'203940':v>-.2?'254b54':v>-.65?'376262':'54776a';
   if(j>10&&v<0)c='23404a';
   if(j>depth-2)c='32424a';
   a.dot(x,2+j,c);
  }
 }
 for(let [x,w,j] of [[22,15,3],[97,27,2],[118,9,6],[9,22,1],[56,10,5],[44,14,8],[55,5,1],[34,8,10],[102,7,9],[66,8,11],[91,15,4]]){
  let u=x+Math.round(2*Math.sin(frame*1.57+j));
  a.box(u,j+2,w,1,j<4?'80af9399':'638a8a9b')
 }
 a.line(6,2,136,2,'7eac99');a.line(23,2,39,2,'b9c9ac');a.line(112,2,131,2,'aab99d');
 let w=frame*3+1;
 a.line(86-w,7,86-w*.4,7,'aac4a8');a.line(86+w*.3,7,86+w,7,'89a799');
 slab(a,0,15,19,9);slab(a,123,15,21,12);wild.tuft(a,136,14,4,10,67);
 tarn.paste(a,144*frame,0)
}
tarn.save('DTarn')
