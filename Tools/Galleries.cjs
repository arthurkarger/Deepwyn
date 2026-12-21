const {PNG}=require('pngjs'),fs=require('fs');
const {Pix,dir,slab,beard,normal,pixel,beds,shale,clay,moss,chalk,edge,floorEdge}=require('./Bedrock.cjs');
const {mix}=require('./Pixels.cjs');
const H=512, paper=new Pix(960,H),spans=new Pix(1088,H),shelves=new Pix(816,H),rim=new Pix(944,H);
// In a cavern the brightest breaks sit behind two or three darker profiles.
const air=['343844','414751','4b5458','59635f','69736a','807e6e'];
const far=['313040','393946','424653','484f57','535957','606458','756f60'];
const bridge=['252531','2b2c39','343544','3e414a','494d50','585851','66665a'];
const shelf=['201f2b','272633','302e3a','373743','484349','545254','736758'];
const near=['1a1926','201e2c','282432','343040','403b44','56505a','716059'];
function outline(x,a){
 for(let i=2;i<a.length;i+=2)if(x<=a[i]){
  let f=(x-a[i-2])/(a[i]-a[i-2]);return Math.round(a[i-1]+f*(a[i+1]-a[i-1]))
 }
 return a.at(-1)
}
const offset=(a,x,y,s=1)=>a.map((v,k)=>k%2?y+v:x+s*v);
function fissure(p,x,y,d,c){
 let a=offset([0,0,4,10,2,14,10,21,7,32,10,37,20,41,16,47,13,48,13,55],x,y,d);
 p.chain(a,c[0],2);p.chain(offset(a,1,0),c[3]);p.chain(offset([8,30,15,25,23,24,30,16],x,y,d),c[0])
}
// Broken escarpment. The lit side splits into slabs as it narrows.
function pier(p,x,w,lean,c,profile){
 const l=[],r=[];
 const A=profile||[0,1,51,.94,99,1.18,128,.89,141,.88,147,.68,187,.7,219,.5,273,.48,304,.71,354,.64,376,.83,413,1.24,450,1.12,512,1];
 for(let y=0;y<=H;y++){
  let t=y/H,b=x+lean*Math.sin(t*6.283),a=w*outline(y,A.map((v,k)=>k%2?v*100:v))/100;
  const u=Math.round(b-a+2*Math.sin(y*.135)+Math.cos(.45*y)),v=Math.round(b+a*.84+5*Math.sin(.085*y)+Math.cos(.24*y));
  l.push(u);r.push(v);
  p.box(u,y,v-u+1,1,c[1]);p.box(u,y,(v-u)*.29,1,c[2]);p.box(u,y,3+(y>>4)%4,1,c[3]);
  p.box(v-(v-u)*.25,y,(v-u)*.25,1,c[0])
 }
 for(let level of [27,52,93,134,176,207,251,293,339,367,408,453,482]){
  let y=level+((level*x)%23)-11;
  let u=l[y],v=r[y],w=v-u,k=y%13;
  if(w>33&&y%3!==1)slab(p,u-3,y+16,Math.round(w*.86),23,c,y%2);
  if(y%3===1)continue;
  p.poly([u-2,y,u+6,y-12,u+w*.58,y-k,u+w*.38,y+8,u+3,y+11],c[2]);
  p.chain([u-2,y,u+w*.42,y+2,u+w*.89,y-3],c[0],3);
  p.line(u-1,y+2,u+w*.39,y+4,c[3],2);p.line(u-1,y+2,u+5,y+3,c[4]);
  p.chain([u+6,y+5,u+4,y+12,u+10,y+18,u+8,y+25],c[1])
 }
}
function bank(p,a,c,up=false){
 for(let x=0;x<p.w;x++){
  let y=outline(x,a)+Math.round(Math.sin(x*.35)*.82+Math.sin(x*.84)*.68),u=(x>>4)%13;
  let s=up?0:y;
  p.box(x,s,1,up?y:H-y,c[1]);
  for(let j=0;j<4;j++){
   let v=3+j*9+(u+j)%7;if((u*7+j*3)%6>1)continue;
   p.box(x,up?y-v:y+v,1,2+j,c[up?0:2]);
   if(!up&&u%3>0)p.box(x,y+v,1,1,c[3])
  }
  if(!up)p.box(x,y,1,2,c[4])
 }
}
function mantle(p,a,c){
 // A continuous rock bridge with inset ribs, fallen sections and eroded corners.
 p.poly([a[0],0,...a,a.at(-2),0],c[1]);
 const ring=a.map((v,i)=>i%2?v-16:v);
 p.poly(a.concat(ring.reduce((b,v,i)=>i%2?[ring[i-1],v,...b]:b,[])),c[2]);
 p.chain(a,c[0],6);p.chain(ring,c[3],4);
 // Layers pinch out around the intrados, with a few blocks sheared off.
 for(let j=2;j<a.length-4;j+=6){
  let x=a[j],y=a[j+1],v=Math.min(a[j+3]-y,6);
  p.poly([x-8,y-21,x+3,y-36,x+19,y-29+v,x+23,y-18+v,x+14,y-5+v,x+1,y-1,x-9,y-6],c[2]);
  p.chain([x-9,y-6,x,y+2,x+14,y-3+v,x+22,y-13+v],c[0],4);
  p.chain([x-9,y-9,x+1,y-5,x+10,y-12+v],c[3],2);
  p.chain([x+5,y-8,x+8,y-19,x+18,y-23,x+19,y-29+v],c[1],2)
 }
 p.chain(offset(ring,0,-3),c[4]);
 for(let j=2;j<a.length-2;j+=4){
  let x=a[j],y=a[j+1];p.chain([x-6,y-19,x-2,y-12,x-4,y-9,x,y],c[1],2)
 }
}
function vein(p,x,y,w,c){
 p.chain(offset([0,0,15,-5,21,-3,w,-8],x,y),c[0],3);
 p.chain(offset([0,-2,15,-7,21,-5,w,-10],x,y),c[3],2);
 p.chain(offset([7,4,21,2,30,4,41,-2],x,y),c[2],2)
}
for(let x=0;x<960;x++)for(let y=0;y<512;y++){
 let t=y+18*Math.sin(x*Math.PI/160)+9*Math.sin(x*Math.PI/48);
 let k=t<40||t>483?0:t<92||t>444?1:t<163||t>401?2:t<203||t>347?3:4;
 paper.dot(x,y,air[k])
}
for(let [x,y,w] of [[157,97,32],[205,106,9],[459,197,44],[718,125,20],[744,124,6],[799,98,11]]){
 paper.poly([x,y,x+w,y-3,x+w-92,366,x-91,362],'737967')
}
for(let [x,w,u] of [[62,42,-8],[221,23,24],[353,51,-28],[554,37,-19],[618,16,11],[870,54,18]])pier(paper,x,w,u,far);
bank(paper,[0,147,110,192,155,187,194,110,252,103,296,169,417,245,504,208,593,115,651,154,701,121,847,135,897,187,960,147],far,true);
bank(paper,[0,365,134,330,224,375,315,361,412,290,518,335,643,345,718,407,809,364,843,343,960,365],far);
mantle(paper,[45,240,120,208,173,209,210,236,246,246,314,265,348,299],far);
for(let [x,w,d] of [[96,43,14],[426,67,-37],[550,23,-12],[817,76,28],[971,19,-21]])pier(spans,x,w,d,bridge);
bank(spans,[0,52,64,91,120,134,171,168,225,132,291,128,345,179,420,235,489,129,561,77,600,140,664,129,722,187,851,208,935,140,990,112,1088,52],bridge,true);
mantle(spans,[122,218,143,179,179,159,225,136,267,131,290,132,315,149,338,176,356,220,353,237,381,256],bridge);
mantle(spans,[549,298,565,273,572,250,597,235,624,235,647,224,689,215,704,227,724,232,759,264,766,283,796,303],bridge);
for(let [x,y,w,h] of [[65,352,87,51],[341,418,114,67],[465,465,265,63],[729,372,127,72],[914,427,93,70]])slab(spans,x,y,w,h,bridge);
bank(spans,[0,419,83,342,124,341,213,403,278,442,382,378,464,354,536,433,671,438,798,342,873,367,949,426,1088,419],bridge);
pier(shelves,173,65,27,shelf,[0,100,94,105,119,72,166,69,178,44,211,40,234,48,259,56,279,37,312,34,349,49,362,56,376,61,421,90,512,100].map((v,k)=>k%2?v/100:v));
pier(shelves,574,49,-23,shelf);
for(let [x,y,w] of [[157,166,58],[159,178,49],[165,194,30],[570,291,43],[573,274,28],[124,327,55]])vein(shelves,x,y,w,shelf);
bank(shelves,[0,420,91,380,175,303,249,328,276,359,351,378,394,369,449,390,520,331,582,309,615,351,689,403,816,420],shelf);
for(let [x,y,w,h] of [[74,395,87,54],[229,360,61,52],[298,389,108,29],[452,381,91,48],[472,350,62,64],[598,377,92,35],[694,421,73,31]])slab(shelves,x,y,w,h,shelf);
fissure(shelves,164,214,1,shelf);fissure(shelves,551,307,-1,shelf);
bank(rim,[0,69,127,36,200,54,255,107,324,143,372,68,400,74,549,53,676,85,721,101,804,46,944,69],near,true);
bank(rim,[0,467,144,430,203,461,373,442,450,399,506,372,572,406,665,389,746,433,827,435,944,467],near);
for(let [x,y,w,h] of [[13,466,87,26],[57,460,74,38],[368,444,104,50],[429,420,76,54],[478,400,90,44],[606,430,61,47],[734,450,73,49]])slab(rim,x,y,w,h,near);
// An overhang closes the opposite side of each wrapped sheet. Don't layer
// four horizontal joins at the same world height.
bank(shelves,[0,39,70,73,174,100,247,46,483,59,514,133,592,116,679,25,735,61,816,39],shelf,true);
function settle(p,c){
 // Only retain outcrops growing from a real wall of this plane.
 const seen=new Uint8Array(p.w*p.h),q=new Int32Array(seen.length);
 let read=0,write=0;
 function visit(i){
  if(!seen[i]&&p.im.data[i*4+3]){seen[i]=1;q[write++]=i}
 }
 for(let x=0;x<p.w;x++){
  p.box(x,0,1,3,c[1]);p.box(x,509,1,3,c[1]);visit(x);visit(p.w*511+x)
 }
 while(read<write){
  let i=q[read++];if(i%p.w>0)visit(i-1);if(i%p.w<p.w-1)visit(i+1);
  if(i>=p.w)visit(i-p.w);if(i<p.w*511)visit(i+p.w);
 }
 for(let i=0;i<seen.length;i++)if(!seen[i])p.im.data[i*4+3]=0;
 // Shared border samples prevent horizontal jumps at panel boundaries.
 for(let y=0;y<512;y++)p.dot(p.w-1,y,pixel(p,0,y))
}
settle(paper,far);settle(spans,bridge);settle(shelves,shelf);settle(rim,near);
paper.save('CaveFar');spans.save('CaveArch');shelves.save('CaveShelf');rim.save('CaveSpurs');
// West cliff. Last pixel column is 2103. The first terrain vertex covers 2104..2119.
const mouth=new Pix(720,344),vault=new Pix(780,310);
mouth.poly([93,0,720,0,720,344,0,344,0,241,27,171,21,158,63,49],near[0]);
pier(mouth,104,59,16,bridge);
for(let [x,y,w,h] of [[18,274,57,70],[38,269,63,48],[8,290,66,32],[72,274,64,44]])slab(mouth,x,y,w,h,shelf);
mouth.save('Chasm');
// This buttress overlaps the leading edge of the four profiles. Its foot sits
// behind the path. It has no parallax relative to the roots and hillside.
const sill=new Pix(168,230);
pier(sill,84,50,-20,shelf);
slab(sill,31,230,91,53,shale);slab(sill,70,230,76,41,shale,true);
slab(sill,26,228,61,29,shale);beard(sill,45,204,16,8);
sill.save('Sill');
const roof=[0,188,24,155,51,126,68,82,106,59,146,21,159,37,180,121,207,173,222,170,245,155,282,154,295,174,349,179,396,142,439,134,469,161,491,212,527,223,573,199,607,198,623,209,654,210,665,210];
const escarp=[0,189,15,142,34,131,52,75,92,54,141,0,665,0];
for(let x=0;x<665;x++){
 let world=1439+x,X=world-2104,bottom=outline(x,roof)+floorEdge(X)+(x>640?0:Math.round(2*Math.sin(x*.57)));
 let top=x<142?outline(x,escarp):0;
 for(let y=top;y<bottom;y++){
  let d=bottom-y-1,soil=x>=510;
  let z=edge(soil?clay:shale,d,X,false,0)||pixel(beds[soil?1:0],X,y-138);
  if(x<530&&x>486&&y<bottom-8)z=pixel(beds[x>508+Math.round(12*Math.sin(y/31))?1:0],X,y-138);
  vault.dot(x,y,z)
 }
}
for(let [x,y,w,h] of [[4,183,63,68],[29,141,58,54],[45,121,81,66],[68,103,92,80],[98,73,94,79],[109,98,85,67],[78,113,56,66],[137,147,79,101],[173,135,69,64]])slab(vault,x,y,w,h,shale);
for(let [x,y,w,h] of [[15,150,16,9],[38,131,19,18],[55,99,38,20],[81,61,23,17],[120,41,34,24],[153,98,28,16],[134,69,16,20]])beard(vault,x,y,w,h);
// An eroded shoulder from the forest floor into the broken lintel. No cutout
// of the sky between the two: the west face turns under and meets the path.
vault.poly([9,186,37,124,109,78,170,153,154,177,163,206,157,225,172,260,174,289,31,272,42,239,26,218,31,198],shale[0]);
vault.poly([9,186,37,124,95,93,112,125,69,171,69,207,57,225,64,237,38,264,31,235,22,215,31,196],shale[2]);
vault.poly([60,202,84,172,122,153,106,182,108,199,98,210,104,244,127,280,63,275,50,236],shale[1]);
for(let [x,y,w,h,d] of [[107,268,53,57,1],[74,243,57,54,1],[68,194,63,37,1],[25,213,63,62,0],[32,247,59,51,1],[7,275,83,47,0],[65,281,72,42,0],[119,293,52,42,1],[28,251,25,26,1],[14,275,41,23,0]])
 slab(vault,x,y,w,h,shale,d);
