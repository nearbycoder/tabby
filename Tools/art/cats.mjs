import { Pixels, Sprite, mix, ink, snow, sky, coin, add } from './pixels.mjs'

// Base coat, light, shadow, stripes, scarf, scarf shadow, iris.
// The first four are free colorways of Gizmo. The others are Night Market outfits.
export const cats=[
  ['Gizmo', 'ff963a ffd06a e66028 9c341c ff334d b51546 fd9130'],
  ['Smoke', '8793b8 ccdef6 576383 374063 27e6d3 177793 64fafe'],
  ['Cream', 'ffe6ad fff8dc ecac74 bc684a ec6288 ac2c79 87ecaf'],
  ['Cocoa', 'ba7552 efb770 87483e 572636 ffbe30 bf5528 ffbd64'],
  ['Sprout','abd858 ecff98 51a970 277460 50e7b8 176678 5bdb8e'],
  ['Mochi', 'f4ede6 ffffff d7bddc c68cac ff6999 b72f70 7ed2ff'],
  ['Pepper','585574 9896b1 312c52 211638 fa485c b22250 ffc955'],
  ['Miso',  'e29357 ffd989 b95735 793132 58c8ff 1b619f 83f3bf'],
  ['Luna',  '6973d1 b4bcff 464393 29275b 9b76ff 43269e e997fd'],
  ['Nova',  'ff8bbc ffd4dc df569c 9c3076 51eff9 4b65c9 7dfcff'],
  ['Ember', 'ef5845 ffa657 bb2844 671837 ffb230 f04d26 fff72e'],
  ['Regal', 'ffca4a fff48b e58921 ae5626 c563ff 6b31ac 56eaea']
]

