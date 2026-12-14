import {Pixels,sprites} from './pixels.mjs'
import {spirits} from './spirits.mjs'
import {toys} from './toys.mjs'
import {mkdirSync} from 'node:fs'
mkdirSync('Builds/sketches',{recursive:true})
spirits()
toys()
for(const [type,n,cols,rows] of [['toy',5,5,2],['mob',10,4,3]]){
 for(let set=0;set<n;set++) {
   const book=new Pixels(cols*128,rows*128)
   for(let i=0;i<cols*rows;i++){
     const id=set*cols*rows+i
     const frame=sprites.get(type+id+(type==='mob'?'_0':''))
     book.paste(frame,128*(i%cols)+64-frame.w/2,128*Math.floor(i/cols)+64-frame.h/2)
   }
   book.scale(2).save('Builds/sketches/'+type+set+'.png')
 }
}
