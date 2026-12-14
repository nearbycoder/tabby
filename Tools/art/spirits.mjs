import { Sprite, ink, snow, sky, rose, add, coin, rng } from './pixels.mjs'

const plum='874fd4', berry='e73c8e', red='fb3951', grape='522567', blush='ff83a0'
const rice='fff6f0', tofu='edd6ed', milk='fffdf1', lavender='a893cc'

function grin(s,x,y,k=3,wide=false) {
  const st=s.art, X=2*x, Y=2*y
  for (const d of [-1,1]) {
    const u=X+d*(k+4)
    st.oval(u,Y,5,5,ink)
    st.poly(ink,[u+d*6,Y-7,u+d*5,Y+1,u-d*6,Y+2])
    st.poly(wide?'ffec52':snow,[u+d*4,Y-3,u+d*3,Y+2,u,Y+3,u-d*3,Y+1])
    st.box(u-1,Y,u,Y+2,ink)
    st.line(u+d*5,Y+7,u+d*9,Y+6,blush,2)
  }
  const r=wide?7:5
  st.poly(ink,[X-r,Y+5,X+r,Y+5,X+r-2,Y+10,X+2,Y+13,X-2,Y+13,X-r+1,Y+10])
  st.oval(X,Y+10,r-3,2,'f7547a').line(X-1,Y+9,X+1,Y+9,'ff99a0')
  st.poly(snow,[X-r+1,Y+6,X-r+3,Y+6,X-r+2,Y+8])
  if(wide)st.poly(snow,[X+r-3,Y+6,X+r-1,Y+6,X+r-2,Y+8])
}

function riceball(f) {
  const s=new Sprite(36,36), noise=rng(546)
  const j=[0,-1,0,1][f]
  s.poly(lavender,[3,23,6,15,13,6,16,4,20,4,23,6,30,15,33,23,32,27,29,29,6,29,3,26])
   .poly(tofu,[3,23,6,15,13,6,16,4,20,4,23,6,30,15,32,24,29,27,6,27,3,25])
   .poly(rice,[4,21,7,14,13,6,16,4,20,4,23,6,29,15,31,22,28,25,8,26,4,24])
   .path('ffffff',[5,20,8,14,14,6,17,5,20,5,23,7],1)
  for(let i=0;i<36;i++) {
    const x=4+noise(27),y=5+noise(21)
    if(s.art.get(x*2,y*2)&255 && (x<8 || x>26 || y<11 || y>22))
      s.line(x,y,x+.5,y-.5,i%3?tofu:'b79ac5',.5)
  }
  s.box(11,22.5,24,30,ink).box(12,23.5,23,29,'254060')
  for(let i=0;i<24;i++)s.dot(12+noise(12),24+noise(6),i%2?'59a1a0':'1d243f')
  s.line(12,24,22,24,'49747a',.5)
  s.line(5,22+j,7,21+j,lavender).line(29,21-j,31,22-j,lavender)
  grin(s,18,14,4)
  return s.outline()
}

function bat(f,boss=false) {
  const s=new Sprite(56,38),d=[-4,0,8,3][f]
  const wing=new Sprite(28,36)
  wing.poly(grape,[24,16,15,5+d,10,6+d,6,9+d,2,18+d,6,17+d,10,18+d,12,22+d,17,21+d,23,26])
      .poly(berry,[22,16,15,7+d,10,8+d,6,12+d,4,16+d,8,16+d,12,19+d,17,19+d,21,23])
      .poly('ff759e',[15,8+d,9,10+d,7,13+d,15,11+d,19,13+d])
      .path('bb7ef8',[24,16,16,6+d,11,7+d,7,10+d,3,16+d])
      .path(grape,[15,7+d,12,14+d,12,21+d],.5).path(grape,[15,8+d,17,14+d,19,21+d],.5)
  s.paste(wing).paste(wing,28,0,true)
  const b=new Sprite(56,38)
  for(const z of [-1,1]) {
    b.poly(plum,[28+z*12,17,28+z*10,5,28+z*4,12])
     .poly(blush,[28+z*10,12,28+z*9.5,7.5,28+z*7,12])
     .oval(28+z*6,30+(z*d*.25),2.5,3,grape)
  }
  b.oval(28,21,12,11,'391e6b').oval(28,19.5,11.5,10,plum)
   .oval(26,17,9,7,'995de4').path('d4aaff',[18,16,21,13,24,11,28,10,31,10],1)
   .line(21,15,22,14,snow,.5)
  if(boss) {
    b.poly(coin,[21,4,25,7,28,1,31,7,35,4,33,10,23,10]).line(23,9,33,9,'ffc058')
     .oval(28,7,1,2,'ff336b').line(25,6,27,4,snow,.5)
  }
  grin(b,28,18,5,true)
  return s.paste(b.outline()).outline()
}

