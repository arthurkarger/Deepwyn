const {Pix,cut}=require('./Bedrock.cjs');
cut();
require("./Minerals.cjs");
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
