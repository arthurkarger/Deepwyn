// Original mono sound effects. The runtime positions and crossfades these by listener distance.
const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
const tau=2*Math.PI,osc=(n,t)=>Math.sin(n*t*tau);
for(let [name,d] of Object.entries({door:1.04,bell:6.7,creak:1.5,fire:5.5,cloth:4.5,timber:.26,cobbles:.21,stream:5,room:5.1})){
 let rate=24000,b=new Float32Array(Math.round(rate*d)),low=0,band=0,tap=0,pitch=0;
 for(let i=0;i<b.length;i++){
  let t=i/rate,n=r()*2-1,v=0;low+=(n-low)*.027;band+=(n-band)*.41;
  if(r()<.00094)tap=r()*.7;
  tap*=.996;
  if(name==='bell'){
   for(let f of [224,446,531,669,892,1195,1393]){
    v+=.121*osc(f,t)*Math.exp(-(f/1280+.36)*t)*(1+.13*osc(2.1,t))
   }
   v*=Math.min(1,t*116)
  }
  if(name==='fire')v=(low*.94+band*.099)*(1+.28*osc(.77,t))+tap*(band*.7+.32*osc(1094,t));
  if(name==='cloth')v=(low+band*.22)*(.54+.37*osc(.9,t)+.18*osc(2.2,t))+.23*band*Math.max(0,osc(1.18,t))**20;
  if(name==='room')v=low*.65+.065*osc(78,t)+.028*osc(154,t)*(.5+.5*osc(.2,t));
  if(name==='stream')v=(low*.92+.16*band)*(.88+.12*osc(.6,t))+.035*osc(850+8*osc(17,t),t)*Math.max(0,osc(2,t))**4;
  if(name==='creak'||name==='door'){
   let k=t/d;pitch+=(245+60*Math.sin(t*7)+9*osc(11,t)+8*n)/rate;
   v=(.13*osc(1,pitch)+.081*osc(2,pitch)+band*.12)*Math.sin(k*Math.PI)**2*(.74+.35*osc(23,t));
   if(name==='door')for(let z of [.04,.76,.83])if(t>z)v+=(.8*band+.36*osc(141,t-z)+.23*osc(96,t-z))*Math.exp(-37*(t-z))
  }
  if(name==='timber'||name==='cobbles'){
   let wood=name==='timber';
   v=(band*(wood?.41:.76)+.32*osc(wood?126:185,t)+.22*osc(wood?218:460,t))*Math.exp(-t*(wood?24:36));
   if(!wood&&t>.048)v+=.25*band*Math.exp(-43*(t-.048))
  }
  b[i]=v*Math.min(1,t*(d<1?850:80),(d-t)*14)
 }
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',rate,'-ac','1','-i','-','-c:a','libvorbis','-q:a','2',dir+'Audio/'+name+'.ogg'],{input:Buffer.from(b.buffer)})
}
