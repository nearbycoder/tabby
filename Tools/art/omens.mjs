// Each district has a different motif. Keep the center bright and the outline
// dark so the moving dots stay legible at small sizes on a busy rooftop.
import {Sprite,add,ink,rose,coin,snow,sky} from './pixels.mjs'
const night='541552',honey='fc8c2e',scarlet='ec334f',pink='ff9bba',ice='a5efff',indigo='5550a6'
const round=Math.round
function shape(s,points,r,r2,c) {
  const p=[]
  for(let i=0;i<points*2;i++) {
    const a=i*Math.PI/points-Math.PI/2
    p.push(round(16+Math.cos(a)*(i%2?r2:r)),round(16+Math.sin(a)*(i%2?r2:r)))
  }
  s.poly(c,p)
}
export function omens() {
  for(let i=0;i<10;i++) {
    const s=new Sprite(32,32)
    switch(i) {
      case 0: // Narutomaki and a swirl of broth
        shape(s,11,14,11,scarlet); shape(s,11,12,10,'ffddb1')
        s.oval(16,15,9,9,snow).path('fc4860',[8,17,10,11,15,8,21,10,23,16,20,20,15,22,12,18,14,14,17,14,18,16],1.7);break
      case 1: // Glacé cherry
        s.oval(16,19,11,10,'b61f66').oval(16,17,11,9,rose).oval(13,16,6,6,'ff837c')
          .path(night,[13,11,16,8,22,3],2).poly('82ed97',[18,8,10,8,6,2,14,3])
          .line(10,12,8,16,snow,2).dot(12,11,snow);break
      case 2: // Wave crest
        s.oval(16,16,13,13,indigo).oval(16,15,12,12,'4181f6').oval(14,13,10,10,sky)
          .path(snow,[4,14,8,7,17,5,24,9,25,17,21,22,17,23,12,18,13,13,18,12],2)
          .poly('5157cc',[5,19,9,15,11,22,20,27,11,27]);break
      case 3: // Flower
        for(let j=0;j<5;j++){
          let a=j*Math.PI*.4-1.57,x=round(16+8*Math.cos(a)),y=round(16+8*Math.sin(a))
          s.oval(x,y,6,6,'d53464').oval(x,y-1,5,5,pink).line(x-2,y-2,x,y-3,snow)
        }
        s.oval(16,16,5,5,honey).oval(16,15,4,4,coin).oval(15,14,2,2,snow);break
      case 4: // Coin from the arcade
        s.oval(16,16,13,13,'d64955').oval(16,14,13,12,coin).oval(16,15,10,10,'b84364')
          .oval(16,16,9,9,honey)
        shape(s,4,10,4,snow)
        s.line(8,5,12,4,snow,1.5).dot(9,6,snow);break
      case 5: // Parade ball
        s.oval(16,16,13,13,'a02662').oval(16,15,13,12,rose)
          .poly('fff2db',[5,10,10,5,18,4,16,13,9,21,4,19]).poly('74f6f5',[16,13,25,8,28,17,24,22])
          .poly(coin,[16,12,21,26,14,27]).oval(15,13,5,5,scarlet).oval(15,12,3,3,snow);break
      case 6: // Spirit flame
        s.poly('c63366',[6,26,4,16,9,19,9,9,12,3,16,10,22,15,25,11,27,21,21,28,13,30])
          .poly('ff692f',[9,25,9,19,13,20,13,10,16,16,22,21,24,18,22,26,14,28])
          .poly('fff186',[13,25,14,17,20,22,19,26,15,28]).oval(16,24,2,3,snow);break
      case 7: // Furnace gear
        for(let k=0;k<4;k++){
          let a=k*Math.PI/4,x=round(12*Math.cos(a)),y=round(12*Math.sin(a))
          s.line(14-x,14-y,14+x,14+y,'ed6235',4)
        }
        s.oval(16,16,11,11,coin).oval(16,16,8,8,'a63050').oval(16,16,5,5,scarlet)
          .oval(16,16,4,4,snow).line(10,9,14,7,snow);break
      case 8: // Bat
        for(const sign of [-1,1]){
          const p=[]
          for(const [x,y] of [[1,16],[5,8],[10,6],[14,14],[10,14],[9,18],[6,17],[4,22]])p.push(16+sign*x,y)
          s.poly('cf6fec',p).line(16+sign*4,14,16+sign*9,8,snow)
        }
        s.poly(night,[10,10,16,14,22,10,22,21,16,26,10,21]).oval(16,18,6,6,rose).line(13,17,14,18,snow,1.5).line(18,18,19,17,snow,1.5);break
      case 9: // Nova
        shape(s,6,15,8,'bf65f4');shape(s,6,11,6,pink)
        s.oval(16,16,6,6,'8c55ee').oval(16,16,4,4,sky)
        shape(s,4,8,2.5,snow);break
    }
    add('omen'+i,s.outline(ink).art)
  }
}
