const fs=require('fs'),path=require('path'),dir=__dirname+'/../../Assets/Deepwyn/Resources/Deepwyn/';
function load(folder,ext,mime){
 return Object.fromEntries(fs.readdirSync(dir+folder).filter(f=>f.endsWith(ext)&&!f.includes('_N.')).map(f=>[path.basename(f,ext),'data:'+mime+';base64,'+fs.readFileSync(dir+folder+'/'+f).toString('base64')]))
}
const payload={map:JSON.parse(fs.readFileSync(dir+'Valley.json')),art:load('Art','.png','image/png'),audio:load('Audio','.ogg','audio/ogg')};
const html=fs.readFileSync(__dirname+'/index.html','utf8').replace('/*PAYLOAD*/null',()=>JSON.stringify(payload)).replace('/*ENGINE*/',()=>fs.readFileSync(__dirname+'/play.js','utf8'));
const output=process.argv[2]||'Builds/Deepwyn.html';
fs.mkdirSync(path.dirname(output),{recursive:true});
fs.writeFileSync(output,html);
