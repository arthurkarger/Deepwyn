// Bake fixed scenery and a hand-laid route. No world generation in the game.
const {Pix,dir,mix,rgba,ir,r,pick}=require('./Pixels.cjs');
const clips=require('./Explorer.cjs'),fs=require('fs');
const ground=[[0,8],[96,8],[140,0],[401,0],[453,8],[507,8],[553,0],[790,0],[870,13],[926,13],[987,2],[1065,2],[1130,11],[1238,11],[1328,0],[1398,0],[1472,10],[1520,10],[1610,-8],[1698,-28],[1795,-28],[1844,-24],[1916,-28],[2112,-28]].map(([x,y])=>({x,y}));
function floor(x){let k=ground.findIndex(p=>p.x>x);if(k<1)return ground.at(-1).y;let a=ground[k-1],b=ground[k];return Math.round(a.y+(b.y-a.y)*(x-a.x)/(b.x-a.x))}
let layers=[],lights=[];
function place(id,x,y,order,depth=1,kind='lit',flip=false){layers.push({id,x,y,order,depth,kind,flip})}
function lamp(x,y,radius,type='fire'){lights.push({x,y,radius,type})}
function crown(p,x,y,w,h,col,light){
 // Cut coves into stepped leaf masses, then light the upper fringes.
 for(let i=0;i<w*1.3;i++){let a=r()*6.283,s=Math.sqrt(r()),u=x+Math.cos(a)*w*s,v=y+Math.sin(a)*h*s;
 let size=ir(2,5);p.oval(u,v,size,ir(1,3),col);
 if(r()<.7)p.line(u+size,v,u+size-2,v+ir(1,4),col)}
 for(let i=0;i<w*.95;i++){let a=r()*3.65-.4,s=.65+r()*.47,u=x+Math.cos(a)*w*s,v=y-Math.sin(a)*h*s;
 let c=r()>.22?light:col;p.box(u,v,ir(2,5),ir(1,2),c);p.box(u-1,v+1,2,1,c);if(r()<.4)p.dot(u+3,v-2,c)}
}
function oak(key,w,h,bend,pal){
 h+=23;let p=new Pix(w,h),cx=w/2;
 let scale=(h-23)/220;
 let bark=['1a2432','302333','49313a','724640','9a6547'];
 let foliage=[];
 function branch(x,y,X,Y,thick,deep){
 let dx=X-x,dy=Y-y,m=x+dx*.45+ir(-6,6),n=y+dy*.55+ir(-5,5);
 let a=thick/2,b=Math.max(1,thick*.33),end=Math.max(.5,thick*.14);
 p.poly([x-a,y,m-b,n,X-end,Y,X+end,Y,m+b,n,x+a,y+1],bark[1]);
 p.chain([x,y,m,n,X,Y],bark[1],Math.max(1,Math.round(thick*.35)));
 p.poly([x-a*.3,y,m,n,X,Y,m+b,n,x+a,y],bark[2]);
 p.chain([x+a-1,y,m+b-1,n,X,Y],bark[3],Math.max(1,Math.round(thick*.09)));
 if(thick>8)for(let i=0;i<7;i++){let t=r()*.75,xx=x+(m-x)*t+ir(-5,5),yy=y+(n-y)*t;p.line(xx,yy,xx+(m-x)*.15,yy+(n-y)*.15,pick(bark.slice(1,4)),ir(1,2))}
 if(deep>0){for(let s of [-1,1])branch(X,Y,Math.min(w-10,Math.max(10,X+s*ir(9,24)*scale)),Math.max(18,Y-ir(9,26)*scale),thick*.53,deep-1)}
 else foliage.push([X,Y])
 }
 branch(cx,h-3,cx+bend,h*.29,22*scale,2);
 for(let i=0;i<7;i++){
 let s=i%2?1:-1,xx=cx+bend*.35;
 let y=h*(.72-.064*i);let X=cx+s*w*(.22+.12*r()),Y=y-h*(.09+r()*.14);
 branch(xx,y,X,Y,ir(5,11)*scale,1);
 p.chain([X,Y,X+s*9,Y-9,X+s*10,Y-16],bark[1]);
 if(i%3===1)p.chain([xx,y,xx+s*22,y-8,xx+s*28,y-7,xx+s*32,y-10],bark[2],2)
 }
 for(let i=-3;i<=3;i++){let X=cx+i*ir(6,12);p.poly([cx-8,h-2,cx+i*2,h-ir(11,25),X,h-5,X+i*4,h],pick(bark.slice(1,3)));p.line(cx+i*2,h-14,X,h-4,bark[3])}
 for(let i=0;i<10;i++){
  let x=cx+ir(-w*.32,w*.32),y=18+(h-18)*(.09+.17*r());
  p.chain([cx+bend,h*.31,(cx+x)*.5+bend*.4,y+h*.047,x,y],bark[1],2);foliage.push([x,y])
 }
 foliage.sort((a,b)=>b[1]-a[1]);
 for(let [x,y] of foliage){let k=ir(0,1),a=ir(14,28)*scale;
 crown(p,x,y,a,a*.53,pal[k],pal[k+1]);
 if(r()<.66){let t=y<h*.29?3:2;crown(p,x+5,y-6,a*.7,a*.34,pal[t-1],pal[t]);if(r()<.42)crown(p,x+9,y-11,a*.41,a*.20,pal[t],pal[t+1])}}
 for(let j=0;j<11;j++){let [x,y]=pick(foliage);if(y<h*.18)continue;
 let len=ir(9,39);for(let i=1;i<len;i++){x+=Math.sin(i*.34)*.26;p.dot(x,y+i,pal[0]);if(i%5===0)p.box(x-1,y+i,ir(2,3),2,pal[1])}}
 p.save(key)
}
let pinePal=['102637','163743','205056','357062','65945c'],fernPal=['102637','133c42','285949','49854a','94ac4c'],goldPal=['1b2f3b','33453e','5e6a40','98913c','deb34f'];
oak('Alder',198,225,16,fernPal);oak('Linden',178,192,-17,goldPal);oak('Ash',204,251,-9,pinePal);oak('Hazel',114,119,6,fernPal);
function pine(p,x,y,h,colors){
 let t=Math.max(1,Math.round(h/40)),lean=ir(-3,3);p.line(x,y,x+lean,y-h,colors[0],t);
 for(let i=h*.15;i<h;i+=Math.max(h/36,1)){
 let f=i/h,a=x+lean*f,b=y-i;
 for(let s of [-1,1]){
 let l=(1-f)*h*(.09+r()*.15),v=l*ir(2,6)*.1;
 let c=colors[ir(0,colors.length-1)];p.poly([a,b-h*.06,a+s*l*.71,b+v*.6,a+s*l,b+v,a+s*l*.42,b+v*.9,a,b+h*.02],c);
 for(let k=1;k<l;k+=2){let fall=r()*l*.24;p.line(a+s*k,b+v*k/l,a+s*(k+1),b+v*k/l+fall,c);p.line(a+s*k,b+v*k/l,a+s*(k+3),b+v*k/l+fall*.7-3,c)}
 }}
}
for(let i=0;i<2;i++){let p=new Pix(96,i?177:229);pine(p,48,p.h-1,p.h-2,i?fernPal.slice(0,3):pinePal.slice(0,3));p.save('Fir'+i)}
let M=new Pix(960,216);
for(let [x,y,b] of [[65,41,210],[221,94,218],[414,31,215],[590,57,178],[770,29,220],[900,56,200],[309,85,186],[508,78,170],[56,96,153]]){
 let base= y>=77?'74889b':'93a0ad',shade=mix(base,'5a6688',.45);
 let edges=[x-b,199];for(let i=-b;i<b;i++){let v=Math.abs(i)/b;edges.push(i+x,y+v*150+Math.sin(i*.094)*4+Math.sin(i*.24)*1.7+ir(-1,1))}edges.push(x+b,216,x-b,216);M.poly(edges,base);
 for(let s of [-1,1])for(let j=0;j<9;j++){let u=ir(2,90),v=y+u*149/b+5,X=x+s*u;
 M.poly([X,v,X+ir(-10,9),v+30,X+ir(-44,47),v+ir(42,92),X+s*ir(15,31),v+ir(29,58)],s<0?shade:mix(base,'d7c6bd',.29))}
 if(y<65)for(let s of [-1,1])for(let j=0;j<4;j++){let i=ir(0,23),X=x+i*s,Y=y+i*150/b+3;M.poly([X,Y,X+s*9,Y+9,X+s*ir(2,9),Y+ir(10,26),X-s*4,Y+8],s>0?'eadac1':'bec0c2')}
}
for(let i=0;i<M.im.data.length;i+=4)if(M.im.data[i+3]){let c=mix([...M.im.data.slice(i,i+3)],'ffcfa0',(i/4/960-70)/167);M.im.data.set(c,i)}
M.save('Ridge');place('Ridge',520,-17,-82,.14,'ridge');
let wild=new Pix(1296,178);
for(let [level,c] of [[0,'819298'],[1,'547984'],[2,'315969']]){
 for(let x=0;x<1296;x+=ir(2,5)){let y=116+level*17+18*Math.sin(x*.015+level)+11*Math.sin(x*.031);
 wild.box(x,y,6,178,c);pine(wild,x,y+5,ir(10,32+level*5),[c])}}