vault.chain([27,185,37,195,53,198,57,206,62,205,64,219,75,228,77,237],shale[0],3);
vault.chain([29,185,39,194,54,197],shale[5]);
for(let [x,y,w,h] of [[16,174,23,15],[27,201,17,8],[28,225,29,17],[49,234,15,9],[13,249,24,8],[83,250,18,8],[155,104,31,18],[193,143,16,9],[239,148,19,10],[310,163,19,8],[395,128,12,8]])
 beard(vault,x,y,w,h);
for(let branch of [[78,121,68,144,72,150,61,170,46,179,39,209,32,215,35,229],[61,169,64,178,60,195,64,201,53,218,56,227,47,244],[48,180,58,184,56,199,44,212],[148,87,146,105,149,123,140,143,139,156,126,170,131,185,133,214],[141,142,154,154,159,175,157,186,164,202]]){
 vault.chain(branch,clay[0],4);vault.chain(branch,clay[3],2);vault.chain(offset(branch.slice(0,-6),-1,0),clay[5]);
}
for(let [x,y,s,d] of [[121,101,1,1],[187,120,1.17,-1],[203,158,.72,1],[313,166,.86,1],[325,173,.41,-1],[514,193,.9,1],[579,174,.75,-1]]){
 function a(arr){return arr.map((v,k)=>k%2?y+v*s:x+d*v*s)}
 for(let r of [[0,0,6,20,3,33,13,40,18,54,16,59,21,67],[4,30,-5,41,-6,52,-13,58,-10,73],[7,36,16,39,21,36,30,49,39,51]]){
  vault.chain(a(r),clay[0],3);vault.chain(a(r.slice(0,-2)),clay[4]);vault.chain(a(r.slice(-4)),clay[1])
 }
}
// A shallow tiled continuation over the map's unbreakable top course.
let cap=new Pix(256,154);
for(let y=0;y<154;y++)for(let x=0;x<256;x++)cap.dot(x,y,pixel(beds[1],x,y-138));
cap.save('Caprock');normal(cap,'Caprock');
vault.save('Vault');normal(vault,'Vault');
// The sloping path uses the same contours and coordinate origin as DBeds.
const bankPath=dir+'Art/Bank.png',old=PNG.sync.read(fs.readFileSync(bankPath));
const path=new Pix(old.width,old.height);old.data.copy(path.im.data);
const slope=[1504,10,1520,10,1610,-8,1698,-28,1795,-28,1844,-24,1916,-28,2112,-28];
for(let x=1504;x<2112;x++){
 let X=x-2104,lip=28-outline(x,slope)+floorEdge(X);
 for(let y=0;y<184;y++){
  if(x>2103||y<lip){path.dot(x,y,[0,0,0,0]);continue}
  let d=y-lip,earth=x>1984+(y>lip+8?Math.round(19*Math.sin(y/23)):0);
  let z=edge(earth?clay:shale,d,X,true,0)||pixel(beds[earth?1:0],X,y+112);
  if(d>=10)z=mix(z.slice(0,3),'1c1c29',Math.min(.84,(d-10)/104)*Math.min(1,Math.max(0,(2050-x)/134)));
  if(x<1560&&y<lip+5&&y>=lip&&d<3&&X%7!==0)z=moss[d?1:3];
  path.dot(x,y,z)
 }
}
path.save('Bank');
let foot=new Pix(256,128);
for(let y=0;y<128;y++)for(let x=0;x<256;x++)
 foot.dot(x,y,mix(pixel(beds[0],x,y+40).slice(0,3),'191722',.74));
