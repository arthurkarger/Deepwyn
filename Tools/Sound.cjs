// Original sound beds. Phase-locked envelopes and a tail folded into the head avoid clicks.
const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
for(let [name,seconds] of Object.entries({wind:8,foliage:6,birds:8,night:6,lake:7,rain:7,depths:9,gravel:.23,soil:.19})){
 const rate=22050,n=Math.round(rate*seconds),seam=seconds>1?rate/2:0,buf=new Float32Array(n+seam);
 let low=0,mid=0,last=0,tau=Math.PI*2,osc=(f,t)=>Math.sin(tau*f*t);
 for(let i=0;i<buf.length;i++){
  let t=i/rate,a=r()*2-1;low+=(a-low)*.016;mid+=(a-mid)*.16;
  let gust=.57+.21*osc(.27,t)+.12*osc(.58,t),z=0;
  switch(name){
   case 'wind':z=(low*2.2+.1*mid+.013*osc(186,t+.0015*osc(.39,t)))*gust;break;
   case 'foliage':z=(mid-low)*(.23+.17*osc(.55,t)+.048*osc(8.7,t))*(.61+.38*osc(.32,t));break;
   case 'birds':
    for(let [s,f] of [[.5,2010],[.67,2300],[.87,2460],[3.4,1750],[3.61,1960],[6.4,2130],[6.6,2000]]){
     let u=t-s;if(u>0&&u<.15)z+=.18*osc(f+2500*u,u)*Math.sin(21*u)**2}
    break;
   case 'night':z=.055*osc(3150,t)*Math.max(0,osc(5,t))**3*gust+.03*osc(3960,t)*Math.max(0,osc(8,t))**4;break;
   case 'lake':z=.11*mid*(.9+.48*osc(.32,t))+.05*low+.027*osc(470,t+.001*osc(3,t))*Math.max(0,osc(.85,t))**8;break;
   case 'rain':z=.16*(a+mid+low);break;
   case 'depths':z=.54*low+.063*osc(71,t)+.05*osc(72.4,t)+.018*osc(109,t);
    for(let s of [1.2,1.49,5.6,5.88]){let u=t-s;if(u>0)z+=.16*Math.exp(-9*u)*osc(655-75*Math.exp(-72*u),u)}break;
   default: z=(.72*mid+.33*osc(118-200*t,t)+(name==='soil'?.08:.32)*(a-last))*Math.exp(-t*22)*Math.min(t*360,1);
  }
  last=a;buf[i]=z;
 }
 for(let i=0;i<seam;i++)buf[i]=buf[i]*i/seam+buf[n+i]*(1-i/seam);
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',rate,'-ac',1,'-i','-','-c:a','libvorbis','-q:a','1',dir+'Audio/'+name+'.ogg'],{input:Buffer.from(buf.buffer,0,n*4)})
}