wild.save('Wilds');place('Wilds',579,-17,-72,.39,'distance');
for(let n=0;n<3;n++){let p=new Pix(220,53);
 for(let i=0;i<22;i++){let x=ir(24,190),y=39-ir(1,26)*(1-Math.abs(x-110)/110);p.oval(x,y,ir(9,31),ir(3,10),i%4?'ffeed7':'ebd8d2')}
 for(let i=0;i<10;i++)p.box(ir(1,182),ir(40,50),ir(10,36),1,'ffe3c6');p.save('Cloud'+n)}
let fog=new Pix(384,54);for(let i=0;i<384;i++){let a=17+7*Math.sin(i/39)+3*Math.sin(i/11);for(let j=0;j<54;j++)fog.dot(i,j,[238,245,237,Math.round(100*Math.pow(Math.sin(i/384*Math.PI),2)*Math.exp(-((j-27)**2)/a/a))])}fog.save('Mist');
for(let [id,size] of [['Sun',27],['Moon',23],['Halo',116],['Shadow',20],['Spark',5],['Leaf',6],['Drop',8]]){
 let p=new Pix(size,id==='Shadow'?5:size),a=Math.floor(size/2);
 if(id==='Halo')for(let i=0;i<size;i++)for(let j=0;j<size;j++)p.dot(i,j,[255,255,255,Math.round(Math.max(0,1-Math.hypot(i-a,j-a)/a)**2.3*255)]);
 else if(id==='Shadow')p.oval(10,2,9,2,'1f17279a');
 else if(id==='Leaf'){p.line(1,4,4,1,'ead476',2);p.line(0,4,4,2,'bd6931')}
 else if(id==='Spark')p.box(2,2,1,1,'ffffff');
 else if(id==='Drop')p.line(2,7,4,0,'d7efff98');
 else {p.oval(a,a,a,a,'fffadd');if(id==='Moon'){p.oval(a-4,a+1,3,2,'dddcd7');p.oval(a+4,a-4,2,3,'c8d3d7')}}
 p.save(id)
}
let stars=new Pix(768,232);for(let i=0;i<220;i++){let x=ir(0,768),y=ir(0,193);stars.dot(x,y,[250,244,210,ir(96,255)]);if(i%31===0){stars.line(x-1,y,x+1,y,'fff2be9d');stars.line(x,y-1,x,y+1,'fff2be9d')}}stars.save('Stars');
function stone(p,x,y,w,h,C){
 let a=x-w*.42,b=x+w*.38,t=y-h,u=x-w*.31,v=x+w*.11;
 p.poly([x-w/2,y,a,y-h*.56,u,t,v,t-2,b,t+h*.33,x+w/2,y],C[0]);
 p.poly([x-w*.5,y,a,y-h*.56,u,t,v,t-2,x+w*.19,t+h*.37,x-w*.13,t+h*.56,x-w*.25,y],C[1]);
 p.poly([a,y-h*.56,u,t,v,t-2,x+w*.22,t+h*.16,x-w*.15,t+h*.25],C[2]);
 p.chain([u,t,x,t,v,t-2,x+w*.24,t+h*.12],C[3])
}
let shale=['191c32','282e48','404963','656780'],slate=['292835','484254','646375','aa9271'];
for(let i=0;i<3;i++){
 let p=new Pix(83,49);
 stone(p,35,48,ir(34,58),ir(24,44),i?shale:slate);for(let j=0;j<8;j++)stone(p,ir(10,73),48,ir(8,23),ir(5,22),slate);p.save('Scree'+i)
}
for(let i=0;i<5;i++){
 let p=new Pix(78,42),C=[fernPal,pinePal,goldPal,fernPal,pinePal][i];
 for(let j=0;j<ir(6,11);j++){let x=ir(12,66),y=ir(i<3?22:33,39);crown(p,x,y,ir(6,13),ir(3,8),C[1],C[2]);crown(p,x+1,y-4,6,3,C[2],C[3])}
 for(let j=0;j<13;j++){let x=ir(5,72),y=ir(27,39),dx=ir(-9,9);p.chain([x,41,x+dx*.6,y,x+dx,y+2],C[3]);
 for(let a=0;a<6;a++)p.line(x+dx*.1*a,40-a*1.6,x+dx*.1*a+(a%2?-3:3),38-a*1.6,a<4?C[2]:C[3]);
 if(i===3)p.box(x+dx,y,2,2,pick(['ffa940','fff3b1','e67138']))}
 p.save('Briar'+i)
}
let fence=new Pix(91,24);for(let i of [9,15]){fence.chain([2,i-1,30,i,60,i+1,89,i-3],'392733',3);fence.chain([2,i-2,30,i-1,60,i,89,i-4],'a4744b')}
for(let x of [4,30,57,86]){let y=ir(2,6);fence.line(x,23,x-1,y,'482835',4);fence.line(x+1,20,x,y,'835438',2);fence.box(x-3,y-2,5,2,'d99954')}fence.save('Fence');
let earth=new Pix(2112,184);
for(let x=0;x<2112;x++){
 let y=28-floor(x),rock=x>1470;
 earth.box(x,y,1,23+Math.round(5*Math.sin(x/41)+2*Math.sin(x/12)),rock?'191c30':'251e2e');earth.box(x,y,1,ir(7,16),rock?'31304a':'523138');
 earth.box(x,y,1,ir(4,8),rock?'565265':'86523b');earth.box(x,y,1,ir(2,4),rock?'716774':'ca9151');
 earth.box(x,y-1,1,2,rock?'a0907a':'eab968');
 if(!rock&&r()<.69){let h=ir(1,6);earth.line(x,y-2,x+ir(-2,2),y-h-2,pick(fernPal.slice(2)));earth.dot(x,y-h-2,'ddd465')}
 if(x%ir(6,18)===0){let s=ir(3,9);earth.line(x,y+6,x+s,y+6,rock?'404455':'85523b');earth.chain([x,y+7,x+1,y+9,x-3,y+12,x-2,y+16],'382737')}
 if(r()<.3)earth.box(x,y+ir(1,3),ir(1,4),1,rock?'57576b':'ab6941');
}
for(let i=0;i<167;i++){let x=ir(4,2107),y=28-floor(x);stone(earth,x,y+ir(8,14),ir(4,14),ir(2,6),x>1470?shale:slate)}
for(let i=0;i<98;i++){let x=ir(0,1440);if(x>179&&x<331)continue;let y=28-floor(x);earth.oval(x,y-2,ir(3,12),ir(1,3),pick(fernPal.slice(2)));for(let j=0;j<12;j++){let u=x+ir(-7,7),l=ir(3,11);earth.line(u,y,u+ir(-4,4),y-l,pick(fernPal.slice(2)));if(r()<.3)earth.box(u,y-l,2,2,pick(['fff1b0','ff8e3a','cedd72']))}}
earth.save('Bank');place('Bank',1056,-156,14);
for(let i=0;i<3;i++){let p=new Pix(16,16);p.box(0,0,16,16,'161a2e');stone(p,9,15,ir(17,26),i?ir(5,10):14,['181b2f','191c30','1c1e33','23263a']);p.save('Strata'+i)}
// Depth coordinates are authored at camera x=256.
for(let [x,k] of [[-25,2],[60,4],[114,1],[314,3],[521,2],[871,4],[919,2],[994,0],[1038,3],[1070,2],[1128,1],[1170,4],[1260,1],[1350,0],[1430,2],[1500,3]]){
 place(['Alder','Fir1','Fir0','Hazel','Ash'][k],Math.round(256+(x-256)*.67),-6,-59,.67,'mid',r()>.5)
}
for(let [x,key,flip] of [[16,'Ash'],[104,'Alder',1],[397,'Hazel'],[534,'Linden'],[871,'Hazel',1],[933,'Fir0'],[974,'Ash'],[1082,'Alder',1],[1191,'Fir0'],[1255,'Linden',1],[1348,'Ash',1],[1420,'Fir1'],[1485,'Alder']])place(key,x,floor(x)-3,-24,1,'wind',!!flip);
place('Hearth',245,0,-10);place('Windows',245,0,-9,1,'glow');
lamp(224,74,38,'window');lamp(254,24,54,'window');lamp(202,28,36,'fire');
for(let x of [154,346,433,712,804,1392])place('Fence',x,floor(x)-3,-7);
for(let x of [62,378,537,887,1023,1310,1442,1512,1563,1671,1752,1968,2028,2082])place('Scree'+ir(0,2),x,floor(x)-4,-6,1,'lit',r()>.5);
for(let x of [16,42,85,134,169,325,371,397,434,504,544,621,709,802,865,928,979,1015,1045,1100,1149,1229,1267,1291,1320,1401,1447,1472,1514])place('Briar'+ir(0,4),x,floor(x)-5,-3,1,'wind',r()>.5);
for(let x of [0,70,452,976,1030,1243,1438])place('Briar1',Math.round(256+(x-256)*1.16),-19,21,1.16,'front');
let cave=new Pix(720,344);
for(let y=0;y<344;y++)cave.box(Math.max(0,67-y*.54+Math.sin(y*.11)*6),y,720,1,mix('100e24','375772',y/340));
for(let i=0;i<30;i++){let x=ir(81,720),y=ir(30,105),w=ir(12,50);cave.poly([x-w,0,x,y+ir(38,200),x+w,0],pick(['18203a','132038','1e2d4e']))}
for(let [v,col] of [[255,['1c2643','243958','32536b','46727c']],[307,['151932','202340','263451','395571']]]){
 for(let x=28;x<720;x+=ir(14,44)){let h=ir(42,159);stone(cave,x,v+30,ir(34,96),h,col);if(r()<.7)cave.poly([x-10,v-10,x-2,v-h-25,x+6,v-21],col[1])}}
