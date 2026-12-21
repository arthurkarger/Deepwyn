// 16 PPU. Like Explorer.cjs, joint coordinates are integer pixels from the foot.
// Eight exposures each: rest, travel, notice, anticipation, contact, settle, hurt, death.
const {Pix}=require('./Pixels.cjs');
const {round:R,abs,min,max}=Math;
const sheet=new Pix(80*16,64*40),ink='242037',night='191e31',leather='67382c',boot='975239',ochre='d8964f',glint='ffdf9b';
const bone='dbbf91',ivory='ffebbb',rust='b46235',moss='548361',water='70b7a5',foam='c8ebc1';
const material=[null,null,
 ['382737','683937','975039','ca8747','f3b664','957458','d4ab71'],
 ['413341','72503e','987654',bone,ivory,bone,ivory],null,
 ['182536','273848','365361','478378','91ab7c','82b8ad','c6d4b4'],
 ['302837','524038','7d5039','996242','d39355','849359','c8c272'],
 ['242835','333e3a','4e6345','75904d','b2b962','92865b','d1ca80'],
 ['272337','383552','4c5176','627498','8cb6c7','8f8494','cbb4a1'],
 ['222236','2f314c','434467','606389','98a1b0','6380a0','acd1db']];
// Plant, weight transfer, toe off, passing. Other half exchanges the legs.
const steps=[[3,6,5,0,-2,6,-4,1],[3,6,2,0,-2,6,-5,3],[1,7,-1,0,1,8,-1,4],[-2,7,-3,0,4,8,4,2]];

