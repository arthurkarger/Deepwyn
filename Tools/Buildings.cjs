const {board,ink,shadow,oak,grain,sap,pine,brass,milk,iron,silver,slate,clay,flax,sage,wine,roofs}=require('./Joinery.cjs');
const buildings={};
// Width, eaves, roof rise, roofing palette, door centre, stack centre, front and plaster.
const plans=[
 ['Home',126,45,34,2,50,96,'patch','ac8059'],
 ['Outfit',150,49,37,4,43,114,'armour','a0805f'],
 ['Hearth',152,49,39,0,50,115,'valley','c49868'],
 ['House1',124,46,35,2,69,30,'porch','b29565'],
 ['House2',94,60,28,1,44,68,'loft','ad926d'],
 ['House3',150,45,43,3,51,38,'annex','bd8959'],
 ['House4',136,47,35,0,93,53,'tiles','c79062'],
 ['House5',158,64,37,3,60,124,'tower','b89875'],
 ['House6',120,67,39,4,43,88,'jetty','d1a877'],
 ['House7',146,56,35,1,94,42,'bay','bba080'],
 ['House8',132,54,45,4,68,31,'cross','ab7456'],
 ['House9',156,62,32,5,42,122,'gallery','b48661'],
 ['House10',158,47,40,1,95,42,'annex','af9574'],
 ['House11',123,55,35,0,72,32,'attic','cc9e6d'],
 ['House12',118,42,37,3,36,88,'straw','ac8858'],
 ['Forge',176,54,37,1,58,129,'smith','947256'],
 ['Wood',148,48,36,2,43,93,'saw','b08355'],
 ['Bread',154,49,34,0,45,105,'loaf','dbab73'],
 ['Goods',162,49,36,3,48,112,'hops','ac926c'],
 ['Inn',182,73,39,4,80,128,'inn','cba171']
];
for(const [id,w,high,rise,type,dx,cx,kind,color] of plans){
 let f=high+rise+22,e=f-high,y=e-rise,name=id==='Hearth'?id:'T'+id;
 const {p,g,b,l,v,dot,stone,timber,planks,nail,door,pane,lamp,barrel,box,blade,logs,vine,awning,roof,gable}=board(w,f);
 let x=14,right=w-15,wide=right-x,upper=high>=54;
 // A corbelled chimney stands behind the roofline.
 stone(cx-6,4,13,e+3);b(cx-8,3,17,4,shadow);b(cx-7,2,15,2,'a7957e');b(cx-8,8,17,2,slate);
 planks(x,e,wide,high);stone(x-1,f-13,wide+2,13);
 b(x+2,e+4,wide-4,high-18,color);
 for(let k of [x,right,dx-14,dx+14])timber(k,e+2,k,f-8,4);
 timber(x-2,f-11,right+2,f-11,4);
 timber(x-1,e+2,right+1,e+2,4);
 for(let [a,sign] of [[x,1],[right,-1]]){timber(a,e+18,a+sign*16,e+3,3);nail(a,e+3)}
 let wx=dx<w/2?right-22:x+20;
 if(upper){
  let start=kind==='jetty'||kind==='inn'?x-5:x;
  b(start,e,w-2*start,high-41,color);timber(start-2,f-41,w-start+1,f-41,5);
  for(let t=start;t<w-start-2;t+=29){
   timber(t,e,t,f-41,3);if(t+18<w-start)timber(t,e+2,t+19,f-42,3);
  }
  timber(w-start-1,e,w-start-1,f-41,4);
  if(high>=59)for(let i=start+14;i<w-start-8;i+=34)pane(i-5,f-56,9,10)
 }
 if(kind==='loft'||kind==='straw'||kind==='tiles'||kind==='tower')stone(x+3,f-39,wide-6,30);
 if(kind==='patch'||kind==='straw'||kind==='smith'||kind==='saw')planks(x+2,e+2,wide-4,9,true);
 for(let j=0;j<6;j++){
  let a=x+4+(j*27+cx)%Math.floor(wide-14),z=f-14-(j*7)%16;
  b(a,z,7,2,'aa7956');b(a+3,z-1,3,1,'aa7956')
 }
 if(kind==='loft'||kind==='cross'||kind==='saw'){
  gable(Math.floor(w/2),e+5,Math.floor(w/2)-6,rise+11,type);
 }else{
  roof(4,y,w-8,rise,type,kind==='patch'?21:kind==='tiles'?26:kind==='hops'?31:14);
  if(kind==='patch'||kind==='straw'||kind==='tiles'||kind==='hops'||kind==='valley'){
   let a=kind==='valley'?74:kind==='tiles'?43:kind==='straw'?75:kind==='hops'?105:35;
   for(let j=0;j<12;j++){
    let u=a+j*3,z=e-5-Math.round(4*Math.sin(j*.55));
    b(u,z,4,4,'545335');b(u-2,z-1,5,2,'77803e');b(u+1,z-2,2,1,'a09b4b')
   }
   vine(a+7,e-6,14);vine(a+25,e-5,9)
  }
  if(['attic','armour','inn','jetty','valley','annex','porch','bay','smith','loaf','saw'].includes(kind)){
   let h=kind==='armour'||kind==='loaf'||kind==='hops'?32:rise+10;
   gable(dx,e+5,Math.min(dx-5,right-dx+10,kind==='smith'?43:27),h,type);
   if(h<36)pane(dx-4,e-11,9,11);
  }
  if(kind==='inn')gable(139,e+1,23,36,1);
  if(kind==='gallery'||kind==='tiles')for(let i of [46,w-52]){gable(i,e-10,14,21,type,false);pane(i-4,e-19,9,9)}
 }
 if(kind==='tower'){
  stone(99,e-8,43,high+6);timber(99,e-8,99,f-6);timber(141,e-8,141,f-6);
  gable(120,e-6,30,rise+3,type);pane(114,e+6,14,16)
 }
 if(kind==='patch'||kind==='straw'){
  for(let [k,a] of [[20,0],[45,2],[66,-1],[94,1]]){
   b(k,e-8+a,12,9,'65412e');b(k+1,e-7+a,10,6,'a5713e');b(k+2,e-6+a,1,4,'d49f5d')
  }
  l(24,e-10,60,e-8,grain,3);l(24,e-11,60,e-9,pine);
  p.chain([28,f-20,31,f-24,30,f-28,35,f-31],'694933');p.chain([94,f-16,90,f-18,91,f-23],'694933')
 }
 door(dx,f-1,kind==='inn'?38:34,kind==='inn'?26:20);
 let sign=['hops','armour','loaf','inn','smith','saw'].includes(kind);
 if(sign){
  let a=kind==='inn'?106:dx+18,u=right-5;
  b(a,f-34,u-a,29,shadow);planks(a+2,f-32,u-a-4,23,true);
  for(let k of [a,u])timber(k,f-35,k,f-2,3);
  if(kind==='smith'){
   stone(117,f-98,24,60);stone(114,f-100,30,8);b(119,f-101,18,2,slate);
   stone(u-33,f-45,31,45);b(u-27,f-27,19,16,ink);b(u-24,f-31,13,5,ink);
   for(let k=0;k<17;k++){let h=4+(k*7)%11;b(u-26+k,f-12-h,1,h,'ce4a21');g.box(u-26+k,f-12-h,1,h,k%3?'ffab30':'fff378')}
   b(a+8,f-7,22,6,iron);b(a+13,f-14,12,7,slate);
   v([a+3,f-19,a+32,f-19,a+29,f-13,a+13,f-13],iron);b(a+3,f-19,28,1,silver);barrel(18,f)
  }else if(kind==='saw'){
   for(let k of [0,4,9]){l(a+6,f-5-k,u-5,f-18-k,grain,4);l(a+6,f-7-k,u-5,f-20-k,sap)}
   logs(u-19,f);box(a,f);let wheel=u-4;p.oval(wheel,f-15,14,14,oak);p.oval(wheel,f-15,11,11,shadow);for(let i=0;i<8;i++)l(wheel,f-15,wheel+Math.cos(i*Math.PI/4)*12,f-15+Math.sin(i*Math.PI/4)*12,sap,2);p.oval(wheel,f-15,3,3,iron)
  }else if(kind==='inn'){
   pane(a+5,f-31,14,16);pane(a+26,f-31);barrel(u-9,f);barrel(35,f);barrel(51,f);pane(30,f-31,16,13)
  }else{
   b(a+1,f-19,u-a-2,2,grain);planks(a,f-12,u-a,12);b(a-1,f-13,u-a+3,2,pine);
   if(kind==='armour'){
    blade(a+12,f-13);blade(a+20,f-13);b(a+33,f-30,9,4,iron);b(a+37,f-26,2,13,pine);box(u-24,f);barrel(u-4,f)
   }else{
    for(let j=0;j<2;j++)for(let i=a+6;i<u-5;i+=9){
     let h=f-15-j*8;p.oval(i,h,4,2,kind==='loaf'?'c37c3a':j?sage:wine);b(i-2,h-2,3,1,kind==='loaf'?milk:brass)
    }
    barrel(u,f)
   }
   awning(a-5,f-44,u-a+11,kind==='hops'?sage:wine)
  }
  // A different pictogram hangs outside each shop.
  let sx=13,sy=f-42;
  timber(3,sy,31,sy,3);b(7,sy+2,1,8,ink);b(19,sy+2,1,8,ink);
  b(3,sy+7,21,20,shadow);b(4,sy+8,19,18,pine);b(5,sy+9,17,16,oak);
  if(kind==='armour'){l(8,sy+22,18,sy+11,silver,2);l(7,sy+17,13,sy+22,brass,2)}
  if(kind==='smith'){b(8,sy+12,11,5,silver);b(13,sy+16,2,7,brass)}
  if(kind==='inn'){b(9,sy+13,8,9,brass);b(9,sy+12,8,3,milk);b(17,sy+16,3,4,pine)}
  if(kind==='loaf'){p.oval(13,sy+17,7,4,brass);for(let i of [9,13,17])l(i,sy+15,i+2,sy+18,milk)}
  if(kind==='saw'){p.oval(13,sy+17,6,6,sap);p.oval(13,sy+17,4,4,oak);p.oval(13,sy+17,2,2,brass)}
  if(kind==='hops'){b(8,sy+15,11,7,sage);l(8,sy+15,14,sy+11,pine);l(14,sy+11,19,sy+15,pine)}
  lamp(dx+13,f-30)
 }else{
  pane(wx-6,f-30,14,14,kind!=='patch');
  if(kind==='gallery'||kind==='bay'){
   let j=kind==='gallery'?x-5:right-60;
   timber(j,f-39,right+6,f-39,5);for(let k=j;k<=right+4;k+=9)timber(k,f-39,k,f-51,2);
   timber(j-1,f-51,right+8,f-51,2);vine(j+9,f-49,26)
  }
  if(kind==='annex'||kind==='valley'||kind==='patch'||kind==='porch'){
   let j=dx>w/2?5:w-35;
   if(kind!=='patch'){timber(j+3,f-33,j+3,f-1);roof(j-4,f-38,37,12,type,5)}
   logs(j+5,f-1)
  }
  if(kind==='patch'||kind==='gallery'||kind==='cross'||kind==='attic'||kind==='straw'){
   let j=dx<w/2?24:w-29;
   b(j-5,f-10,10,8,'83432d');b(j-6,f-11,12,3,'bd7045');
   for(let k=-4;k<=4;k+=2){l(j,f-11,j+k,f-17-k%3,sage);b(j+k-1,f-19-k%3,3,2,k%4?milk:'ea7849')}
  }
  if(kind==='jetty'||kind==='tiles'||kind==='tower')barrel(w-10,f);
  lamp(dx+(dx>w/2?14:-15),f-28);
  if(kind!=='patch'){vine(dx<w/2?right-5:x+6,e+3,high-12);vine(dx<w/2?right-15:x+14,e+3,14)}
 }
 if(kind==='inn'||kind==='armour'||kind==='hops'||kind==='loaf'){
  for(let k=0;k<3;k++)vine(right-6-k*4,e+1,24-k*7)
 }
 // Contact shadows under the projecting upper storey and eaves.
 for(let y=0;y<f;y++)for(let i=0;i<w;i++){
  let j=(y*w+i)*4,a=p.im.data;
  if(!a[j+3])continue;
  if((y>=e+3&&y<e+10&&i>x-1&&i<right)||y>=f-4||i<x+6&&y>e){
   a[j]=Math.round(a[j]*.74);a[j+1]=Math.round(a[j+1]*.77);a[j+2]=Math.round(a[j+2]*.85)
  }
  if(g.im.data[j+3]&&a[j]<135&&a[j+1]<86)g.im.data[j+3]=0
 }
 buildings[name]={lamp:sign?[dx+13-w/2,27]:[wx-w/2,23],stack:[cx-w/2,f-3]};
 p.save(name);g.save(id==='Hearth'?'Windows':name+'Glow')
}
{
 const {p,g,b,l,stone,roof,gable,pane,door,timber,lamp,vine}=board(184,174);
 stone(10,109,163,65);roof(4,75,174,39,1);
 gable(61,111,46,55,1);stone(25,111,72,62);
 door(61,173,45,28);lamp(38,142);lamp(85,142);
 stone(107,60,48,114);stone(102,59,58,9);b(114,42,34,17,ink);
 for(let x of [110,151])timber(x,39,x,60,5);
 p.poly([100,42,125,18,131,5,136,18,162,42],slate);
 p.poly([100,42,131,5,124,41],'606174');l(100,42,131,5,'a49a89',2);b(101,41,61,3,ink);
 b(130,0,2,16,brass);b(126,5,10,2,brass);
 p.poly([123,57,127,53,128,46,135,46,137,53,140,57],brass);b(122,57,19,2,grain);
 for(let i of [118,135])pane(i,86,8,26);
 pane(125,136,13,22);
 p.oval(61,110,14,14,shadow);p.oval(61,110,11,11,'947347');p.oval(61,110,9,9,'61455a');
 for(let [x,y] of [[61,105],[61,115],[56,110],[66,110],[61,110]]){p.oval(x,y,2,2,brass);g.oval(x,y,2,2,'ffe197')}
 vine(16,113,45);vine(162,111,24);p.save('TChurch');g.save('TChurchGlow')
}
{
 const {p,g,b,l,stone,roof,pane,lamp,vine,timber}=board(180,144);
 for(let [x,y] of [[10,43],[120,64]]){
  stone(x,y,50,144-y);stone(x-4,y-5,58,10);
  timber(x,y-22,x,y-4);timber(x+49,y-22,x+49,y-4);
  b(x+3,y-23,43,18,shadow);roof(x-10,y-39,69,18,1,13);
  pane(x+20,y+15,9,16);vine(x+7,y+2,48);
  for(let j=0;j<3;j++)b(x+8+j*14,y-18,5,11,ink)
 }
 stone(56,77,69,67);b(65,101,50,43,ink);p.oval(90,103,25,19,ink);
 for(let x=63;x<=117;x+=6){b(x,70,4,7,oak);b(x,75,4,4,pine)}
 for(let x=70;x<=110;x+=7){let y=103-Math.round(18*Math.sqrt(1-((x-90)/25)**2));b(x,y,3,8,oak)}
 lamp(57,109);lamp(123,109);p.save('TGate');g.save('TGateGlow')
}
{
 const {p,b,stone,vine}=board(94,63);stone(0,15,94,48);
 for(let x=0;x<94;x+=16)stone(x,7,10,10);
 b(0,17,94,2,slate);vine(15,17,35);vine(78,18,18);p.save('TWall')
}
for(const [id,w] of [['TMarket',92],['TSilk',86],['TWell',64],['TSpring',70],['TLight',25]]){
 let f=id==='TLight'?57:68;
 const {p,g,b,l,stone,timber,planks,awning,roof,barrel,lamp,vine,ember}=board(w,f);
 if(id==='TLight'){
  timber(15,56,15,5,3);timber(5,8,21,8,3);l(5,7,15,18,oak,2);lamp(6,16);stone(11,49,10,8)
 }else if(id==='TWell'){
  stone(7,48,50,20);b(5,47,54,4,oak);b(6,47,52,1,pine);timber(13,48,13,19);timber(50,48,50,19);
  roof(1,4,62,18,2,20);timber(12,30,54,30,3);b(32,28,2,13,brass);planks(27,38,11,9);vine(46,22,18)
 }else if(id==='TSpring'){
  stone(5,50,60,18);stone(22,18,26,40);stone(18,11,33,9);stone(27,5,15,7);
  for(let s of [1,-1]){l(35,37,35+15*s,42,'566574',3);l(35+15*s,42,35+17*s,54,silver)}
  b(6,54,58,3,slate);b(5,53,60,2,'a5896b');vine(21,17,20)
 }else{
  planks(10,24,w-20,39,true);timber(9,66,9,19);timber(w-11,66,w-11,19);roof(0,6,w,15,3,9);
  awning(2,16,w-5,id==='TMarket'?wine:sage);planks(6,51,w-12,16);b(5,50,w-9,2,pine);
  for(let j=18;j<w-8;j+=14){
   if(id==='TMarket')for(let k=-2;k<=2;k++)p.oval(j+k*2,46+Math.abs(k),2,2,[sage,wine,brass][j%3]);
   else{b(j,28,9,17,j%3?wine:sage);b(j,40,9,2,pine);b(j+2,32,4,4,brass)}
  }
  if(id==='TSilk')lamp(12,34);else barrel(11,68)
 }
 p.save(id);if(id==='TLight'||id==='TSilk')g.save(id+'Glow')
}
module.exports=buildings;
