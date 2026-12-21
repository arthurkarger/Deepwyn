// Layered shale. Native sizes only. Each value group has one shadow plane,
// a fracture colour and a narrow shelf of reflected light.
const {Pix}=require('./Pixels.cjs');
const w=960,h=512;
let seed=5021;
function span(lo,hi){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return lo+(seed>>>12)%(hi-lo+1)}
function mass(p,x,y,r,len,c,up=false){
 const s=up?-1:1;
 let a=x-r,b=x+r,top=x+span(-Math.floor(r*.5),Math.floor(r*.4));
 let z=y+s*len,m=y+s*Math.floor(len*.54),t=top+Math.round(r*.43);
 p.poly([a,y,b,y,b-3,m,t,z-s*11,top,z,top-r*.31,z-s*3,a+4,m],c[0]);
 p.poly([a,y,a+3,m,top-r*.31,z-s*3,top,z,top+3,z-s*13,x-2,m,x+6,m-s*4,x+4,y],c[1]);
 p.poly([a+3,m,top-r*.31,z-s*3,top,z,top-2,z-s*13,x-r*.28,m-s*4],c[2]);
 p.chain([a+4,m,top-r*.31,z-s*3,top,z],c[3]);
 for(let k=1;k<=4;k++){
  let j=y+s*Math.round(len*k*.155),u=a+span(4,Math.max(4,r-6)),v=x+span(3,r-2);
  p.chain([u,j,u+5,j-3,v-4,j-4,v,j-2],c[0],2);
  p.line(u+4,j-4,v-5,j-5,c[2]);if(k%2===1)p.line(u,j,u-4,j+6,c[0])
 }
}
function tooth(p,x,y,r,l,c,up=false){
 const end=x+span(-4,4),v=y+(up?-l:l);
 p.poly([x-r,y,x+r,y,end+3,(y+v)/2,end,v,end-1,v,end-6,(y+v)/2],c[0]);
 p.poly([x-r,y,x-1,y,end,v,end-5,(y+v)/2],c[1]);
 p.line(x-r,y,end-4,(y+v)/2,c[2])
}
function root(p,x,y,h){
 let u=x;for(let i=0;i<h;i+=8){
  let v=u+span(-6,6),s=i<17?4:i<h*.7?2:1;
  p.line(u,y+i,v,y+i+8,'211e27',s+1);p.line(u-1,y+i,v-1,y+i+8,'5f4334',s);
  if(span(1,4)===2)p.chain([u,y+i,u+6,y+i+6,u+3,y+i+13,u+9,y+i+19],'513931');
  u=v
 }
}
let far=new Pix(w,h),mid=new Pix(w,h),near=new Pix(w,h);
let back=['38455b','3f5265','4b6070','516979'],med=['282d42','30394f','3a495d','4c586c'],front=['191c32','242941','303851','445570'];
far.box(0,0,w,h,'5c7781');
for(let x=-50;x<1100;x+=span(54,125)){
 mass(far,x,0,span(27,71),span(120,360),back);
 mass(far,x+24,h,span(36,90),span(95,268),back,true)
}
for(let [x,r,bend] of [[12,50,24],[176,19,-25],[294,59,26],[528,31,-19],[685,22,5],[843,79,14],[957,48,7]]){
 let c=x+bend;
 mid.poly([x-r-32,0,x+r+34,0,x+r,85,c+r*.5,192,c+r*.65,340,x+r+16,465,x+r+43,h,x-r-18,h,x-r,388,c-r*.8,292,c-r*.73,193,x-r,98],med[0]);
 mid.poly([x-r,0,x-r*.3,0,c,149,c-3,214,c+4,238,x-8,370,x+3,h,x-r,h,x-r,388,c-r*.8,292,c-r*.73,193,x-r,98],med[1]);
 mid.chain([x-r,90,c-r*.73,190,c-r*.8,268,c-r*.85,300,x-r,385],med[2],4);
 for(let k=0;k<5;k++){
  let y=span(115,405),z=(x+c)/2;
  mid.chain([z-r*.6,y,z+4,y-4,z+9,y-3,z+r*.66,y-9],med[0],3);
  mid.line(z-r*.6,y-2,z+2,y-6,med[2]);
 }
}
for(let x=0;x<w;x+=span(34,80)){
 let n=span(15,41);
 mass(mid,x,0,n,span(50,126),med);mass(mid,x+7,h,n,span(52,145),med,true);
 tooth(mid,x+span(-32,32),53,12,span(45,111),med)
}
for(let [x,y,wid] of [[25,190,50],[305,405,101],[520,130,48],[740,351,65],[901,215,57]]){
 near.poly([x-wid,y,x-23,y-8,x+wid,y-17,x+wid-29,y+10,x+24,y+17,x+20,y+50,x-9,y+83,x-17,y+18],front[0]);
 near.chain([x-wid+5,y-1,x-26,y-9,x+24,y-11,x+wid,y-18],front[2],4);
 near.line(x-19,y-12,x+15,y-13,front[3]);
 for(let a=-18;a<19;a+=9)tooth(near,x+a,y+9,6,span(30,94),front);
 for(let a=-29;a<=21;a+=12)tooth(near,x+a,y-9,7,span(10,51),front,true);
}
for(let x=-12;x<1020;x+=span(36,121)){
 for(let n=0;n<4;n++){
  tooth(near,x+n*10,0,span(5,12),span(40,174),front);
  tooth(near,x+n*16,h,span(6,13),span(20,130),front,true)
 }
}
far.save('CaveFar');mid.save('CaveShelf');near.save('CaveSpurs');
// The mouth has a fixed outline. Its recess overlaps the scrolling layers.
let backwall=new Pix(720,344),frame=new Pix(780,310);
for(let y=0;y<344;y++){
 let x=Math.max(0,Math.floor(76-y*.4+Math.sin(y*.091)*6));
 backwall.box(x,y,720-x,1,'241f2a')
}
for(let [left,top,x,y,r,len] of [[103,0,94,0,26,198],[156,0,168,0,57,126],[160,0,185,0,23,154],[64,1,53,342,49,135],[165,1,121,345,57,166]]){
 mass(backwall,x,y,r,len,['362d38','49373b','655042','8a6950'],!!top)
}
for(let x=127;x<780;x+=span(38,75))mass(frame,x,0,span(24,52),span(64,126),front);
for(let x=126;x<780;x+=span(13,27))tooth(frame,x,39,span(6,14),span(33,139),front);
for(let x=100;x<555;x+=span(14,43))root(frame,x,75,span(61,112));
for(let x=54;x<780;x+=span(42,99))mass(frame,x,310,span(18,39),span(30,83),front,true);
for(let [x,y] of [[131,115],[220,73],[353,81],[499,121]])for(let j=0;j<8;j++){
 let u=x+span(-18,12),z=y+span(-3,4);
 frame.box(u,z,span(2,7),2,'52593b');frame.box(u+2,z+2,2,span(3,9),'343e33')
}
backwall.save('Chasm');frame.save('Vault');