function head(n,f) {
  const [base,light,shade,stripe,scarf,low,iris]=cats[n][1].split(' ')
  const h=new Sprite(32,30)
  const cream='fff5d9', blush='fe967d',pink='ff7885',sh='efc0a4'
  // The ears angle out as Gizmo pounces.
  const tip=f===9?4:f===10?5:f===1?0:1
  for(const sign of [-1,1]){
    const ear=new Sprite(16,19)
    ear.poly(shade,[3,15,2,tip+1,4,tip,13,7,14,14])
       .poly(base,[3,12,3,tip+1,5,tip+1,12,7,10,10])
       .line(3,tip+1,4,tip+1,light).line(4,tip+1,9,tip+6,light)
       .poly(stripe,[4,13,3.5,tip+2.5,10,10])
       .poly(pink,[4.5,12.5,4,tip+4,9.5,10])
       .poly('ffafab',[5.5,11,5,tip+6.5,8,10])
       .poly(cream,[4.5,12,5,9,6,10.5,7,8,8,10,6,12])
       .line(3,tip+1,4.5,tip+1.5,cream,.5)
    h.paste(ear,sign===-1?0:15,1,sign===1)
  }
  h.oval(15,15,12,10,shade)
    .poly(shade,[5,13,2,16,4,16,1,19,5,19,3,21,10,23,20,23,27,22,26,20,29,20,27,17,29,17,25,13])
    .oval(15,14,12,9,base)
    .poly(base,[5,13,2,16,5,16,2,18,4,18,5,19,8,19,9,14])
    .poly(base,[26,15,28,17,26,17,28,19,24,20,23,16])
    .path(light,[5,10,8,7,11,6,12,6,14,5,18,5,21,6,23,7])
    .line(7,9,10,7,light)
    .poly(stripe,[10,7,12,6,13,10,11,9])
    .poly(stripe,[15,5,18,5,17,9,16,11,15,9])
    .poly(stripe,[21,6,23,7,21,10,20,10])
    .line(16,5,17,5,shade)
    .poly(stripe,[3,14,7,15,4,16])
    .poly(stripe,[4,18,7,17,5,19])
    .poly(stripe,[26,14,24,15,27,16])
    .line(25,17,27,18,stripe)
    .poly(sh,[6,20,10,19,16,17,24,18,26,21,22,24,19,25,13,25,9,24,5,21])
    .poly(cream,[6,20,12,19,16,16,18,14,19,17,24,19,26,20,22,23,18,24,13,24,10,23])
    .poly(cream,[6,19.5,9.5,18.5,13,18,16,16.5,17,15.5,18.5,17,26.5,19,25,20,25.5,21,21,22,11,22])
    .poly(cream,[9,22,11,23.5,11,22,14,24,20,24,22,22,24,21,7,21])
    .path(mix(base,light,.6),[5.5,11,7,9.5,6.5,11,9,8,7.5,11],.5)
    .path(light,[4.5,13,6,11.5,5.5,13,7,12],.5)
    .line(13,6,14.5,5.5,cream,.5)
    .line(15.5,6,16.5,5.5,mix(shade,light,.6),.5)
    .line(21.5,7,22,6.5,shade,.5)
  if(n===6)h.poly(cream,[14,17,16,12,18,11,19,13,20,18,16,20])
  if(n===7)h.poly('4b2c3b',[3,13,6,9,10,7,11,12,8,15,6,16])
  if(n===11)h.line(9,8,10,7,snow).line(22,8,23,8,snow)
  for(const [x,sign] of [[10,1],[22,-1]]) {
    if(f===2||f===11)h.path(ink,[x-2,16,x-1,15,x+1,15,x+2,16])
    else if(f===10)h.path(ink,[x-2*sign,13,x+sign,15,x-2*sign,17],1)
    else {
      h.oval(x,15,3,3.5,ink).oval(x,15,2.5,3,cream)
        .oval(x+.5,15,2.5,3,ink)
        .oval(x+.5,15.5,2,2,mix(iris,ink,.55)).oval(x+.5,16.5,1.5,1,iris)
        .oval(x+.5,14.5,1.5,1.5,ink).line(x,17.5,x+1,17.5,mix(iris,snow,.4),.5)
        .oval(x-.5,13.5,1,1,'ffffff').dot(x+1.5,15,'fffaf0').dot(x+2,15,'fffaf0')
      if(f===9 || f===5 || f===6){
        h.line(x-sign*2,11,x+sign*2,13,ink).dot(x,12,ink).dot(x,13,snow)
      }else h.line(x-1,11,x+1,11,light)
    }
    h.oval(x-sign*2.5,19,1.5,.5,blush).dot(x-sign*3,19,'fe636a').dot(x-sign*2,19,'fe636a')
  }
  h.poly('9a3246',[15.5,18.5,16.5,18,18,18,18.5,18.5,17,20])
   .line(16,18.5,18,18.5,pink,.5).dot(16.5,18.5,snow)
  if(f===11||f===9||f===5||f===8)h.box(15,20,19,21,ink).line(16,22,18,22,ink).line(16,21,18,21,pink).dot(19,20,snow)
  else h.path('622339',[14,20,15,21,16,21,17,20,18,21,19,21,20,20])
  h.line(5.5,18.5,0,17.5,cream,.5).line(6,20,1,21,cream,.5).line(25,18.5,30,17.5,cream,.5).line(25.5,20,30,21,cream,.5)
  h.dot(11,20,'d99982').dot(12,19.5,'d99982').dot(21,19.5,'d99982').dot(22,20,'d99982')
  h.outline()
  // Wardrobe pieces are separate silhouettes, even when viewed as tiny portraits.
  const a=new Sprite(38,34)
  switch(n) {
    case 4: // Sprout
      a.line(18,9,17,5,'2e8060',2).poly('3ec574',[17,6,12,6,9,2,14,2,17,4])
       .poly('64dd4e',[18,7,19,3,25,1,23,5]).line(18,7,22,4,'299766').line(11,2,14,2,'e2ff71')
      break
    case 5: // Mochi
      for(const [x,y] of [[10,7],[7,9],[13,9],[8,12],[12,12]])a.oval(x,y,2,2,'fb609d').line(x-1,y-1,x+1,y-1,'ffbde7')
      a.oval(10,10,1,1,coin).dot(10,9,snow);break
    case 6: // Pepper
      a.poly('b21f4c',[7,9,2,7,4,12,1,14,8,13])
       .path(scarf,[7,10,16,8,22,8,29,10],2).path('ff956a',[8,10,18,8,23,8,28,10])
       .box(16,8,20,10,snow).dot(18,9,scarf)
      break
    case 7: // Miso
      a.box(12,5,24,9,'cdc9ed').box(13,5,23,8,'ffefef')
      for(const [x,y] of [[13,5],[18,4],[23,5]])a.oval(x,y,4,3,'fffaff').dot(x-1,y-1,snow)
      a.line(15,6,15,7,'c6badf').line(21,6,21,7,'c6badf');break
    case 8: // Luna
      a.poly('4f378d',[5,10,10,9,15,1,21,2,24,5,20,4,24,9,29,11,23,12,12,11])
       .poly('9d71ed',[12,8,15,2,19,2,16,4,15,8]).line(11,8,23,9,'ff9e52',2)
       .line(7,10,27,11,'7d57db').oval(18,8,2,2,coin).dot(19,7,snow).oval(19,7.5,1.5,1.5,'603fb9')
       .line(15,4,15,5,snow,.5).line(14.5,4.5,15.5,4.5,snow,.5).dot(21,3,snow)
      break
    case 9: // Nova
      a.path('3b368d',[6,17,6,12,11,7,17,5,22,5,29,9,31,14,31,18],2)
       .path(sky,[7,11,12,6,17,5,22,5,29,9])
      for(const x of [6,31])a.oval(x,18,3,5,'70349c').oval(x-1,17,2,4,'1eb9d4').oval(x-1,17,1,2,'adffff')
      break
    case 10: // Ember
      for(const [x,s] of [[10,1],[26,-1]])a.poly('822339',[x,10,x-2*s,4,x+3*s,7,x+4*s,10])
        .poly(coin,[x,8,x-2*s,3,x+2*s,6,x+3*s,9]).dot(x,6,snow)
      break
    case 11: // Regal
      a.poly('d66a27',[10,3,14,6,18,1,22,6,26,3,24,9,12,9])
       .poly(coin,[10,3,14,6,18,1,22,6,26,3,24,8,12,8])
       .line(13,8,23,8,'ffec88').oval(18,6,1,2,'f23064').dot(18,5,snow).dot(13,7,sky).dot(23,7,sky)
      break
  }
  return new Sprite(38,34).paste(h,3,4).paste(a.outline())
}

