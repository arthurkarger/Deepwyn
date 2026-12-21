// Town art and level layout, authored in 16 ppu world pixels. Run offline with node.
const {Pix,dir,r,ir,pick,mix}=require('./Pixels.cjs'),fs=require('fs'),{PNG}=require('pngjs');
const buildings=require('./Buildings.cjs');
const west=-12288;
const ground=[[-12288,5],[-11890,5],[-11794,12],[-11410,12],[-11308,4],[-10868,4],[-10794,9],[-10229,9],[-10130,3],[-9604,3],[-9480,11],[-9018,11],[-8920,5],[-8160,5],[-8060,14],[-7264,14],[-7173,9],[-6790,9],[-6660,18],[-5920,18],[-5800,6],[-5330,6],[-5245,2],[-5120,2],[-4966,2],[-4900,9],[-4640,9],[-4582,3],[-4300,3],[-4248,10],[-3880,10],[-3824,6],[-3410,6],[-3350,14],[-3170,14],[-3100,20],[-2540,20],[-2482,11],[-1720,11],[-1656,5],[-1380,5],[-1335,1],[-672,1],[-586,8],[-390,8],[-340,8],[-208,8],[-162,8],[-114,3],[-40,8]].map(([x,y])=>({x,y}));
const heights=[...ground,...JSON.parse(fs.readFileSync(dir+'Valley.json')).ground];
function height(x){let i=heights.findIndex(e=>e.x>x);if(i<1)return 2;let a=heights[i-1],b=heights[i];return Math.round(a.y+(b.y-a.y)*(x-a.x)/(b.x-a.x))}
const objects=[],lights=[],smoke=[];
// A hand-laid road with discrete stands of trees, retaining the old eastern bank.
const rooms=[
 {label:'Casa',facade:'THome',art:'Home',x:-941,door:-954,exit:-11},
 {label:'Loja',facade:'TOutfit',art:'Outfit',x:-1512,door:-1544,exit:15}
];
function put(id,x,y,order,kind='lit',flip=false){objects.push({id,x,y,order,kind,flip})}
function at(id,x,z=-15,dy=0,kind='lit',flip=false){put(id,x,height(x)+dy,z,kind,flip)}
function lamp(x,y,radius,type='window'){lights.push({x,y,radius,type})}
const row=[
 ['Gate',-11996],['House12',-11557],['House2',-11091],['House1',-10478],
 ['House3',-9896],['Wood',-9366],['House4',-8781],['House10',-8275],
 ['House9',-7742],['House5',-7411],['Church',-6918],['House7',-6472],
 ['House6',-6080],['House11',-5536],['Inn',-4746],['Bread',-4102],
 ['House8',-3602],['Goods',-2790],['Forge',-1988],
 ['Outfit',rooms[1].x],['Home',rooms[0].x],['Gate',-477]
];
for(let [name,x] of row){
 let y=height(x),key='T'+name,kit=buildings[key];
 at(key,x,-20,0,'facade',x===-477);
 let [u,v]=name==='Forge'?[35,19]:kit?kit.lamp:name==='Gate'?[-33,31]:[-31,63];
 lamp(x+u,y+v,name==='Forge'?62:44,name==='Forge'?'fire':'window');
 if(kit)smoke.push({x:x+kit.stack[0],y:y+kit.stack[1]});
}
for(let [x,id] of [[-11435,'Wash'],[-10992,'Cart'],[-10398,'Pot'],[-9795,'Crates'],[-9246,'Bench'],[-8668,'Wash'],[-8143,'Pot'],[-7850,'Bench'],[-7314,'Pot'],[-6804,'Bench'],[-6553,'Pot'],[-5983,'Cart'],[-5350,'Silk'],[-5224,'Market'],[-5105,'Well'],[-4952,'Spring'],[-4648,'Crates'],[-4529,'Bench'],[-4004,'Cart'],[-3509,'Pot'],[-3194,'Wash'],[-2680,'Crates'],[-2102,'Cart'],[-1412,'Crates'],[-1048,'Garden'],[-877,'Pot'],[-380,'Bench']])
 at('T'+id,x,-4,0,id==='Wash'?'laundry':id==='Silk'?'facade':'lit',x===-4004);
