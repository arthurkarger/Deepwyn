const {Pix}=require('./Pixels.cjs'),{tuft,frond,fern,rng}=require('./Understory.cjs');
// Cell-sized footprint, 12 pixels of clearance above or below an exposed face.
const p=new Pix(16*8,40*6);
for(let row=0;row<6;row++)for(let k=0;k<8;k++){
 const q=new Pix(16,40),r=rng(2201+3273*k+row*131);
 const moss=['182932','1a3439','264941','476141','788548','bdad61'];
 const lichen=['141f2b','1d3540','275652','377969','8eac6d','c6ba7c'];
 const mineral=['1a1e2d','2d3045','434c58','555d70','7c8395','c8bf9d'];
 let c=[moss,fern,lichen,mineral,moss,lichen][row],h=4+Math.floor(r()*7);
 if(row<4){
  if(row===1||row===2)tuft(q,8,14,7,h,k+41,c);
  else frond(q,7,14,7,4+k%4,k+29,c);
  for(let i=0;i<12;i++){
   let x=2+Math.floor(r()*12),y=10+Math.floor(r()*5);
   q.line(x,y,x+2,y-1,c[i%4+1]);if(i%4===1)q.dot(x,y-2,c[4])
  }
  if(row===2&&k%3===1)for(let [x,y] of [[5,6],[9,8],[12,5]]){
   q.line(x,11,x-1,y,'57746c');q.box(x-2,y-1,4,2,'915b51');q.box(x-1,y-2,2,1,'cc9565')
  }
 }else{
  for(let x=0;x<16;x++){
   let y=26+Math.floor((h-2)*(.6+.3*Math.sin(x+k))*(r()+.55));
   q.line(x,25,x,Math.min(37,y),c[1]);
   if(x%3===1){q.box(x,27,2,3,c[2]);q.dot(x,y,c[3]);if(k===4)q.dot(x,y+1,'8f9d85')}
  }
 }
 p.paste(q,k*16,row*40)
}
p.save('DVerge')
