const {Pix,dir}=require('./Pixels.cjs');
// Hip lift, lean, near knee/ankle, far knee/ankle, near/far wrists, hair, shoulder strap.
// One cycle spans 32 px walking or 48 px running, indexed by ground travel.
const walk=[
 [0,0, 3,7,5,0, -2,6,-4,1, -4,11,5,12,0,0],
 [-1,0, 3,6,3,0,-3,6,-5,2,-3,11,4,11,1,0],
 [0,0, 2,7,1,0,0,7,-4,4, -1,10,2,10,0,1],
 [1,0, 0,7,-1,0,3,8,0,4, 2,10,-1,11,-1,0],
 [1,0,-2,7,-3,0,4,8,4,3, 4,11,-3,11,-1,-1]
],run=[
 [0,2,5,8,7,0,-3,7,-7,3,-5,13,8,15,-1,1],
 [-2,2,4,5,3,0,-3,6,-8,5,-4,12,7,14,0,0],
 [-1,2,2,6,-1,0,1,7,-5,7,0,10,4,11,1,1],
 [1,2,0,7,-5,1,5,10,0,6,4,11,-1,11,0,0],
 [2,2,-2,8,-8,3,6,11,5,5,8,14,-4,13,-1,-1],
 [2,2,-3,8,-9,4,6,11,8,3,9,16,-5,14,-1,-1]
];
function cycle(a){return [...a,...a.map(([h,x,a,b,c,d,e,f,g,i,j,k,l,m,n,o])=>[h,x,e,f,g,i,a,b,c,d,l,m,j,k,n,o])]}
const idle=[0,0,1,6,2,0,-2,6,-2,0,0,10,3,11,0,0];
const clips={
idle:Array.from({length:8},(_,i)=>{let a=idle.slice();a[12]=i===4?-1:0;a[13]=i>=3&&i<=5?1:0;a[9]+=a[13];return a}),
walk:cycle(walk),run:cycle(run),
jump:[[-2,2,4,5,4,0,-1,5,-4,0,-3,11,6,13,1,0],[1,1,4,9,3,3,-1,6,-5,1,-5,13,6,17,0,-1],[2,1,5,11,3,5,-2,7,-5,2,-6,15,6,21,1,-1],[1,0,5,10,4,4,-2,6,-5,2,-6,16,7,20,1,0]],
fall:[[1,0,4,8,4,2,-2,6,-4,1,-6,17,7,18,-1,1],[1,0,3,7,4,1,-2,7,-4,2,-6,18,7,17,-2,1],[1,0,3,7,4,1,-2,6,-4,2,-6,19,6,17,-1,1]],
land:[[0,1,3,6,4,0,-1,6,-3,0,-4,12,6,12,-1,1],[-3,3,4,4,4,0,0,4,-3,0,0,7,7,7,0,1],[-2,2,4,5,3,0,0,5,-3,0,0,8,6,9,1,-1],idle],
turn:[[0,-1,1,6,3,0,-2,6,-3,0,-3,11,4,11,0,0],[-1,0,2,6,3,0,-2,6,-3,0,-4,10,4,10,1,0],[-1,1,2,5,3,0,-2,6,-3,0,-3,11,4,11,1,0],idle]};
// Five directed swings. The fourth zero-based frame is contact.
let swings=new Pix(8*80,5*64);
let tools=[];
for(let dir=0;dir<5;dir++){
 let angle=[0,90,-90,45,-45][dir],poses=[],data=[];
 for(let step=0;step<8;step++){
  // Key the shoulders, planted boot, lifted heel and grips separately.
  const high=dir===1||dir===3,low=dir===2||dir===4;
  const arc=[
    [78,112,132,64,0,-9,12,49],
    [90,135,169,144,90,81,87,65],
    [55,84,98,12,-90,-98,-63,18],
    [71,115,147,104,45,36,42,60],
    [64,94,110,32,-45,-56,-24,29]
  ][dir];
  const a=arc[step]*Math.PI/180,dx=Math.cos(a),dy=Math.sin(a);
  const lean=[0,-2,-3,1,high?1:low?4:3,low?4:2,1,0][step];
  const h=(high?[0,-1,-2,1,2,1,0,-1]:low?[0,1,2,-1,-4,-4,-2,-1]:[0,-1,1,1,-1,-2,-1,0])[step];
  const px=Math.round(lean+3+dx*4),py=Math.round(16+h+dy*5);
  const knee=[2,1,2,4,5,5,4,2][step],heel=[0,0,0,1,2,2,1,0][step];
  poses.push([h,lean,knee,6+Math.min(0,h),5,0,-3+heel,6+heel,-4,heel,px,py,px+dx*4,py+dy*4,
    [0,-1,-1,0,1,1,-1,0][step],[0,1,0,-1,-1,1,1,0][step]]);
  data.push([px,py,dx,dy])
 }
 clips['mine'+dir]=poses;tools.push(data)
}
function tool(p,[x,y,u,v]){
 function pt(a,b){return [40+x+u*a-v*b,47-y-v*a-u*b]}
 function l(a,b,c,d,col,w=1){p.line(...pt(a,b),...pt(c,d),col,w)}
 l(-4,0,17,0,'1a1427',3);l(-4,0,17,0,'ab643a',2);l(1,1,16,1,'e6a055');
 for(let sign of [-1,1]){
  l(16,0,15,sign*5,'191629',4);l(15,sign*5,12,sign*9,'171624',2);
  l(16,0,15,sign*5,'8292a8',2);l(15,sign*5,12,sign*9,'96b4c5');
  l(17,0,16,sign*5,'fee5b4')
 }
 l(15,0,17,0,'8e4a29',3);l(15,1,17,1,'ffb656');l(0,0,1,0,'ef9658',2)
}
const steel=process.argv.includes("--steel")?require("./Steel.cjs"):null;
const blade=require("./Blade.cjs");blade.register(clips);
let trim=new Pix(32*12,32*7);
let sheet=new Pix(32*12,32*7),meta=[];
for(let [row,[name,frames]] of Object.entries(Object.entries(clips))){
 const action=row>=7;
 if(!action)meta.push({name,row:+row,count:frames.length,fps:[5,13,20,14,9,22,26][row]});
 frames.forEach((pose,n)=>{
 const [h,x,a,b,c,d,e,f,g,i,j,k,l,m,hair,bag]=pose;
 function figure([h,x,a,b,c,d,e,f,g,i,j,k,l,m,hair,bag]){
 let p=new Pix(32,32),B=(a,b,w,h,c)=>p.box(16+a,32-b-h,w,h,c),L=(a,b,c,d,f,w=1)=>p.line(16+a,31-b,16+c,31-d,f,w);
 let ink='242037',pants='39344a',leather='67382c',gold='d8964f',lit='ffdf9b',skin='e69458',shade='a95835';
 let hip=12+h,y=hip+7+(name==='idle'&&bag?1:0);
 function leg(a,b,c,d,near){L(0,hip,a,b,ink,3);L(a,b,c,d+1,ink,2);if(near){L(1,hip,a+1,b,'565166');L(0,hip,a,b,pants)}
 L(c,d+1,(c+a)/2,d+4,near?leather:'442937',2);B(c-1,d+4,3,1,near?'ac6540':leather);B(c-1,d,4,1,ink);B(c,d+1,3,1,near?'975239':leather);if(near)B(c+2,d+1,1,1,gold)}
 leg(e,f,g,i,false);leg(a,b,c,d,true);
 function arm(u,v,near){let z=Math.round((x+u)*.5)+(v>12?(u>x?-1:0):0),t=(action?Math.round((y+v)/2)-2:Math.max(y-4,v-2));L(x,y-1,z,t,near?'d9a966':'90513a',3);L(z,t,u,v,near?'c17749':shade,2);L(x+1,y,z+1,t,near?lit:'bd8654');B(z-1,t,3,1,near?'f5c985':'985e42');B(u,v,2,2,near?skin:shade)}
 arm(l,m,false);
 L(0,hip+2,x,y-2,'704338',6);L(1,hip+2,x+1,y-1,'d79d59',5);L(2,hip+1,x+2,y,lit,2);B(-3,hip,7,2,'edb86b');B(-3,hip+2,7,1,leather);B(2,hip+2,1,1,'ffcb63');
 let t=x-6,s=y-7+bag;B(t,s,5,7,ink);B(t-1,s+1,5,5,leather);B(t,s+2,3,4,'a96035');B(t-1,s+5,5,2,'bb713b');B(t,s+6,4,1,gold);B(t+1,s+4,1,2,lit);L(x-2,y,x+2,hip+2,leather);
 arm(j,k,true);B(x-2,y,5,2,'994027');B(x,y+1,4,1,'f07936');L(x-1,y+1,x-5,y+hair,'c54526');
 let front=name==='turn'&&n===1;
 B(x-2,y+2,6,5,'713828');B(x,y+2,4,4,skin);B(x+1,y+2,2,1,lit);B(x+3,y+3,front?1:2,1,'ffc47d');B(x+2,y+4,1,1,ink);
 if(front)B(x-1,y+4,2,1,ink);
 B(x-3,y+4,4,4,'492331');B(x-2,y+6,6,3,'703428');B(x-1,y+9,3,1,'90432a');B(x-4,y+6+hair,3,1,'542735');B(x-3,y+3,2,2,'512a2e');B(x+1,y+5,1,2,'72332a');B(x+3,y+6,2,1,'ac4f28');B(x-1,y+8,5,1,'b4572b');B(x+1,y+8,2,1,'ffb74e');B(x-3,y+7,3,1,'9c4627');B(x-1,y+4,1,1,skin);
 return p;
 }
 let p=figure(pose),y=19+h+(name==='idle'&&bag?1:0),s=y-7+bag,t=x-6;
 const B=(a,b,w,h,c)=>p.box(16+a,32-b-h,w,h,c);
 if(steel){steel.frame(+row,n,pose,y,figure,tools,blade);return;}
 if(row>=12){blade.paint(p,row-12,n);return;}
 if(action){swings.paste(p,n*80+24,(row-7)*64+16);let z=new Pix(80,64);if(n!==4)tool(z,tools[row-7][n]);swings.paste(z,n*80,(row-7)*64);return;}
 sheet.paste(p,n*32,row*32)
 // Separate embroidery and hardware pass, leaving the original silhouette intact.
 p=new Pix(32,32);
 B(t-1,s+5,1,1,'f0ab5d');B(t,s+2,2,1,'97452b');B(t+1,s+4,1,1,'eeba63');
 B(x+1,y+1,2,1,'f7994e');B(x-2,y+6,2,1,'803526');
 B(x-1,y+7,1,1,'d46d33');B(x,y+4,1,1,'eaa76b');
 B(1,hip,1,1,'cc8448');B(3,hip+2,1,1,'ce8e46');B(c,d+2,1,1,'d18a51');
 trim.paste(p,n*32,row*32)
 }) }
if(steel)steel.save();else{
swings.save('DSwing');trim.save('TTrim');sheet.save('Explorer');module.exports=meta;
blade.save();
}
