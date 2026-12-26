// A joined seam continues at the same scan line on both sides of a tile.
// Each deposit has four hand-placed groups: body, rim, fracture and inclusion.
const {Pix,dir}=require('./Pixels.cjs'),{PNG}=require('pngjs'),fs=require('fs');
const vein=new Pix(320,112),facets=new Pix(320,80);
const hues=[
 ['171625','252435','424158','797587','b2a4a2','343551'],
 ['502738','933d31','d46635','ff9a53','ffda94','4d9986'],
 ['492b31','854d39','66606b','b0aca4','f2f1da','cf8147'],
 ['592d24','9c501d','e8941f','ffd757','fff8b2','bb651d'],
 ['282641','394867','3c828e','74d7cf','d0fff1','8875af'],['302342','555575','7789a9','b2cfea','f6f8ff','697799'],['142637','15505a','288e90','6dc2b1','dcffe6','7966a4']
];
// Native pixel motifs. Pores on the brittle face, patina, limonite,
// hairline gold splays and the split faces of rock crystal.
const stamps=[
 ['....333...','..3322200.','.420001110','2210012200','000012300.','.0012000..','..1000....'],
 ['.....33...','..5432231.','.55221131.','5121032100','.0103310..','..03115...','...0155...'],
 ['.....553..','..1534430.','.53322000.','3200015531','.01443320.','..322200..','..010.....'],
 ['.......53.','.....2430.','..123310..','.23201253.','310.3430..','0..230....','..520.....'],
 ['.....4....','....342...','....3421.3','3..53421.2','4351342132','3421231231','.32212121.','..212110..','..100.....'],
 ['....3342..','..243220..','.3210..34.','110.24320.','...3210...','..210..32.'],
 ['...3...34.','..243.532.','.32143210.','231321053.','01210532..','..10321...','...120....']
];
for(let k=0;k<7;k++)for(let m=0;m<20;m++){
 const p=new Pix(16,16),f=new Pix(16,16),c=hues[k],flip=(m&1)!==0;
 const x=7+(m%3),y=7+((m*3+k)%3);
 for(const [bit,points] of [[1,[8,0,8,2,6,4,x,y]],[2,[15,7,13,7,12,6,x,y]],[4,[8,15,8,13,10,10,x,y]],[8,[0,7,2,7,4,9,x,y]]]){
  if(m>=16||!(m&bit))continue;
  p.chain(points,c[0],k===0?5:4);p.chain(points,c[1],k===0?3:2);
  p.chain(points,c[k===0?1:k===3?3:2]);
  let u=points[4],v=points[5];p.line(u,v-1,u+1,v-2,c[3]);
  if(k===1)p.dot(u-1,v,c[5]);
 }
 const glyph=stamps[k];
 glyph.forEach((line,j)=>[...line].forEach((v,i)=>{
  if(v==='.')return;
  let u=x+(flip?4-i:i-5),w=y+j-(k===4?5:3);
  p.dot(u,w,c[+v]);
  if(v==='4'||v==='3'&&(i+j)%4===0)f.dot(u,w,'fffde6');
 }));
 const motifs=[[2,11,5,10,4,12],[10,4,12,3,13,4],[10,12,12,10,14,10],[1,6,2,4,4,4]];
 for(let j=0;j<2;j++){
  const [a,b,d,e,u,v]=motifs[(m+2*j)%4];
  p.chain([a,b,d,e,u,v],c[0],2);p.line(a,b,d,e,c[k===0?2:3]);
  p.dot(u,v,c[k===1||k===2?5:2]);if(k===3)p.dot(d,e,c[4]);
 }
 vein.paste(p,m*16,k*16);
 if(k>=1&&k!==4)facets.paste(f,m*16,(k>4?k-2:k-1)*16)
}
vein.save('DVeins');facets.save('DFacet');
const cracks=new Pix(64,16),q=new Pix(16,16);
for(const [j,lines] of [
 [[7,8,9,7,10,5],[8,8,6,6],[8,8,8,10]],
 [[6,6,4,5,4,2],[10,5,12,4,13,2],[8,10,6,12,6,14]],
 [[7,8,5,9,3,8,0,9],[9,8,11,9,11,11,14,13],[10,6,13,7,15,6]],
 [[3,8,2,6,0,6],[11,10,14,10,15,9],[6,12,4,12,2,15],[4,3,3,0],[12,4,11,1]]
].entries()){
 for(const chain of lines){
  q.chain(chain.map((z,i)=>i%2?z+1:z),'c6a180');q.chain(chain,'160f21');
 }
 q.box(7,7,2,j>1?3:2,'1e1427');cracks.paste(q,j*16,0)
}
cracks.save('DChip');
// A shallow bevel at each opaque silhouette and a second, finer
// material relief. Keep adjacent animation frames completely isolated.
for(const [id,w,h,depth] of [['Explorer',32,32,42],['TTrim',32,32,24],['DBlade',80,64,42],
 ['DSwing',80,64,42],['DWild',80,64,45],['DPeople',64,40,41],['DVeins',16,16,86]]){
 const image=PNG.sync.read(fs.readFileSync(dir+'Art/'+id+'.png'));
 const {width:W,height:H,data}=image,n=new Pix(W,H);n.box(0,0,W,H,[128,128,255]);
 if(W%w||H%h)throw Error(id);
 for(let row=0;row<H;row+=h)for(let col=0;col<W;col+=w){
  const at=(x,y)=>4*(col+x+W*(row+y));
  function relief(x,y){
   if(x<0||x>=w||y<0||y>=h)return 0;
   let j=at(x,y);if(!data[j+3])return 0;
   return .58+.42*Math.round((data[j]+2*data[j+1]+data[j+2])/128)/8
  }
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   if(!data[at(x,y)+3])continue;
   let dx=relief(x-1,y)-relief(x+1,y),dy=relief(x,y+1)-relief(x,y-1);
   dx+=.38*(relief(x-2,y)-relief(x+2,y));dy+=.38*(relief(x,y+2)-relief(x,y-2));
   let z=127/Math.hypot(dx*depth,dy*depth,127);
   n.dot(x+col,y+row,[128+dx*depth*z,128+dy*depth*z,128+127*z].map(Math.round))
  }
 }
 n.save(id+'_N');
 if(id!=='DWild')continue;
 const eyes=new Pix(16*w,8*h);
 for(let y=0;y<eyes.h;y++)for(let x=0;x<eyes.w;x++){
  const i=(x+W*(H-eyes.h+y))*4;
  if(data.readUInt32BE(i)===0xb9f4e1ff)eyes.dot(x,y,'acd5cc')
 }
 eyes.save('DEyes')
}
// Redraw only slots 3..7. Earth, rock, controls and tools belong to Stone.cjs.
for(const [name,size] of [['DDrop',12],['DItems',24]]){
 const src=PNG.sync.read(fs.readFileSync(dir+'Art/'+name+'.png'));
 const atlas=new Pix(src.width,src.height);src.data.copy(atlas.im.data);
 for(const [k,c] of hues.slice(0,5).entries()){
  const x=(k+3)*size;
  atlas.box(x,0,size,size,'00000000');
  const tile=new Pix(size,size);
  function nugget(u,v,mirror){
   const rows=stamps[k];
   for(let pass=0;pass<2;pass++)rows.forEach((row,j)=>[...row].forEach((a,i)=>{
    if(a==='.')return;
    const px=u+(mirror?9-i:i);
    if(!pass)tile.box(px-1,v+j-1,3,3,k===0?'100e1e':'211a2c');
    else tile.dot(px,v+j,c[+a]);
   }));
  }
  if(size===12)nugget(1,k===4?1:2,false);
  else{
   const y=k===4?2:5;
   nugget(10,y,true);nugget(2,y+4,false);nugget(10,y+8,false);
   tile.line(5,y+3,7,y+2,c[3]);tile.dot(5,y+4,c[2]);
  }
  atlas.paste(tile,x,0);
 }
 atlas.save(name);
}