for(let y=154;y<328;y++)for(let x=0;x<720;x++){
 let k=(y*cave.w+x)*4;
 if(cave.im.data[k+3])cave.dot(x,y,mix([...cave.im.data.slice(k,k+3)],'417790',Math.pow(Math.sin(Math.PI*(y-154)/174),2)*(.46+.19*Math.sin(x*.04+y*.005))));
}
for(let i=0;i<21;i++){
 let x=43+Math.floor(i*32+11*Math.sin(i*25)),y=284,h=16+Math.floor(47*(.5+.5*Math.cos(2*i))),w=h*.27;
 cave.poly([x-w,y,x-4,y-h*.49,x,y-h,x+3,y-h*.72,x+w,y],'1a3045');
 cave.poly([x,y-h,x+3,y-h*.72,x+w,y,x+2,y-h*.28],'37566a');
}
for(let i=0;i<55;i++){
 let x=Math.round(18+i*12),y=284,h=14+Math.floor(15*Math.sin(i*32));
 stone(cave,x,y,37,h+13,['12172c','171f38','263956','355069'])
}
cave.save('Chasm');place('Chasm',1872,-79,-39,1,'cave');
let roof=new Pix(780,310);
for(let x=0;x<780;x++){let h=x<140?Math.min(252,Math.round(330-1.24*x)):Math.round(123+24*Math.sin(x/41)+14*Math.sin(x/23));
 let rim=182-1.42*x+8*Math.sin(x/7);roof.box(x,Math.max(0,rim),1,h-Math.max(0,rim),'121428');
 if(x<135){stone(roof,x,Math.floor(rim+52),ir(29,48),ir(21,42),shale);if(r()<.31)crown(roof,x,rim+5,7,4,fernPal[1],fernPal[2])}
 if(x>55 && x%9===0){let w=ir(3,16),a=ir(8,69);
 roof.poly([x-w,h-16,x-w*.62,h+9,x-2,h+a,x+w,h-20],shale[0]);roof.poly([x-1,h+a,x+w,h-20,x+1,h-6],shale[1]);if(x<195||r()<.15)roof.chain([x,h-6,x+3,h+16,x,h+26,x+2,h+ir(31,57)],'503441',ir(1,2))}
}
for(let i=0;i<45;i++)stone(roof,ir(145,762),ir(19,88),ir(30,98),ir(26,80),['101227','17182e','20233a','302e4b']);
for(let x=16;x<138;x+=ir(14,24)){
 let y=195-1.42*x+8*Math.sin(x/7);stone(roof,x,y+24,ir(43,64),ir(38,59),slate);
 crown(roof,x,y-19,18,6,fernPal[1],fernPal[3]);
 for(let j=0;j<4;j++){
 let a=x+ir(2,11);roof.chain([a,y-15,a-4,y,a-2,y+10,a-6,y+ir(14,33)],pick(fernPal.slice(0,3)),1)
 }
}
for(let x=135;x<758;x+=ir(12,25)){
 let y=Math.round(123+24*Math.sin(x/41)+14*Math.sin(x/23)),len=ir(16,57);
 roof.poly([x-17,y-27,x-8,y+6,x,y+len,x+9,y+4,x+20,y-20],'1d203a');
 roof.poly([x-17,y-27,x-8,y+6,x,y+len,x-4,y,x+6,y-14],'292941');
 roof.chain([x-10,y-9,x-4,y+10,x,y+len],'3d3a53')
}
roof.save('Vault');place('Vault',1829,-32,-18,1,'cave');
let crystal=new Pix(50,42);
for(let [x,t,h,w] of [[20,-11,24,9],[25,6,36,10],[32,10,16,6],[16,-8,12,5],[27,2,19,6]]){let y=40-h;crystal.poly([x-w/2,41,x+t-w/2,y+6,x+t,y,x+t+w/2,y+6,x+w/2,41],'2088a0');crystal.poly([x,41,x+t,y+7,x+t+w/2,y+6,x+w/2,41],'55c7c6');crystal.chain([x+t-w/2,y+6,x+t,y,x+t+w/2,y+6,x+t,y+8,x,41],'a8fcea')}
crystal.save('Quartz');for(let x of [1612,1805,1950,2025]){place('Quartz',x,floor(x),-4,1,'glow',x%2===0);lamp(x,floor(x)+17,69,'quartz')}
let torch=new Pix(12,39);torch.line(6,38,5,7,'422335',4);torch.line(5,38,4,7,'b56737');torch.box(2,7,7,6,'392636');torch.box(3,7,5,3,'e75d26');torch.poly([4,9,2,4,5,6,7,0,8,8],'ffbe47');torch.box(4,5,2,4,'fff5ac');torch.save('Torch');
for(let x of [588,1156,1508,1724,1892]){let y=floor(x);place('Torch',x,y,-1);lamp(x,y+33,70)}
layers.sort((a,b)=>a.order-b.order);
fs.writeFileSync(dir+'Valley.json',JSON.stringify({ground,layers,lights,clips},null,1));
