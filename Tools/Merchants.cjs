// Authored in the same foot-relative pixel coordinates as DPeople.
// Frames 0–7 stride, 8–9 breath, 10 asks, 11–12 nod and reach, 13–14 reconsider.
const {Pix}=require('./Pixels.cjs');
const people=new Pix(32*15,40*12);
const ink='272137',boot='66372d',tan='ad613b',honey='e29c4b',sun='ffda83',pale='ffe5ad';
const dyes=[
'342334 723242 a94949 e48559 572636 a84831','25323e 335452 649370 a7bf81 392836 89482c',
'392636 6c4340 975c42 dd8941 4b2832 90452f','27233b 414256 66727c b8b3a0 302131 5d3533',
'172c36 204f50 337b65 85bc73 522a31 b35e34','302038 623447 a75542 e6a351 2d2030 593034',
'302136 553636 91563c d9944b 352434 775340','302439 463956 7c5471 c58a80 733837 c06037',
'312035 602e40 904257 d58358 422333 60312f','202239 2a4152 376675 81b3a2 3b2832 74453d',
'1f2338 3c4053 6f7b83 b7c2ac 4c2431 884232','272439 514249 90755b e3b866 302438 672b36'
].map(d=>d.split(' '));
for(let j=0;j<12;j++)for(let n=0;n<15;n++){
 const job=j>>1,alt=j%2,[shade,low,face,trim,hair,shine]=dyes[j];
 const p=new Pix(32,40),b=(x,y,w,h,c)=>p.box(x+16,40-y-h,w,h,c),
  l=(x,y,u,v,c,w=1)=>p.line(16+x,39-y,16+u,39-v,c,w),
  g=(a,c,w=1)=>p.chain(a.map((x,i)=>i%2?39-x:16+x),c,w);
 const skin=[1,4,6,9].includes(j)?'ce7746':'ec9856',shadow=skin=='ce7746'?'894132':'a8543b';
 const walk=n<8,sway=walk?[0,-1,0,1,0,-1,0,1][n]:+(n==9),fold=n==11||n==14;
 const hip=11+sway,shoulder=hip+8+ +(job==5),h=shoulder+1-(fold?2:0),x=fold?2:job==2?1:0;
 const leg=(far)=>{
   let f=walk?(n+(far?4:0))%8:-1,
       foot=f<0?far?-3:2:[5,3,0,-2,-5,-3,0,3][f],lift=f<0?0:[0,0,0,0,0,2,3,2][f],
       knee=f<0?far?-2:2:[3,2,1,-1,-2,1,4,4][f];
   g([far?-1:1,hip,knee,6+lift,foot,lift+1],ink,3);
   l(far?-1:1,hip,knee,6+lift,far?shade:low,2);
   l(knee,6+lift,foot,lift+2,far?boot:tan,2);b(foot-1,lift,4,2,far?'51303a':boot);
   b(foot,lift+1,3,1,far?boot:tan);b(knee-1,lift+5,3,1,far?tan:trim);
   if(job==5){b(knee-1,6+lift,3,2,face);b(knee,7+lift,2,1,trim)}
 };
 const stride=walk?[3,2,0,-2,-3,-2,0,2][n]:0;
 leg(true);leg(false);
 if(job==2||job==4||job==5){
   const tip=-7-(walk?[1,2,2,3,2,2,1,0][n]:0),len=job==4?5:job==5?8:6;
   g([-2,shoulder,-5,hip+3,tip,len+2],shade,4);g([-3,shoulder-2,-5,hip+2,tip,len+2],low,2);
   l(tip-1,len+1,tip+3,len+2,face);b(tip,len,2,1,trim)
 }
 if(job==1||job==2||job==4){
   b(-7,hip,5,8,boot);b(-7,hip+2,3,6,tan);b(-7,hip+6,4,2,honey);b(-6,hip,1,8,hair);
   if(job==1){g([-10,hip-2,-5,shoulder+3],boot,2);l(-9,hip,-5,shoulder+3,honey);
     g([-10,shoulder+2,-7,shoulder+3,-3,shoulder+4,0,shoulder+3],'839391',2);l(-8,shoulder+4,-4,shoulder+5,'d8d8bb')}
   if(job==2){l(-8,shoulder+4,-5,hip+3,boot,3);for(let i=0;i<2;i++)b(-9+2*i,shoulder+4+i,1,3,pale)}
   if(job==4){b(-8,shoulder-1,5,3,'844337');b(-8,shoulder+1,5,1,honey);b(-6,shoulder-1,1,3,boot)}
 }
 l(3,shoulder-1,4-stride,hip+2,low,3);b(3-stride,hip+1,3,2,shadow);
 b(-4,hip-1,8,9,shade);b(-2,hip,6,8,low);b(1,hip+1,3,7,face);
 b(-3,shoulder,6,1,trim);b(4,hip+4,1,3,trim);
 if(j==0||j==7||j==9){
   let q=4+sway;
   b(-4,q+1,9,7,low);b(-5,q,11,3,shade);b(-4,q+1,9,1,face);
   b(0,q+2,4,5,face);l(2,q+6,4,q+2,trim);b(3,q+1,3,1,trim)
 }else {b(-4,hip-2,9,3,low);b(0,hip-2,5,1,trim)}
 if(job==3||job==1){
   b(-1,hip-2,6,9,boot);b(0,hip,4,6,tan);l(-2,shoulder,2,hip+4,honey);b(2,hip+1,2,2,boot);
   if(job==3){b(3,hip+2,1,3,pale);b(2,hip-1,3,2,honey)}
 }
 if(job==5){b(-2,hip+2,7,5,face);b(1,hip+5,4,2,trim);b(0,hip+3,4,1,low);b(3,hip+6,2,1,pale);l(-2,hip+1,-7,hip-4,boot,2);l(-1,hip,0,hip+3,honey,2)}
 if(job==4){b(0,hip-1,1,7,honey);b(4,hip,1,6,honey);b(1,shoulder-2,4,2,sun);b(3,shoulder-3,1,1,pale)}
 if(job==2)l(-3,shoulder,4,hip+1,tan,2);
 b(-4,hip+1,9,2,boot);b(1,hip+1,2,2,honey);b(2,hip+2,1,1,sun);b(-4,hip,3,3,tan);
 b(x-3,h,7,6,shadow);b(x,h+1,4,5,skin);b(x+2,h+1,2,2,'ffbd79');
 b(x+4,h+2,1,1,skin);b(x+2,h+3,1,1,n==9?shadow:ink);
 b(x-4,h+2,4,5,hair);b(x-3,h+5,7,2,hair);b(x-2,h+6,4,2,shine);
 b(x-1,h+4,2,2,shine);b(x-2,h+1,1,2,skin);
 if([0,3,4,7,10].includes(j)){
   g([x-4,h+3,x-5,h,x-5-stride/3,h-3],hair,2);b(x-5,h+1,1,2,shine);b(x-6,h-2,2,1,honey)
 }else if(j!=1){b(x,h-1,4,2,hair);b(x+3,h-2,1,2,shine)}
 switch(job){
 case 0:if(!alt){b(x-4,h+5,7,2,'dfb881');l(x-4,h+5,x-6,h+2,'c48d65',2);b(x-2,h+7,4,1,pale)}
        else {b(x-4,h+6,8,2,face);b(x-3,h+8,5,1,trim);b(x-2,h+5,8,1,low)}break;
 case 1:b(x-4,h+5,8,3,boot);b(x-5,h+5,10,1,honey);b(x-3,h+7,6,2,tan);
        b(x+2,h+6,3,3,low);b(x+3,h+7,2,2,sun);b(x+4,h+8,1,1,pale);break;
 case 2:b(x-4,h-1,9,2,alt?'457378':'9c3a35');l(-4,h,-7,h-2,alt?'a3c8af':'e77f43');
        if(alt){g([x-4,h+2,x-4,h+6,x,h+8,x+3,h+7],face,2);b(x-1,h+6,5,1,trim)}break;
 case 3:if(!alt){b(x-4,h+5,8,1,trim);b(x-1,h+6,2,2,'8a9d93');b(x+2,h+6,2,2,'eec678')}
        else{b(x-6,h+5,3,3,hair);b(x-5,h+6,3,1,shine);b(x-3,h+6,1,1,sun)}break;
 case 4:b(x-6,h+5,12,1,shade);b(x-4,h+6,8,2,face);b(x-3,h+8,6,1,trim);l(x-4,h+7,x+3,h+6,honey);
        g([x-2,h+7,x-5,h+10,x-6,h+10],alt?'86bda1':'ef8751');b(x-2,h+6,1,1,sun);break;
 case 5:b(x-4,h+4,4,3,low);b(x-4,h+5,9,2,face);b(x-3,h+7,6,2,face);b(x-5,h+5,10,1,trim);
        b(x-1,h+8,3,1,pale);b(x+3,h+4,1,2,trim);b(x+4,h+6,1,1,pale);
        if(alt)g([x,h+8,x-2,h+10,x-5,h+10,x-7,h+8],'b74e45',2);break;
 }
 const hand=n==10||n==12?6:n==13?2:stride-2;
 const reach=n==10?16:n==12?14:n==13?h:hip+1;
 g([-2,shoulder-1,-3+stride*.5,hip+4,hand,reach],shade,4);
 g([-2,shoulder-1,-3+stride*.5,hip+4,hand,reach],face,2);
 b(-4,shoulder-2,4,2,job==5?trim:face);b(-3,shoulder-1,3,1,trim);
 b(hand-1,reach,3,2,skin);b(hand,reach+1,2,1,job==5?honey:'ffc283');
 if(n==12){b(hand+1,reach+2,2,2,honey);b(hand+2,reach+3,1,1,sun)}
 people.paste(p,n*32,j*40)
}
people.save('MGuests');
const coin=new Pix(14,14);
for(const [inset,c] of [[0,'542635'],[1,'a45027'],[2,'eea53c'],[3,'ffdb66'],[4,'ca722a']]){
 let k=inset;
 coin.poly([k+3,k,11-k,k,14-k,k+3,14-k,11-k,11-k,14-k,k+3,14-k,k,11-k,k,k+3],c)
}
coin.chain([4,8,4,5,6,7,8,5,8,8,4,8],sun);coin.box(4,9,5,1,honey);coin.box(2,3,3,1,pale);coin.box(5,2,3,1,pale);coin.save('MGold');
const gate=new Pix(44,48);
for(let i=0;i<2;i++){
 const x=i*41;gate.box(x,3,3,45,'2d1927');gate.box(x,6,2,37,'673732');gate.box(x+1,6,1,37,'9e5138');gate.box(x,7,3,2,'492739');
 for(let y of [12,35,41]){gate.box(x,y,3,2,ink);gate.dot(x+1,y,honey)}
}
gate.box(2,3,40,45,'211928');gate.box(4,5,36,40,'301f2b');
gate.box(4,15,36,27,'332832');gate.box(3,40,38,7,'513132');gate.box(4,44,36,2,'865039');
for(let i=0;i<5;i++){gate.box(6+i*7,43,1,4,'452233');gate.box(5+i*7,44,1,1,honey)}
for(let i=0;i<2;i++)for(let k=0;k<4;k++){
 let x=i?37-k*3:3+k*3;gate.box(x,2+Math.max(0,4-k),4,9-k,'613532');
 gate.box(x,3+Math.max(0,4-k),4,2,'955039');gate.box(x,8+Math.max(0,4-k),4,1,'512a2b')
}
gate.box(0,0,44,5,'3f252c');gate.box(1,1,42,2,'804233');gate.box(5,1,19,1,'a75d39');
gate.save('MArcade');
const curtain=new Pix(24,40);
curtain.poly([0,0,24,0,24,40,15,40,18,36,12,38,10,33,13,26,8,20,6,12], '402235');
curtain.poly([1,0,23,0,23,36,18,37,20,24,13,19,8,13],'873839');
curtain.chain([5,1,10,9,15,13,17,16],'b65138',3);curtain.chain([10,1,14,9,19,12],'592638',2);
curtain.chain([9,14,14,20,22,23,24,23],'d48a47',2);
curtain.chain([18,22,21,30,18,39],'c77e40');curtain.box(17,39,3,1,sun);curtain.save('MDrape');
const book=new Pix(244,158);
book.box(0,0,244,158,'241a26');
for(let y=1;y<158;y+=7){
 book.box(2,y,240,5,y%3?'30202a':'2d1c28');book.box(2,y,240,1,'35242e');
}
book.box(6,23,232,108,'211b26');book.box(7,24,230,106,'261d29');
for(const m of [0,1]){
 for(let i=0;i<5;i++){
  let x=m?243-i:i,y=m?157-i:i,c=['170f1a','502730','8b4a31','bb7840','412432'][i];
  book.box(x,0,1,158,c);book.box(0,y,244,1,c)
 }
 for(let x=5;x<232;x+=4)book.box(x,m?153:4,2,1,'d79752')
 for(let y of [22,131])book.box(6,y,232,1,'6b4135')
 for(let x of [0,243]){
  const dir=x===0?1:-1;
  for(let i=0;i<=10;i++){
   let y=m?157-i:i;
   book.box(x===0?0:243-(11-i),y,12-i,1,i===10?'643531':'9a5933');
   book.dot(x+dir*(11-i),y,'e3a752')
  }
  book.box(x+dir*4-1,m?152:3,3,3,'613234');book.dot(x+dir*4,m?152:4,pale)
 }
}
book.save('MBook');
const dark=new Pix(26,37);
dark.box(0,4,26,33,'271928');dark.box(3,2,20,8,'271928');dark.box(7,0,12,4,'271928');
dark.box(1,34,24,2,'623734');dark.box(2,33,22,1,'9b5737');dark.save('MThreshold');
const stand=new Pix(16,12);
stand.box(0,10,16,2,'422735');stand.box(2,2,12,8,'713630');stand.box(1,1,14,7,'b3723a');
stand.box(2,2,12,5,'306555');stand.box(3,8,10,1,honey);
stand.chain([4,3,6,5,8,3,10,5,12,3],pale);stand.save('MOpen')
