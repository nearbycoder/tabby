// Playable surfaces. Keep the highest contrast on the edges of the arenas so
// that tiny pickups and the coral hazard rings always sit above these textures.
import { Pixels, mix, rng, add } from './pixels.mjs'

const styles = [
  ['slate','393e6a','8689c0','171c37','ac7892'],
  ['boards','49375b','ad7593','281e41','a95a75'],
  ['ripples','254768','69acbb','102a44','4994aa'],
  ['moss','294957','6ca995','132e39','599372'],
  ['chips','383062','897ad9','1c1443','9865e3'],
  ['toys','4d3d57','af927c','2a233e','a17a61'],
  ['tatami','403963','bd94a6','25183c','aa815b'],
  ['iron','493445','ac7280','241929','f27848'],
  ['ivy','392958','906ca8','1b1833','91629a'],
  ['star','293f63','91b6de','11233d','4ea4db']
]
const dark='0b102c'
function stars(p,x,y,tone){
  p.poly(tone,[x,y-7,x+2,y-2,x+7,y-2,x+3,y+1,x+4,y+6,x,y+3,x-5,y+6,x-3,y+1,x-7,y-2,x-2,y-2])
}
function deck(n,alt) {
  const [kind,base,hi,lo,tint]=styles[n], rnd=rng(n*911+alt*1243+78261)
  const w=176,h=128, p=new Pixels(w,h,mix(lo,base,.28))
  const wood=['boards','ivy','toys'].includes(kind), metal=['chips','iron','star'].includes(kind)
  function bolt(cx,cy,c){
    p.oval(cx,cy,2,2,mix(c,lo,.63)).line(cx-1,cy-1,cx+1,cy-1,mix(c,hi,.39)).dot(cx,cy,c)
  }
  function block(x,y,bw,bh) {
    const c=mix(base,rnd(2)?hi:lo,rnd(8)/90)
    const bright=k=>mix(c,hi,k), shade=k=>mix(c,lo,k)
    const right=x+bw-1, bottom=y+bh-1
    p.box(x+1,y+1,right,bottom-1,shade(.44))
    p.box(x+1,y+2,right-1,bottom-3,c)
    p.line(x+2,y+1,right-3,y+1,bright(wood?.2:.29))
    p.line(x+1,y+2,x+1,bottom-3,bright(.15))
    p.line(x+3,y+2,x+rnd(bw-12)+7,y+2,bright(.15))
    p.line(x+3,bottom-3,right-1,bottom-3,shade(.19))
    for(let i=0;i<20;i++){
      const left=x+5+rnd(bw-16), top=y+4+rnd(bh-9)
      const length=2+rnd(wood?31:13)
      p.line(left,top,Math.min(right-3,left+length),top,i%2?bright(.09):shade(.14))
    }
    if(wood) {
      for(let j=0;j<4;j++){
        const u=x+4+rnd(bw-55),v=y+6+rnd(bh-12)
        p.path(j%2?shade(.31):bright(.09),[u,v,u+10,v,u+14,v+2,u+20,v+2,u+26,v,u+47,v])
      }
      bolt(x+6,y+bh/2,c);bolt(right-6,y+bh/2,c)
      const ox=x+16+rnd(bw-29),oy=y+8+rnd(bh-16)
      p.oval(ox,oy,8,3,shade(.26)).oval(ox,oy,6,2,c).oval(ox,oy,3,1,shade(.37))
      if(kind==='toys'&&!rnd(3))stars(p,x+23,y+bh/2,bright(.2))
      if(kind==='ivy'&&!rnd(2)){
        let u=x+10+rnd(bw-56),v=bottom-6
        for(let k=0;k<6;k++){
          const z=v-Math.round(2*Math.sin(k*1.3))
          p.line(u,z,u+8,v,shade(.52)).oval(u+3,z-2,3,1,mix(c,tint,.33));u+=7
        }
      }
    } else if(metal) {
      for(let xx of [x+6,right-6])for(let yy of [y+6,bottom-7])bolt(xx,yy,c)
      p.line(x+12,y+5,right-13,y+5,shade(.25)).line(x+12,bottom-6,right-13,bottom-6,bright(.1))
      if(kind==='iron'){
        if(rnd(4)===0)for(let j=0;j<6;j++){
          const u=x+12+j*9
          p.line(u,y+35,u+10,y+22,shade(.7),2).line(u+2,y+36,u+12,y+23,bright(.13))
        }
        for(let j=0;j<19;j++)p.oval(x+5+rnd(bw-8),y+4+rnd(bh-9),rnd(4),rnd(2),mix(c,tint,.09))
      } else {
        const u=x+13+rnd(12),v=y+16+rnd(20)
        p.path(mix(c,tint,.40),[u,v,u+16,v,u+24,v+8,u+48,v+8])
        p.oval(u+49,v+8,2,2,mix(c,tint,.47)).dot(u+49,v+8,c)
        p.path(shade(.41),[u,v+4,u+14,v+4,u+22,v+12,u+29,v+12])
        p.box(right-25,bottom-9,right-14,bottom-7,shade(.7)).line(right-24,bottom-8,right-18,bottom-8,mix(c,tint,.71))
        p.line(x+8,y+1,x+25,y+1,mix(c,tint,.6))
      }
    } else if(kind==='tatami'){
      for(let j=5;j<bh-6;j+=3)p.line(x+5,y+j,right-4,y+j,shade(.15))
      p.box(x+1,y+1,x+6,bottom,shade(.66))
      for(let j=3;j<bh-3;j+=10)p.path(mix(c,tint,.42),[x+1,y+j+3,x+3,y+j,x+6,y+j+3,x+3,y+j+6,x+1,y+j+3])
    } else {
      if(!rnd(3)){
        const u=x+8+rnd(bw-33)
        p.path(shade(.4),[u,y+1,u+4,y+6,u+3,y+9,u+10,y+13,u+11,y+15])
          .line(u+5,y+8,u+11,y+6,shade(.3)).line(u+6,y+10,u+10,y+12,bright(.14))
      }
      if(kind==='ripples'||kind==='slate'&&!rnd(6)){
        const u=x+15+rnd(bw-32),v=y+8+rnd(bh-18)
        for(let i=0;i<3;i++){
          const xx=u+(i===1?6:i===2?-6:0),yy=v+(i?4:0)
          for(let j=0;j<2;j++)p.path(mix(c,tint,kind==='slate'?.26:.34),[xx-5+j*2,yy,xx-3+j,yy-3+j,xx,yy-4+j*2,xx+3-j,yy-3+j,xx+5-j*2,yy])
        }
      }
      if(kind==='moss'){
        for(let i=0;i<29;i++){
          const u=rnd(24),v=rnd(10)
          p.oval(x+u,bottom-v,rnd(5),rnd(3),mix(c,'47906d',rnd(6)/12))
          if(!rnd(4))p.line(x+u,bottom-v,x+u+2,bottom-v-3,mix(c,'8ebd77',.32))
        }
      }
    }
  }
  const rows=metal||kind==='tatami'?2:4
  const bw=kind==='boards'||kind==='ivy'?176:88
  for(let row=0;row<rows;row++) {
    const offset=metal||kind==='tatami'?0:row%2*bw/2
    for(let x=-offset;x<w;x+=bw)block(x,row*h/rows,bw,h/rows)
  }
  return p
}
export function terrain(){
  for(let n=0;n<styles.length;n++)for(let k=0;k<4;k++)add('deck'+n+'_'+k,deck(n,k))
}
