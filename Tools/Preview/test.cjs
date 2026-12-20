// Browser-only QA. Run against a packed copy with Playwright and Chromium.
const {chromium}=require('playwright'),assert=require('node:assert/strict'),{pathToFileURL}=require('url'),fs=require('fs');
(async()=>{
 const browser=await chromium.launch({executablePath:process.env.CHROMIUM||undefined});
 const errors=[];
 try{
  let page=await browser.newPage({viewport:{width:1024,height:576},hasTouch:true});
  page.on('pageerror',e=>errors.push(e.message));
  await page.goto(pathToFileURL(process.argv[2]).href);
  await page.waitForFunction(()=>window.ready);
  await page.evaluate(()=>{fixed=true;tick(1/120)});
  let key=page.keyboard,run=(n)=>page.evaluate(n=>{for(let i=0;i<n;i++)tick(1/120);draw();return {...hero,ground:ground(hero.x),hour,rain}},n);
  await key.down('KeyD');assert.equal((await run(50)).mode,1);
  await key.down('Shift');assert.equal((await run(80)).mode,2);
  await key.down('Space');let air=await run(50);assert.ok(air.y-air.ground>34);await key.up('Space');
  let land=await run(80);assert.equal(land.grounded,true);assert.equal(land.y,land.ground);
  await key.up('KeyD');await key.down('KeyA');assert.equal((await run(5)).mode,6);
  await run(650);await key.up('KeyA');assert.equal((await run(2)).x,9);
  await key.down('Space');await run(3);await key.up('Space');let short=await run(21);assert.ok(short.y-short.ground<25);
  await run(70);await key.down('KeyD');
  let past=0;for(let i=0;i<27;i++){
   let v=await run(105);assert.ok(v.x>=past&&v.y===v.ground);past=v.x;
  }
  assert.equal(past,2103);await key.up('KeyD');await key.up('Shift');
  let poses=await page.evaluate(()=>Array.from(seen));assert.equal(poses.length,7);
  await key.press('r');let wet=await run(370);assert.ok(wet.rain>=.99);
  await key.press('t');let later=await run(1);assert.ok(Math.abs(wet.hour-later.hour)>.12);
  await page.evaluate(()=>{hero.x=camX=676;hero.y=0;camY=48;hour=.39;storm=rain=0;draw()});
  const water=()=>page.evaluate(()=>{let data=out.getImageData(0,212,W,H-212).data;return data.reduce((s,x,i)=>s+x*(i%13),0)});
  let before=await water();await run(86);assert.notEqual(await water(),before);
  let cdp=await page.context().newCDPSession(page);
  const touch=(type,...points)=>cdp.send('Input.dispatchTouchEvent',{type,touchPoints:points.map(([id,x,y])=>({id,x,y}))});
  const point=id=>page.evaluate(id=>{let b=document.getElementById(id).getBoundingClientRect();return [b.x+b.width/2,b.y+b.height/2]},id);
  await page.setViewportSize({width:915,height:412});
  await page.waitForTimeout(80);
  let [x,y]=await point('move'),a=[2,...await point('sprint')],j=[3,...await point('leap')];
  await touch('touchStart',[1,x,y]);await touch('touchMove',[1,x+51,y]);
  await touch('touchStart',[1,x+51,y],a);let sprint=await run(62);assert.equal(sprint.mode,2);
  await touch('touchStart',[1,x+51,y],a,j);let leap=await run(32);assert.ok(leap.y-leap.ground>20);
  await touch('touchEnd');assert.equal((await run(160)).mode,0);
  assert.deepEqual(errors,[]);
  console.log('OK',poses,'bounds 9–2103, full and short jumps, gradients, rain, water, multi-touch',sprint.vx,leap.y);
  if(process.argv[3]){
   fs.mkdirSync(process.argv[3],{recursive:true});await page.setViewportSize({width:1024,height:576});await page.waitForTimeout(80);
   for(let [name,x,t,r] of [['Hearth',286,.685,0],['Night',304,.02,.5],['Lake',675,.32,0],['Wood',1130,.48,.8],['Pass',1498,.37,0],['Vault',1840,.04,0]]){
    let data=await page.evaluate(([x,t,r])=>{fixed=true;age=3;hero.x=camX=x;hero.y=ground(x);camY=48+hero.y;hero.frame=0;hour=t;rain=r;draw();return screenCanvas.toDataURL()},[x,t,r]);
    fs.writeFileSync(process.argv[3]+'/'+name+'.png',Buffer.from(data.split(',')[1],'base64'))
   }
  }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
