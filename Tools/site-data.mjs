// Generate the field guide, toy box and wardrobe directly from the Unity data.
import {readFileSync,writeFileSync} from 'node:fs'
import {cats} from './art/cats.mjs'
const read=name=>readFileSync(name,'utf8')
const resources=name=>read('Game/Assets/Resources/'+name+'.txt').trim().split(/\r?\n/).map(r=>r.split('|'))
const spirits=resources('Spirits').map(([district,color,name,key,move,talent,behavior,one,two])=>({name,district,color,behavior,note:one+' '+two}))
const toys=resources('Toys').map(([name,style,effect,color,action,evolution,seconds,power,trick])=>({name,style,effect,color,action,evolution,seconds,power,trick}))
const outfits=Array.from(read('Game/Assets/Scripts/Catalog.cs').matchAll(/new Outfit\("([^"]+)","([^"]+)","([^"]+)",(\d+)\)/g),
  ([,name,color,perk,cost],i)=>({name:i===0?'Gizmo':i<4?cats[i][0]+' Gizmo':name,color,perk,cost:+cost,art:cats[i][0].toLowerCase()}))
if(spirits.length!==120||toys.length!==50||outfits.length!==12)throw Error('Incomplete collection')
const atlas=read('Game/Assets/Resources/IllustratedMap.txt').trim().split(/\r?\n/).map(row=>row.split(' ')[0])
for(const [group,key,offset] of [[spirits,'enemy',0],[toys,'item',120],[outfits,'portrait',170]])
  group.forEach((item,i)=>{if(atlas[i+offset]!==key+i)throw Error('Unexpected atlas position')})
writeFileSync('Site/collection.js','// Generated with node Tools/site-data.mjs\nconst catalog = '+JSON.stringify({spirits,toys,outfits},null,2)+'\n')
console.log('Site collection includes '+atlas.length+' illustrations')
