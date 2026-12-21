const {Pix,cut,normal}=require('./Bedrock.cjs');
cut();
const veins=new Pix(320,80);
const hues=[
 ['151421','201e2d','343144','80737a'],['633332','9a4836','ce7545','f8b674'],
 ['494452','857a7c','b6afa6','f8dcad'],['844128','ca7422','f3b53c','fff5a3'],['233b53','3b747f','65abae','b6e0cf']];
for(let k=0;k<5;k++)for(let m=0;m<20;m++){
 let p=new Pix(16,16),c=hues[k],u=6+(m*7+k)%5,v=6+(m*3+k)%4;
 let arms=[[8,0,5,4],[15,7,12,8],[8,15,10,12],[0,7,4,6]];
 function flake(x,y,r){
  p.poly([x-r-1,y,x-r+1,y-r,x+1,y-r-1,x+r,y-1,x+r-1,y+2,x-2,y+3],'282032');
  p.poly([x-r,y,x+1,y-r,x+r,y-1,x+1,y+2,x-2,y+1],c[1]);
  p.chain([x-r,y,x,y-r+1,x+r-1,y-1],c[2]);p.line(x-1,y-r+1,x+1,y-r,c[3]);
  if(k===4){p.poly([x-1,y,x-2,y-3,x+1,y-5,x+2,y-3,x+1,y+1],c[2]);p.line(x+1,y-5,x,y,c[3])}
 }
 arms.forEach(([x,y,a,b],j)=>{
   if(m>=16||!(m&(1<<j)))return;
   p.chain([x,y,a,b,u,v],c[0],4);p.chain([x,y,a,b,u,v],c[1],2);
   p.line(a,b-1,u,v-1,c[2]);if((j+m)%3!==1)flake(a,b,2)
 });
 if(k===0){p.chain([3,9,5,6,u,7,11,6,13,7],c[0],4);p.chain([4,7,6,6,u,7,11,6],c[2]);p.line(6,7,8,6,c[3])}
 else if(k===1){flake(u,v,3);p.chain([4,10,3,7,6,5],'478783',2);p.line(10,9,13,8,c[2],2)}
 else if(k===2){p.chain([4,6,10,5,13,7],c[2],2);p.line(5,7,8,7,c[0]);flake(u,10,2)}
 else if(k===3){flake(u,v,2);p.chain([3,9,6,11,9,10,11,13],c[2]);p.box(5,10,2,2,c[3])}
 else{flake(u,9,3);p.line(5,9,3,5,c[2],2);p.line(5,9,3,6,c[3])}
 p.box(12-(m%4),4,2,1,c[2]);p.dot(3,11,c[3]);veins.paste(p,m*16,k*16)
}
veins.save('DVeins');normal(veins,'DVeins',16);
const marker=new Pix(16*20,20);
for(let m=0;m<16;m++){
 let p=new Pix(20,20);
 for(let s=0;s<4;s++){
  let edge=(m>>s)&1;
  for(let j=0;j<16;j++){
   let x=j+2,y=edge?1+Math.round(Math.sin((j+3*s)*.51)):3+Math.round(Math.sin((j+4)*.35));
   for(let z=0;z<s;z++)[x,y]=[19-y,x];
   if(edge||j===3||j===4||j===11||j===12)p.dot(x,y,edge?'ffed9c':'f7be59b0');
   if(edge&&(j===3||j===9))p.box(x,y,2,2,'fff3bd')
  }
 }
 if(!m)p.chain([8,10,10,8,12,10,10,12,8,10],'ffeab4');
 marker.paste(p,m*20,0)
}
marker.save('DMark');
const chips=new Pix(64,16),crack=new Pix(16,16);
for(const [i,lines] of [
 [[9,8,6,6,6,3],[7,7,12,6]],[[8,8,7,11,4,13,4,15],[7,8,3,8,1,6]],
 [[9,8,12,10,13,14],[10,7,13,5,13,2]],[[4,8,3,11,0,12],[6,5,3,4,2,1],[11,10,15,9]]
].entries()){
 for(let a of lines){crack.chain(a,'170f22',2);crack.chain(a.map((z,j)=>j%2?z:z-1),'efba84');crack.chain(a,'0e0b17')}
 chips.paste(crack,16*i,0)
}
chips.save('DChip');
let fx=new Pix(12*8,8);
for(let [j,c] of ['ac6d45','ab9f9c','493e4a','e27942','b5c7dc','fcbc21','45ded8','ffbf47','ffebaf','74e2ff','7a6d77','9dc6d0'].entries()){
 let p=new Pix(8,8);
 if(j<7){p.poly([1,4,3,1,6,2,5,6,2,6],'33233a');p.poly([1,3,3,1,6,2,5,4,3,5],c);p.line(2,3,4,2,['80737a','ffc37c','f8dcad','fff5a3','b1ffeb'][j-2]||'efc091')}
 else if(j===10)p.oval(4,4,3,2,'ada0a495');
 else if(j===11){p.oval(4,4,1,2,c);p.dot(4,5,'f0ffff')}
 else{p.line(2,6,5,1,c);p.box(3,3,2,2,'fff4d9')}
 fx.paste(p,j*8,0)
}
fx.save('DShards');
// Secondary ledges: N, E, S, W, NE, SE, SW, NW. The dual tiles define
// geometry. These pixel accents only occupy the interior of the solid cell.
const scarp=new Pix(256,256);
for(let bits=1;bits<256;bits++){
 let p=new Pix(16,16);
 for(let side=0;side<4;side++){
  let edge=bits&(1<<side),other=bits&(1<<((side+1)%4)),corner=bits&(16<<side);
  function point(x,y){
   for(let n=0;n<side;n++)[x,y]=[15-y,x];
   return [x,y]
  }
  function l(x,y,X,Y,c){p.line(...point(x,y),...point(X,Y),c)}
  if(edge){
   l(4,4,10,5,'1c192c68');l(6,3,9,3,side===0?'edbc7b95':'8f71633c');
   if(other){
    l(10,4,11,7,'26182e91');l(9,6,8,8,'20192971')
   }
  }else if(!other&&corner){
   l(11,1,14,4,'16162a99');l(10,2,12,4,'27203678');l(12,6,14,5,'be937845')
  }
 }
 scarp.paste(p,(bits%16)*16,(bits>>4)*16)
}
scarp.save('DScarp')