function pose(id,row,f){
 let p=new Pix(80,64);
 const B=(x,y,w,h,c)=>p.box(40+R(x),56-R(y)-h,w,h,c),
 L=(x,y,u,v,c,w=1)=>p.line(40+R(x),55-R(y),40+R(u),55-R(v),c,w),
 P=(a,c)=>p.poly(a.map((v,i)=>i%2?55-R(v):40+R(v)),c),
 C=(a,c,w=1)=>p.chain(a.map((v,i)=>i%2?55-R(v):40+R(v)),c,w),
 F=(...a)=>a[f],blink=row===0&&f===6,
 rise=F(0,0,1,1,1,0,0,0),sway=F(0,1,2,1,0,-1,-2,-1),
 crush=[-rise,0,F(0,1,0,-1,-2,-1,-1,0),F(0,1,2,3,4,5,5,4),F(3,1,-1,-2,-1,0,2,3),F(3,3,2,1,1,0,0,0),F(1,3,4,3,2,1,0,0),F(1,3,4,5,7,8,9,10)][row],
 lean=[0,1,F(0,-1,-2,-1,1,2,2,1),F(1,0,-1,-2,-3,-4,-4,-3),F(-2,0,3,5,6,6,5,4),F(4,3,2,1,1,0,-1,0),F(-3,-5,-5,-4,-3,-2,-1,0),F(-2,-4,-3,0,3,6,9,11)][row];
 function sprig(x,y,k){
  L(x,y,x+k*2,y+5,'3f684f',2);C([x,y+1,x+3*k,y+4,x+5*k,y+4],'81964e');
  B(x+k,y+4,2,2,'b5b85a');L(x,y,x-k*2,y+3,'577357')
 }
 function gem(x,y,h,d){
  let a=x+d,v=y+h;
  P([x-3,y,a-2,v-3,a,v,a+3,v-3,x+2,y],ink);
  P([x-2,y+1,a-1,v-3,a,v-1,x+1,y+2],'6485ab');
  C([x-1,y+2,a-1,v-3,a,v-1,a+2,v-3],'a6cacc');
  L(x+1,y+2,a+1,v-4,'58718e');B(a-1,v-2,2,1,'d2ebe1')
 }
 function cap(x,y,w,k=1,copper=true){
  let z=x+k,h=y+R(w*.63);
  L(x,y-2,z,h,ink,3);L(x+1,y-2,z+1,h,bone);
  P([z-w,h,z-w+2,h+2,z-1,h+R(w*.49)+1,z+w-1,h+2,z+w,h-1,z,h-2],copper?'733442':'325355');
  L(z-w+1,h,z+w-1,h,copper?'e29360':'89bf94');L(z-1,h-1,z+2,h-1,copper?'a86d52':'50867a');
  C([z-w+1,h+1,z-1,h+R(w*.49),z+2,h+R(w*.42)],copper?'cd6244':'58a28a');
  B(z-1,h+R(w*.49),2,1,copper?glint:foam)
 }
 function shale(x,y,w,h){
  let a=x-w,b=x+w;
  P([a,y+2,a+1,y+h-2,x-2,y+h,b-2,y+h-1,b,y+h-4,b-1,y+1,x+1,y-1],ink);
  P([a+1,y+3,a+2,y+h-2,x,y+h-1,b-1,y+h-3,b-2,y+2,x,y+1],'434662');
  C([a+1,y+h-3,x-1,y+h-1,b-2,y+h-2,b-1,y+h-4],'798097',2);
  L(x,y+2,b-2,y+4,'2d314a');L(a+1,y+4,x,y+5,'555b79');
  B(x,y+h-1,3,1,'a4a6ae')
 }
 // The translucent mantle follows a darker stone core, a rim and two delayed bubbles.
 if(id===0){
  let h=[10+rise,F(7,6,9,13,14,12,9,6),F(9,9,11,13,14,13,12,11),F(10,9,8,6,5,4,4,5),F(6,9,12,13,13,11,9,7),F(6,5,7,10,12,11,10,10),F(9,7,6,8,13,12,11,10),F(9,12,11,8,5,4,3,2)][row];
  const w=R(14-h*.52),dx=R(lean*.69),a=dx-3;
  P([-w,0,-w,2,a-4,h*.67,a,h-1,dx+2,h,dx+5,h-2,w,3,w+1,1,w-2,0], '23373ead');
  P([1-w,1,dx-5,h-4,dx-2,h-1,dx+3,h-1,w-1,3,w-1,1],'458378e6');
  C([dx-5,h-3,dx-2,h-1,dx+2,h,dx+5,h-2,w-1,3],'8cb581');
  L(dx,h-1,dx+2,h-1,'cbe4a1');L(-w+2,1,w-2,1,'295255');
  if(h>=5){
   P([dx-5,2,dx-3,h*.57,dx,h*.6,dx+3,2],'326151');
   B(dx+2,h*.47,2,2,'394332');if(!blink)B(dx+3,h*.5,1,1,'edc459');
   B(dx-3,h-4,2,1,'8bc79b');B(dx-5,2+rise,1,1,foam)
  }
  if(row===7&&f>=3)for(let k=0;k<4;k++)B((k%2?1:-1)*(k+f+3),max(0,8-f+(k%2)*3),2,1,water)
 }else if(id===1){
  // The feet hold the ceiling at +14. The wrist folds first, then the wing fingers.
  let hang=row===0||row===2&&f<4,h=hang?3:row===7?F(7,7,6,5,4,3,2,2):7+rise;
  let tip=hang?3+rise:row===7?9:[10,16,21,19,13,9,8,9][f];
  let ty=hang?1:row===7?max(0,10-f*2):row===4?F(16,14,10,4,2,6,11,14):F(23,20,13,4,0,3,11,19);
  if(row===6){tip-=4;ty=F(13,3,1,3,7,12,17,15)}
  if(row===3)ty+=F(-1,0,3,6,8,9,8,3);
  function wing(s,far){
   let x=s*tip,y=ty+(far&&!hang?2:0),u=R(.55*x),v=hang?11:R(.56*(y+h)+6);
   if(row===7)v=max(h,9-f);
   const a=far?'362639':'553047',b=far?'693a48':'934953';
   P([s,h+2,u,v,x,y,x*.69,y*.6+h*.4+1,x*.55,y*.58+h*.42-2,u*.51,h,s,h-2],a);
   C([s,h+2,u,v,x,y],ink,2);C([s,h+2,u,v,x,y],far?'785064':'b67562');
   L(u,v,x*.55,y*.58+h*.42-1,b);L(u,v,u*.51,h,b);
   if(!hang)B(u,v,2,2,ochre)
  }
  wing(1,true);
  if(hang){L(-1,14,1,5,ink,3);B(-2,13,4,1,'88554c')}
  L(-3,h+(hang?6:-2),2,h+1,'342033',5);L(0,h,3,h,'704036',3);
  B(1,h-1,5,4,'51303a');L(1,h+1,0,h+5,'97574a',2);
  L(3,h+2,4,h+4,'73413c');B(5,h-1,2,1,'c28a6b');
  if(!blink&&row!==7)B(4,h+1,1,1,'ffc465');
  wing(-1,false);
  if(hang){
   C([-2,12,-4,10,-4,6,-2,4,1,2],'91524b');
   L(-2,10,2,2,'66404a',2);B(-2,12,2,2,'ad7655');
   L(2,6,4,3,'9e644d');B(3,2,2,1,'c08055')
  }
 }else if(id===4){
  const h=max(3,12-crush+(row===1?F(-3,-5,-1,2,3,1,-2,-4):0));
  let x=R(lean*.63),kick=row===4?F(1,3,5,6,7,5,3,2):row===1?F(0,1,2,4,6,5,1,0):0;
  L(x-4,h-4,-10-kick,2,ink,5);L(-9-kick,1,-4-kick,0,'78904f',2);
  P([-9,2,-7,h-3,x-2,h,x+6,h-1,x+10,h-5,x+8,3,2,1],'253c37');
  P([-8,3,x-3,h-1,x+6,h-2,x+9,h-5,x+4,h-6,-3,3],'5d824d');
  C([-7,h-5,x-2,h-1,x+5,h-2],'94a853',2);
  L(x+2,h-5,x+7,h-6,'adc071',2);L(x+3,h-6,x+6,3,'957644',3);
  B(x+3,h-1,4,3,'698246');B(x+4,h,3,1,'cead55');
  if(!blink&&row!==7)B(x+5,h-1,1,2,ink);
  L(x+2,h-6,x+3,2,ink,3);L(x+2,h-6,x+4,1,'889751',2);B(x+4,0,5,1,'ccb863');
  L(-6,3,x-3,h-5,'344934',6);L(-7,4,x-2,h-5,'71934e',4);
  L(-7,5,x-4,h-4,'94a853');B(-6,4,2,2,'42644a');B(-7,0,6,2,'5f7b44')
 }else{
  const c=material[id],miner=id===2,bones=id===3,sodden=id===5,shroom=id===6,warden=id===7,ice=id===8,golem=id===9;
  const big=warden||golem,heavy=big||sodden,wide=golem?8:warden?7:sodden?4:3;
  const stride=row===1,fall=row===7,drop=fall?F(0,0,1,2,3,5,7,9):0;
  const hip=(golem?16:warden?13:12)+(stride?F(0,-1,0,1,0,-1,0,1):0)-max(0,crush)-(fall?1:0);
  const sy=hip+(golem?14:warden?11:8)-drop+(row===0?rise:0);
  const sx=lean+(bones||sodden||shroom?2:big?1:0);
  function leg(near){
   let side=near?1:-1,step=steps[f%4],j=(f<4)===near?0:4;
   let x=stride?step[j]:side*(big?5:2),y=stride?step[j+1]:(hip*.52),ax=stride?step[j+2]:side*(big?6:3),ay=stride?step[j+3]:0;
   if(big&&stride){x*=1.5;ax*=1.5;y*=golem?1.24:1.05}
   if(fall){ax-=F(0,0,1,2,3,4,6,8);x-=f*.5;ay=0}
   if(row===4&&near)ax+=F(0,1,2,3,3,3,2,2);
   if(!stride&&!near&&row===3)ax-=2;
   y=max(2,y);
   const w=big?6:bones?2:3;
   C([0,hip,x,y,ax,ay+1],ink,w+1);
   C([0,hip,x,y,ax,ay+1],bones?bone:near?c[2]:c[1],w-1);
   if(golem){L(x,y,side*4,hip,c[3],4);shale(x,y-2,4,7);shale(ax,ay+1,4,6);B(ax-3,ay,9,2,c[2]);return}
   if(warden){L(x,y,side*3,hip,c[3],3);L(x,y,ax,ay+1,c[3],3);L(x+2,y+2,ax+2,ay+1,c[4]);sprig(ax,ay+1,-1)}
   if(bones)B(x-1,y,3,2,ivory);
   L(ax,ay+2,(x+ax)*.5,ay+4,near?leather:c[0],w);
   B(ax-(w>>1),ay,w+1,2,ink);B(ax,ay+1,w,1,near?boot:leather);
   B(ax-(w>>1),ay+4,w,1,near?c[3]:c[1]);
  }
  leg(false);leg(true);
  // Hand keys relative to the shoulder. Each blow has a different line of action.
  const wind=row===3,hit=row===4,recover=row===5;
  let hand=wind?F(3,3,2,0,-3,-6,-7,-6):hit?F(-5,-2,4,9,10,10,9,8):recover?F(8,7,7,6,5,4,3,3):3;
  let lift=wind?F(-6,-4,-1,3,6,8,9,9):hit?F(9,10,8,3,-3,-6,-7,-8):recover?F(-8,-9,-8,-8,-7,-7,-6,-6):-6;
  if(stride){hand+=F(-4,-3,0,3,5,3,1,-3);lift+=sway}
  if(row===2){hand+=F(0,1,2,2,3,3,2,1);lift+=F(0,1,2,3,4,3,2,1)}
  if(row===6||fall){hand=-2+f;lift=-5+crush*.5}
  if(sodden||bones||ice){lift=wind?-4+f:hit?F(3,3,2,1,0,-1,-3,-4):lift;hand=wind?2-f*.88:hand}
  function arm(near){
   const two=miner&&(hit||wind||recover),s=near?-1:1;
   let x=sx+wide*s,y=sy-1;
   let u=sx+(near?hand:two?hand+2:big&&hit?hand+1:stride?4-sway*2:4);
   let v=sy+(near?lift:two?lift+2:big&&hit?lift-1:-6+rise);
   if(big&&!hit&&!wind&&near)u-=5;
   if(heavy){u+=(hit||wind?R(hand*.52):near?-4:6);v+=(hit&&f<3?3:wind?2:big?-6:-3)}
   if(ice&&near&&hit)u+=4;
   if(fall){v=max(1,sy-f);u=sx+(near?-3:5)}
   let a=(x+u)/2+(near?-2:2),b=(v+y)/2-2;
   if(wind||hit&&f<3)b+=2;
   let w=big?7:bones?2:3;
   C([x,y,a,b,u,v],ink,w+1);C([x,y,a,b,u,v],near?c[2]:c[1],w);
   L(x+1,y,a+1,b,near?c[4]:c[3],bones?1:2);L(a,b,u,v,near?c[5]:c[2],big?4:1);
   B(u-1,v-1,3,3,bones?bone:near?c[5]:c[2]);
   if(golem){L(a,b,u,v,c[3],5);shale(a,b-3,5,9);shale(u,v-4,6,9);gem(a,b+3,6,-3)}
   if(warden){L(a-1,b,u-1,v,c[3],4);cap(a,b+2,4,-1,false);B(u-2,v-2,6,4,'614e3d');L(u,v,u+2,v-2,'aa895a')}
   if(sodden||shroom){L(a,b,u,v,c[3],2);B(u,v-1,4,1,c[6]);B(u+1,v-2,2,1,c[3])}
   if(!near)return;
   if(miner||bones){
    let angle=wind?F(45,68,84,102,116,133,144,147):hit?F(140,114,72,29,0,-22,-27,-27):recover?F(-27,-28,-27,-23,-15,3,19,39):40+sway*3;
    if(bones)angle=wind?63+f*12:hit?F(133,96,53,17,0,-16,-24,-25):angle;
    if(fall||row===6)angle=10-f*2;
    const dx=Math.cos(angle*Math.PI/180),dy=Math.sin(angle*Math.PI/180);
    let at=(l,q)=>[u+dx*l-dy*q,v+dy*l+dx*q],l=(a,b,x,y,c,w=1)=>L(...at(a,b),...at(x,y),c,w);
    l(-3,0,miner?13:12,0,ink,3);l(-3,0,12,0,boot,2);l(2,1,11,1,ochre);
    if(miner){
     for(let z of [-1,1]){l(13,0,12,z*4,ink,4);l(12,z*4,10,z*7,ink,2);l(13,0,12,z*4,'7a8490',2);l(12,z*4,10,z*7,'a5a1a0');l(14,0,13,z*3,bone)}
     l(11,1,14,1,rust,2);
    }else{l(3,-3,3,3,leather,2);l(4,0,13,0,'825348',3);l(4,1,14,1,'c48656');l(10,0,15,1,'b2a381')}
    B(u-1,v-1,3,3,miner?leather:bone);B(u,v+1,2,1,miner?ochre:ivory)
   }
   if(ice){gem(a-1,b,8,-3);L(u,v,u+3,v+2,'82afc4',2);B(u+3,v+2,2,1,'b1dddf')}
  }
  arm(false);
  if(big){
   // Taper into the pelvic arch. Leave each kneecap visible during weight transfer.
   P([-5,hip+1,-wide,hip+7,sx-wide-1,sy+1,sx+wide,sy+1,wide,hip+5,4,hip,1,hip-1],c[0]);
   P([-4,hip+2,sx-wide,sy,sx+wide-1,sy+1,wide-2,hip+4,2,hip+1],c[2]);
   C([1,hip+1,wide-2,hip+4,sx+wide-1,sy-1,sx+4,sy+1],c[3],2);
   if(warden){
    C([-2,hip+4,1,hip+5,sx+2,sy-2,sx-2,sy+1],c[1],2);
    L(1,hip+2,sx+6,sy-3,'94a655');B(2,hip+6,2,1,'ccc370')
   }
  }else{
  L(0,hip+1,sx,sy-2,c[0],wide*2+2);
  L(1,hip+2,sx+1,sy-1,c[2],wide*2);
  L(wide-1,hip+2,sx+wide-1,sy,c[3],big?4:2);
  }
  if(bones){
   L(0,hip,sx,sy,ink,5);L(0,hip,sx,sy,bone);
   for(let i=0;i<3;i++)C([sx-2,sy-i*2,sx+2,sy-1-i*2,sx+4,sy-i*2],i===0?ivory:bone)
  }
  if(golem){
   shale(0,hip-1,7,9);shale(sx,sy-9,10,12);
   C([sx-5,sy-4,sx-2,sy-5,sx+2,sy-3,sx+5,sy-5,sx+3,sy-7],c[1],2);
   C([sx-3,sy-3,sx-1,sy-5,sx+3,sy-5,sx+1,sy-9],c[5]);
   L(sx-1,sy-4,sx+1,sy-6,c[6]);gem(sx-6,sy,11,-5);gem(sx+4,sy,7,2)
  }else{
   B(-wide,hip,wide*2+1,2,c[1]);B(1,hip+1,2,1,ochre);L(sx-2,sy,2,hip+1,leather,2);
   if(sodden){for(let i=-4;i<=3;i+=2)L(i,hip+3,i-2,hip-2-abs(i),c[i===2?3:1]);B(sx-5,sy,5,2,moss)}
   if(miner||ice){B(sx-7,sy-7,5,7,c[0]);B(sx-7,sy-5,4,4,leather);B(sx-7,sy-2,5,1,boot);B(sx-6,sy-3,1,2,ochre)}
  }
  let x=sx+(big?2:1),y=sy+(row===2?1:0)-(fall?min(3,f):0);
  if(golem){shale(x,y,6,9);B(x-2,y+2,8,3,ink);gem(x,y+7,7,-2)}
  else{
   B(x-3,y+2,7,6,c[1]);B(x,y+1,4,6,c[5]);B(x+1,y+1,3,1,c[6]);
   B(x+3,y+3,2,1,c[6]);L(x-2,y+1,x+3,y,c[0],2);
   if(miner){
    B(x-4,y+6,9,2,leather);B(x-3,y+8,7,2,boot);B(x-1,y+10,4,1,ochre);
    B(x-3,y+7,10,1,'c68b46');B(x+2,y+8,3,2,glint);B(x-1,y+2,4,2,'472936')
   }
   if(bones){B(x-2,y+4,6,4,bone);B(x-1,y+7,4,2,ivory);B(x,y+3,3,3,ink);B(x+1,y+1,4,1,bone);B(x+3,y+2,1,1,night);B(x-2,y,5,1,rust)}
   if(sodden||ice||shroom){
    B(x-3,y+6,7,3,c[1]);B(x-4,y+4,3,4,c[0]);B(x-4,y+2,2,4,c[2]);B(x,y+7,4,1,c[3]);
    if(sodden){C([x-3,y+6,x-6,y+4,x-5,y,x-7,y-3],moss);L(x+2,y+2,x+1,y-2,'416754');B(x+2,y+5,2,1,foam)}
    if(ice){gem(x-2,y+4,7,-3);B(x-4,y,7,2,'754449');L(x-1,y,x-8,y-2-sway,'9b5553',2)}
   }
   if(shroom||warden){
    sprig(sx-3,sy,-1);cap(sx-5,sy+1,warden?6:4,-1,false);
    cap(x+1,y+(warden?6:5),warden?9:5,0);
    cap(sx-3,sy+(warden?6:5),3,-1,warden);
    if(warden){cap(x-8,y+2,5,-1);L(x+3,y+3,x+1,y-3,'464e36',3)}
   }
  }
  if(!blink&&!(fall&&f>1)){B(x+2,y+4,big?3:1,1,golem||ice?'b9f4e1':sodden?foam:'ffb552');B(x+1,y+5,3,1,c[0])}
  arm(true);
  if(warden){for(let j=0;j<4;j++)L(3-j*2,hip,4-j*2,hip-3-j%2,c[3]);cap(-6,hip+2,3,-1,false)}
  if(ice){gem(sx-6,sy,7,-5);gem(sx-3,sy+1,9,-1)}
  if(warden)cap(sx-7,sy,5,-1);
  if(golem){shale(sx-8,sy-4,6,8);B(sx-11,sy+1,3,1,"87afb8");C([sx+6,sy-6,sx+3,sy-8,sx+4,sy-11],"8293a5");gem(sx-8,sy+1,9,-4)}
 }
 // Crop below the baseline. Dissolve as a falling fringe, never scale a pose.
 for(let y=0;y<64;y++)for(let x=0;x<80;x++){
  let a=(80*y+x)*4+3;
  if(y>=56||row===7&&f>=5&&y<19+(f-5)*15+(x%7))p.im.data[a]=0;
 }
 return p
}
for(let id=0;id<10;id++)for(let row=0;row<8;row++)for(let f=0;f<8;f++){
 const i=id*64+row*8+f;
 sheet.paste(pose(id,row,f),80*(i%16),64*(i>>4))
}
sheet.save('DWild');
// Five garnets with four facets of remaining health per stone.
let gauge=new Pix(5*13,12);
for(let j=0;j<5;j++){
 let x=j*13;
 gauge.poly([x,3,x+3,0,x+6,2,x+9,0,x+12,3,x+12,5,x+6,11,x,5],ink);
 for(let a=1;a<=11;a++){
  let u=abs(a-6),v=abs(u-3),top=1+R(v*.77),base=10-u;
  for(let y=top;y<=base;y++){
   let c=1+Math.floor((a-1)*4/11)>j?'55413e':y===top?'f6a959':y<5?'ce4635':'902938';
   gauge.dot(x+a,y,y===base?'b17243':c)
  }
 }
 if(j>0)gauge.box(x+2,3,2,1,glint);
}
gauge.save('DLife')
