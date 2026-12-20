// Town art and level layout, authored in 16 ppu world pixels. Run offline with node.
const {Pix,dir,r,ir,pick,mix}=require('./Pixels.cjs'),fs=require('fs'),{PNG}=require('pngjs');
const ground=[[-5120,2],[-4966,2],[-4900,9],[-4640,9],[-4582,3],[-4300,3],[-4248,10],[-3880,10],[-3824,6],[-3410,6],[-3350,14],[-3170,14],[-3100,20],[-2540,20],[-2482,11],[-1720,11],[-1656,5],[-1380,5],[-1335,1],[-672,1],[-586,8],[-390,8],[-340,8],[-208,8],[-162,8],[-114,3],[-40,8]].map(([x,y])=>({x,y}));
const heights=[...ground,...JSON.parse(fs.readFileSync(dir+'Valley.json')).ground];
function height(x){let i=heights.findIndex(e=>e.x>x);if(i<1)return 2;let a=heights[i-1],b=heights[i];return Math.round(a.y+(b.y-a.y)*(x-a.x)/(b.x-a.x))}
const objects=[],lights=[],smoke=[];
// Each kit links a facade and room. The offsets are local to the facade's bottom centre.
// A different facade can have its own door, window light and chimney positions.
const family=[
 {label:'Casa',facade:'THome',art:'TInsideHome',x:-810,threshold:-13,exit:-11,window:[25,28],chimney:[39,99]},
 {label:'Loja',facade:'TOutfit',art:'TInsideOutfit',x:-1034,threshold:-32,exit:15,window:[-3,76],chimney:[49,103]}
];
const rooms=family.map(({label,facade,art,x,threshold,exit})=>({label,facade,art,x,door:x+threshold,exit}));
function building({facade,x,window,chimney}){return [facade.slice(1),x,...window,...chimney]}
function put(id,x,y,z,kind='lit',flip=false){objects.push({id,x,y,order:z,kind,flip})}
function at(id,x,z=-15,dy=0,kind='lit',flip=false){put(id,x,height(x)+dy,z,kind,flip)}
function lamp(x,y,radius,type='window'){lights.push({x,y,radius,type})}
// Architectural rhythm: a western gate, weavers, the high street, chapel hill,
// market square and craft row, then the little houses above the east brook.
// key, position, offset to a lit window, offset to chimney.
const row=[
 ['Gate',-4866,-52,44],['House12',-4650,27,26,-24,104],['House2',-4490,17,27,-21,103],
 ['House1',-4340,-26,21,42,91],['House3',-4164,8,27,42,99],['Wood',-3978,-31,32],
 ['House4',-3760,34,31,40,101],['House10',-3550,-18,28,33,122],['House9',-3260,19,24,26,133],
 ['House5',-3002,-22,23],['Church',-2808,-37,24],['House7',-2617,32,22,-49,125],
 ['House6',-2425,-33,22,-24,133],['Inn',-1972,-31,29,66,116],['Bread',-1771,-19,27,52,100],
 ['House8',-1548,3,25,-41,127],['Goods',-1352,-29,27,48,110],['Forge',-1182,28,32,38,116],
 building(family[1]),building(family[0]),['House11',-640,-29,18,31,122],['Gate',-477,53,44]
];
for(let [name,x,u,v,chim,h] of row){
 let y=height(x),flip=x===-477;
 put('T'+name,x,y,-20,'facade',flip);
 lamp(x+u,y+v,name==='Forge'?58:42,name==='Forge'?'fire':'window');
 if(chim)smoke.push({x:x+chim,y:y+h})
}
for(let [x,id] of [[-4562,'Wash'],[-4282,'Cart'],[-4070,'Pot'],[-3871,'Crates'],[-3691,'Bench'],[-3444,'Wash'],[-3195,'Pot'],[-3130,'Bench'],[-2924,'Pot'],[-2706,'Bench'],[-2534,'Pot'],[-2496,'Cart'],[-2333,'Silk'],[-2241,'Market'],[-2155,'Well'],[-2072,'Spring'],[-1894,'Crates'],[-1861,'Bench'],[-1692,'Cart'],[-1608,'Pot'],[-1457,'Wash'],[-1286,'Crates'],[-1122,'Cart'],[-965,'Crates'],[-912,'Garden'],[-743,'Pot'],[-405,'Bench']])
 at('T'+id,x,-4,0,id==='Wash'?'laundry':id==='Silk'?'facade':'lit',x===-1692);
