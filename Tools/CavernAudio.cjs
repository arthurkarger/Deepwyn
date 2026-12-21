const {dir,r}=require('./Pixels.cjs'),{execFileSync}=require('child_process');
const rate=24000;
for(const [name,length,partials,pulses] of [
 ['seep',1.35,[697,1048,1690],[0,.31,.76]],
 ['slip',1.65,[76,144,267],[0,.062,.13,.18,.26,.48,.57,.78,1.06]],
 ['fissure',.23,[130,281,411],[0,.02,.074]],
 ['coke',.28,[108,194,272],[0,.036,.067]],
 ['cupric',.45,[377,910,1358],[0,.023]],
 ['golden',.6,[513,765,1020],[0,.02]],
 ['tinkle',.48,[1461,1772,2178],[0,.052,.113,.184,.265]],
 ['draft',7,[64,110,162],[0]]
]){
 let drop=name==='seep',wind=name==='draft',debris=['coke','slip','fissure'].includes(name);
 let data=new Float32Array(rate*length);
 for(let [j,start] of pulses.entries()){
  let pitch=.89+r()*.22,gain=.67/(1+j*.4),low=0,hi=0;
  for(let i=Math.floor(rate*start);i<data.length;i++){
   let t=i/rate-start,noise=2*r()-1;
   low+=.035*(noise-low);hi+=.43*(noise-hi);
   let a=wind?2*low:(debris?1.4:.26)*(hi-low*.7);
   for(let [k,f] of partials.entries()){
    let q=drop?t+.017*Math.exp(-t*36):t;
    a+=Math.sin(q*2*Math.PI*f*pitch)*Math.exp(-t*(wind?.1:drop?8:17)*(1+.67*k))*(wind?.018:debris?.09:.235)
   }
   data[i]+=a*gain*(wind?Math.sin(t*Math.PI/length)**2:Math.exp(-t*(drop?17:debris?31:11)))*Math.min(1,Math.max(0,t*960),(length-i/rate)*65)
  }
 }
 execFileSync('ffmpeg',['-v','error','-y','-f','f32le','-ar',rate,'-ac','1','-i','-','-c:a','libvorbis','-q:a','3',dir+'Audio/'+name+'.ogg'],{input:Buffer.from(data.buffer)})
}
