// Silhouettes grow from a contact edge. Ceiling variants are inverted at placement.
const {Pix}=require('./Pixels.cjs');
const sheet=new Pix(384,1680);
const ink='1a1c34',rock='323451',shale='505473',slate='737996',wet='94a4ae',wood='56303a',oak='95543c',rust='b67343',gold='efa85b',moss='45624f',leaf='82a367';
for(let id=0;id<21;id++)for(let n=0;n<4;n++){
 let p=new Pix(96,80),b=(x,y,w,h,c)=>p.box(x,80-y-h,w,h,c),
 L=(x,y,X,Y,c,w=1)=>p.line(x,79-y,X,79-Y,c,w),
 pts=a=>a.map((v,i)=>i%2?79-v:v),C=(a,c,w=1)=>p.chain(pts(a),c,w),P=(a,c)=>p.poly(pts(a),c);
 function stone(x,y,w,h,deep=false){
  let a=x-w,d=x+w,t=y+h;
  P([a,y,a+2,t-h*.36,x-w*.3,t,x+w*.55,t-1,d,y+h*.35,d-1,y],deep?'14192c':ink);
  P([a+2,y+1,a+2,t-h*.36,x-w*.3,t,x+w*.52,t-1,x+1,y+1],deep?'202139':rock);
  C([a+2,t-h*.36,x-w*.3,t,x+w*.52,t-1],deep?rock:slate);
  L(a+4,t-h*.32,x+1,t-2,deep?rock:shale)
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
  let [a,q,m,u,e]=blue?['35315d','484275','7369a0','789fcb','c1e7e6']:[ink,rock,shale,slate,wet];
  P([x-w,y,f-w*.6,t-6,f,t,f+w*.6,t-8,x+w,y],a);
  P([x-w,y,f-w*.6,t-6,f,t,x+1,y],q);
  P([x-w*.45,y,f-w*.6,t-6,f,t,f+1,t-10,x+1,y],m);
  C([x-w,y,f-w*.6,t-6,f,t,f+w*.6,t-8],u);
  if(blue){L(f,t-1,x+1,y,u);L(f,t-1,f-1,t-6,e);L(f-w*.5,t-6,f+1,t-10,e);if(n===1)b(f-1,t+1,1,2,e)}
 }
 function cap(x,y,w,h,d,col){
  let f=x+d,t=y+h,c=col?'30545c':'483056',m=col?'467978':'814664',edge=col?'68b39b':'cd7885';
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
 case 0:roots(42,0,1.5,false);roots(60,0,.8,true);stone(46,0,24,6);break;
 case 1:
 case 3:{
  let a=id===1;
  if(a)P([10,0,14,25,21,46,42,65,72,58,81,23,82,0],'17182f');
  for(let j=0;j<4;j++){
   let y=j*3;
   C([5-y,0,14-y,20,17-y,41,28-y,53,43-y*.45,63+y,58,63+y,76+y,49+y,81+y,16,93+y,0],['242039','31304b','42415c','353451'][j],6-j);
  }
  C([12,22,19,41,32,55,55,62,69,54],shale,2);C([71,61,66,53,68,42,63,39,60,28],ink,2);
  C([19,44,27,38,21,30,21,21,16,17],ink);C([43,65,49,52,46,47,52,36],rock,2);
  if(a){roots(21,3,.75,true);stone(70,0,19,14);rubble(32,0)}else {stone(16,0,18,25,true);stone(80,0,20,16,true)}
  break}
 case 2:stone(47,0,16,13);stone(59,0,11,8);rubble(33,0);rubble(61,0);b(47,10,4,2,oak);b(51,8,2,1,rust);break;
 case 4:
  plank(16,1,18,73,8);plank(81,1,76,71,8);plank(17,40,43,64);plank(75,45,60,65);
  plank(8,66,87,64,8);plank(2,73,53,73,4);plank(58,72,78,71,4);bolt(18,66);bolt(76,64);
  for(let j=0;j<3;j++)L(12,17+j*2,20,16+j*2,rust);
  C([38,62,43,51,51,47,62,48,67,57],wood,2);C([38,62,43,51,51,47,62,48,67,57],rust);
  b(70,33,2,7,gold);b(69,34,4,1,rust);rubble(14,0);stone(79,0,12,9);break;
 case 5:
  for(let j of [6,17,32,43,59,74,87]){L(j,0,j+4,6,wood,5);L(j,0,j+4,6,oak,2)}
  b(0,2,96,3,ink);b(0,4,96,1,rust);b(2,5,41,1,slate);b(52,5,36,1,slate);rubble(61,0);break;
 case 6:
  for(let x of [36,58]){p.oval(x,73,6,6,ink);p.oval(x,73,4,4,oak);p.oval(x,73,3,3,rock);bolt(x,6)}
  P([24,31,68,28,63,10,31,9],ink);P([27,29,66,27,61,12,33,11],wood);
  for(let j=0;j<3;j++)L(30+j,26-j*6,64-j,24-j*6,oak,4);
  L(25,31,68,28,slate,3);L(26,32,66,29,wet);L(34,11,31,31,rock,3);L(60,11,64,30,rock,3);
  bolt(33,24);bolt(62,22);stone(37,31,7,6);stone(50,30,10,5);L(47,33,59,48,wood,3);L(47,34,59,49,rust);rubble(64,0);break;
 case 7:
  for(let i=0;i<8;i++){let x=48+(i%2);b(x-1,4*i,3,6,ink);L(x-1,4*i,x-1,4*i+3,slate);b(x,4*i+4,1,1,rust)}
  b(43,35,11,12,ink);b(42,35,13,2,oak);b(45,38,7,7,'783e33');b(47,39,3,5,rust);b(42,46,13,2,shale);b(48,36,1,10,ink);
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
  P([2,3,22,6,58,8,91,6,80,2,52,0,19,0],'254159');b(12,4,75,1,'6193aa');
  for(let i=0;i<7;i++)b(16+(i*13+n*2)%62,1+i%5,2+i%4,1,i%2?'99b4bd':'426583');
  L(47-n*2,4,50+n*2,4,'c7dce0');stone(13,0,9,4);stone(88,1,6,3);break;
 case 11:
  for(let i=0;i<11;i++){let x=37+i*2;L(x,0,x-i*.24,72+i%4,'47678762',2);
   for(let t=0;t<3;t++){let y=(n*6+i*13+t*25)%75;L(x-1,y,x-1,y+4+i%6,i%2?'70b3bc73':'b4e0d991')}}
  stone(30,0,13,17);stone(65,0,10,12);break;
 case 12:stone(49,0,24,12);rubble(24,0);for(let i=0;i<9;i++){let x=25+5*i,y=6+Math.sin(.35*i)*5;L(x,y,x+4,y+2,moss,4);L(x,y+1,x+4,y+3,leaf);L(x,y,x-1,y-4-i%4,moss)}
  cap(61,10,4,9,2,true);cap(67,6,3,7,1,false);break;
 case 13:case 18:
  for(let [x,h,w,d] of [[28,18,9,4],[42,36,10,-4],[59,27,8,-4],[70,12,8,1]])ice(x,0,h,w,d,id===18);
  if(id===13)L(38,39+n*9,38,41+n*9,'a2bede');break;
 case 14:case 15:{
  if(id===14){cap(57,0,14,43,-5,false);cap(32,0,11,27,-6,true);cap(62,0,8,29,5,true);cap(49,0,8,24,-5,false)}
  else{cap(53,0,10,24,3,true);cap(45,0,7,16,-5,false);cap(63,0,4,13,1,true)}
  cap(35,0,5,11,-3,true);rubble(45,0);drift(28,18,'a2e7b9ae');break}
 case 16:roots(39,0,1.38,true);roots(59,0,.84,true);drift(36,29,'87cdb080');break;
 case 17:ice(58,0,34,7,11);ice(44,0,50,9,-4);ice(34,0,27,7,-11);ice(50,0,22,5,5);rubble(47,0);drift(23,12,'b0c4ebb1');break;
 case 19:stone(47,0,22,21);ice(41,4,16,5,-6);ice(49,4,19,4,2);ice(54,2,13,4,7);rubble(42,0);break;
 case 20:stone(39,0,11,8,true);stone(58,0,14,6,true);rubble(59,0,true);break;
 }
 sheet.paste(p,96*n,id*80)
}
sheet.save('DGalleries')