for(let x of [-4964,-4599,-4411,-4226,-3881,-3651,-3343,-3116,-2896,-2723,-2509,-2379,-2195,-2039,-1859,-1669,-1451,-1261,-1104,-946,-586,-387,-188]){
 let flip=x%2===0;at('TLight',x,1,0,'facade',flip);lamp(x+(flip?-6:6),height(x)+37,58,'lantern')
}
for(let x of [-4998,-4910,-3001,-2746,-2369,-2194,-2034,-568,-402])at('TStandard',x,-5,0,'banner',x===-402);
for(let x of [-4770,-4727,-4024,-3464,-3375,-3352,-2890,-2754,-2342,-2211,-2165,-2160,-1478,-914,-890,-735,-548,-260])
 at('Briar'+(Math.abs(x)%5),x,-7,-6,'wind');
for(let [x,key] of [[-5076,'Ash'],[-4984,'Alder'],[-4763,'Hazel'],[-4426,'Fir0'],[-4280,'Linden'],[-3921,'Fir1'],[-3853,'Ash'],[-3642,'Hazel'],[-3380,'Alder'],[-3128,'Linden'],[-2931,'Fir0'],[-2712,'Fir1'],[-2539,'Alder'],[-2184,'Linden'],[-1888,'Hazel'],[-1666,'Ash'],[-1455,'Fir0'],[-1260,'Hazel'],[-936,'Alder'],[-690,'Fir1'],[-558,'Linden'],[-402,'Hazel'],[-123,'Ash'],[-49,'Hazel']])at(key,x,-36,-4,'wind',x%2===0);
for(let x of [-4980,-4896,-4811,-4737,-2970,-2879,-2788,-2697,-624,-534,-444,-358])at('TWall',x,-40,-3,'wall',x%2===0);
for(let x of [-4806,-4678,-4612,-4388,-4092,-3947,-3827,-3394,-3150,-3091,-2504,-2419,-2351,-2194,-2068,-2015,-1815,-1646,-1449,-1267,-1097,-925,-752,-618,-410,-184,-58])
 at('TFringe'+(Math.abs(x)%3),x,19,-63,'front',x%2===0);
