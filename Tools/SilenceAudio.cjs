// Source synthesis. Keep transients short and give the four beds different loop lengths.
const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
const rate=24000,TAU=2*Math.PI;
function render(name,len,fn,level){
 let d=new Float32Array(Math.round(rate*len)),lo=0,hi=0,mid=0,peak=.001;
 for(let i=0;i<d.length;i++){
  let t=i/rate,z=r()*2-1;
  lo+=.024*(z-lo);mid+=.18*(z-mid);hi+=.68*(z-hi);
  let f=fn(t,lo,mid,hi)*Math.min(1,t*900,(len-t)*80);
  d[i]=f;peak=Math.max(peak,Math.abs(f))
 }
 for(let i=0;i<d.length;i++)d[i]*=level/peak;
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',rate,'-ac','1','-i','-','-c:a','libvorbis','-q:a','4',dir+'Audio/'+name+'.ogg'],{input:Buffer.from(d.buffer)})
}
const tone=(f,t)=>Math.sin(TAU*f*t),bell=(f,t,decay)=>t<0?0:(tone(f,t)+.41*tone(f*1.42,t)+.19*tone(f*2.83,t))*Math.exp(-t*decay)*Math.min(1,220*t);
render('swipe',.26,(t,l,m,h)=>((m-l)+.34*(h-m)+.1*tone(950-1480*t,t))*Math.exp(-((t-.067)**2)*330),.8);
render('straw',.39,(t,l,m,h)=>.95*bell(149,t,27)+.24*bell(537,t,34)+1.7*h*Math.exp(-t*36)+1.1*l*Math.exp(-t*9)+.31*bell(234,t-.042,22),.91);
for(let [j,f] of [105,203,133,157,120,93].entries()){
 const len=[.106,.091,.13,.105,.128,.145][j],a=[6,4,8,6,5,4][j],g=[14,9,10,12,13,17][j];
 render('voice'+j,len,(t,l,m,h)=>{
  let u=t/len,x=f*t*(1+.08*Math.sin(u*3)+.07*u*(j%2?1:-1));
  let throat=tone(1,x)+tone(2,x)*.54+tone(3,x)*.27;
  return (throat+.45*tone(a,x)+.16*tone(g,x)+m*.19)*Math.sin(u*Math.PI)**1.2
 },.68);
}
function bed(name,len,fn){
 render(name,len,(t,l,m,h)=>fn(t,l,m,h)*Math.min(1,t*3,(len-t)*3),.59)
}
bed('shoring',9.75,(t,l,m)=>{
 let v=.57*l;
 for(let s of [1,1.27,1.46,4.9,7.4,7.46]){let x=t-s;if(x>=0)v+=.24*bell(107+4*Math.sin(x*46),x,9)+.09*bell(269,x,12)+m*Math.exp(-28*x)}
 return v
});
bed('rill',7.5,(t,l,m,h)=>{
 let x=t%1.5;
 return (l+.24*(m-l)+.071*h)*(.85+.15*tone(.4,t))+.034*bell(750+85*Math.sin(x*7),x,14)+.04*bell(582,x-.11,14)
});
bed('mycelium',8.6,(t,l,m)=>l+.068*tone(95,t)*tone(.35,t)+.16*bell(268,t-4.2,4)+.09*bell(232,t-4.39,3)+m*.18*Math.max(0,tone(.6,t)));
bed('quartz',10.5,(t,l)=>l+.055*tone(271,t)*tone(.24,t)+.14*bell(872,t-1.6,2)+.093*bell(1241,t-1.84,2.4)+.078*bell(1161,t-7.4,2));
render('links',2.3,t=>[0,.07,.21,.29,.68,1.23].reduce((v,s,j)=>v+bell(760+31*j,t-s,6)/(j+1)**.55,0),.75);
render('whistle',3.4,(t,l)=>(l+.099*tone(284+3*tone(.51,t),t)+.068*tone(143,t))*Math.sin(Math.PI*t/3.4)**2,.54);