function lantern(f,boss=false) {
  const s=new Sprite(36,44),j=[-2,-1,2,0][f]
  s.line(17,33,17+j,40,coin,2)
  for(let x=15;x<=20;x+=2)s.line(x,35,x+j,40,red)
  s.oval(18,7,4,4,'795777').oval(18,7,2,2,ink)
   .box(11,6,24,35,'352549').box(12,7,23,7,coin).box(12,33,23,33,coin)
   .oval(18,20,14,12,'af1a47').box(10,9,25,31,'cb2144')
   .oval(17,20,12,12,red).oval(17,19,10,11,'ff8537').oval(17,19,8,9,'ffe55e')
  for(let y=11;y<=29;y+=3) {
    const r=Math.round(13*Math.sqrt(1-((y-20)/12)**2))
    s.line(18-r,y,17+r,y,'da4045',.5).line(14,y,21,y,'f89a36',.5)
  }
  s.path('ffc09b',[6,18,7,14,10,11],1).line(6,20,6,21,snow,.5)
  grin(s,18,17,5,true)
  if(boss)for(const d of [-1,1])s.poly(coin,[18+d*7,10,18+d*16,2,18+d*15,11,18+d*12,14])
    .line(18+d*13,8,18+d*15,4,snow,.5)
  return s.outline()
}

function jelly(f) {
  const s=new Sprite(34,32),dy=[0,-2,-1,1][f]
  for(const [dx,dy2] of [[4,22],[28,22],[10,26-dy],[22,26+dy]])s.oval(dx,dy2,2.5,3,'3bc6c3')
  s.oval(16.5,18,13,10,'2e69ac').oval(16.5,16,12.5,10-dy,'35d0bd')
   .oval(16,14+dy,11,7,'8fffa8').oval(12,11+dy,3,1.5,milk).dot(16,9+dy,milk)
   .line(7,15,7,18,sky).line(8,20,9,21,sky)
  for(const x of [11,22])s.oval(x,16+dy,1.5,3,ink).dot(x,15+dy,snow).oval(x-1,20+dy,2,1,blush)
  s.oval(16,20+dy,2,2,'18506d').line(16,21+dy,17,21+dy,rose)
  return s.outline()
}

function tea(f) {
  const s=new Sprite(32,42),d=[-2,-1,2,1][f]
  s.line(17,13,23+d,2,'d33477',3).line(18,13,24+d,2,'ff83aa',1)
   .poly('ba8ee2',[4,12,28,12,25,34,23,36,9,36,7,34])
   .poly('ffccaa',[6,14,26,14,24,34,9,34])
   .poly('dc8a83',[8,27,24,26,24,34,9,34])
   .poly('fffde5',[5,12,7,12,9,32,8,32])
   .box(3,10,28,14,'7654ba').box(3,10,28,12,'b087ff').line(5,10,19,10,rice)
   .oval(16,9,10,2,'bc83eb').line(9,8,15,8,rice)
  for(let i=0;i<7;i++)s.oval(11+(i%4)*3.5,32-Math.floor(i/4)*3.5,1.5,1.5,'49264f').dot(10.5+(i%4)*3.5,31.5-Math.floor(i/4)*3.5,'ad6c80')
  grin(s,16,19,2)
  return s.outline()
}

function shrimp(f) {
  const s=new Sprite(42,35),d=[-3,0,3,0][f]
  s.poly('d13051',[27,17,36,8+d,34,14+d,39,17+d,29,21])
   .poly('fb6780',[29,17,35,11+d,33,15+d,37,17+d,29,19])
   .oval(18,20,14,9,'b32c48').oval(18,18,13,9,'ff7d49')
   .oval(16,17,11,7,'ffbd57').path('fff194',[6,15,10,12,15,11,19,11])
   .path(red,[22,11,24,14,25,19,24,24],1.5).path(red,[26,13,28,18,27,22],1)
   .path(red,[13,11,10,5,6,3,3,3],1).path(red,[16,11,17,6,20,4,23,4],.5)
  for(let i=0;i<4;i++)s.line(12+i*4,27,10+i*4+d,30,red)
  grin(s,14,17,2)
  return s.outline()
}

