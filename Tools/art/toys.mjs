// Five personalities in each family. The effect order also sets the accent
// color on the card, the projectile trail and the little sparks on impact.
import {Sprite,ink,snow,coin,rose,mix,sky,add} from './pixels.mjs'
import {readFileSync,writeFileSync} from 'node:fs'
export const effects=['Knockback','Chill','Burn','Chain spark','Life steal']
export const colors=['ffcb51','58edff','ff724b','ce94ff','72f8ae']
export const families=[
 ['Volley','Fires at the closest spirit','Adds a split volley',[
   ['Lucky Fish','fish',.48,11],['Snow Pea','pea',.39,8],['Hot Sauce','pepper',.68,12],['Star Candy','star',.57,10],['Clover Coin','coin',.46,9]]],
 ['Orbit','Circles you on a string','Opens a second orbit',[
   ['Yarn Ball','yarn',.41,14],['Glacier Ring','crystal',.52,14],['Sunflower','flower',.48,12],['Disco Ball','disco',.54,14],['Moon Pearl','pearl',.46,13]]],
 ['Zap','Zaps a chain of spirits','Lightning jumps twice more',[
   ['Jingle Bell','bell',1.1,14],['Polar Plug','plug',1.35,16],['Lava Lamp','lava',1.45,16],['Cloud Nine','cloud',1.3,12],['Lucky Bamboo','bamboo',1.28,14]]],
 ['Rain','Drops from above in a splash','Drops a second splash',[
   ['Pudding Cup','pudding',1.1,21],['Snow Globe','globe',1.28,22],['Fire Comet','comet',1.48,24],['Soda Pop','soda',1.35,20],['Matcha Mug','mug',1.08,18]]],
 ['Pulse','Sends out a circular pulse','Echoes each pulse',[
   ['Bass Drum','drum',1.48,23],['Mint Bubble','bubble',1.2,16],['Volcano','volcano',1.55,19],['Boom Box','boombox',1.42,17],['Temple Gong','gong',1.64,22]]],
 ['Buddy','A friend shoots at spirits','Calls a second friend',[
   ['Honey Bee','bee',.48,10],['Snow Finch','bird',.58,11],['Pocket Drake','drake',.72,12],['Robo Mouse','mouse',.64,11],['Jade Turtle','turtle',.8,15]]],
 ['Swipe','Sweeps a wide arc ahead','Swipes behind you too',[
   ['Paw Mitt','paw',.76,19],['Frost Fan','fan',.88,20],['Sizzle Wand','wand',.93,19],['Neon Ribbon','ribbon',.8,16],['Palm Frond','leaf',.78,16]]],
 ['Trail','Leaves a surprise in your wake','Leaves a double trail',[
   ['Jackbox','box',.86,23],['Ice Tray','cube',.72,17],['Chili Oil','jar',.96,20],['Pop Rocks','rocks',.82,16],['Catnip Bag','bag',.8,18]]],
 ['Return','Flies out and back again','Throws a twin on return',[
   ['Yo-yo','yoyo',.93,13],['Arctic Disc','disc',.81,10],['Fire Kite','kite',1.18,13],['Paper Plane','plane',1,11],['Duck Float','duck',1.12,13]]],
 ['Beacon','Plants a toy that fires nearby','Keeps two toys active',[
   ['Pinwheel','wheel',.49,10],['Ice Castle','castle',.61,12],['Festival Lamp','lamp',.67,12],['Plasma TV','tv',.59,10],['Lucky Pot','pot',.65,12]]]
]

