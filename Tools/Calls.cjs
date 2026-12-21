// Six dry, mono cues per voice. The existing soundscape supplies distance and pan.
const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
const {sin,cos,exp,PI,min,max,abs}=Math,rate=24000;
const wave=t=>sin(2*PI*t);
function ring(t,f,q){return t<0?0:wave(t*f)*exp(-q*t)*min(t*500,1)}
const roots=[280,1380,112,373,139,87,125,69,411,61];
for(let species=0;species<10;species++)for(let event=0;event<6;event++){
 let f=roots[species],length=[.21,.47,.35,.25,.29,.64][event]*(species===9?1.28:1);
 let data=new Float32Array(Math.ceil(rate*length)),lo=0,mid=0,z=0,phase=0,peak=.001;
 for(let i=0;i<data.length;i++){
  const t=i/rate,u=t/length,n=r()*2-1;
  lo+=.033*(n-lo);mid+=.2*(n-mid);z+=.006*(n-z);
  let pitch=[.64,.9+u*.63,.9+sin(PI*u)*.55,.6,1.55-u,.98-u*.6][event];
  phase+=pitch*f*(1+.08*wave(t*18))/rate;
  let breath=sin(PI*u)**.75,flutter=.63+.37*wave(t*(species===4?22:9));
  let rasp=(wave(phase)+.36*wave(phase*2.05)+.29*wave(phase*3.07)+mid*.6);
  let body=ring(t,88+species*5,26)+mid*2*exp(-35*t);
  let voice=0;
  switch(species){
   case 0:voice=.5*ring(t,370-360*t,16)+ring(t-.058,183+450*t,22)+.65*wave(phase*1.3)*flutter;break;
   case 1:voice=event===0?2*(mid-lo)*flutter:wave(phase*1.5)*(.52+.48*wave(18*t))**4+.25*(n-mid);break;
   case 2:voice=rasp*.36+lo*3+ring(t-.031,546,13)+.5*ring(t-.07,789,11);break;
   case 3:for(let a=0;a<4;a++)voice+=ring(t-a*.042,552+109*a,54)+.6*ring(t-a*.042,1362,72);
    voice+=.26*mid+.17*wave(phase);break;
   case 4:voice=rasp*flutter+.39*wave(phase*3.03)*flutter+lo;break;
   case 5:voice=.54*rasp+3.7*lo+1.1*mid*flutter+.2*wave(phase*4.2);break;
   case 6:voice=.34*rasp+(n*.21+mid)*flutter+.11*wave(phase*5.06);break;
   case 7:voice=rasp*.65+z*6+mid*.7+wave(phase*.51)*.3;break;
   case 8:voice=.47*wave(phase)+.34*ring(t,915,7)+.42*ring(t-.047,1312,8)+mid*.54;break;
   case 9:voice=rasp+.6*wave(phase*.72)+z*6+ring(t-.029,543,11)+.4*ring(t-.12,804,7);break
  }
  let v=[body*.74+voice*breath*.47,voice*breath,voice*breath*.64+(mid-lo)*exp(-((u-.48)**2)*33)*2,
   body+voice*exp(-t*16)*.54+n*exp(-55*t),voice*(1-u)+body*.49,
   voice*breath*.95+lo*1.7*(1-u)+body*.34][event];
  v*=min(1,t*800,(length-t)*54);peak=max(peak,abs(v));data[i]=v
 }
 for(let i=0;i<data.length;i++)data[i]*=.8/peak;
 execFileSync('ffmpeg',['-loglevel','error','-y','-f','f32le','-ar',rate,'-ac',1,'-i','-','-c:a','libvorbis','-q:a',3,dir+'Audio/den'+species+'_'+event+'.ogg'],{input:Buffer.from(data.buffer)})
}