function dumpling(f) {
  const s=new Sprite(40,36),n=[0,1,0,-1][f]
  s.oval(20,20,17,11,'c66359').oval(20,19,16,10,'f8ac72')
  for(let x=6;x<35;x+=5) {
    const y=9+Math.round((x-20)**2/36)
    s.oval(x,y,3,5,'b45855').oval(x-1,y,2.5,4,coin).line(x-2,y-2,x-1,y-3,snow)
  }
  s.oval(20,20,14,8,'fee09c').path('fff1bf',[8,19,11,16,20,13,29,16,32,20])
  s.line(9,26,31,26,'df9258',1.5)
  grin(s,20,18+n,6,true)
  return s.outline()
}

function ice(f) {
  const s=new Sprite(32,40),d=[-2,-1,2,0][f]
  s.box(14,27,18,37,'dc9158').box(15,28,17,36,'ffde97')
   .oval(16,11,11,8,'ae4cb1').box(5,11,26,28,'ae4cb1')
   .box(6,11,25,25,'fa5883').oval(16,11,10,7,'fa5883')
   .box(6,19,25,24,'ffa4af').box(6,22,25,24,milk)
   .oval(10,25,2,3+d/2,milk).oval(21,25,2,3-d/2,milk)
   .path('ffe0d3',[8,12,9,9,12,7,18,6],1).dot(8,14,rice)
  grin(s,16,15,3,true)
  return s.outline()
}

function ramen(f) {
  const s=new Sprite(54,52),d=[0,-1,0,1][f]
  for(const i of [16,22,28])s.path('ffc669',[i,18,i-2,12,i+1+d,8,i+2,3],1)
  s.line(31,24,45,3,'efa357',2).line(31,23,49,8,'bc634a',2).line(36,17,47,8,snow,.5)
   .box(16,42,37,48,'6e245e').line(16,47,37,47,coin)
   .poly('82164d',[3,22,51,22,48,32,42,41,34,45,18,45,11,40,6,32])
   .poly('fa3553',[5,23,48,23,46,32,41,39,32,43,19,43,12,38,9,32])
   .oval(27,22,24,8,'ffedc4').oval(27,21,22,6,'d56543').oval(27,22,20,5,'fe982f')
  for(let i=0;i<5;i++)s.path('ffe36f',[13+i,20+i,19+i,23+i,24+i,19+i,31+i,20+i,35+i,17+i],.5)
  s.oval(14,17+d,7,7,'c58271').oval(14,16+d,6,6,milk).oval(14,16+d,3.5,3.5,coin)
   .poly('44b385',[33,21,34,11,42,12,43,19,39,22]).line(35,12,40,13,'87f5ac')
   .oval(32,19-d,5,5,snow).path(rose,[28,20-d,29,17-d,33,16-d,35,18-d,33,21-d,31,20-d,32,19-d])
  s.path('ff9571',[6,28,14,31,26,32,39,31,47,28],1.5).line(11,35,16,40,coin)
  grin(s,27,33,6,true)
  return s.outline()
}

import { creature } from './creatures.mjs'
import { pages, rosterText } from './roster.mjs'
import { writeFileSync } from 'node:fs'

export function spirits(limit=pages.length){
  const book=new Sprite(12*52,limit*48,'211e45')
  const recipes={rice:riceball,bat,jelly,lantern,shrimp,dumpling,tea,ice,ramen,
    royalbat:f=>bat(f,true),oni:f=>lantern(f,true)}
  writeFileSync('Game/Assets/Resources/Spirits.txt',rosterText())
  for(const [district,[,tint,list]] of pages.slice(0,limit).entries())
    for(const [slot,[,key]] of list.entries()){
      const id=district*12+slot
      const frames=new Sprite(4*56,52)
      for(let f=0;f<4;f++) {
        const s=recipes[key]?.(f) ?? creature(key,f,id)
        add('mob'+id+'_'+f,s.art)
        frames.paste(s,56*f+28-Math.round(s.art.w/4),26-Math.round(s.art.h/4))
        if(f===0){
          book.paste(s,slot*52+26-Math.round(s.art.w/4),district*48+24-Math.round(s.art.h/4))
          book.line(52*slot,district*48+47,52*slot+51,district*48+47,tint,.5)
        }
      }
      if([0,1,2,3,4,5,6,7,11,12,24,36,49,64,77,88,99,111].includes(id))frames.art.save('Site/art/spirit-'+id+'.png')
    }
  book.art.save('Builds/spirits.png')
}
