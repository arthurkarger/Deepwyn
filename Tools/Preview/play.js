// Offline browser companion. The map, poses, pigment ramps and sounds come from the Unity project.
const $=id=>document.getElementById(id),screenCanvas=document.querySelector('canvas'),out=screenCanvas.getContext('2d',{alpha:false});
const frame=document.createElement('canvas'),c=frame.getContext('2d',{alpha:true,willReadFrequently:true});
const {max,min,abs,sin,cos,PI,floor,round,sign,exp}=Math, clamp=(a,l=0,h=1)=>max(l,min(h,a)),lerp=(a,b,t)=>a+(b-a)*t,mod=(x,n)=>(x%n+n)%n;
const img={},keys=new Set(),moving=new Map(),sounds={};
let W,H,age=0,hour=.677,day=1,rain=0,storm=-1,quality=2,camX=284,camY=48,look=0,analog=0,stick=null,anchor,started=false,muted=false;
let hero={x:286,y:0,vx:0,vy:0,grounded:true,grace:.105,queue:0,land:0,turn:0,face:1,stride:0,mode:0,age:0,frame:0,step:-1};
let fixed=false,last=0,acc=0;
const resize=()=>{
 H=288;W=round(clamp(innerWidth/innerHeight,1.04,2.42)*H*.5)*2;
 frame.width=screenCanvas.width=W;frame.height=screenCanvas.height=H;
 let scale=min(innerWidth/W,innerHeight/H);
 screenCanvas.style.width=(W*scale)+'px';screenCanvas.style.height=(H*scale)+'px';out.imageSmoothingEnabled=c.imageSmoothingEnabled=false
};
addEventListener('resize',resize);resize();
for(let [id,url] of Object.entries(audio)){let a=sounds[id]=new Audio(url);a.loop=!['gravel','soil'].includes(id);a.volume=0}
function startSound(){
 if(started)return;started=true;
 for(let a of Object.values(sounds))if(a.loop)a.play().catch(()=>{});
}
function audioMix(){
 if(!started)return;const sky=clamp((1680-hero.x)/210),forest=clamp(1-abs(hero.x-1150)/430),lake=clamp(1-abs(hero.x-675)/610),dry=sky*(1-rain*.77);
 let levels={wind:sky*.25,foliage:dry*(.15+forest*.4),birds:dry*day*.28,night:dry*(1-day)*.38,lake:lake*.54+.12*(1-sky),rain:rain*(.1+.33*sky),depths:(1-sky)*.59};
 for(let [id,gain] of Object.entries(levels)){let s=sounds[id];s.volume=muted?0:lerp(s.volume,gain,.06)}
}
function stepSound(){
 if(!started||muted)return;
 let a=hero.x>1450?sounds.gravel:sounds.soil;
 a.currentTime=0;a.volume=.36;a.playbackRate=.94+.14*Math.random();a.play().catch(()=>{})
}
const nextTime=()=>hour=mod(hour+.125,1),weather=()=>storm=(storm===1||storm<0&&rain>.2)?0:1;
$('time').onclick=nextTime;$('rain').onclick=weather;
$('sound').onclick=()=>{muted=!muted;$('sound').style.opacity=muted?.4:1;if(!muted)startSound()};
$('full').onclick=()=>{if(document.fullscreenElement)document.exitFullscreen();else document.documentElement.requestFullscreen?.().then(()=>screen.orientation.lock?.('landscape')).catch(()=>{})};
const active=k=>Array.from(moving.values()).includes(k);
addEventListener('keydown',e=>{
 if(e.code==='Space')e.preventDefault();if(e.repeat)return;startSound();keys.add(e.code);
 if(e.code==='Space')hero.queue=.135;if(e.code==='KeyR')weather();if(e.code==='KeyT')nextTime();
 if(/^Digit[1-4]$/.test(e.code))quality=+e.code.slice(-1)-1;
});
addEventListener('keyup',e=>keys.delete(e.code));
function move(e){
 if(stick!==e.pointerId)return;
 let dx=e.clientX-anchor.x,dy=e.clientY-anchor.y,len=Math.hypot(dx,dy),r=min(innerWidth,innerHeight)*.08;
 analog=sign(dx)*clamp((abs(dx)/r-.12)/.88);
 let k=min(1,r/max(.01,len));$('knob').style.transform='translate('+dx*k+'px,'+dy*k+'px)';
}
addEventListener('pointerdown',e=>{
 startSound();if(e.target.closest('button'))return;
 const x=e.clientX,y=e.clientY;
 if(x<innerWidth*.53&&stick==null){
  stick=e.pointerId;anchor={x,y};
  Object.assign($('move').style,{left:x+'px',top:y+'px',transform:'translate(-50%,-50%)'});move(e)
 }else for(let k of ['leap','sprint']){
  let b=$(k).getBoundingClientRect();
  if(b.width>0&&Math.hypot(x-b.x-b.width/2,y-b.y-b.width/2)<b.width*.68){
   moving.set(e.pointerId,k);if(k==='leap')hero.queue=.135;$(k).style.background='#fbdf964f';break;
  }
 }
});
function up(e){
 if(e.pointerId===stick){analog=0;stick=null;$('move').removeAttribute('style');$('knob').removeAttribute('style')}
 let k=moving.get(e.pointerId);if(k){moving.delete(e.pointerId);$(k).removeAttribute('style')}
}
addEventListener('pointermove',move);addEventListener('pointerup',up);addEventListener('pointercancel',up);
addEventListener('blur',()=>{keys.clear();for(let pointerId of [...moving.keys(),stick])up({pointerId})});
function ground(x){
 let prev=map.ground[0];for(let p of map.ground){if(p.x>x)return lerp(prev.y,p.y,(x-prev.x)/(p.x-prev.x));prev=p}return prev.y;
}
const seen=new Set();
function tick(dt){
 age+=dt;hour=mod(hour+dt/240,1);rain+=clamp((storm<0?clamp((sin(age*.048-1.55)-.45)*2):storm)-rain,-dt*.38,dt*.38);
 const p=hero,axis=analog||(+keys.has('KeyD')-keys.has('KeyA')),run=active('sprint')||keys.has('ShiftLeft')||keys.has('ShiftRight'),held=active('leap')||keys.has('Space');
 let accel=16*(axis?28:35)*(p.grounded?1:.58),target=axis*(run?101.6:52);
 p.vx+=clamp(target-p.vx,-dt*accel,dt*accel);
 if(p.grounded)p.grace=.105;else p.grace-=dt;
 if(p.grace>0&&p.queue>0){p.grounded=false;p.grace=p.queue=p.land=0;p.vy=188.8}
 p.queue-=dt;p.land-=dt;p.turn-=dt;
 let ox=p.x;p.x=clamp(p.x+p.vx*dt,9,2103);
 if(p.x===ox)p.vx=0;
 let y=ground(p.x);
 if(!p.grounded){
  p.vy-=dt*400*(p.vy<0?1.38:held?1:2.5);p.y+=p.vy*dt;
  if(p.y<=y&&p.vy<=0){p.grounded=true;p.vy=0;p.land=.145}
 }
 if(p.grounded)p.y=y;
 if(p.face*axis<0){p.face*=-1;p.turn=.135}
 let mode=!p.grounded?(p.vy>0?3:4):p.land>0?5:p.turn>0?6:abs(p.vx)<2.72?0:abs(p.vx)>68?2:1;
 if(p.mode!==mode){p.age=0;p.step=-1;p.mode=mode}p.age+=dt;
 const clip=map.clips[mode];seen.add(clip.name);
 if(mode===1||mode===2){
  p.stride=mod(p.stride+abs(p.x-ox)/(mode===1?32:48),1);p.frame=floor(p.stride*clip.count);
  let step=floor(2*p.stride);if(step!==p.step){stepSound();p.step=step}
 }else p.frame=mode===0||mode===4?floor(p.age*clip.fps)%clip.count:min(clip.count-1,floor(p.age*clip.fps));
 look=lerp(look,p.vx*.375,1-exp(-dt*3.8));let x=p.x+look;
 camX=clamp(lerp(camX,x-clamp(x-camX,-19,19),1-exp(-dt*5.7)),W/2,2112-W/2);
 camY=lerp(camY,y+48+max(0,p.y-y-27)*.2,1-exp(-dt*3.2))
}
const ramps=[
 '0c112d 302146 85587d 508cb3 417fb2 805879 2d2853 0c112d',
 '385486 a47485 ffba78 ffe6b0 ffe5ad ff9746 bc5e69 385486',
 '5166a4 73689e ffa77b fff2cd fffada ffb46b 8c6b9c 5166a4',
 '112744 272345 774758 335966 235365 63364c 322643 112744'
].map(a=>a.split(' ').map(x=>x.match(/../g).map(y=>parseInt(y,16))));
const mix=(a,b,t)=>a.map((v,i)=>round(lerp(v,b[i],clamp(t)))),css=a=>'rgb('+a.join(',')+')';
function ramp(k){
 let hours=[0,.21,.267,.39,.57,.72,.8,1],i=hours.findIndex(x=>x>hour);return mix(ramps[k][i-1],ramps[k][i],(hour-hours[i-1])/(hours[i]-hours[i-1]))
}
function sprite(id,x,y,alpha=1,flip=false,bend=0){
 const s=img[id],w=s.width,h=s.height;
 if(x+w/2<0||x-w/2>W||alpha<=0)return;
 x=round(x);y=round(y);c.globalAlpha=clamp(alpha);
 if(flip)c.setTransform(-1,0,0,1,x*2,0);
 if(bend&&quality>0){
  for(let j=0;j<h;j+=6){let len=min(6,h-j),shift=round(bend*clamp(1-j/h*1.6)*sin(age*1.7+j*.085+(x+round(camX))*.008));c.drawImage(s,0,j,w,len,x-w/2+shift,y-h+j,w,len)}
 }else c.drawImage(s,x-floor(w/2),y-h);
 if(flip)c.resetTransform();c.globalAlpha=1;
}
function glow(x,y,r,rgb,a){
 if(x+r<0||x-r>W||a<=0)return;
 let gr=c.createRadialGradient(x,y,0,x,y,r);gr.addColorStop(0,'rgba('+rgb+','+a+')');gr.addColorStop(.42,'rgba('+rgb+','+a*.36+')');gr.addColorStop(1,'rgba('+rgb+',0)');
 c.fillStyle=gr;c.fillRect(x-r,y-r,r*2,r*2)
}
const background=document.createElement("canvas"),bg=background.getContext("2d");
function draw(){
 const cx=round(camX),cy=round(camY),left=cx-W/2,base=H/2+cy;
 const angle=(hour-.25)*2*PI,alt=sin(angle),xx=-cos(angle)*W*.325;
 day=clamp(alt*1.46+.36);let dull=[72,87,115],top=mix(ramp(0),dull,rain*.54),low=mix(ramp(1),dull,rain*.57),light=mix(ramp(2),[125,146,179],rain*.55),lake=ramp(3);
 let wind=.92+.43*sin(age*.49)+rain*.63;
 c.clearRect(0,0,W,H);
 for(let y=0;y<H;y+=3){c.fillStyle=css(mix(top,low,y/(H*.7)));c.fillRect(0,y,W,3)}
 sprite('Stars',W*.5,232,(1-day)*(1-rain));
 let u=W*.5+(alt>0?xx:-xx),v=H*(.67-abs(alt)*.53);
 glow(u,v,93,alt>0?'255,207,93':'129,185,255',.75*(1-rain));sprite(alt>0?'Sun':'Moon',u,v+13,(1-rain)*clamp(abs(alt)*12));
 for(let i=0;i<6;i++)sprite('Cloud'+i%3,W*.5+mod(i*190+age*(1+i*.12)-cx*.06,1140)-570,H*(.49-i%3*.11),.18+day*.39);
 if(background.width!==W){background.width=W;background.height=H}
 bg.drawImage(frame,0,0);c.clearRect(0,0,W,H);
 const emissive=[];
 let lastOrder=-120;
 for(let e of map.layers){
  if(lastOrder< -65&&e.order>=-65||lastOrder< -51&&e.order>=-51){
   let k=lastOrder< -65?.36:.67;
   for(let i=0;i<3;i++)sprite('Mist',W*.5+mod(i*355+age*3*k-cx*k,1065)-532,base-(k===.36?22:3),.56+rain*.24);
  }
  lastOrder=e.order;
  let x=e.x-left+(cx-256)*(1-e.depth),y=base-e.y;
  if(e.id==='Bank'){
   for(let px=-mod(left,16);px<W;px+=16){
    for(let py=base-round(ground(left+px+8))+9;py<H;py+=16){
     sprite('Strata'+(1+((floor((px+left)/16)+floor(py/16))%2)),px+8,py+16)
    }
   }
  }
  if(e.kind==='glow'){emissive.push(e);continue}
  sprite(e.id,x,y,e.kind==='mid'?.73:e.kind==='ridge'?.65:e.kind==='distance'?.81:1,e.flip,e.kind==='wind'?wind:0)
 }

 sprite('Mist',1830-left+sin(age*.1)*80,base+19,.39);
 sprite('Shadow',hero.x-left,base-ground(hero.x)+3);
 // Preserve depth alpha when tinting transparent foliage.
 let tone=c.getImageData(0,0,W,H),pix=tone.data;
 for(let i=0;i<pix.length;i+=4){
  if(!pix[i+3])continue;
  let cave=clamp((left+(i/4)%W-1505)/148);
  pix[i]*=lerp(light[0]/255,.67,cave);
  pix[i+1]*=lerp(light[1]/255,.79,cave);
  pix[i+2]*=lerp(light[2]/255,.99,cave)
 }
 c.putImageData(tone,0,0);c.globalCompositeOperation='destination-over';c.drawImage(background,0,0);c.globalCompositeOperation='source-over';
 for(let e of emissive)sprite(e.id,e.x-left,base-e.y);
 for(let l of map.lights){
  let x=l.x-left,y=base-l.y;if(x< -l.radius||x>W+l.radius)continue;
  let quartz=l.type==='quartz',k=(l.x>1500?.94:1-day*.67)*(.93+.046*sin(age*8+l.x)+.06*sin(age*13+l.y));
  c.globalCompositeOperation='lighter';glow(x,y,l.radius,quartz?'25,179,192':'255,113,29',k*.64);
  if(l.type==='fire'){c.fillStyle='#ffe597';c.fillRect(x-1,y-1,2,round(3+sin(12*age)));for(let i=0;i<4;i++)c.fillRect(round(x+4*sin(i*12+age*2)),round(y-mod(age*16+i*7,23)),1,1)}
  c.globalCompositeOperation='source-over'
 }
 let px=round(hero.x-left),py=round(base-hero.y);
 c.save();c.translate(px,py);c.scale(hero.face,1);c.drawImage(img.Explorer,hero.frame*32,hero.mode*32,32,32,-16,-32,32,32);c.restore();
 for(let i=0;i<round(62*(.45+quality*.25));i++){
  let x=round(mod(i*151+sin(age*.56+i)*11,2150)),y=round(base-ground(x)-25-17*cos(i*32+age*.89));
  if(x>1500&&x<2100&&x-left<W)y-=round(i%5*16);
  if(x<left||x>left+W)continue;
  c.fillStyle=i%3===0?'#ffe9a987':'#e5ff75';c.globalAlpha=.26+.61*(1-day);c.fillRect(x-left,y,1,1);c.globalAlpha=1;
  if(i%2===0&&x<1500)sprite('Leaf',x-left+sin(age+i)*18,base-159+mod(i*29+age*17,160),.87,i%4===0)
 }
 for(let i=0;i<7;i++){let t=mod(age*.31+i*.143,1);glow(284-left+t*34+sin(i+age)*3,base-95-55*t,7+t*12,'205,192,188',(1-t)*.36)}
 // Mirror the actual rendered shoreline in source pixel space. Quantize after distortion.
 let surface=c.getImageData(0,0,W,H),d=surface.data,grid=quality===0?3:quality===1?2:1;
 for(let x=0;x<W;x++){
  const wx=left+x,under=wx>1472,edge=under?min(abs(wx-1775)/110,abs(wx-1968)/82):clamp((wx-1438)/32);
  if(edge>=1)continue;
  let waterline=base+(under?40:12),tint=under?[16,30,57]:lake,fade=under?clamp((1-edge)*6):1-edge;
  for(let y=waterline;y<H;y++){
   let dep=y-waterline,step=floor(dep/grid)*grid;
   let ripple=sin(step*.72+age*1.25+wx*.023)+.51*sin(step*1.69-age*1.84-wx*.014);
   let sx=clamp(floor((x+ripple*clamp(dep/24))/grid)*grid,0,W-1),sy=clamp(waterline-1-step+round(1.32*ripple*clamp(dep/49)),0,H-1),j=4*(y*W+x),k=4*(sy*W+sx);
   let spec=dep===0?25:ripple>1.4&&sin(wx*.37+step)>0?33:0;
   for(let i=0;i<3;i++)d[j+i]=lerp(d[j+i],lerp(d[k+i],tint[i],.24+.38*dep/91)+spec,fade)
  }
 }
 c.putImageData(surface,0,0);
 if(rain>.01){
  c.fillStyle='#d3efff70';
  for(let i=0;i<round(rain*(100+quality*89));i++){
   let x=round(mod(89*i-age*(69+i%5)-left,W));if(x+left>1500)continue;
   let y=round(mod(397*i+age*(390+i%8*13),base+12));
   c.fillRect(x,y,1,3);c.fillRect(x-1,y+3,1,3);
   if(i%4===0){let a=mod(age*2+i*.718,1);c.globalAlpha=1-a;c.fillRect(x,round(base+14+i%70),round(1+a*8),1);c.globalAlpha=1}
  }
 }
 out.drawImage(frame,0,0)
}
function loop(now){
 if(!fixed){
  acc+=min(.1,(now-last)/1000);while(acc>=1/120){tick(1/120);acc-=1/120}draw();audioMix()
 }
 last=now;requestAnimationFrame(loop)
}
Promise.all(Object.entries(art).map(async ([key,src])=>{let s=img[key]=new Image();s.src=src;await s.decode()})).then(()=>{window.ready=true;resize();draw();requestAnimationFrame(loop)})
