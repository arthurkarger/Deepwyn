// Recesses between the old trees. The stationary art that can touch a block
// is drawn in Relics. These hanging gardens belong to their own distant planes.
const {Pix,mix}=require('./Pixels.cjs');
const {root,frond,tuft,rng}=require('./Understory.cjs');
const {sin,cos,floor,abs,min,max,round}=Math;
function profile(a,x){
 for(let i=2;i<a.length;i+=2)if(x<=a[i])return a[i-1]+(a[i+1]-a[i-1])*(x-a[i-2])/(a[i]-a[i-2]);
 return a.at(-1)
}
const deep=['25313d','30434c','3e5659','516763','61756a','768677','92a085','aeb492'];
const middle=['202839','263342','30454a','395552','455f55','577460','788967'];
const ledge=['141f2b','1c2934','23353c','314543','46554b','635f53','82745c'];
const near=['171c2a','1c2331','222d39','2c3742','38423f','4e5647','686843'];
function breakline(x,q=0){return 2*sin(x*.29+q)+3*sin(x*.1)+sin(x*.77+q)+.5*cos(x*1.87)}
function bank(p,a,c,up,seed){
 let r=rng(seed);
 for(let x=0;x<p.w;x++){
  let base=profile(a,x);
  let edge=round(base+breakline(x,seed)),d=up?-1:1;
  let band=sin(x*.037+seed)+cos(x*.092)+.4*sin(x*.357);
  for(let t=0;t<(up?edge+1:512-edge);t++){
   let a=t+breakline(x*.54,t*.02)*.46;
   let k=a<3&&band>0?4:a<9?3:a<24&&band>-.8?2:1;
   if(a>22&&a<31&&band>.45)k=2;
   if(a>18&&t<min(120,up?edge-10:501-edge)){
    let fold=a+3*sin(x*.044+t*.04)+7*sin(x*.013);
    if(fold%28<5&&band>-.1)k++;
    if(fold%28>24&&band<.3)k--;
   }
   if(t<=1&&band>1.1&&!up)k=5;
   let Y=edge+d*t,lip=min(Y,511-Y);
   if(lip<13+round(band*4))k=up?3:1;
   p.dot(x,Y,c[up?max(0,k-2):k])
  }
 }
 for(let j=13;j<p.w-30;j+=round(16+r()*43)){
  let x=j,y=round(profile(a,x)+breakline(x,seed)),h=4+r()*13;
  if(up){
   for(let k=0;k<10;k++){let u=x+k-4,v=round(profile(a,u)+breakline(u,seed)),l=round(r()*h);
    p.line(u,v-1,u,v+l,c[k%3?1:2]);if(l>9)p.box(u-1,v+l*.5,3,1,c[2])}
  }else tuft(p,x,y+4,6,h*.65,x,c)
 }
}
// A projecting wall is built out of fluted water-worn ribs. Each rib has
// its own catchlight and foot, like the branch clusters in Valley.cjs.
function pier(p,x,span,drift,c,seed){
 let r=rng(seed), phase=seed*.61;
 let w=y=>span*(.59+.39*cos(y*.01227)+.21*sin(y*.029+phase)+.12*cos(y*.049+phase));
 let axis=y=>x+drift*sin(y*.01227)+sin(y*.062+phase)*3;
 for(let y=0;y<512;y++){
  let a=axis(y),z=max(12,w(y));
  let edge=round(a-z+breakline(y,phase)),end=round(a+z*.74+breakline(y,phase*2));
  for(let u=edge;u<=end;u++){
   let v=(u-a)/z,b=sin(7*v+sin(y*.042+phase)*.4)+sin(13*v+.3*sin(y*.1))*.44;
   let k=1+(v<-.24?1:0)+(b>.5?1:b<-.7?-1:0);
   if(u-edge<3&&y%39<28)k=4;
   if(end-u<5)k=0;
   p.dot(u,y,c[k])
  }
 }
 for(let y=30+seed%21;y<470;y+=round(21+r()*44)){
  let z=max(12,w(y)),a=axis(y),v=round(a-z),d=round(z*(.54+r()*.59));
  for(let i=0;i<d;i++){
   let h=y+round(2*sin(i*.25)-i*.16+.5*sin(i*1.6));
   p.box(i+v-2,h,1,4,c[1]);p.box(i+v-2,h-1,1,2,c[i<d*.48?4:2])
  }
  if(r()>.3)frond(p,v+3,y,7,4,seed+y,c)
 }
}
function planes(){
 const paper=new Pix(960,512),spans=new Pix(1088,512),shelves=new Pix(816,512),rim=new Pix(944,512);
 for(let x=0;x<960;x++)for(let y=0;y<512;y++){
  let u=x+y*.37,d=abs(y-269+18*sin(x*.022)),b=cos(u*.026)+.49*sin(u*.092)+.24*sin(u*.22);
  let t=3.36+1.19*cos((y-258)*.01227)+.26*b-.002*d;
  paper.dot(x,y,deep[floor(max(0,min(7,t)))])
 }
 // Fissures behind the pillars reveal narrow ranks of submerged stone.
 const r=rng(135);
 for(let step=0;step<3;step++){
  for(let x=0;x<960;x+=round(4+r()*10)){
   let y=287+step*35+sin(x*.027+step)*24+cos(x*.081)*8,w=2+floor(r()*10),h=12+floor(r()*49);
   for(let j=0;j<h+32;j++){
    let t=w*(.29+j*.79/h);
    paper.box(x-t+2*sin(j*.19),y-h+j,2*t+1,1,deep[3-step]);
    if(j<h-5&&step<2)paper.box(x-t+2*sin(j*.19),y-h+j,1,1,deep[4-step])
   }
  }
 }
 for(let x of [11,82,345,467,662,719,896])for(let j=0;j<11;j++){
  let a=x+floor(r()*22);
  for(let y=112;y<249;y++)paper.box(a-y*.22,y,1,1,deep[4])
 }
 for(let [x,w,d] of [[54,19,-8],[134,28,22],[229,11,14],[356,83,41],[483,38,14],[537,15,17],[693,51,-16],[786,25,-1],[880,49,-14]])pier(paper,x,w,d,deep,x);
 bank(paper,[0,322,99,381,260,338,344,289,440,344,546,333,603,365,780,339,892,305,960,322],deep,false,4);
 bank(paper,[0,143,49,178,188,209,212,164,370,131,476,175,546,156,678,222,736,167,810,147,936,129,960,143],deep,true,7);
 for(let [x,w,d] of [[103,54,19],[297,32,-13],[522,85,1],[688,44,-12],[899,68,33],[995,29,8]])pier(spans,x,w,d,middle,x);
 bank(spans,[0,313,68,274,155,307,214,358,274,333,378,339,436,387,550,361,657,332,713,296,770,342,824,359,891,339,959,384,1088,313],middle,false,8);
 bank(spans,[0,108,99,205,136,197,201,118,282,95,378,113,451,158,510,221,601,158,683,113,738,192,788,137,843,114,916,129,978,182,1088,108],middle,true,2);
 for(let [x,w,d] of [[179,81,19],[565,64,-29]])pier(shelves,x,w,d,ledge,x);
 bank(shelves,[0,406,57,376,99,361,157,291,188,303,243,322,287,355,320,368,391,356,447,380,506,312,568,289,606,339,668,363,706,397,783,390,816,406],ledge,false,1);
 bank(shelves,[0,77,64,98,148,155,195,114,304,58,441,96,563,191,671,89,720,68,816,77],ledge,true,31);
 for(let [x,y,dx,h,w] of [[158,97,-42,180,16],[172,117,-3,177,13],[566,119,53,148,19],[544,114,-46,105,14],[68,78,-44,88,8],[763,44,-49,147,8],[383,43,-67,123,13]]){
  root(shelves,x,y,dx,h,w,3,x,['141d26','1b2430','28303a','374241','504d46'],['17202b','202b32','283a3c','304840','46554b'])
 }
 bank(rim,[0,502,88,473,147,490,210,487,313,495,422,467,489,444,561,478,711,502,813,492,944,502],near,false,7);
 bank(rim,[0,12,70,21,160,16,195,29,328,14,448,38,536,52,628,21,742,11,811,29,944,12],near,true,9);
 for(let [x,w,d] of [[157,17,-19],[439,16,18],[791,13,-12]])pier(spans,x,w,d,middle,x);
 return {paper,spans,shelves,rim}
}
module.exports={planes}