export function cat(n,f) {
  const [base,light,shade,stripe,scarf,low]=cats[n][1].split(' ')
  const p=new Sprite(44,44), body=new Sprite(44,44)
  const hop=[0,-1,0,0,-1,-2,0,-1,-2,-1,1,-2][f]
  const tail=[0,-2,1,-2,0,2,1,-1,-2,2,3,-3][f]
  const wave=[0,-2,0,-1,0,2,0,-1,1,-3,4,-2][f]
  const shift=f===9?3:0
  const h=head(n,f)
  // Articulated striped tail, alternating planted feet, then the scarf trails behind.
  const t=new Sprite(44,44)
  for(let i=0;i<=14;i++) {
    const a=i/14
    const x=Math.round(3+16*a*a),y=Math.round(24+tail+(12-tail)*Math.sin(a*Math.PI/2))
    const col=[stripe,base,stripe,base,stripe][Math.floor(i/3)]
    t.oval(x,y,2,2,col).line(x-1.5,y-1,x-1.5,y,col===base?light:shade,.5)
  }
  p.paste(t.outline())
  const k=[0,0,0,1,3,4,0,-3,-4,5,-1,3][f]
  for(const s of [-1,1]){
    const x=22+s*(5+k),y=38+(s*k>1?-2:0)+(f===11?-2:0)
    body.oval(x,y-2,3,3,shade).oval(x,y,3,2,'deb19e').oval(x,y-1,3,1,snow)
  }
  body.oval(22,32+hop,9+shift,6,shade).oval(23,31+hop,8+shift,6,base)
      .line(14,31+hop,17,32+hop,stripe).line(15,34+hop,17,34+hop,stripe)
      .oval(25+shift,33+hop,5,4,'f3be9d').oval(25+shift,32+hop,5,4,snow)
  for (const s of [-1,1]) {
    const x=24+s*5-k,y=(f===9||f===11?32:36)+hop+(s*k>0?1:0)
    body.oval(x,y-2,2.5,3,stripe).oval(x,y-2,2,2,base).oval(x,y,2,2,'eebea6').oval(x,y-.5,2,1.5,snow)
      .line(x-.5,y+.5,x-.5,y+1,'eebea6',.5).line(x+1,y+.5,x+1,y+1,'eebea6',.5)
  }
  p.paste(body.outline())
  const scarfEnd=new Sprite(44,44)
  scarfEnd.poly(low,[18,28+hop,8,25+wave,2,26+wave,5,28+wave,2,30+wave,10,29+wave,16,32+hop])
    .path(scarf,[16,29+hop,9,26+wave,5,26+wave],2).line(5,26+wave,9,26+wave,'ffaba1')
    .oval(23+shift,29+hop,9,2,low).line(16+shift,29+hop,30+shift,29+hop,scarf,2)
  p.paste(scarfEnd.outline()).paste(h,5+shift,1+hop+(f===5||f===8?0:1))
  const bx=26+shift,by=32+hop
  p.oval(bx,by,2.5,2.5,ink).oval(bx,by,2,2,'d96621').oval(bx,by-.5,1.5,1.5,coin)
    .line(bx-1,by-1,bx-.5,by-1.5,snow,.5).oval(bx+.5,by+.5,.5,.5,'81312c').line(bx+.5,by+.5,bx+.5,by+2,'81312c',.5)
  return p.art
}

export function makeCats(){
  const parade=new Sprite(44*6,44*2,'262050')
  for(let n=0;n<cats.length;n++) {
    for(let f=0;f<12;f++)add('cat'+n+'_'+f,cat(n,f))
    const face=head(n,0).art
    add('face'+n,face)
    parade.paste(cat(n,0),44*(n%6),44*Math.floor(n/6))
    const poses=new Sprite(44*6,44)
    for(let i=0;i<6;i++)poses.paste(cat(n,i+3),44*i,0)
    poses.art.save('Site/art/'+cats[n][0].toLowerCase()+'.png')
  }
  parade.art.scale(3).save('Builds/crew.png')
  const icon=new Pixels(64,64,'181741')
  for(let i=0;i<15;i++)icon.oval(32,30,38-i,38-i,['202361','2c3387','313b9d','4452c0','6273d0'][Math.floor(i/3)])
  icon.paste(cat(0,0),-15,-3)
  icon.scale(16).save('Game/Assets/Icon.png')
  for(const size of [1,3,8])icon.scale(size).save('Site/art/app-'+64*size+'.png')
  head(0,0).art.save('Site/art/face.png')
}