export function icon(key,c) {
  const s=new Sprite(28,28),d=mix(c,'4d2265',.56),l=mix(c,snow,.6)
  const red='fd475d', pink='ff87b8',navy='3c326e',orange='ff8747',green='55cc89',white='fff9e6',blue='5695ec',tan='c98053'
  function orb(x,y,a,b,col=c){
    s.oval(x,y,a,b,mix(col,navy,.55)).oval(x-.5,y-.5,a-.5,b-1,col)
    s.oval(x-a*.4,y-b*.5,Math.max(1,a*.22),Math.max(.5,b*.14),mix(col,snow,.78))
  }
  function box(x,y,r,b,col=c) {
    s.box(x,y,r,b,mix(col,navy,.55)).box(x+1,y+1,r-1,b-2,col)
     .line(x+1,y+1,r-1,y+1,mix(col,snow,.7),.5)
  }
  function star(x,y,a,b,col=c,n=5){
    let p=[]
    for(let i=0;i<2*n;i++){
      const u=Math.PI*(i/n-.5)
      p.push(Math.round(x+Math.cos(u)*(i%2?b:a)),Math.round(y+Math.sin(u)*(i%2?b:a)))
    }
    s.poly(col,p)
  }
  function ray(x,y,n,rad,col=c){
    for(let i=0;i<n;i++){
      const a=i/n*Math.PI*2
      orb(x+rad*Math.cos(a),y+rad*Math.sin(a),3,3.5,col)
    }
  }
  switch(key) {
    case 'fish':
      s.poly(orange,[2,8,10,13,2,21,4,14]).poly(orange,[10,10,11,5,18,10])
      orb(15,14,10,6);s.oval(19,13,1.5,1.5,ink).dot(19,12.5,snow).path(orange,[13,12,10,14,13,16],1)
      break
    case 'pea':
      s.poly(green,[4,12,10,20,23,7,24,17,13,24,5,21])
      for(let i=0;i<3;i++)orb(8+i*5,16-i*4,4.5,5);break
    case 'pepper':
      s.poly(red,[3,23,11,17,12,9,18,6,22,11,20,18,14,22])
       .path(orange,[12,19,16,15,16,10]).path(green,[13,8,17,7,19,4,23,4],2)
      break
    case 'star':
      star(14,14,12,6,d);star(13,13,11,5);star(13,13,6,2,white,4);break
    case 'coin':
      orb(14,14,10,11,coin);orb(13,13,8,8,orange);ray(13,12,4,3,c);s.line(14,14,15,18,green);break
    case 'yarn':
      s.path(pink,[22,16,24,22,19,24,9,23,4,24],1)
      orb(13,13,10,10,'ff6998')
      for(let i=0;i<4;i++)s.path(i%2?'b83375':'ffc6c4',[5+i,13+i*2,10+i*2,8+i*2,17+i,6+i*2],.5)
      s.path('ffcccd',[10,5,17,10,21,17],1);break
    case 'crystal':case 'rocks':
      for(let i=0;i<3;i++){
        const x=8+i*6,Y=i===1?3:9
        s.poly(d,[x-4,17,x-3,Y+5,x,Y,x+4,Y+4,x+4,17,x,22])
         .poly(c,[x-3,Y+6,x,Y,x+2,Y+5,x,20]).line(x-1,Y+5,x,Y+2,white,.5)
      }
      if(key==='rocks')star(21,6,4,1,coin,4)
      break
    case 'flower':ray(14,14,9,8,c);orb(14,14,6,6,coin);break
    case 'disco':
      s.line(14,2,14,6,steel());orb(14,15,10,10)
      for(let i=-2;i<=2;i++)for(let j=-2;j<2;j++)if(i*i+j*j<6)s.box(13+i*3,14+j*3,14+i*3,15+j*3,[d,l,sky,pink][(i+j+4)%4])
      star(8,8,5,1,white,4);break
    case 'pearl':case 'bubble':
      orb(14,14,10,10);orb(14,14,8,8,key==='bubble'?blue:l)
      s.path(snow,[6,13,9,8,13,7]).line(17,20,20,17,white,.5)
      if(key==='bubble')orb(21,6,3,3)
      break
    case 'bell':
      orb(14,6,3,3,orange);orb(14,15,9,9)
      s.line(5,16,22,16,orange,1.5).oval(14,18,2,2,ink).line(14,18,14,24,ink,1.5);break
    case 'plug':
      s.path(d,[13,17,13,22,18,24,22,22],2).line(9,3,9,10,steel(),2).line(16,3,16,10,steel(),2)
      orb(13,13,8,7);box(5,9,21,12);break
    case 'lava':
      s.poly(navy,[9,3,19,3,22,24,6,24]).poly('872c6a',[10,6,18,6,20,20,8,20])
      orb(15,10,3,3);orb(12,16,3,4,coin);s.line(9,22,19,22,c);break
    case 'cloud':
      star(14,18,7,3,coin,4);orb(9,12,6,5);orb(19,12,6,5);orb(14,9,6,6)
      s.poly(coin,[13,14,18,14,15,18,18,18,11,25,13,20,10,20]);break
    case 'bamboo':
      for(const x of [7,14]){
        box(x,x===7?8:3,x+5,23,green)
        s.line(x,14,x+5,14,coin).line(x+1,10,x+1,19,c,.5)
      }
      s.poly(c,[16,15,21,9,25,9,22,14]);break
    case 'pudding':
      s.oval(14,21,11,3,snow).poly(c,[5,20,9,8,20,8,23,20]).oval(14,8,6,2,tan)
      orb(16,5,3,2,red);break
    case 'globe':
      orb(14,12,10,9);star(14,12,6,3,white,6);box(6,19,22,23,blue);break
    case 'comet':
      s.poly(c,[3,4,12,9,10,4,18,10,24,20,13,23,5,15,10,16]);orb(17,17,7,7,coin);break
    case 'soda':case 'jar':
      box(6,6,21,23);box(6,4,21,8,steel())
      s.box(7,11,20,19,white);star(14,15,4,2,c,4);if(key==='soda')s.path(l,[14,6,15,3,21,2]);break
    case 'mug':
      orb(20,15,5,5,white);orb(20,15,3,3,0x281e55ff)
      box(4,10,19,22);s.oval(12,10,8,3,snow).oval(12,10,6,2,green)
       .path(white,[9,7,8,5,10,3],.5).path(white,[15,7,14,5,16,3],.5);break
    case 'drum':
      box(4,10,23,22,red);s.oval(14,10,10,4,snow).line(4,22,22,22,coin)
      for(let i=0;i<3;i++)s.line(5+5*i,14,8+5*i,20,coin)
      s.line(6,3,11,10,tan,1.5).line(22,3,16,10,tan,1.5);break
    case 'volcano':
      s.poly(tan,[3,23,10,12,17,12,24,23]).poly(c,[9,12,12,7,16,12,21,19,16,16,14,20,11,15,7,18])
      star(17,6,4,2,coin);s.oval(8,6,2,2,c);break
    case 'boombox':
      s.path(steel(),[8,11,8,5,18,5,18,11],1.5);box(3,9,24,22)
      for(const x of [8,19]){orb(x,16,4,4,navy);orb(x,16,2,2,pink)}break
    case 'gong':
      s.line(4,4,4,23,tan,1.5).line(22,4,22,23,tan,1.5).line(3,5,24,5,red,1.5)
      orb(14,14,8,8,coin);orb(14,14,4,4);break
    case 'bee':
      orb(8,8,5,5,sky);orb(17,7,5,5,white);orb(13,16,10,7)
      for(const x of [8,13])s.line(x,10,x,21,navy,2)
      s.oval(19,15,1,2,ink);break
    case 'bird':case 'drake':
      s.poly(c,[3,7,14,15,21,8,20,20,12,23,7,16])
      orb(14,16,8,6);orb(18,10,6,6);orb(9,14,5,4,d)
      s.poly(coin,[21,9,25,12,21,13]).oval(19,9,1,1.5,ink)
      if(key==='drake')s.poly(coin,[11,10,9,3,15,6]).line(4,19,10,20,orange,2)
      break
    case 'mouse':
      s.path(pink,[10,20,4,19,3,12,5,9],1.5)
      orb(14,16,9,6);orb(12,9,5,5,pink);orb(19,14,1.5,2,ink);s.oval(23,17,1.5,1.5,rose);break
    case 'turtle':
      for(const x of [8,17])orb(x,20,3,3,l)
      orb(12,15,9,7,green);orb(22,15,4,4);s.oval(23,14,1,1,ink).line(5,18,19,18,c)
      star(12,13,4,2,l,6);break
    case 'paw':
      orb(14,18,8,6,pink)
      for(let i=0;i<4;i++)orb(5+6*i,6+(i===0||i===3?4:0),3,3.5,'ff839a')
      break
    case 'fan':
      s.poly(c,[3,11,8,5,18,4,24,10,14,24])
      for (let i=0;i<5;i++)s.line(4+i*5,10-Math.min(2,4-i,i)*2,14,23,d,.5)
      s.line(14,20,14,24,coin,1.5);break
    case 'wand':
      s.line(5,21,18,7,pink,2);star(18,9,8,4,c);star(18,9,5,2,coin);star(6,9,3,1,l,4);break
    case 'ribbon':
      for(const x of [7,20]){orb(x,11,5,6);s.oval(x,11,2,3,0);s.line(12,13,x,23,pink,3)}
      orb(14,13,4,4,coin);break
    case 'leaf':
      s.poly(green,[5,23,6,13,13,6,23,4,20,14,14,20]).poly(c,[5,23,6,13,13,6,23,4]).line(4,24,19,8,d)
      for (let i=0;i<3;i++)s.line(9+i*3,18-i*3,10+i*3,13-i*3,white,.5)
      break
    case 'box':
      box(5,13,22,24,red);star(14,18,5,2,coin)
      s.path(blue,[10,14,18,11,11,10,16,6],1.5);orb(14,6,5,4)
      s.oval(12,6,1,1,ink).oval(16,6,1,1,ink);break
    case 'cube':
      s.poly(d,[4,9,15,3,24,7,24,19,13,25,4,20]).poly(c,[4,9,14,13,14,24,4,19])
       .poly(l,[4,9,15,3,24,7,14,13]).line(14,13,23,8,white,.5);star(9,14,4,1,white,4);break
    case 'bag':
      s.poly(tan,[6,3,13,7,20,3,16,10,23,18,21,24,5,24,4,17,10,10])
      s.line(8,10,18,10,rose,1.5);star(13,17,5,3,c,6);break
    case 'yoyo':
      s.path(snow,[11,15,7,5,13,3,20,15,22,22,18,24],.75)
      orb(16,14,8,8,d);orb(12,15,9,9);star(11,14,5,2,white);break
    case 'disc':
      orb(14,15,11,6);orb(14,13,8,4,blue);orb(14,13,5,2);break
    case 'kite':
      s.path(snow,[12,19,15,23,21,22,23,24]).poly(c,[3,10,11,2,24,9,12,21]).poly(coin,[3,10,11,2,12,10,24,9,12,21,12,10])
      break
    case 'plane':
      s.poly(l,[2,9,25,4,15,24,10,15]).poly(d,[10,15,24,5,11,20]).poly(c,[11,20,13,16,16,19]);break
    case 'duck':
      orb(13,18,10,6,c);orb(17,10,6,6,coin)
      s.oval(18,9,1,1,ink).oval(23,12,2,1.5,orange).oval(11,18,7,2,green);break
    case 'wheel':
      s.line(12,9,14,25,tan,1.5)
      for(let i=0;i<4;i++) {
        const a=i*Math.PI/2,x=Math.cos(a),y=Math.sin(a)
        s.poly([red,coin,green,blue][i],[13,13,13+11*x,13+11*y,13+7*x-6*y,13+7*y+6*x])
      }
      orb(13,13,2,2,snow);break
    case 'castle':
      box(4,11,23,23);box(9,4,18,19,blue)
      for(const x of [5,11,17,22])s.box(x,8,x+2,13,l)
      s.oval(14,21,3,4,d);break
    case 'lamp':
      s.line(13,2,13,25,coin,1.5);box(8,4,19,22,navy)
      orb(14,13,9,8,red);orb(14,13,6,7,orange)
      for(const y of [9,13,17])s.line(7,y,20,y,coin,.5)
      break
    case 'tv':
      s.path(l,[7,3,14,10,20,3]);box(3,8,24,22)
      box(5,10,19,20,navy);star(12,15,4,1,sky,4);s.dot(22,12,white);break
    case 'pot':
      s.line(13,7,13,19,green,2);orb(9,9,5,3);orb(18,6,5,4,green)
      s.poly(tan,[5,14,23,14,20,24,8,24]);box(5,13,22,16,orange);break
    default:throw Error(key)
  }
  return s.outline().art
}
function steel(){return '98a4c6'}
export function toys() {
  const book=new Sprite(10*30,5*30,'201e41')
  const tricks=readFileSync(new URL('./tricks.txt',import.meta.url),'utf8').trim().split(/\r?\n/).map(row=>row.split('|'))
  if(tricks.length!==50||new Set(tricks.map(row=>row[1])).size!==50)throw Error('Expected 50 unique tricks')
  const data=[]
  for(const [family,[name,desc,evolve,list]] of families.entries())for(const [i,[title,key,wait,power]] of list.entries()){
    const n=family*5+i
    const p=icon(key,colors[i])
    add('toy'+n,p)
    book.paste(p,n%10*30+1,Math.floor(n/10)*30+1)
    const [who,trick]=tricks[n]
    if(title!==who || !trick)throw Error('Missing trick for '+title)
    data.push([title,name,effects[i],colors[i],desc,evolve,wait,power,trick].join('|'))
  }
  if(data.length!==50||new Set(data.map(row=>row.split('|')[0])).size!==50)throw Error('Expected fifty distinct toys')
  writeFileSync('Game/Assets/Resources/Toys.txt',data.join('\n')+'\n')
  book.art.scale(2).save('Builds/toys.png')
  book.art.save('Site/art/toys.png')
}
