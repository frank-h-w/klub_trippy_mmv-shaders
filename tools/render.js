// Usage: node tools/render.js <dir with .fs> <out dir>  (needs playwright + chromium). Renders each shader idle + with audio params pushed.
const {chromium}=require('playwright');const fs=require('fs');const path=require('path');
const [dir,out]=process.argv.slice(2);
const cases={NebulaPulse:[{},{bass:0.9,high:1}],TunnelDrive:[{},{kick:1,level:1}],SpectrumHalo:[{demo:true},{}],
 FeedbackBloom:[{},{push:1}],GlitchSlicer:[{},{hit:1,crush:0.6}]};
(async()=>{const b=await chromium.launch();const p=await b.newPage({viewport:{width:640,height:360}});
 p.on('pageerror',e=>console.log('PAGEERR',e.message));
 for(const f of fs.readdirSync(dir).filter(f=>f.endsWith('.fs'))){const n=f.slice(0,-3);const src=fs.readFileSync(path.join(dir,f),'utf8');
  for(const [i,v] of (cases[n]||[{}]).entries()){await p.goto('file://'+path.join(__dirname,'preview.html'));
   const r=await p.evaluate(([s,v])=>window.run(s,v,60).catch(e=>({ok:false,err:String(e)})),[src,v]);
   console.log(n,i,JSON.stringify(r));await p.locator('#c').screenshot({path:`${out}/${n}_${i}.png`});}}
 await b.close();})();
