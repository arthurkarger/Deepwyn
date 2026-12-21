const {Pix}=require('./Pixels.cjs');
const sheet=new Pix(512,280);
const ink='242037',boot='67382c',tan='a96035',honey='d8964f',gold='ffcb63',lit='ffdf9b',skin='e69458',shade='a95835',hair='492331';
const dyes=[
 ['452b32','954328','cb6840','f4a558'],['193043','226060','3b9081','86c590'],
 ['303045','46556b','70869a','b2bdad'],['362c42','5b493c','a06b40','efab62'],
 ['362136','663652','954753','cd7959'],['19192b','242037','39344a','565166']];
for(let id=0;id<7;id++)for(let n=0;n<8;n++){
 let p=new Pix(64,40),b=(x,y,w,h,c)=>p.box(32+x,40-y-h,w,h,c),
 l=(a,b,x,y,c,w=1)=>p.line(32+a,39-b,32+x,39-y,c,w),
 path=(v,c,w=1)=>p.chain(v.map((t,i)=>i%2?39-t:32+t),c,w);
 if(id===6){
  let h=[0,6,5,3,-3,-2,1,0][n];
  l(0,0,h,26,'402535',4);l(1,0,h+1,25,'ac6244');b(-7,0,15,2,boot);b(-5,2,10,1,honey);
  l(h-12,20,h+11,20,boot,3);l(h-12,21,h+11,21,honey);
  for(let s of [-1,1]){
   l(h+s*5,20,h+s*9,20,'984328',4);l(h+s*8,21,h+s*10,21,'d48a46');b(h+8*s,18,1,5,'ffe198');
   for(let j=0;j<4;j++)l(h+s*10,18+j,h+s*(11+j%3),16+j*2,j%2?gold:tan);
  }
  b(h-5,10,11,12,'8b4e36');b(h-3,11,8,11,'d28744');b(h+2,13,3,9,'f4ae4d');
  for(let j=0;j<9;j++)l(h+j-4,11,h+j-4,7+j%3,j%2?gold:honey);
  b(h-5,11,11,2,'734035');b(h-4,12,8,1,honey);b(h-3,22,7,7,'8d5339');b(h-2,23,6,6,'df9e52');b(h-2,28,5,2,lit);
  b(h-1,26,1,1,ink);b(h+3,26,1,1,ink);b(h-4,21,9,2,'a12e2b');l(h-2,21,h-7,17,'e35530',2);b(h-2,22,5,1,'f68047');
  if(n===1)path([h-4,16,h,19,h+3,18],lit)
 }else{
  const [dark,mid,light,edge]=dyes[id],smith=id===0,sit=id===2,old=id===3,book=id===4,hood=id===5,talk=n>5;
  const breath=+(n===2||n===3||n===7);
  let x=old?2:smith?[1,0,-1,0,3,3,1,1][n]:sit?1:talk?1:0;
  let y=(sit?14:hood?19:old?18:19)+(smith?[0,1,1,0,-2,-2,0,0][n]:breath);
  let h=sit?8:12;
  function leg(k,f,c){
   l(0,h,k,6,ink,3);l(k,6,f,1,ink,3);l(k,6,f,2,c,2);
   b(f-1,0,4,2,boot);b(f,1,3,1,tan);b(f-1,4,3,1,honey)
  }
  if(sit){b(-5,0,9,7,'453235');b(-4,1,7,5,'925136');b(-5,5,9,1,honey);b(-5,2,9,1,'343242')}
  leg(sit?4:-2,sit?3:-3,'442937');leg(sit?7:3,sit?8:smith?5:2,'565166');
  if(old||hood||book){
   path([x-3,y,x-5,13,-7,6,-9-breath,4],dark,4);
   path([x-3,y,x-4,13,-6,7,-9-breath,5],mid,2);l(-5,10,-7,7,light)
  }
  if(old){
   l(9,0,10,23,boot,2);l(10,1,11,21,honey);path([9,21,11,24,13,24],lit,2);
   b(-8,11,7,10,boot);b(-7,13,6,7,tan);b(-8,19,8,2,honey);b(-9,20,9,3,'646a54');b(-7,22,5,1,'c5bd74');b(-5,13,1,10,'603037');
   l(-9,9,-6,19,boot,2);l(-10,17,-5,19,'b5c3b9',2);l(4,17,10,16,mid,3);b(9,16,2,2,skin)
  }
  let wide=smith?5:4;
  l(0,h+1,x,y-1,dark,wide*2);l(1,h+1,x+1,y-1,mid,wide+1);l(2,h,x+2,y,light,3);l(3,h+2,x+3,y-1,edge);
  if(!sit){
   let base=smith?7:id===1?3:old?10:1;
   for(let j=base;j<=13;j++){
    let w=4+Math.floor((13-j)/5);b(-w,j,w*2,1,dark);b(-w+2,j,w,1,mid);b(1,j,w-1,1,light);b(1,j,1,1,mid)
   }
   b(-4,base+1,8,1,edge);b(-4,13,9,2,boot);b(2,13,2,2,honey);b(3,14,1,1,lit)
  }
  if(smith){l(x-3,y,2,14,boot,2);b(2,15,1,4,'fcb762')}
  if(id===1||book){l(x-3,y,2,13,honey);b(-6,10,4,5,boot);b(-5,13,3,2,tan);b(-4,13,1,1,gold)}
  b(x-2,y,6,2,mid);b(x,y+1,4,1,hood?'528896':gold);
  if(hood){
   b(2,0,3,1,'975239');b(-3,0,2,1,'442937');
   path([x-4,y+2,x-6,y+7,x-2,y+10,x+2,y+8,x+4,y+4],dark,3);
   b(x-4,y+2,7,8,mid);b(x,y+2,4,5,'110f22');path([x-3,y+10,x+2,y+9,x+5,y+6],edge);
   b(x+2,y+4,2,1,n===4?mid:'b2ebce');l(x-5,y+3,x-1,y,light,3);l(x-2,y+2,x+4,y,'427279',2);
   b(x+2,y-2,1,3,honey);b(x+1,y-3,3,2,'86bca7');
  }else{
   let grey=book||old||sit;
   b(x-3,y+2,7,6,hair);b(x,y+2,4,5,skin);b(x+3,y+3,2,1,'ffc47d');b(x+2,y+4,1,1,n===5?shade:ink);
   b(x-3,y+3,3,5,grey?'74616a':hair);b(x-2,y+6,6,3,grey?'aba399':smith?'63312b':'693025');b(x-1,y+8,4,1,grey?'edd8ad':'b8572c');
   b(x-1,y+4,1,1,skin);
   if(smith||sit||book){b(x,y+1,4,3,grey?'aa9e85':hair);b(x+1,y-1,3,3,grey?'d8cda9':'6b3025');b(x+3,y+2,2,1,grey?lit:'994628');b(x+1,y+3,2,1,shade)}
   if(smith){b(x-4,y+6,8,1,'ac3428');b(x+1,y+6,3,1,'f07c39');l(x-3,y+6,x-6,y+4+breath,'a63826')}
   if(book){b(x+2,y+4,3,1,gold);b(x+3,y+4,1,1,ink);b(x-3,y+7,7,2,mid);b(x-2,y+9,5,1,light)}
   if(sit||old){b(x-6,y+6,13,1,honey);b(x-3,y+7,7,3,old?boot:tan);b(x-2,y+9,5,1,honey);b(x-3,y+7,7,1,mid);b(x+1,y+6,6,1,lit)}
   if(id===1||old){b(x-4,y+2,2,5,old?'a49589':hair);b(x-5,y+5,2,3,mid);b(x-4,y+7,3,2,light);b(x-3,y+8,5,2,edge);b(x-1,y+5,1,2,old?'c2b096':hair);b(x-2,y+3,1,1,gold)}
  }
  let u=talk?6:3,v=talk?15+n%2*2:12+breath;
  if(smith){
   b(9,0,9,7,boot);b(11,1,6,6,tan);b(13,1,1,5,honey);b(7,7,13,2,ink);b(10,9,7,3,'423e51');b(6,11,14,3,'4f586d');b(5,13,16,1,'9eb3bc');b(9,14,10,1,'e85228');b(14,14,4,1,lit);
   u=[7,6,5,7,10,9,7,7][n];v=[16,21,24,22,16,16,13,14][n];let a=[5,2,-2,4,5,5,3,3][n],d=[3,6,6,5,0,0,4,4][n];
   l(u-1,v-1,u+a,v+d,boot,2);l(u,v,u+a,v+d,honey);l(u+a-d*.46,v+d+a*.46,u+a+d*.46,v+d-a*.46,'38394b',4);l(u+a-d*.45,v+d+a*.45+1,u+a+d*.45,v+d-a*.45+1,'a9b1ad',2);
   if(n===4){l(17,17,20,20,gold);b(13,19,1,2,lit);b(21,15,2,1,gold)}
  }
  if(sit){u=7;v=12+breath;path([4,9,17,20+breath,25,23+breath,29,22],honey);l(29,21,29,2,'d5cf9c88');b(28,1+breath,3,2,'dc673b')}
  if(book){u=5;v=14+breath;b(3,v,6,6,boot);b(4,v+1,4,5,'e5bb76');b(5,v+1,1,5,'9c5a35');b(4,v+5,4,1,lit)}
  if(hood&&!talk){u=0;v=12+breath}
  l(x-2,y-1,x-3,y-5,smith?skin:mid,3);l(x-3,y-4,u,v,smith?shade:light,3);
  l(x-2,y,x-2,y-4,smith?lit:edge);l(x-2,y-4,u,v+1,smith?skin:edge);b(u,v,2,2,hood?dark:skin)
 }
 sheet.paste(p,n*64,id*40)
}
sheet.save('DPeople')