foot.save('Footwall');
// Mineral pockets at the entrance. Separate colour planes retain an amber rim under torchlight.
for(let [n,spires] of [[[14,10,-4],[20,17,3],[25,8,5]],[[21,9,-3],[27,6,3]],[[17,12,-2],[23,23,5],[30,12,6]],[[21,6,1],[25,11,4]]].entries()){
 let p=new Pix(50,32);
 slab(p,5,32,35,10,shale);slab(p,24,32,18,7,shale,true);
 for(let [x,h,d] of spires){
  let t=29-h,f=x+d;
  p.poly([x-3,30,f-3,t+3,f,t,f+3,t+2,x+2,30],'386075');
  p.poly([x-2,28,f-3,t+3,f,t,x+1,27],'568f99');
  p.chain([x-2,27,f-3,t+3,f,t,f+3,t+2],'9fc4b4');p.line(f,t+2,x,26,'86b6b2')
 }
 slab(p,11,32,21,5,shale);let key='Quartz'+(n||'');p.save(key);normal(p,key)
}
let rays=new Pix(238,215);
for(let [a,w,c] of [[135,21,'ffdd9840'],[165,6,'fbdda929'],[177,37,'ffce8627'],[227,8,'ffd48e26']])
 for(let y=0;y<206;y++){
  let x=Math.round(a-y*.549);
  rays.box(x,y,w+Math.floor(y/21),1,c.slice(0,6)+[c.slice(6),'19','10','09','04'][~~(y/43)])
 }
