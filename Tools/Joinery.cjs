// All coordinates are native pixels. The same planks, masonry and fittings are used inside and out.
const {Pix,dir}=require('./Pixels.cjs');
const ink='1a1825',shadow='292029',oak='553536',grain='864d38',sap='bf7951',pine='c99c6d',
 brass='efa853',milk='ffe2a4',iron='586176',silver='afbab6',slate='3e3946',
 clay='a76c4c',flax='d3ac75',sage='72744a',wine='8e3e37';
const stones=['514653','66565a','756461','897667','60535b','706465'];
const roofs=[
 ['422335','703038','a34c36','ce6d3e','eb9952'],['262333','393445','4f4f61','69707b','969588'],
 ['4a2f31','765037','a37239','c79245','edbf65'],['2b292a','42483a','646844','8c9051','c9a351'],
 ['342334','522935','813a3b','b55343','da7549'],['272533','373846','405053','5a726b','8a9c82']
];
function board(w,h){
 let p=new Pix(w,h),g=new Pix(w,h);
 const b=(...a)=>p.box(...a),l=(...a)=>p.line(...a),v=(...a)=>p.poly(...a),dot=(...a)=>p.dot(...a);
 function stone(x,y,w,h){
  b(x,y,w,h,slate);
  for(let j=0;j<h;j+=5){
   for(let i=0;i<w;){
    let k=Math.min(w-i, (i===0&&j%2?5:9+((i*3+j*7+x)%6))),hh=Math.min(h-j,5);
    b(x+i,y+j,k-1,hh-1,stones[Math.abs(j+3*i+x)%6]);
    b(x+i+1,y+j,k-3,1,j%3?'958273':'a28b73');
    if(k>6)b(x+i+k-2,y+j+1,1,hh-2,'514551');i+=k
   }
  }
 }
 function timber(x,y,u,z,t=4){
  l(x,y,u,z,shadow,t+2);l(x,y,u,z,oak,t);
  let a=Math.abs(z-y)>Math.abs(u-x);
  l(x-(a?1:0),y-(a?0:1),u-(a?1:0),z-(a?0:1),grain,t>=5?2:1);
  if(t>=4)l(x-(a?2:0),y-(a?0:2),u-(a?2:0),z-(a?0:2),sap);
 }
 function planks(x,y,w,h,dark=false){
  b(x,y,w,h,shadow);
  for(let j=0;j<h-1;j+=5){
   b(x,y+j,w,Math.min(4,h-j),dark?oak:j%3?'804735':'754034');
   b(x,y+j,w,1,dark?grain:'a66241');
   if(w>14)b(x+2+(j*17)%(w-11),y+j+1,6,1,dark?'634039':'98533b')
  }
 }
 function nail(x,y){b(x-1,y-1,3,3,ink);dot(x,y,'c3905e')}
 function door(x,f,h=34,w=20,curve=4){
  let y=f-h,a=x-Math.floor(w/2);
  b(a-3,y+curve,w+6,h-curve,shadow);b(a-1,y+1,w+2,curve+2,shadow);
  b(a+2,y-1,w-4,4,shadow);b(a,y+curve,w,h-curve,ink);b(a+3,y+2,w-6,h-4,ink);
  for(let j=2;j<w-2;j+=4){
   let v=y+4+(j<4||j>w-6?3:1);
   b(a+j,v,4,f-v-1,oak);b(a+j,v,3,f-v-1,j%3?grain:oak);b(a+j,v,1,f-v-1,j%3?'ac6542':'915035')
  }
  for(let k of [y+10,f-7]){b(a+1,k,11,2,'332832');dot(a+3,k,'9f8d69');dot(a+9,k,'bc9a72')}
  b(a+w-6,f-15,3,5,ink);b(a+w-5,f-14,2,2,brass);
  b(a-4,f-1,w+8,2,slate);b(a-3,f-2,w+6,1,'b59777')
 }
 function pane(x,y,w=14,h=14,shut=false){
  b(x-3,y-3,w+6,h+7,shadow);b(x-2,y-2,w+4,h+4,grain);
  b(x-1,y-1,w+2,h+2,ink);b(x,y,w,h,'61372d');
  for(let j=0;j<h;j++)for(let i=0;i<w;i++){
   if(i%5===4||j===Math.floor(h*.48))continue;
   dot(x+i,y+j,j<h/2?'a25632':'d7863a');
   g.dot(x+i,y+j,j<4?'fa9e46':j<h-3?'ffd16b':'fff0a3');
  }
  b(x-4,y+h+2,w+8,3,oak);b(x-4,y+h+2,w+8,1,sap);
  if(shut)for(let i of [x-8,x+w+3]){planks(i,y,5,h,true);l(i,y+h-1,i+4,y,grain)}
 }
 function ember(x,y){
  v([x-2,y,x-2,y-4,x,y-8,x+2,y-3,x+1,y],brass);
  b(x-1,y-4,2,5,milk);g.box(x-1,y-4,2,5,'ffe490')
 }
 function lamp(x,y){
  b(x-4,y-4,9,3,ink);b(x-3,y-1,7,10,ink);b(x-2,y,5,7,brass);b(x-1,y,2,6,milk);
  g.box(x-2,y,5,7,'ffd783');l(x-2,y-4,x,y-7,ink);l(x,y-7,x+2,y-4,ink);b(x-4,y+7,9,2,shadow)
 }
 function barrel(x,y){
  b(x-6,y-15,13,15,shadow);b(x-7,y-12,15,10,oak);
  for(let k=0;k<4;k++)b(x-5+k*3,y-14,2,13,k===2?grain:'9d6040');
  for(let a of [y-13,y-4]){b(x-7,a,15,3,ink);b(x-6,a,12,1,iron);b(x-5,a,5,1,silver)}
  b(x-5,y-16,11,1,sap)
 }
 function box(x,y){
  planks(x,y-14,16,14);b(x,y-14,16,2,sap);l(x+1,y-1,x+14,y-13,oak,3);l(x+1,y-2,x+14,y-14,pine)
 }
 function blade(x,y,dir=1){
  l(x,y,x+dir*4,y-13,ink,4);l(x,y,x+dir*4,y-13,iron,2);l(x,y,x+dir*4,y-13,silver);
  l(x+4*dir,y-13,x+6*dir,y-20,grain,2);l(x+dir,y-15,x+8*dir,y-12,brass,2);
  b(x+dir*6-1,y-21,3,2,brass)
 }
 function logs(x,f){
  for(let y=0;y<3;y++)for(let k=0;k<4-y;k++){
   let u=x+y*3+k*6,j=f-3-y*5;
   p.oval(u,j,4,3,shadow);p.oval(u,j,2,2,'b87448');b(u-1,j,2,1,oak)
  }
 }
 function vine(x,y,h){
  for(let i=0;i<h;i+=3){
   let u=x+Math.round(Math.sin(i*.25)*2);
   b(u,y+i,1,4,'454631');
   for(let sign of [1,-1]){
    if((i%5===2&&sign>0)||(i%7===0&&sign<0))continue;
    let z=y+i+(sign>0?2:0);b(u+(sign<0?-4:1),z,4,2,'344432');
    b(u+sign*3,z-1,2,2,i%4?'697633':'929443');dot(u+sign*2,z+2,'536630');
   }
  }
 }
 function awning(x,y,w,c=wine){
  b(x,y+7,w,8,shadow);
  for(let i=0;i<w;i++){
   let k=Math.floor(i/7),j=i%7;
   b(x+i,y,1,10,k%2?c:flax);b(x+i,y+2,1,1,k%2?'bb6040':'e6bd7e');
   b(x+i,y+9,1,3+(j===0||j===6?0:1),k%2?'733132':'a67750')
  }
  b(x-1,y-2,w+2,2,oak);b(x,y-2,w,1,sap)
 }
 function roof(x,y,w,h,type=0,slope=13){
  let c=roofs[type];
  for(let j=0;j<h;j++){
   const k=Math.floor(j/6),dx=Math.round(slope*(h-1-j)/h);
   for(let i=dx;i<w-dx;i++){
    let v=Math.round((1-Math.pow(2*i/w-1,2))*2.8),z=y+j+v;
    let a=(i+5*k)%11, row=j%6;
    let slate=((Math.floor((i+5*k)/11)*13+k*5)%7);
    let tone=row===0&&slate!==1||a===0&&row>3?1:row===1&&a>2&&slate%3===0?3:2;
    if(row>1&&row<5&&slate===5)tone--;
    if(type===2&&j>3){tone=j%9===0?1:((i+Math.floor(j/5))%7<2&&row>0?3:2);if(i%13<4&&j>h-6)v++}
    if(j>h*.68&&slate===3)tone=1;
    if(j>h-3&&i%15<4)z++;
    if(i<dx+3||i>w-dx-4||j>=h-2)tone=0;
    dot(x+i,z,c[tone]);
   }
  }
  for(let j=0;j<=w-2*slope;j++){
   let k=Math.round(2.4*Math.sin(j*Math.PI/(w-2*slope)));
   b(x+slope+j,y+k-1,1,4,c[1]);dot(x+slope+j,y+k-1,c[3])
  }
  l(x,y+h,x+Math.floor(w/2),y+h+2,c[0],3);l(x+Math.floor(w/2),y+h+2,x+w-1,y+h,c[0],3)
 }
 function gable(x,e,w,h,type=0,attic=true){
  let a=x-w,d=x+w,y=e-h,c=roofs[type];
  v([a,e,x,y,d,e],oak);
  for(let j=5;j<h;j+=5){
   let k=Math.floor(j*w/h);
   b(x-k,y+j,k*2,4,j%3?'724334':'633934');b(x-k,y+j,k*2,1,'995938')
  }
  timber(a+4,e,d-4,e,4);
  if(attic){
   timber(x,y+5,x,e,3);timber(x-w*.68,e,x-1,y+10,3);timber(x+w*.68,e,x+1,y+10,3);
   if(h>35)pane(x-5,e-19,9,12);
  }
  for(let end of [a,d]){
   l(x,y,end,e+3,shadow,9);l(x,y-2,end,e,c[1],7);
   l(x,y-5,end,e-3,c[3],3);l(x,y-6,end,e-4,c[4]);
   l(x,y+2,end,e+5,grain,2);nail(end,e+4)
  }
  b(x-3,y-8,7,6,oak);b(x-3,y-8,7,2,sap)
 }
 return {p,g,b,l,v,dot,stone,timber,planks,nail,door,pane,lamp,ember,barrel,box,blade,logs,vine,awning,roof,gable}
}
module.exports={board,ink,shadow,oak,grain,sap,pine,brass,milk,iron,silver,slate,clay,flax,sage,wine,roofs};