for(let x of [-4905,-4588,-3880,-2852,-2538,-2228,-1832,-1140,-668,-357,-244])at('TFringe2',x,19,-87,'front',true);
at('TFence',-878,-10,-2);at('TFence',-740,-10,-2,'lit',true);
for(let x of [-4939,-4267,-3890,-3480,-3145,-1653,-1493,-150,-66])at('Fence',x,-25,-3);
for(let [x,n] of [[1528,0],[1650,1],[1738,2],[1859,0],[1933,2],[2001,1],[2083,0]])at('TBasalt'+n,x,-12,-3,'lit',x%2===0);
// A timber truss crossing the east brook.
const bridge=new Pix(202,73);
for(let x of [11,42,99,160,192]){
 bridge.line(x,19,x,72,'281e2b',6);bridge.line(x-1,22,x-1,72,'915137',2);
 bridge.line(x+2,27,x+2,71,'57323a');bridge.box(x-3,20,7,2,'d59558');
 for(let y of [31,34,50])bridge.box(x-3,y,7,2,'654337');
}
for(let i of [11,42,100,160])for(let sign of [-1,1]){
 let u=i+(sign<0?0:30);bridge.line(u,25,u+30,47,'472737',4);bridge.line(u,45,u+30,25,'9b6842',3)
}
for(let i=0;i<202;i+=5){
 bridge.box(i,22,5,7,'4e3040');bridge.box(i,23,4,4,pick(['976347','ae754a','784031']));bridge.box(i,22,4,1,'ffcf75')
}
for(let x=2;x<201;x+=19){bridge.box(x,3,4,19,'56303a');bridge.box(x,4,1,17,'d98c4f');bridge.box(x-1,3,6,2,'efb05f')}
for(let y of [7,14]){bridge.box(0,y,202,3,'774335');bridge.box(0,y,202,1,'c0804a')}
bridge.save('TBridge');put('TBridge',-286,-43,13);
let fence=new Pix(68,23);
fence.chain([0,8,29,10,36,16],'764133',3);fence.chain([39,16,44,11,67,9],'9c603d',3);
for(let i of [3,18,41,54,65]){fence.line(i,22,i+(i%5)-3,ir(1,9),'663439',4);fence.line(i+1,21,i+(i%5)-2,7,'c9915e')}
fence.save('TFence');
let flag=new Pix(42,88);
flag.line(3,87,3,4,'392334',3);flag.line(4,81,4,4,'c38655');flag.poly([3,0,6,5,3,10,1,5],'fbd674');
flag.poly([5,8,21,11,40,6,31,19,40,31,18,32,5,28],'662139');
flag.poly([5,9,21,12,39,7,30,18,38,29,17,30,5,26],'b43936');
flag.chain([6,10,23,13,37,9],'f39545');flag.chain([6,26,22,29,36,27],'e79649');
flag.poly([17,12,22,19,17,27,12,19],'ffd377');flag.poly([17,15,20,19,17,24,15,19],'841d3a');flag.save('TStandard');
for(let j=0;j<3;j++){
 let cliff=new Pix(88,88);
 for(let i=0;i<11;i++){
  let x=ir(8,78),w=ir(5,16),y=ir(34,74)-(j===1?24:0),u=x+(j===0?-11:9);
  cliff.poly([x-w,88,x-w+2,y+19,u,y,u+w,y+6,x+w,88],'16192e');
  cliff.poly([x-w,88,x-w+2,y+19,u,y,u+4,y+8,x,88],'393953');
  cliff.poly([x-w+2,y+19,u,y,u+w,y+6,u+4,y+8],'72607b');cliff.chain([x-w,y+19,u,y,u+w,y+6],'8a839c');
  for(let n=1;n<=3;n++){let k=y+n*12;cliff.chain([x-w+3,k+4,x-2,k,x+w-4,k+1],'232741')}
 }cliff.save('TBasalt'+j);
 let f=new Pix(122,54);
 for(let i=0;i<19;i++){
  let x=ir(6,117),y=ir(14,41);
  f.oval(x,y,ir(7,14),ir(5,13),'132133');
  for(let k=0;k<25;k++){
   let u=x+ir(-10,10),v=y+ir(-6,5);
   f.line(u,v,u+ir(-3,5),v-ir(3,9),pick(['182836','203949','294642']),ir(1,3))
  }
  f.line(x,53,x,y,'192135',3)
 }f.save('TFringe'+j)
}
// Foreground masonry, stream banks, cobbles and earth.
for(let j=0;j<5;j++){
 let p=new Pix(1024,160),start=-5120+j*1024;
 for(let i=0;i<1024;i++){
  let x=start+i,y=40-height(x),stone=x<-966&&x>-4914;
  let stream=x>-378&&x<-194;
  if(stream)continue;
  p.box(i,y,1,155,'19192a');
  for(let k=0;k<5;k++){
   let v=y+Math.round(7+k*12+3*Math.sin(x/37+k)+2*Math.sin(x/9));
   p.box(i,v,1,13,['442932','382635','322134','281e31','1d192c'][k])
  }
  p.box(i,y,1,ir(8,13),stone?'4c3944':'663e38');
  p.box(i,y,1,ir(4,7),stone?'976953':'a7653f');
  p.box(i,y-1,1,3,stone?'c59569':'daa95e');
  if(!stone&&r()<.5)p.line(i,y-1,i+ir(-2,3),y-ir(2,7),pick(['778443','a5b449','6b803f']));
  if(i%ir(4,9)===0)p.box(i,y+ir(-1,2),ir(1,3),1,'ffe3a1');
 }
 for(let x=0;x<1024;){
  let g=start+x,y=40-height(g);
  if(g>-385&&g<-195){x+=6;continue}
  let w=ir(5,12);
  if(g<-966&&g>-4914){
   p.box(x,y+2,w,ir(2,4),pick(['8d6864','af8266','896455']));p.box(x,y+1,w,1,pick(['d79d71','e6bc8a']))
  }
  if(r()<.43)p.chain([x,y+7,x+3,y+12,x,y+15,x+1,y+ir(17,24)],'694036');
  if(r()<.31)p.line(x,y+1,x+3,y-1,pick(['d78032','ac543d','fed97a']),2);
  x+=w+1
 }
 p.save('TLane'+j);put('TLane'+j,start+512,-120,14);
}
// Distant skyline is scenery only. City blocks do not repeat along the playable street.
let roof=new Pix(1220,152);
for(let x=-4;x<1210;x+=ir(32,53)){
 let h=ir(56,92),w=ir(20,36),a=152-h,c=pick(['5c5366','555566','6a5863','596376']);
 roof.box(x-w,a+20,w*2,h,c);roof.box(x+6,a,6,28,c);
 roof.poly([x-w-2,a+21,x-8,a-ir(0,18),x+w+2,a+21],c);
 for(let i=0;i<3;i++)roof.box(x-w+8+i*11,a+25,4,8,'404854')
}
roof.save('TSkyline');
fs.writeFileSync(dir+'Town.json',JSON.stringify({ground,objects,lights,smoke,rooms},null,1));
