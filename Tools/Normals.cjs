const {Pix,dir}=require('./Pixels.cjs'),{PNG}=require('pngjs'),fs=require('fs');
for(let key of ['Hearth','Scree0','Scree1','Scree2','Quartz','Vault','THome','TOutfit','TInsideHome','TInsideOutfit','TChurch','TGate','TForge','TInn','TWall','TBridge']){
 let {width:w,height:h,data:d}=PNG.sync.read(fs.readFileSync(dir+'Art/'+key+'.png')),p=new Pix(w,h);
 function height(x,y){if(x<0||x>=w||y<0||y>=h)return 0;let i=(x+w*y)*4;return (d[i]*.4+d[i+1]*.5+d[i+2]*.1)*d[i+3]/255}
 for(let y=0;y<h;y++)for(let x=0;x<w;x++){let dx=height(x-1,y)-height(x+1,y),dy=height(x,y+1)-height(x,y-1),n=127/Math.hypot(dx,dy,130);p.dot(x,y,[128+dx*n,128+dy*n,128+n*130])}
 p.save(key+'_N')
}
