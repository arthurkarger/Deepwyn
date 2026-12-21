// All pieces below have independent sprite rects and bottom-centre pivots.
// Packed once, reused at multiple positions in each room.
const {board,ink,shadow,oak,grain,sap,pine,brass,milk,iron,silver,slate,clay,flax,sage,wine}=require('./Joinery.cjs');
const {Pix,dir}=require('./Pixels.cjs'),fs=require('fs');
let pieces=[],atlas=new Pix(512,512),x=1,y=1,line=0;
function piece(id,w,h,paint,glow=false){
 let q=board(w,h);paint(q,w,h);
 function add(name,img){
  if(x+w+2>512){x=1;y+=line+2;line=0}
  if(y+h>512)throw Error('Room sheet full');
  atlas.paste(img,x,y);pieces.push({id:name,x,y:512-y-h,w,h});x+=w+2;line=Math.max(line,h)
 }
 add(id,q.p);if(glow)add(id+'Glow',q.g)
}
piece('Plaster',44,70,({b,l,p})=>{
 b(0,0,44,70,'895938');b(0,8,44,56,'aa7750');b(0,8,44,6,'966343');
 p.poly([0,34,6,41,9,55,19,60,0,63],'996441');
 for(let [x,y,w] of [[13,47,7],[31,15,6],[25,18,7],[14,45,5]])b(x,y,w,2,'946047')
});
piece('Boards',44,72,({planks})=>planks(0,0,44,72,true));
piece('Masonry',44,24,({stone})=>stone(0,0,44,24));
piece('OakFloor',44,9,({b})=>{b(0,0,44,8,ink);b(0,1,44,5,oak);b(0,1,43,2,grain);b(2,1,38,1,pine);b(26,4,12,1,'764434')});
piece('Post',9,80,({timber,nail,b})=>{timber(4,3,4,77,6);for(let j of [7,56,72]){b(0,j,9,4,shadow);nail(4,j+1)}});
piece('Lintel',88,9,({timber,nail})=>{timber(3,4,84,4,6);for(let x of [7,43,80])nail(x,4)});
piece('Rafter',34,32,({timber})=>timber(3,28,30,3,5));
piece('Roof',88,25,({planks,timber})=>{planks(0,3,88,22,true);timber(3,4,84,4,6)});
piece('Doormat',40,3,({b})=>{b(0,0,40,3,wine);for(let i=2;i<39;i+=4)b(i,0,1,2,brass)});
piece('Door',32,42,({door})=>door(16,41,37,23));
piece('Window',32,26,({pane})=>pane(6,3,19,18,true),true);
piece('Bed',36,26,({b,planks,nail,l})=>{
 planks(0,3,6,22);b(4,10,31,9,'a45f40');b(4,10,30,4,'d1a26d');b(5,8,9,5,milk);
 b(13,10,20,9,wine);b(13,10,20,2,'b64c35');b(15,10,2,8,pine);b(18,11,1,7,brass);
 b(2,18,32,5,oak);b(3,18,31,1,sap);planks(31,14,5,12,true);nail(3,20)
});
piece('Armoire',26,43,({planks,b,nail})=>{
 planks(2,5,22,37,true);b(1,3,24,4,oak);b(0,2,26,2,sap);
 for(let i of [4,14]){b(i,8,8,29,grain);b(i+1,10,6,25,oak);b(i+2,12,4,21,'71412f')}
 nail(10,25);nail(15,25);b(1,38,24,3,shadow)
});
piece('Table',48,19,({b,l})=>{
 for(let x of [4,39]){b(x,2,5,17,shadow);b(x,2,2,16,grain)}
 b(7,14,32,2,oak);b(0,2,48,5,oak);b(0,1,48,2,sap);b(1,1,45,1,pine)
});
piece('Chair',15,24,({b,planks})=>{
 b(0,0,3,24,oak);b(11,12,3,12,oak);planks(0,1,6,8);b(1,11,14,3,grain);b(1,11,14,1,sap)
});
piece('Hearth',46,74,({stone,planks,b,v,g,ember})=>{
 stone(11,0,24,48);v([3,41,10,23,35,23,43,41],slate);
 stone(2,42,42,32);planks(0,39,46,5);
 b(9,52,28,18,ink);b(13,49,20,6,ink);b(8,70,30,2,clay);
 for(let j of [13,18,22,27,31]){ember(j,68);ember(j+1,69-j%6)}
 b(12,68,21,2,'b74421');g.box(12,68,21,1,'f87b24');
 b(17,55,11,5,slate);b(16,54,13,2,iron);b(22,45,1,9,ink)
},true);
piece('Candle',7,15,({b,ember})=>{b(1,13,6,2,shadow);b(2,7,3,6,flax);ember(3,8)},true);
piece('Lantern',10,21,({lamp,b})=>{b(5,0,1,8,shadow);lamp(5,10)},true);
piece('Supper',29,10,({b,p})=>{b(2,8,25,1,silver);p.oval(10,6,7,2,brass);b(6,5,3,1,milk);b(22,2,5,6,oak);b(22,2,5,1,brass)});
piece('Pots',30,15,({b,l,p})=>{b(0,0,30,2,oak);for(let x of [4,15,25]){b(x,2,1,8,ink);p.oval(x,10,x===15?5:3,4,x===15?iron:clay);l(x-2,9,x,7,silver)}});
piece('Shelf',52,49,({b,planks})=>{
 planks(0,0,52,49,true);b(3,3,46,44,shadow);for(let j of [1,14,29,44]){b(0,j,52,4,oak);b(0,j,51,1,sap)}
});
piece('Barrel',17,17,({barrel})=>barrel(8,16));
piece('Crate',16,14,({box})=>box(0,14));
piece('Ironwork',44,37,({b,blade,l,nail})=>{
 b(0,2,43,4,grain);b(0,25,43,5,oak);blade(7,28);blade(18,28);blade(34,28,-1);
 for(let x of [3,40]){b(x-2,0,4,37,oak);nail(x,27)}
});
piece('Tools',34,24,({b,l})=>{
 b(0,2,34,3,grain);
 for(let j of [5,16,27]){b(j,4,2,15,pine);b(j-3,4,9,5,iron);l(j-3,4,j+4,4,silver)}b(15,9,4,10,oak)
});
piece('Counter',78,23,({b,l,planks})=>{
 planks(2,2,74,20);for(let i of [4,25,49,71]){b(i,3,4,20,oak);b(i,3,1,19,sap)}
 b(0,0,78,4,oak);b(1,0,76,2,pine);b(2,20,74,3,shadow)
});
piece('Anvil',25,14,({b,v})=>{b(5,10,19,4,iron);b(10,4,8,6,slate);v([0,0,23,0,22,5,10,6,2,3],iron);b(1,0,22,1,silver)});
piece('Volume',8,10,({b})=>{b(1,0,6,10,wine);b(1,2,6,1,brass);b(1,7,6,1,brass)});
piece('Garland',26,21,({vine})=>{vine(5,0,16);vine(14,1,9);vine(22,0,20)});
piece('Pitcher',11,12,({b,p})=>{p.oval(5,7,5,4,clay);b(3,1,5,5,grain);b(2,1,7,2,pine);b(6,5,2,3,pine)});
piece('Hammer',19,7,({b})=>{b(1,3,17,2,sap);b(4,0,5,7,iron);b(4,0,6,1,silver)});
atlas.save('Fittings');
const rooms=[];
for(const home of [true,false]){
 let items=[];const add=(id,x,y,order=-10,flip=false)=>items.push({id,x,y,order,flip});
 for(let i=-110;i<=110;i+=44){
  add(home?'Plaster':'Boards',i,0,-30);add('Masonry',i,0,-28);add('OakFloor',i,-8,-1);
  if(!home)add('Masonry',i,23,-28)
 }
 for(let i of [-88,0,88]){add('Roof',i,home?66:70,-24);add('Lintel',i,home?63:67,-16)}
 for(let i of home?[-128,-52,8,74,128]:[-128,-79,-12,35,128]){
  add('Post',i,0,-20);if(i<128)add('Rafter',i+15,home?36:40,-21);
  if(i>-128)add('Rafter',i-15,home?36:40,-21,true);
 }
 add('Door',home?-11:15,0,-12);add('Doormat',home?-11:15,-1,-3);
 if(home){
  add('Bed',-108,0);add('Bed',-70,0,-10,true);
  add('Armoire',-39,0);add('Volume',-40,42);add('Garland',-44,60,-8);
  add('Window',-88,31,-11);add('Window',39,32,-11);
  add('Pots',81,45,-9);add('Hearth',103,0,-11);
  add('Chair',15,0);add('Chair',67,0,-10,true);add('Table',41,0,-9);
  add('Supper',47,17,-8);add('Candle',28,18,-7);add('Pitcher',112,35,-7);
  add('Lantern',-54,42,-6)
 }else{
  add('Ironwork',-103,18,-11);add('Shelf',-47,0,-12);add('Pitcher',-62,20);add('Volume',-33,34);
  add('Volume',-40,34);add('Hammer',-45,20);add('Counter',-54,0,-8);add('Candle',-77,22,-7);
  add('Barrel',-115,0);add('Crate',-98,0);add('Crate',-99,14);add('Window',90,37,-12);
  add('Lantern',-88,40,-6);add('Lantern',54,44,-6);add('Table',85,0);add('Tools',74,24,-9);
  add('Hammer',98,18,-7);add('Anvil',75,18,-8);add('Crate',46,0);add('Crate',52,14);add('Barrel',117,0)
 }
 rooms.push({items})
}
fs.writeFileSync(dir+'Rooms.json',JSON.stringify({pieces,rooms}));
