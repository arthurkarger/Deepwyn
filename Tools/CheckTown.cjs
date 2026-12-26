// Read-only preflight for artists, independent of Unity. See Docs/Validation.md.
const fs = require('node:fs');
const assert = require('node:assert/strict');
const {PNG} = require('pngjs');
const {dir} = require('./Pixels.cjs');
const town = JSON.parse(fs.readFileSync(dir+'Town.json'));
const valley = JSON.parse(fs.readFileSync(dir+'Valley.json'));
const cache = new Map();

function sprite(key) {
  if (!cache.has(key)) cache.set(key, PNG.sync.read(fs.readFileSync(dir+'Art/'+key+'.png')));
  return cache.get(key);
}
function aligned(id, suffix) {
  const a = sprite(id), b = sprite(id+suffix);
  assert.equal(a.width,b.width,id+' width');
  assert.equal(a.height,b.height,id+' height');
  if (suffix !== 'Glow') return;
  let visible = 0;
  for (let i=3; i<a.data.length; i+=4) {
    if (!b.data[i]) continue;
    assert(a.data[i],id+' light outside facade');
    visible++;
  }
  assert(visible,id+' empty glow');
}

const houses = town.objects.filter(e=>/^THouse\d+$/.test(e.id));
assert.equal(houses.length,12);
assert.equal(new Set(houses.map(e=>e.id)).size,12);
assert.equal(town.rooms.length,3);
for (const room of town.rooms) {
  const facade = town.objects.find(e=>e.id===room.facade && e.x===room.x && e.kind==='facade');
  assert(facade,room.label+' missing facade');
  assert(Math.abs(room.door-room.x) < sprite(room.facade).width/2,room.label+' unreachable entrance');
  assert(Math.abs(room.exit) < 123,room.label+' wall at entrance');
  aligned(room.facade,'_N');
}
assert(Math.abs(town.rooms[0].door-town.rooms[1].door)>40,'overlapping entrances');
for (const key of ['TForge','TGoods','TInn','TWood','TBread','TChurch','TWell','TMarket','TBridge'])
  assert.equal(town.objects.filter(e=>e.id===key).length,1,key);
assert.equal(town.objects.filter(e=>e.id==='TGate').length,2);
const plans=JSON.parse(fs.readFileSync(dir+'Rooms.json'));
const atlas=sprite('Fittings'), pieces=new Map();
assert.equal(plans.rooms.length,town.rooms.length);
for(const p of plans.pieces){
  assert(!pieces.has(p.id) && p.x>=0 && p.y>=0 && p.x+p.w<=atlas.width && p.y+p.h<=atlas.height,p.id);
  for(const b of pieces.values())
    assert(p.x>=b.x+b.w||p.x+p.w<=b.x||p.y>=b.y+b.h||p.y+p.h<=b.y,p.id+' overlaps '+b.id);
  let painted=false;
  for(let x=p.x;x<p.x+p.w;++x) for(let y=p.y;y<p.y+p.h;++y)
    if(atlas.data[4*((atlas.height-1-y)*atlas.width+x)+3])painted=true;
  assert(painted,'empty '+p.id);
  pieces.set(p.id,p);
}
for(const [i,room] of plans.rooms.entries()){
  for(const item of room.items)assert(pieces.has(item.id),item.id);
  assert.equal(room.items.find(t=>t.id==='Door').x,town.rooms[i].exit);
  for(const id of ['Door','OakFloor','Post','Window',...(i?['Ironwork','Shelf','Counter','Anvil']:['Bed','Table','Hearth','Chair'])])
    assert(room.items.some(t=>t.id===id),'missing '+id);
}
for(const [name,width] of Object.entries({CaveFar:960,CaveArch:1088,CaveShelf:816,CaveSpurs:944})){
  assert.equal(sprite(name).width,width);assert.equal(sprite(name).height,512);
}
const road=town.objects.filter(e=>e.kind==='facade'&&!['TSilk','TLight'].includes(e.id)).sort((a,b)=>a.x-b.x);
const gaps=road.slice(1).map((b,i)=>{
  const a=road[i];
  const trees=town.objects.filter(e=>e.kind==='wind'&&!e.id.startsWith('Briar')&&e.x>a.x&&e.x<b.x);
  assert(trees.length>=2,'bare road near '+a.id);
  return b.x-a.x-(sprite(a.id).width+sprite(b.id).width)/2;
});
console.log(pieces.size+' interior parts, clear spans '+Math.min(...gaps)+' – '+Math.max(...gaps)+' pixels');
const ground = town.ground.concat(valley.ground);
for (let i=1; i<ground.length; i++) {
  const u=ground[i-1], v=ground[i];
  assert(v.x>u.x && Math.abs(v.y-u.y)<.4*(v.x-u.x),'ground near '+u.x);
}

// Check the activation distance against the real PNG extents across the entire scroll.
const sectors = new Map();
for (const e of town.objects) {
  if (e.kind==='facade') aligned(e.id,'Glow');
  const cell = Math.floor(e.x/512);
  if (!sectors.has(cell)) sectors.set(cell,{center:512*cell+256,radius:256,items:[]});
  const sector = sectors.get(cell);
  sector.radius = Math.max(sector.radius,Math.abs(e.x-sector.center)+(e.id.startsWith('TLane')?512:118));
  sector.items.push({x:e.x,half:sprite(e.id).width/2,id:e.id,cost:e.kind==='facade'?2:1});
}
for (const width of [286,512,698,852]) {
  let peak = 0;
  for (let x=ground[0].x+width/2; x<=2112-width/2; x++) {
    let count=0;
    for (const s of sectors.values()) {
      const on = Math.abs(x-s.center)-s.radius-width/2<68;
      for (const e of s.items) {
        if (on) count+=e.cost;
        else assert(Math.abs(x-e.x)>=width/2+e.half,e.id+' culled at '+x);
      }
    }
    peak=Math.max(peak,count);
  }
  console.log(width+'px • peak active town sprites '+peak+' before camera culling');
}
const base=sprite('Explorer'), trim=sprite('TTrim');
assert(base.width===trim.width && base.height===trim.height);
let poses=0;
for (const clip of valley.clips) for (let n=0;n<clip.count;n++) {
  let opaque=0;
  for (let y=0;y<32;y++) for (let x=0;x<32;x++) {
    const alpha=4*((32*clip.row+y)*trim.width+32*n+x)+3;
    if (trim.data[alpha]) opaque++;
  }
  assert(opaque>0,clip.name+' missing trim '+n);
  poses++;
}
console.log(town.objects.length+' objects • '+town.lights.length+' sources • '+poses+' poses • OK');
