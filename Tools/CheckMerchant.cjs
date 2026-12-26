const fs=require('fs'),assert=require('assert/strict'),{PNG}=require('pngjs'),{dir}=require('./Pixels.cjs');
const read=name=>PNG.sync.read(fs.readFileSync(dir+'Art/'+name+'.png'));
const actors=read('MGuests'),unique=new Set();
assert.equal(actors.width,32*15);assert.equal(actors.height,40*12);
for(let look=0;look<12;look++){
  const strides=new Set();
  for(let n=0;n<15;n++){
    let count=0,feet=0,shape=[];
    for(let y=0;y<40;y++)for(let x=0;x<32;x++){
      const j=4*((look*40+y)*actors.width+n*32+x);
      if(!actors.data[j+3])continue;
      assert(x>0&&x<31&&y>0,'clipped customer');
      if(y==39)feet++;
      shape.push([x,y,actors.data.readUInt32BE(j)]);
      count++
    }
    assert(count>=120&&feet>=2,'empty or floating '+look+','+n);
    if(n<8)strides.add(JSON.stringify(shape));
    if(n==8)unique.add(JSON.stringify(shape))
  }
  assert.equal(strides.size,8,'duplicate gait '+look)
}
assert.equal(unique.size,12);
for(const [id,w,h] of [['MGold',14,14],['MOpen',16,12],['MBook',244,158],['MDrape',24,40],['MArcade',44,48],['MThreshold',26,37]]){
 const tex=read(id);assert.equal(tex.width,w);assert.equal(tex.height,h)
}
assert.equal(fs.readFileSync(dir+'Audio/coins.ogg').subarray(0,4).toString(),'OggS');
console.log('12 customer looks, 180 grounded frames, coin, shop fittings and register OK');
