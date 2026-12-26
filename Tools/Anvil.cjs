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
// Short non-musical transients, filtered steel swipes and a damped bowstring.
for(const [id,d,s] of [['knife',.14,1],['chop',.32,.2],['thrust',.23,.7]])
 render(id,d,(t,lo,mid,hi)=>Math.sin(t*Math.PI/d)**2*((1-s)*lo*4+mid+s*(hi-mid)*.42+Math.sin((300+s*700)*t*(4-6*t))*.05),.58);
render('anvil',.53,(t,l,m,h)=>Math.exp(-t*78)*(m+h)+Math.exp(-t*9)*(.34*Math.sin(12931*t)+.17*Math.sin(25757*t)+.26*Math.sin(6795*t)),.55);
render('string',.23,(t,l,m,h)=>Math.exp(-t*16)*(.41*Math.sin((2740-3200*t)*t)+.22*Math.sin(5200*t)+.76*m)+h*Math.exp(-t*77),.53)