for(let x of [-12144,-11876,-11464,-11190,-10390,-9788,-9444,-8872,-8429,-7825,-7320,-7025,-6808,-6400,-5987,-5431,-5295,-5167,-4864,-4630,-4205,-3833,-3466,-2890,-2330,-1876,-1620,-1147,-840,-590,-387,-188]){
 let flip=x%2===0;at('TLight',x,1,0,'facade',flip);lamp(x+(flip?6:-6),height(x)+37,58,'lantern')
}
for(let x of [-12101,-11869,-7004,-6812,-5440,-5179,-4856,-568,-402])at('TStandard',x,-5,0,'banner',x===-402);
for(let x of [-12163,-12077,-11991,-11905,-11819,-7030,-6954,-6872,-6792,-624,-534,-444,-358])at('TWall',x,-40,-3,'wall',x%2===0);
// Anchors entered west to east. The number is the species, not a scale factor.
const species=['Ash','Hazel','Linden','Fir0','Fir1','Alder'];
const copses=[
 [-12235,0],[-12162,1],[-11858,4],[-11793,3],[-11680,0],[-11471,1],[-11268,5],[-11187,2],
 [-10989,3],[-10934,4],[-10830,1],[-10772,2],[-10630,0],[-10588,1],
 [-10379,5],[-10255,2],[-10068,1],[-9996,3],[-9803,2],[-9710,0],[-9619,5],[-9508,4],
 [-9276,3],[-9212,4],[-9148,3],[-9010,5],[-8924,1],[-8689,0],[-8440,2],[-8359,4],
 [-8174,3],[-8079,5],[-7969,2],[-7829,1],[-7640,5],[-7540,4],[-7316,2],[-7249,0],[-7168,1],[-7087,4],
 [-6776,3],[-6644,0],[-6561,5],[-6390,4],[-6260,2],[-6169,0],[-5975,1],[-5857,5],[-5761,2],[-5639,0],
 [-5440,3],[-5364,4],[-5182,2],[-4995,5],[-4873,1],[-4641,2],[-4518,0],[-4410,1],[-4328,5],[-4221,2],
 [-3980,0],[-3928,1],[-3799,4],[-3720,3],[-3498,0],[-3360,5],[-3265,2],[-3106,3],[-3022,4],[-2940,5],[-2899,1],
 [-2689,4],[-2552,5],[-2451,1],[-2375,2],[-2250,5],[-2155,3],[-2098,4],
 [-1867,1],[-1755,5],[-1627,0],[-1399,3],[-1333,4],[-1246,2],[-1101,0],[-1030,1],
 [-846,3],[-772,5],[-672,2],[-573,1],[-402,4],[-123,0],[-49,1]
];
function clear(x){return x< -389||x> -184}
function green(x,k){
 if(!clear(x)||row.some(e=>Math.abs(e[1]-x)<69)||x<west||x>0)return;
 at('Briar'+k,x,-7,-6,'wind',x%2===0)
}
for(let [x,k] of copses){
 at(species[k],x,-36,-4,'wind',x%2===0);
 green(x-17,(k+3)%5);green(x+24,(k+1)%5);
 if(x%3)green(x+52,3);
}
for(let i=0;i<row.length;i++){
 const x=row[i][1],next=row[i+1]?.[1]||0;
 if(row[i][0]!=='Gate'){green(x-76,3);green(x+72,4)}
 let n=0;
 for(let u=x+128;u<next-80;u+=[74,93,46,133,81][(i+n++)%5]){
  green(u,[1,3,0,4,2][(n+i)%5]);
  if(clear(u)&&n%3===1)at('TFringe'+i%3,u,19,-63,'front',i%2===0);
 }
}
at('TFence',-1011,-10,-2);at('TFence',-869,-10,-2,'lit',true);
for(let x of [-11714,-10842,-9890,-9062,-8314,-7217,-6690,-6255,-5889,-4894,-4415,-3861,-3446,-3271,-2899,-2480,-2202,-1671,-1293,-718,-150,-66])at('Fence',x,-25,-3);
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
for(let j=5;j<12;j++){
 let p=new Pix(1024,160),start=west+(j-5)*1024;
 for(let i=0;i<1024;i++){
  let x=start+i,y=40-height(x),stone=x<-966&&x> -11956;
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
  if(g<-966&&g> -11956){
   p.box(x,y+2,w,ir(2,4),pick(['8d6864','af8266','896455']));p.box(x,y+1,w,1,pick(['d79d71','e6bc8a']))
  }
  if(r()<.43)p.chain([x,y+7,x+3,y+12,x,y+15,x+1,y+ir(17,24)],'694036');
  if(r()<.31)p.line(x,y+1,x+3,y-1,pick(['d78032','ac543d','fed97a']),2);
  x+=w+1
 }
 p.save('TLane'+j);put('TLane'+j,start+512,-120,14);
}
for(let i=0;i<5;i++)put('TLane'+i,-4608+1024*i,-120,14);
fs.writeFileSync(dir+'Town.json',JSON.stringify({ground,objects,lights,smoke,rooms}));
