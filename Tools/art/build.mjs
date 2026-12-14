import { mkdirSync, writeFileSync } from 'node:fs'
import { Pixels,Sprite,ink,snow,rose,coin,sky,add,sheet } from './pixels.mjs'
import { world } from './world.mjs'
import { omens } from './omens.mjs'
import { terrain } from './terrain.mjs'
import { alphabet } from './type.mjs'
import { makeCats } from './cats.mjs'
import { spirits } from './spirits.mjs'
import { toys } from './toys.mjs'

mkdirSync('Builds',{recursive:true})
mkdirSync('Site/art',{recursive:true})
makeCats()
spirits()
toys()
alphabet()
world()
omens()
terrain()
add('white',new Pixels(4,4,'ffffff'))
const spot=new Pixels(128,128)
for(let y=0;y<128;y++)for(let x=0;x<128;x++) {
  const dist=Math.min(1,Math.hypot(x-63.5,y-63.5)/64)
  spot.dot(x,y,0xffffff00+Math.round(255*(1-dist)**2.5))
}
add('bloom',spot)
add('round',new Pixels(96,96).oval(48,48,47,47,'ffffff'))
add('ring',new Pixels(128,128).oval(64,64,63,63,'ffffff').oval(64,64,59,59,0))
add('flash',new Pixels(32,32).poly('ffffff',[16,0,19,13,31,16,19,19,16,31,13,19,1,16,13,13]))
add('petal',new Sprite(8,6).poly('ff98c2',[1,5,2,2,7,0,5,4]).line(2,4,5,2,'ffe1cf',.5).art)
add('xp',new Sprite(16,16).poly('295baf',[1,6,4,3,12,3,15,6,8,14]).poly('22e4f3',[2,6,5,3,11,3,14,6,8,13]).poly('abffed',[5,6,7,3,10,3,12,6]).poly('55a8ff',[6,7,13,7,8,13]).line(4,6,11,6,snow,.5).outline(ink,true).art)
add('heart',new Sprite(18,18).poly('a22659',[1,6,4,3,7,3,9,5,11,3,14,3,16,6,16,9,9,16,1,9])
  .poly('ff4868',[2,6,4,3,7,3,9,5,11,3,14,3,16,6,14,10,9,14,2,9]).line(4,5,6,5,snow,1).dot(4,6,snow).outline(ink,true).art)
add('ticket',new Sprite(22,16).box(2,3,19,12,'d96535').box(2,3,19,10,coin).box(3,5,18,9,'f7923b')
  .line(3,4,17,4,snow).line(14,4,14,10,'b85a42',.5).oval(8,7,2,2,snow).outline().art)
add('load',new Sprite(24,24).path('ffffff',[5,8,10,3,14,3,19,8],2).poly('ffffff',[15,10,22,10,22,3])
  .path('ffffff',[18,15,14,20,9,20,5,16],2).poly('ffffff',[2,14,9,14,2,21]).art)
add('gear',new Sprite(20,20).box(7,1,12,18,'ffffff').box(1,7,18,12,'ffffff').line(3,3,13,13,'ffffff',3).line(13,3,3,13,'ffffff',3)
  .oval(10,10,7,7,'ffffff').oval(10,10,3,3,0).art)
add('dash',new Sprite(22,20).poly('ffffff',[2,3,8,3,14,10,8,17,2,17,8,10]).poly('ffffff',[10,3,16,3,22,10,16,17,10,17,16,10]).art)
add('play',new Sprite(16,16).poly('ffffff',[3,1,14,8,3,15]).art)
add('pause',new Sprite(18,18).box(3,2,6,15,'ffffff').box(11,2,14,15,'ffffff').art)
add('lock',new Sprite(20,20).oval(10,8,6,6,'ffffff').oval(10,8,3.5,3.5,0).box(3,8,16,18,'ffffff')
  .oval(10,12,1.5,1.5,0).line(10,12,10,15,0,.5).art)
add('tick',new Sprite(18,18).path('ffffff',[1,9,6,14,15,4],2).art)
add('down',new Sprite(16,16).poly('ffffff',[1,5,15,5,8,12]).art)
add('pointer',new Sprite(20,20).path('ffffff',[2,10,17,10],1.5).path('ffffff',[10,3,17,10,10,17],1.5).art)
add('cross',new Sprite(20,20).line(4,4,14,14,'ffffff',2).line(4,14,14,4,'ffffff',2).art)
sheet('Game/Assets/Graphics/Atlas','Game/Assets/Resources/AtlasMap.txt')