rays.save("CaveSun");

// Small environmental vignettes in the middle distance. Each piece grows
// directly from the silhouette in CaveShelf and uses its exact transform.
const workings=new Pix(816,512),springs=new Pix(816,512),grove=new Pix(816,512),seams=new Pix(816,512);
function settled(layer,key){
 // Clip the distant structures to the opening in the rock. They stay behind
 // the near bank. Only the middle ground can carry these distant details.
 for(let y=0;y<H;y++)for(let x=0;x<816;x++){
  let o=(x+y*816)*4;
  if(shelves.im.data[o+3])layer.im.data[o+3]=0
 }
 layer.save(key)
}
const timber=['292432','393038','503e3b','6d5443','886849'];
function joist(x,y,u,v,w=6){
 workings.line(x,y,u,v,timber[0],w+3);workings.line(x,y-1,u,v-1,timber[1],w);
 workings.line(x-1,y-2,u-1,v-2,timber[2],w*.44);
 workings.line(x-2,y-3,u-2,v-3,timber[3])
}
for(let [x,y,h] of [[207,244,108],[294,239,151],[451,235,156],[512,232,113],[621,288,88],[731,287,131]]){
 joist(x+3,y+h,x,y,10);joist(x+17,y+3,x,y+28,5);
 joist(x-20,y,x,y+22,4);joist(x+1,y+8,x+22,y+2,4);
 workings.box(x-5,y+28,12,4,timber[0]);workings.box(x-2,y+29,2,1,timber[4])
}
for(let [x,y,u,v] of [[180,243,303,237],[302,238,334,248],[432,233,585,229],[579,284,775,285]]){
 joist(x,y,u,v,8);joist(x-2,y-5,u+4,v-5,3);
 for(let j=x+11;j<u;j+=17)workings.line(j,y-8+(v-y)*(j-x)/(u-x),j+5,y-9+(v-y)*(j-x)/(u-x),timber[1],3)
}
joist(295,263,210,309);joist(215,253,274,318);joist(409,319,454,243);
joist(615,305,678,353);joist(726,329,657,289);
for(let k of [0,12])joist(258+k,232,278+k,352,3);
for(let k of [0,1,2,3,5,8,9])joist(258+2*k,242+11*k,272+2*k,242+11*k,2);
workings.chain([145,104,199,130,245,146,328,153,364,151,478,122,535,98],timber[0],2);
for(let x of [328,343]){
 workings.line(x,153,x+1,192,timber[1]);
 workings.box(x-1,191,5,8,timber[0]);workings.box(x,193,2,3,timber[3])
}
workings.chain([299,239,324,261,352,271,397,268,435,233],timber[1],2);
settled(workings,'OldRoad');
// Water collecting in the notch of a tilted bed.
const damp=['252435','2b303c','343d45','3c5050','576865','708478','748679'];
for(let [x,y,w,h] of [[195,283,98,46],[230,277,48,52],[451,315,127,78],[649,398,115,54],[67,402,77,54]])slab(springs,x,y,w,h,damp);
springs.poly([186,205,218,213,227,235,253,242,263,261,229,283,211,287,207,306,186,327,176,292],damp[1]);
springs.chain([194,232,219,246,241,249,249,253],damp[3],4);
springs.chain([185,278,216,268,223,255,240,254],damp[0],5);
for(let [x,y,a,w] of [[256,255,356,9],[266,255,357,2],[478,297,367,13],[498,289,357,4],[698,369,416,5]]){
 for(let i=0;i<w;i++){
  let d=i%3;
  springs.line(x+i,y-d,x+i-3,a+12,d?'50686295':'79918888');
  springs.line(x+i,y+9+i*7%17,x+i-2,y+28+i*5%13,'94ada774')
 }
 for(let j=0;j<6;j++)springs.line(x-42+j*6,a+j*2,x+34-j*4,a+j*2,damp[3+j%2])
}
springs.poly([232,352,502,350,480,372,434,400,262,382],damp[1]);
for(let [x,y,w] of [[228,349,287],[256,352,71],[378,351,77],[290,358,69],[312,367,86],[385,374,30],[440,354,36]]){
 springs.line(x,y,x+w,y,damp[3],2);springs.line(x+3,y,x+w*.35,y,damp[4])
}
for(let [x,y,h] of [[187,117,56],[157,141,28],[517,166,61],[541,211,43],[570,232,49]]){
 springs.chain([x,y,x+6,y+6,x+10,y+4,x+12,y+h],damp[2],4);
 springs.line(x+12,y+7,x+13,y+h-2,damp[4])
}
settled(springs,'Rill');
// A petrified shelf garden. The largest caps follow the bank, while the
// oldest colony brackets the eroded pier on the far side of the opening.
for(let [x,y,h,w,d] of [[127,354,71,29,-9],[72,401,50,19,6],[237,345,80,22,18],[217,350,64,21,-2],[285,373,44,11,-9],[381,390,96,40,12],[344,386,52,16,4],[429,392,61,18,-3],[615,363,137,36,25],[667,397,99,22,-7],[703,410,65,16,3],[716,419,39,12,13],[766,438,86,32,-9]]){
 const f=x+d,t=y-h;
 grove.chain([x,y,x+1,y-h*.4,f-3,t+16,f,t],'2a3238',7);
 grove.chain([x-2,y,f-5,t+17,f-2,t],'495058',2);
 grove.poly([f-w,t+2,f-w*.5,t-w*.47,f+3,t-w*.65,f+w*.66,t-w*.39,f+w,t,f+w*.54,t+5,f-3,t+8],w>20?'334e4a':'493e4a');
 grove.chain([f-w,t,f-w*.32,t-w*.51,f+2,t-w*.63,f+w*.65,t-w*.4],'557267',2);
 grove.chain([f-w,t+2,f-w*.4,t+5,f+2,t+7,f+w*.6,t+3,f+w,t],'647a68',2);
 for(let v=-2;v<=2;v++)grove.line(f+v,t+4,f+v*w*.39,t,'7f8569')
}
for(let [x,y,d] of [[178,191,1],[186,202,1],[189,216,1],[134,251,-1],[565,148,1],[561,162,1],[561,172,1]]){
 grove.poly(offset([0,0,20,-5,41,-4,46,1,21,10,0,12],x,y,d),'344b44');
 grove.chain(offset([0,12,21,10,45,2,43,0],x,y,d),'647765',2)
}
for(let [x,d] of [[146,-1],[197,1],[542,-1],[552,1]]){
 let a=offset([0,17,28,80,26,102,42,119,41,153,59,173,54,213],x,0,d);
 grove.chain(a,'2f393d',7);grove.chain(a,'4b574a',2);
 grove.chain(offset([38,119,56,137,63,164,69,173,73,192],x,0,d),'4a5548',2)
}
settled(grove,'OldGrowth');
const slateBlue=['20222e','262838','343449','444761','485474','636b82','728592'];
for(let [x,y,w,h,d] of [[61,400,95,91,1],[236,350,72,68,0],[352,399,164,80,1],[395,394,83,128,0],[577,357,89,62,1],[686,424,84,143,1]])slab(seams,x,y,w,h,slateBlue,d);
for(let [x,y,d] of [[182,182,-1],[188,116,1],[554,244,-1],[553,186,1],[446,292,1],[736,321,-1]]){
 let a=offset([0,0,23,-9,32,-5,48,-12,59,-10,70,0,76,17,52,34,27,40,0,27],x,y,d);
 seams.poly(a,slateBlue[2]);
 seams.chain(offset([0,14,29,16,51,4,70,0],x,y,d),slateBlue[4],3);
 for(let j=0;j<5;j++){
  let u=x+d*(11+j*9),v=y+11-j*2,h=8+j*5%12;
  seams.poly([u,v,u+d*7,v-h,u+d*12,v-h+3,u+d*7,v+2],slateBlue[4]);
  seams.line(u,v,u+d*7,v-h,slateBlue[6])
 }
}
settled(seams,'Lodes');
