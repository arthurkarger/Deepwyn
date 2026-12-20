const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
const rate=24000;
for(const [k,d,tones,thud,decay] of [
 ['earth',.2,[98,145],.72,25],['strike',.27,[344,733,1097],.92,27],
 ['metal',.35,[791,1660,2024],.6,15],['chime',.58,[1302,1953,2612],.34,8],
 ['crumble',.42,[81,126],.87,14],['gather',.2,[719,1078],.07,18],
 ['kindle',.39,[192,322],.52,10],['satchel',.33,[174,89],.46,13],
 ['shift',.125,[287,541],.36,30],['snap',.6,[392,539,1587],.58,8]
]){
 let data=new Float32Array(Math.ceil(rate*d)),low=0,mid=0,grain=0;
 for(let i=0;i<data.length;i++){
  let t=i/rate,n=r()*2-1;
  low+=(n-low)*.041;mid+=(n-mid)*.38;grain*=.976;
  if(r()<(k==='crumble'?.006:.001))grain=r();
  let v=thud*(mid+low*1.8)*Math.exp(-t*decay);
  for(let j=0;j<tones.length;j++){
   let start=j*(k==='snap'?.094:k==='gather'?.052:.004),a=t-start;
   if(a>0)v+=(.135+.05*(1-thud))*Math.sin(tones[j]*Math.PI*2*a)*Math.exp(-a*(decay+j*2))*Math.min(1,a*620);
  }
  if(['crumble','satchel','kindle','earth'].includes(k))v+=grain*(mid+.7*low)*.76*Math.exp(-t*3);
  data[i]=Math.tanh(v)*.8*Math.min(1,(d-t)*50,t*1000)
 }
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',rate,'-ac','1','-i','-','-c:a','libvorbis','-q:a','3',dir+'Audio/'+k+'.ogg'],{input:Buffer.from(data.buffer)})
}
