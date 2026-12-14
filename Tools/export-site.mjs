// Create a separate, static Pages tree. No dependence on local absolute URLs.
import {copyFileSync,cpSync,mkdirSync,readFileSync,readdirSync,writeFileSync,rmSync,statSync} from 'node:fs'
import {createHash} from 'node:crypto'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('../',import.meta.url)))
await import('./site-data.mjs')
const page='Builds/Pages'
const player=page+'/play'
const data=['Web.data.unityweb','Web.framework.js.unityweb','Web.wasm.unityweb','Web.loader.js']
for (const name of data)if(statSync('Builds/Web/Build/'+name).size<1000)throw Error('Incomplete WebGL build')
rmSync(page,{force:true,recursive:true})
mkdirSync(page+'/art',{recursive:true})
for(const file of ['index.html','main.js','collection.js','style.css'])copyFileSync('Site/'+file,page+'/'+file)
for(const dir of ['fonts','media','play'])
  cpSync('Site/'+dir,page+'/'+dir,{recursive:true,filter:path=>!/(?:\.DS_Store|\/Build|\/StreamingAssets)$/.test(path)})
for(const file of ['face.png','app-64.png','app-192.png','app-512.png','gizmo.png','collection.webp','title.webp','skyline.webp','districts.webp'])
  copyFileSync('Site/art/'+file,page+'/art/'+file)
mkdirSync(player+'/Build',{recursive:true})
mkdirSync('Site/play/Build',{recursive:true})
for(const name of data){
  copyFileSync('Builds/Web/Build/'+name,player+'/Build/'+name)
  copyFileSync('Builds/Web/Build/'+name,'Site/play/Build/'+name)
}
const hash=createHash('sha256')
for(const name of readdirSync(player,{recursive:true}).sort()){
  const file=player+'/'+name
  if(statSync(file).isFile())hash.update(name).update(readFileSync(file))
}
const build=hash.digest('hex').slice(0,20)
const worker=player+'/offline.js'
const content=readFileSync(worker,'utf8')
if(!content.includes('__BUILD_ID__'))throw Error('Missing cache marker')
writeFileSync(worker,content.replaceAll('__BUILD_ID__',build))
writeFileSync(page+'/.nojekyll','')
console.log('WebGL player '+build+' and website ready in '+page)
