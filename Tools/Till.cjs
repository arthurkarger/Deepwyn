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
// Small pile hitting oak. Independent, damped inharmonic impacts.
render('coins',.59,(t,lo,mid,hi)=>{
 let out=0;
 for(const [on,rate,level] of [[0,1940,1],[.056,2360,.7],[.133,1680,.77],[.176,2700,.5],[.258,1970,.42]]){
  let u=t-on;if(u<0)continue;
  out+=level*(Math.exp(-u*26)*(.34*Math.sin(TAU*rate*u)+.17*Math.sin(TAU*rate*1.81*u))
                    +Math.exp(-u*110)*(hi+mid*.8)+Math.exp(-u*64)*Math.sin(1360*u)*.27)
 }
 return out
},.57)
