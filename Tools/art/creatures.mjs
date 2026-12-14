import { Sprite, ink, snow, sky, coin, rose, mix, rng } from './pixels.mjs'

const pink='fe77b6', wine='983d73',lime='9ee65f',mint='5becbe', red='ff4b52',
      fire='ff903c', blue='4b91f6',lilac='af86ff',purple='774dd6', cream='ffebbb',
      teak='b5613e', white='fffcf6',navy='353261',choc='723846',steel='8fb1d5'
const dark=c=>mix(c,'3b124a',.50), lit=c=>mix(c,'fffaca',.56)

function expression(s,x,y,mood,blink) {
  for (const d of [-1,1]) {
    const u=x+4*d
    if(blink) s.path(ink,[u-2,y+.5,u,y-1,u+2,y+.5],1)
    else if(mood===1||mood===3) {
      s.oval(u,y,2.5,2.5,ink).oval(u,y,1.5,1.5,mood===1?coin:white)
       .line(u,y-.5,u,y+.5,ink,.5).line(u-3*d,y,u+2*d,y-3,ink)
    }else if(mood===4)s.line(u-2,y-1,u+1,y,ink,1.5)
    else s.oval(u,y,1.5,2.5,ink).dot(u-.5,y-1,white).dot(u,y-1,white)
    if(mood!==1)s.oval(u+d,y+3,1.5,.5,rose)
  }
  if(mood===0)s.oval(x,y+3,1.5,2,ink).line(x-.5,y+4,x+.5,y+4,rose,.5)
  if(mood===1||mood===2)s.path(ink,[x-2,y+2,x-1,y+3,x+1,y+3,x+2,y+2])
  if(mood===3)s.poly(ink,[x-3,y+2,x+3,y+2,x+2,y+5,x,y+6,x-2,y+5])
    .line(x-1,y+5,x+1,y+5,rose,.5).line(x-2,y+2,x-2,y+3,snow,.5)
  if(mood===4)s.line(x-1,y+3,x+1,y+3,ink,.5)
}

function draw(s,kind,f,id) {
  const j=[0,1,0,-1][f], flap=[-3,0,3,0][f], r=rng(id+85)
  const d=dark,b=lit
  function ball(x,y,a,h,c){
    s.oval(x,y,a,h,d(c)).oval(x-.5,y-1,a-1,h-1,c)
    if(h>=4 && a>=4)s.line(x-a*.65,y-h*.58,x-a*.32,y-h*.8,b(c),.75).dot(x-a*.7,y-h*.36,white)
  }
  function block(x,y,u,v,c){
    s.box(x,y,u,v,d(c)).box(x+1,y+1,u-1,v-2,c)
     .line(x+1,y+1,u-1,y+1,b(c),.5).line(x+1,y+1,x+1,v-2,b(c),.5)
  }
  function spoke(n,x,y,a,h,c,rot=0,outer=3){
    for(let i=0;i<n;i++) {
      const ang=i/n*Math.PI*2+rot,dx=Math.cos(ang),dy=Math.sin(ang)
      s.line(x+a*dx,y+a*dy,x+h*dx,y+h*dy,c,outer)
    }
  }
  function star(x,y,a,h,c,n=5,rot=-Math.PI*.5){
    const p=[]
    for(let i=0;i<n*2;i++) {
      let t=rot+Math.PI*i/n
      p.push(Math.round((x+Math.cos(t)*(i%2?h:a))*2)/2,Math.round((y+Math.sin(t)*(i%2?h:a))*2)/2)
    }
    s.poly(c,p)
  }
  function drip(x,y,u,c,n=4) {
    s.box(x,y,u,y+2,c)
    for(let i=0;i<n;i++)s.oval(x+1+i*(u-x-2)/(n-1),y+2,1.5,1+r(4),c)
  }
  function sprinkle(x,y,w,h,n=11){
    for(let i=0;i<n;i++){
      const a=x+r(w),o=y+r(h)
      s.line(a,o,a+1,o+(i%2?1:-1),[sky,coin,rose,mint,white][i%5],.75)
    }
  }
  function stalk(x,y,c){
    s.line(x,y,x+j,y-6,d(c),1.5).poly(c,[x,y-3,x-7,y-4-j,x-9,y-9-j,x-3,y-8-j,x,y-6])
     .poly(b(c),[x,y-3,x+2,y-9+j,x+9,y-10+j,x+7,y-5+j])
     .line(x-6,y-7-j,x,y-4,d(c),.5).line(x,y-4,x+6,y-8+j,c,.5)
  }
  function arms(c,y=22,a=12){
    for (const v of [-1,1]) ball(20+v*a,y+v*flap,3,3,c)
  }
  function feet(c,y=32,a=6){
    for (const v of [-1,1])ball(20+v*a,y+v*j,3.5,2.5,c)
  }
  function wings(c){
    for(const v of [-1,1]){
      ball(20+v*12,15+flap,6,6,c)
      ball(20+v*12,22+flap,5,4,c)
      s.line(20+v*17,13+flap,20+v*10,19,d(c),.5)
    }
  }
  function crown(x,y){
    s.poly('df7924',[x-8,y-7,x-4,y-4,x,y-9,x+4,y-4,x+8,y-7,x+6,y,x-6,y])
     .poly(coin,[x-8,y-7,x-4,y-4,x,y-9,x+4,y-4,x+8,y-7,x+6,y-2,x-6,y-2])
     .oval(x,y-4,1,2,rose).line(x-5,y-2,x-2,y-2,white,.5)
  }
  function fins(c) {
    s.poly(d(c),[12,19,5,12+j,2,12+j,5,20,2,27+j,6,27+j,12,23]).line(5,15+j,8,19,c)
    s.poly(c,[15,14,18,6,28,14])
  }
  function stripe(x,y,a,h,c){
    s.line(x-a,y,x+a,y,d(c),h).line(x-a,y,x+a,y,c,h-.5)
  }
  let X=20,Y=19,mood=id%5,drawEyes=true
  switch(kind) {
  // Lantern Row
  case 'roll':
    ball(20,23,14,10,navy);s.box(6,14,33,22,navy)
    ball(20,14,14,8,ink);ball(20,14,12,6,white);ball(19,14,6,3,fire)
    s.box(21,12,23,15,mint).line(11,23,28,23,'58b4ab',.5)
    s.box(12,21,28,30,'9dddc9');Y=25;break
  case 'tofu':
    feet(cream);block(7,10,32,30,cream)
    s.poly(white,[7,10,15,5,34,5,32,10]).poly('df9f64',[32,10,35,5,35,25,32,30])
    for(let k=0;k<6;k++)s.line(13+k*3,7,15+k*3,8,k%2?lime:teak)
    arms(white,23,14);mood=4;break
  case 'takoyaki':
    ball(20,21,14,13,teak);ball(20,20,12,11,fire)
    drip(9,12,30,choc,6);s.oval(20,12,11,5,choc)
    for(let i=0;i<4;i++)s.path(cream,[10+i*5,12,13+i*5,9,14+i*5,13],1)
    sprinkle(15,8,10,4);Y=22;break
  // Sugar Wharf
  case 'donut':
    ball(20,20,15,14,teak);ball(20,18,14,12,pink)
    drip(8,19,30,pink);ball(20,16,5,4,choc);s.oval(20,17,3,2,ink)
    sprinkle(10,9,19,5,18);Y=23;break
  case 'flan':
    s.oval(20,29,17,5,'c9b1e1').oval(20,28,16,4,white)
     .poly(coin,[6,27,11,11,29,11,34,27]).oval(20,26,14,4,coin)
     .line(11,17,9,25,snow)
    drip(11,11,29,teak);s.oval(20,11,9,3,choc);ball(22+j,7,3.5,3.5,red)
    Y=20;break
  case 'cake':
    s.poly('69a3ef',[6,19,34,19,30,34,10,34])
    for(let i=0;i<5;i++)s.line(9+5*i,20,11+4*i,32,'4f61b9')
    ball(20,17,15,7,pink);ball(20,12,11,6,'ffafc5');ball(21,8,6,4,white)
    star(22+j,5,4,2,coin);sprinkle(10,14,20,5);Y=25;break
  case 'cone':
    s.poly(teak,[8,16,32,16,20,37]).poly(coin,[10,17,30,17,20,34])
    for(let i=0;i<3;i++)s.line(13+i*2,21+i*3,21+i,18+i*3,teak,.5)
    ball(20,14,13,11,mint);drip(9,19,31,mint);sprinkle(12,8,14,3)
    Y=14;break
  case 'macaron':
    ball(20,24,15,8,purple);ball(20,21,14,5,cream);ball(20,16,15,9,lilac)
    stripe(20,21,13,1,pink);Y=14;break
  case 'pretzel':
    for (const v of [-1,1]) {
      ball(20+v*7,18,10,11,teak);s.oval(20+v*7,16,5,6,0)
      s.line(18+v*12,25,17-v*6,11,fire,4)
    }
    ball(20,25,11,7,fire)
    for(let i=0;i<8;i++)s.line(7+i*3,11+i%3,8+i*3,11+i%3,snow,.5)
    Y=23;break
  case 'cotton':
    s.line(17,15,20+j,36,snow,2)
    for (const [x,y,a] of [[13,19,8],[25,20,9],[14,11,7],[24,12,7],[20,16,10]])ball(x,y+j,a,a,'ff9ccd')
    Y=16+j;break
  case 'cookie':
    feet(teak);arms(teak);ball(20,19,14,14,'e1a262')
    for (let i=0;i<11;i++)ball(20+11*Math.cos(i*.57),19+10*Math.sin(i*.57),1+r(2),1.5,choc)
    break
  case 'jam':
    block(7,11,32,33,'e74d79');block(9,7,30,12,white)
    s.box(10,16,29,28,cream)
    for(let i=0;i<6;i++)s.box(9+i*4,7,10+i*4,11,red)
    s.line(8,16,8,26,white,.5);Y=21;break
  case 'pie':
    s.poly('8c4942',[5,20,34,16,32,30,5,33]).poly(pink,[6,22,33,18,31,28,6,31])
     .poly(coin,[4,20,27,6,35,16])
    for(let k=0;k<5;k++)ball(26+2*k,7+2*k,3,3,teak)
    ball(20,13,4,3,white);Y=24;X=18;break
  case 'choc':
    block(10,5,29,33,choc)
    for(let i=0;i<6;i++)block(11+i%3*6,6+Math.floor(i/3)*6,15+i%3*6,10+Math.floor(i/3)*6,teak)
    block(7,15,32,34,'f56187');s.poly(white,[8,14,22,15,25,24]);Y=24;break
  case 'sundae':
    s.oval(20,35,10,2,'87deff').box(18,24,21,35,sky)
    for(const [x,y,c] of [[10,17,mint],[29,17,pink],[19,11,cream]])ball(x,y,8,8,c)
    s.poly('6e9dfd',[3,18,36,18,31,28,23,32,16,32,9,28]).line(4,19,34,19,sky,2)
    drip(10,18,30,white,5);sprinkle(8,11,22,6)
    crown(20,10);Y=25;mood=1;break
  // Koi Canal
  case 'crab':
    for(const v of [-1,1]){
      for(let i=0;i<3;i++)s.path('ff7357',[20+v*10,19+i*3,20+v*15,21+i*3,20+v*16,24+i*3+v*j],1.5)
      ball(20+v*13,12+v*flap,5,6,red)
      s.poly(0,[20+v*14,12+v*flap,20+v*10,6+v*flap,20+v*15,4+v*flap])
    }
    ball(20,22,12,9,'ff7552');Y=20;break
  case 'medusa':
    for(let i=0;i<5;i++)s.path(i%2?lilac:sky,[10+i*5,20,9+i*5+j,25,11+i*5-j,30,10+i*5+j,34-i%2*3],1.5)
    ball(20,15,14,11,'b391fc');drip(8,20,32,'d8bcff',6)
    s.oval(13,10,3,2,sky);Y=15;break
  case 'angler':
    fins('4d839f');s.path(sky,[22,13,24,6,30,3,35,6,35,12])
    ball(35,12,3,3,'eaff71');ball(21,23,13,12,blue)
    s.oval(22,27,10,6,navy)
    for(let q=0;q<5;q++)s.poly(white,[14+q*3,24,17+q*3,24,16+q*3,27])
    X=22;Y=18;mood=1;break
  case 'squid':
    s.poly(pink,[5,18,20,3,35,18,31,20,9,20])
    for(let i=0;i<5;i++)s.path(rose,[12+i*4,23,13+i*4-j,29,12+i*4+j,34],2)
    ball(20,19,10,11,'ffb2d6');Y=18;break
  case 'shark':
    fins(steel);ball(21,21,15,11,steel);s.oval(22,26,13,5,white)
    s.poly(blue,[12,23,7,30+j,19,25]);X=24;Y=20;mood=3;break
  case 'ray':
    s.line(19,22,21+flap,36,navy,2).poly(blue,[2,9+flap,18,15,37,9+flap,29,24,20,29,10,24])
     .line(4,11+flap,18,18,sky).line(35,11+flap,22,18,sky)
    ball(20,19,9,10,'74b7fd');break
  case 'shell':
    for(let i=-3;i<4;i++)ball(20+i*4,12+Math.abs(i)*2,5,8,pink)
    ball(20,22,15,10,wine);ball(20,20+j,8,8,white)
    s.oval(20,29,14,4,'ff96a0');Y=18+j;break
  case 'puffer':
    spoke(14,19,19,10,16,coin,f*.15,1.5);ball(20,20,13,13,coin)
    s.oval(20,26,10,5,cream);arms(fire,19,13);mood=0;break
  case 'koi':
    fins('ff7771');ball(22,21,14,10,white);ball(16,15,5,3,fire)
    s.oval(27,14,4,2,red).oval(15,26,5,3,red).path(coin,[27,25,31,29,35,28+j])
    Y=19;X=24;break
  case 'octo':
    for(let i=0;i<6;i++)ball(7+i*5,28+(i%2?j:-j),3,4,purple)
    ball(20,17,13,12,'c872f3');s.oval(20,22,4,3,pink);Y=18;mood=0;break
  case 'starfish':
    star(20,21,18,9,'ff6c5f',5,-1.56+j*.14);star(20,20,15,7,'ffb563',5,-1.56+j*.14)
    for(let i=0;i<4;i++)s.dot(18+i,13+i,snow)
    break
  case 'whale':
    fins(blue);s.path(sky,[18,16,17,7,12,4,9,6],2).path(sky,[19,15,21,7,25,5,29,7],2)
    ball(22,22,15,12,'3ebbee');s.oval(23,28,13,5,white)
    for(let i=0;i<5;i++)s.line(16+i*3,28,17+i*3,32,steel,.5)
    crown(22,13);X=23;Y=21;mood=1;break
  // Moss Garden
  case 'mushroom':
    feet(teak);block(11,16,28,31,cream)
    ball(20,14,16,11,red);s.oval(20,18,16,4,'fd8055').oval(20,19,14,3,d(red))
    for(const [x,y,a] of [[12,11,3],[25,8,3],[31,14,2],[19,15,2]])s.oval(x,y,a,a*.75,white)
    Y=24;break
  case 'turnip':
    stalk(20,13,'5fd267');ball(20,21,12,11,snow)
    s.poly('edd2c1',[13,29,21+j,36,25,30]).line(11,16,29,16,'ffb7c7',1.5);Y=20;break
  case 'pot':
    s.line(19,19,21,9,teak,3)
    ball(13,12+j,8,6,'42b88a');ball(27,12-j,8,5,'74db60');ball(20,8,8,6,lime)
    s.poly(teak,[6,18,34,18,30,34,10,34]).poly('f58c58',[7,19,33,19,29,32,11,32])
    block(5,17,34,21,fire);Y=25;break
  case 'frog':
    feet(mint,29,11);ball(20,23,14,10,'43c76d');s.oval(20,25,11,6,'bbfa8f')
    for(const x of [12,27]){ball(x,13+j,6,6,lime);s.oval(x,13+j,4,4,snow).oval(x,13+j,2,3,ink).dot(x,12+j,white)}
    s.path(ink,[12,22,16,24,24,24,28,22]);s.oval(20,26,3,2,rose);drawEyes=false;break
  case 'bee':
    wings('e4f9ff');s.poly(ink,[17,29,20,36,23,29]);ball(20,21,11,12,coin)
    for(const y of [23,28])s.line(12,y,26,y,choc,2)
    ball(20,15,10,8,'ffcd51');s.path(ink,[15,10,13,5,11,5]).path(ink,[25,10,27,5,29,5])
    Y=15;break
  case 'moth':
    for(const v of [-1,1]){
      ball(20+v*10,13+flap,8,7,'9974ff');ball(20+v*10,25+flap,6,7,'fc8bba')
      star(20+v*11,13+flap,5,2,coin,4)
      s.line(20+v*4,11,20+v*8,3,cream)
    }
    ball(20,22,6,12,purple);ball(20,17,8,7,'f1ccff');Y=17;break
  case 'beetle':
    for(let i=0;i<3;i++)for(const v of [-1,1])s.path(steel,[20+v*9,16+i*5,20+v*15,15+i*5,20+v*17,18+i*5+j],1.5)
    ball(20,24,12,11,'4977b4');s.line(20,21,20,34,navy)
    ball(20,16,11,8,'68adae')
    s.path('6587c9',[17,12,12,8,13,3,16,6,18,5],2).path('6587c9',[23,12,27,8,26,3,24,6,22,5],2)
    Y=15;break
  case 'carrot':
    stalk(20,13,lime);s.poly('ba462c',[8,15,31,15,25,30,19,36,12,26]).poly(fire,[9,15,29,15,23,30,19,34,13,26])
    s.oval(19,15,11,6,fire).line(15,27,19,27,teak).line(13,12,16,11,cream)
    Y=18;break
  case 'acorn':
    ball(20,20,12,14,'db8553');s.poly(teak,[18,32,20,36,22,32])
    s.line(19,10,22+j,3,choc,2);ball(20,13,15,7,teak)
    for(let i=0;i<5;i++)s.line(9+i*5,11,11+i*5,14,choc,.5)
    Y=22;break
  case 'snail':
    s.oval(19,29,16,4,lime);ball(15,20,12,12,'f68776')
    s.path(wine,[22,18,18,13,11,13,8,20,13,26,18,25,19,20,14,18,13,21],1.5)
    s.line(25,15,26,28,mint,5)
    for(const x of [23,32])s.line(x,18,x+j,11,sky,1.5).oval(x+j,10,2,2,lime)
    ball(28,21,9,8,mint);X=28;Y=20;break
  case 'snap':
    s.line(19,20,19,35,'52b369',2);stalk(20,35,lime)
    ball(20,16,13,12,'df3879');s.oval(20,21,12,5+j,ink)
    for(let k=0;k<5;k++)s.poly(white,[12+4*k,19-j,15+4*k,19-j,13+4*k,22-j])
    Y=11;mood=1;break
  case 'bloom':
    for(let k=0;k<9;k++){
      const u=k*.698+f*.08
      ball(20+12*Math.cos(u),20+12*Math.sin(u),6,6,k%2?'f94585':'ff8e5d')
    }
    ball(20,20,11,11,coin);star(20,13,3,1,white,4);mood=3;break
  // Coin Arcade
  case 'coin':
    feet(fire);ball(20,19,12+j*2,14,fire);ball(20,18,10+j*2,13,coin)
    s.line(14,11,20,7,white,1.5);break
  case 'joystick':
    s.line(19,22,19+flap,8,steel,3);ball(20+flap,9,6,6,red)
    block(4,18,35,33,blue);s.line(6,19,33,19,sky,1.5).box(26,15,30,17,coin)
    Y=24;break
  case 'pad':
    s.path(steel,[19,15,18,7,21,3,25,3],1.5)
    ball(10,21,7,10,lilac);ball(30,21,7,10,lilac);block(6,12,33,26,lilac)
    s.line(6,20,11,20,navy,1.5).line(9,17,9,22,navy,1.5)
    ball(30,19,2,2,red);ball(33,22,2,2,lime);break
  case 'dice':
    s.poly('d597b1',[5,11,14,5,33,5,33,26,25,33,5,33])
     .poly(snow,[5,11,14,5,33,5,25,11]);block(5,11,26,33,'fff7f6')
    for(const [x,y] of [[9,14],[9,29],[23,14],[23,29],[30,13],[30,20],[20,8]])s.oval(x,y,1,1,rose)
    X=16;Y=20;break
  case 'claw':
    s.line(19,1,19,9,navy,2)
    for(const v of [-1,1])s.path(steel,[20+v*8,17,20+v*(16+j),24,20+v*14,31,20+v*8,34],2)
    block(9,8,30,24,'ee749f');block(13,5,26,9,steel);Y=16;break
  case 'ufo':
    ball(20,15,11,10,'91f4ed');ball(20,23,17,6,steel)
    s.oval(20,23,16,3,navy);for(let k=0;k<6;k++)s.oval(8+5*k,23,1.5,1.5,k===f?white:coin)
    s.oval(20,30,7,2,mint);Y=13;break
  case 'bot':
    feet(navy);arms('f36c76',21,14);block(11,21,28,31,blue)
    s.line(20,11,20+j,4,navy);ball(20+j,5,2,2,rose);block(7,10,32,25,steel)
    block(10,12,29,22,'8afbef');Y=16;break
  case 'tv':
    s.path(steel,[10,3,20,11,29,4]);feet(navy)
    block(4,10,35,31,fire);block(6,12,28,28,'9ff8fa')
    ball(32,16,2,2,navy);ball(32,22,2,2,snow)
    s.line(8,14+f*3,26,14+f*3,white,.5);X=17;break
  case 'tape':
    block(3,10,36,30,'8698da');block(5,12,34,16,'f695b5')
    block(9,17,30,26,cream);s.line(10,28,29,28,navy,1.5)
    for(const x of [12,27]){ball(x,21,4,4,navy);spoke(5,x,21,1,3,white,f,.5)}
    s.path(ink,[18,22,20,23,22,22]);drawEyes=false;break
  case 'heart':
    wings(white)
    s.poly(red,[4,16,7,9,15,9,20,14,25,9,33,9,36,16,32,23,20,34,8,23])
    s.path(pink,[7,16,9,12,14,12,19,17],1.5).line(9,14,11,12,white);Y=20;break
  case 'cart':
    feet(navy);block(7,6,32,31,'69bcfb');block(10,9,29,25,'c6ff94')
    s.box(9,28,30,32,navy);for(let x=11;x<31;x+=3)s.line(x,29,x,32,coin)
    Y=16;break
  case 'cabinet':
    block(6,3,33,33,purple);block(8,4,31,9,rose);block(9,10,30,25,sky)
    block(4,24,35,31,'52489d');s.line(10,20,11,25,steel);ball(10,20,2,2,red)
    for(let k=0;k<3;k++)ball(23+k*4,25,1.5,1.5,[mint,rose,coin][k])
    for(let k=0;k<4;k++)star(12+5*k,6,2,1,white,4)
    arms(lilac,18,16);feet(steel,34);Y=16;mood=3;break
  // Toy Parade
  case 'top':
    s.line(19,3,19,12,coin,2).poly(blue,[5,17,35,17,20,36]).poly(lilac,[8,18,32,18,20,32])
    ball(20,15,16,7,rose);s.oval(20,14,13,4,coin).line(11+j,13,13+j,15,white)
    Y=21;break
  case 'plane':
    s.poly('93a7f2',[2,9,38,14,12,33,11,23]).poly(white,[2,9,38,14,11,23])
     .poly('c6e9ff',[6,28,38,14,23,34]).line(13,24,31,17,blue)
    Y=23;X=22;break
  case 'bear':
    feet(teak);arms(teak);ball(20,25,9,9,teak);s.oval(20,27,5,4,cream)
    for (const v of [-1,1]){ball(20+v*10,9,5,5,teak);s.oval(20+v*10,9,3,3,pink)}
    ball(20,16,13,10,'d9955b');s.oval(20,19,5,4,cream).box(18,17,21,18,choc)
    Y=15;mood=2;break
  case 'train':
    block(4,11,18,28,red);block(2,9,20,12,coin);block(7,14,15,20,sky)
    block(10,18,35,29,'58b8b0');block(21,10,28,19,navy)
    ball(25,8+j,4,3,steel);ball(30,5+j,3,2,snow)
    for(let i=0;i<3;i++){ball(9+i*10,31,4,4,navy);s.oval(9+i*10+j,31,2,2,coin)}
    X=24;Y=22;break
  case 'duck':
    ball(20,26,15,8,coin);s.poly(coin,[12,23,4,18,4,26])
    ball(23,16,10,10,'ffdf52');s.oval(23,21,5,2,fire).oval(13,25+flap,6,3,'ffe896')
    Y=15;X=23;mood=4;break
  case 'mouse':
    s.path(pink,[11,25,4,23,3,17+j,6,14+j])
    ball(20,24,13,9,steel)
    for (const x of [15,28]){ball(x,14,6,6,steel);s.oval(x,14,4,4,pink)}
    ball(23,22,10,8,'cad4ef');s.oval(23,23,1.5,1,rose)
    s.path(coin,[10,19,9,8,7,6,5,7,5,9,11,8,12,6,10,5,9,8],1)
    X=23;Y=20;mood=2;break
  case 'kite':
    s.path(cream,[20,28,23+j,33,16+j,37]);s.line(21,33,25,35,red,1.5)
    s.poly(red,[3,14,20,2,37,14,20,32]).poly(coin,[3,14,20,2,20,14,37,14,20,32,20,14])
     .line(4,14,36,14,wine,.5).line(20,3,20,30,wine,.5);break
  case 'balloon':
    s.path(cream,[20,26,22+j,31,18+j,36])
    s.poly(red,[18,24,15,30,23,30]);ball(20,15,12,13,'fa5789')
    s.oval(13,10,2,3,'ffc4c8');Y=15;break
  case 'doll':
    ball(20,22,15,14,red);ball(20,16,13,11,'ff624a');ball(20,16,10,9,cream)
    s.line(15,28,24,28,coin).line(20,26,20,32,coin).line(17,31,23,31,coin)
    Y=14;mood=1;break
  case 'jack':
    block(9,23,30,36,blue)
    star(20,30,5,2,coin)
    s.path(steel,[18,25,23,22,16,20,22,18,19,15])
    ball(20,13+flap,10,7,white)
    for(const z of [-1,1])ball(20+10*z,11+flap,4,4,red)
    s.oval(20,14+flap,2,2,rose);Y=12+flap;break
  case 'drum':
    block(5,11,34,30,red);s.oval(20,12,15,6,cream).oval(20,12,12,4,white)
    s.line(6,29,34,29,coin,2)
    for(const v of [-1,1])s.line(20+v*15,4+v*flap,20+v*9,12+v*flap,teak,1.5).oval(20+v*9,12+v*flap,2,2,fire)
    Y=21;break
  case 'ship':
    s.line(19,2,19,25,teak,2).poly(rose,[20,3,29,5,20,8])
     .poly(cream,[17,7,4,19,17,19]).poly(snow,[22,9,35,19,22,19])
     .poly(teak,[2,20,37,20,30,33,10,33]).line(4,21,34,21,coin,1.5)
    s.path(sky,[4,32+j,10,35,17,32+j,24,35,30,32+j,35,35],1)
    Y=25;mood=3;break
  // Moon Temple
  case 'tengu':
    wings(steel);ball(20,19,12,13,red)
    s.poly(navy,[11,9,15,3,25,3,29,9]).line(13,7,27,7,coin)
     .poly(fire,[18,19,32,21,18,23]).path(white,[13,26,20,35,27,26],2)
    Y=15;mood=1;break
  case 'kappa':
    feet(mint);arms(lime);ball(20,23,13,11,lime);ball(20,16,12,10,mint)
    s.oval(20,9,13,5,'1f8868').oval(20,8,11,4,cream).oval(20,8,8,2,sky)
     .oval(20,22,6,2,coin);Y=16;mood=4;break
  case 'ghostfire':
    s.poly('4b75fe',[7,20,14,12,13,6,18,10,23+flap,2,27,13,31,9,32,24])
    ball(20,23,13,12,'4b75fe');ball(20,23,10,10,sky)
    s.poly(sky,[12,20,19+j,11,19,17,25,13,29,22]);Y=22;break
  case 'storm':
    s.poly(coin,[18,21,10,31,18,30,16+j,37,29,25,23,25])
    ball(11,19,9,8,steel);ball(29,18,9,9,blue);ball(20,14,12,10,'9cb6ed')
    s.oval(20,19,14,6,'9cb6ed');Y=15;break
  case 'paper':
    block(10,3,29,34,'ffefb1');s.box(12,6,27,12,red).line(14,8,24,8,cream)
    s.path(red,[14,27,17,30,22,27,25,31]).line(18,5,18,12,cream)
    for(const v of [-1,1])s.path(snow,[20+v*10,16,20+v*15,20+j,20+v*12,25,20+v*16,28],1.5)
    break
  case 'umbrella':
    s.line(19,15,19,31,teak,2).line(19,30,14+flap,34,coin,2)
    s.poly(red,[2,22,11,10,20,5,29,10,37,22])
    for(const x of [6,15,25,34])s.oval(x,21,4,3,rose).line(x,20,20,6,wine,.5)
    s.oval(20,16,5,6,white).oval(20+j,16,2,4,ink).oval(20,23,3,5,red);drawEyes=false;break
  case 'fox':
    s.poly(cream,[5,4,14,10,25,10,34,4,32,23,20,34,7,22])
    for(const v of [-1,1]){
      s.poly(red,[20+v*13,7,20+v*7,12,20+v*11,16])
       .path(red,[20+v*12,19,20+v*8,22,20+v*11,22],1)
    }
    s.poly(red,[17,12,20,17,23,12]);Y=20;mood=1;break
  case 'gate':
    for(const x of [8,27]){block(x,7,x+4,34,red);s.box(x,30,x+4,34,navy)}
    s.path(navy,[2,5,8,7,30,7,35,5],3).line(4,10,35,10,red,1.5).line(5,15,33,15,red,1.5)
    block(12,12,27,26,coin);break
  case 'chime':
    s.line(20,24,20,31,red,1.5).line(20,30,20+flap,36,sky,3)
    ball(20,17,12,12,sky);s.oval(20,25,13,4,steel).oval(20,25,10,2,blue)
    s.oval(12,13,2,3,snow);Y=16;break
  case 'knot':
    for(const v of [-1,1]){
      ball(20+v*9,14,8,7,red);s.oval(20+v*9,14,4,3,0)
      s.line(20+v*3,23,20+v*7+j,34,red,2).line(20+v*6+j,31,20+v*8+j,31,coin)
    }
    ball(20,20,10,8,'ff9968');break
  case 'dust':
    star(20,21,17,12,'524078',17,f*.08);ball(20,21,12,12,'7258a1')
    s.poly('7258a1',[11,12,6,4,18,10,28,5,26,12])
    s.oval(16,18,3,4,white).oval(24,18,3,4,white).oval(16+j,19,1,2,ink).oval(24+j,19,1,2,ink)
    drawEyes=false;break
  // Cinder Works
  case 'kettle':
    s.oval(21,14,13,12,navy).oval(21,14,10,10,0)
     .poly(steel,[12,22,2,13,5,21,13,28])
    ball(21,22,13,11,'b0594e');s.oval(21,13,10,3,steel).oval(21,10,3,2,navy)
    X=21;Y=22;break
  case 'bolt':
    block(14,15,25,34,steel)
    for(let i=0;i<5;i++)s.line(12,24+i*2+j,26,22+i*2+j,navy,.5)
    s.poly(steel,[6,10,12,5,28,5,34,10,34,18,28,23,12,23,6,18])
     .line(8,10,13,6,white).line(14,6,27,6,snow)
    Y=13;break
  case 'gear':
    spoke(9,18.5,18.5,10,15,steel,f*.12,4)
    ball(20,20,13,13,steel);ball(20,20,10,10,fire);break
  case 'magnet':
    s.oval(20,21,14,14,red).box(6,7,33,20,red).oval(20,20,6,7,0).box(14,4,25,20,0)
    block(6,5,13,12,steel);block(26,5,33,12,steel)
    star(20,13+j,5,2,coin,4);Y=25;mood=4;break
  case 'bulb':
    block(15,26,24,35,steel)
    for(let i=0;i<3;i++)s.line(15,29+i*2,24,28+i*2,navy,.5)
    ball(20,16,12,12,'ffe65b')
    if(j!==1)spoke(7,20,16,14,16,coin,.3,1)
    Y=15;break
  case 'car':
    feet(navy,29,11);block(9,11,30,25,coin);block(11,13,28,22,sky)
    block(3,20,36,29,fire);s.box(16,7,23,11,cream)
    for(const x of [9,31])ball(x,24,3,3,white)
    Y=16;break
  case 'ember':
    s.poly(red,[5,22,8,9,13,16,19+flap,3,24,16,30,9,34,22])
    ball(20,23,14,12,red);ball(20,23,11,10,fire)
    s.poly(coin,[12,22,20+j,12,28,22]);Y=23;break
  case 'battery':
    block(15,3,24,9,steel);block(9,7,30,35,'57d088');block(9,7,30,13,navy)
    s.line(17,10,22,10,coin).line(20,8,20,12,coin)
    for(let i=0;i<=f;i++)s.box(12+i*4,28,14+i*4,31,lime);Y=20;break
  case 'piston':
    block(14,8,25,31,navy);block(6,5,33,22+flap,steel)
    s.line(8,8,31,8,navy);block(8,29,31,35,fire)
    for(let x=9;x<30;x+=6)s.line(x,33,x+3,30,navy,2)
    Y=14+j;break
  case 'can':
    block(8,8,31,32,steel);block(7,5,32,10,navy);block(7,30,32,34,navy)
    s.box(9,12,29,28,'f36e61').line(11,12,11,27,cream,.5);break
  case 'fan':
    for(let i=0;i<4;i++){
      const t=i*1.57+f*.39
      ball(20+11*Math.cos(t),20+11*Math.sin(t),6,6,sky)
    }
    ball(20,20,10,10,'abb6f5');break
  case 'forge':
    block(6,9,33,34,'675089');block(3,6,36,12,steel);block(9,14,30,29,fire)
    for(let i=0;i<5;i++)s.line(10+i*4,31,11+i*4,33,coin)
    for(const x of [9,20,31])s.poly(rose,[x-3,8,x+j,1,x+3,8])
    arms(steel,23,15);Y=20;mood=1;break
  // Gloam Grove
  case 'pumpkin':
    s.line(19,13,22+j,5,'4dbd69',2)
    for(const x of [12,28,20])ball(x,21,8,12,fire)
    s.poly(coin,[12,29,16,31,18,29,22,32,28,27,23,28]);mood=1;break
  case 'straw':
    s.line(19,19,19,35,teak,2).line(5,28,33,28,teak,2)
    ball(20,18,12,10,cream)
    s.poly(teak,[9,12,14,3,25,4,31,12]).oval(20,12,17,3,coin)
    for(const x of [7,30])s.line(x,14,x-2+j,22,coin,1.5)
    Y=18;mood=4;break
  case 'candle':
    s.oval(20,32,14,3,steel);block(11,13,28,32,'ffe2ab');drip(13,13,26,white)
    s.poly(red,[15,10,20+flap,2,25,11]);ball(20,10,4,4,fire)
    s.oval(20,11,2,2,coin);Y=22;break
  case 'spirit':
    ball(20,17,13,13,'c1d6ff')
    s.poly('c1d6ff',[7,16,31,16,34,32+j,26,28,21,34-j,14,29,7,33])
    arms(white,21,13);mood=0;Y=16;break
  case 'spider':
    for(let i=0;i<4;i++)for(const v of [-1,1])s.path(lilac,[20+v*7,13+i*4,20+v*13,9+i*5,20+v*17,15+i*5+v*j],1.5)
    ball(20,17,10,12,navy);ball(20,23,10,8,purple)
    s.oval(17,13,2,2,rose).oval(23,13,2,2,rose);Y=21;mood=1;break
  case 'chest':
    ball(20,14,15,9,teak);s.box(5,12,35,16-j,teak).box(6,17-j,34,24,ink)
    for(let i=0;i<6;i++)s.poly(white,[7+4*i,17-j,10+4*i,17-j,9+4*i,21-j])
    block(5,23,34,33,teak);s.box(17,24,22,30,coin).box(19,26,20,28,ink)
    s.line(6,14,33,14,coin);Y=10;mood=1;break
  case 'crow':
    wings(navy);ball(20,20,11,12,'544b89')
    s.poly(coin,[16,21,24,21,20,27]).poly(navy,[14,10,13,4,21,9,22,4,25,12])
    Y=14;mood=1;break
  case 'fang':
    s.poly(wine,[3,17,36,17,32,33,20,29,6,34])
    ball(20,17,12,12,navy);ball(20,20,10,9,'d7c7ff')
    s.poly(navy,[16,10,24,10,20,15]);mood=3;break
  case 'witch':
    ball(20,24,12,10,'b8dc88')
    s.poly(purple,[8,17,17,3,25,5,21,6,30,17]).oval(20,17,17,3,purple)
    s.line(12,13,26,13,fire,1.5);star(19,14,4,1,coin,5)
    Y=23;break
  case 'mummy':
    arms(cream);feet(cream);block(12,19,27,31,cream);ball(20,15,12,11,white)
    for(let i=0;i<4;i++)s.line(11,9+5*i,28,11+5*i,'e1b694',1.5)
    s.line(10,12,30,14,navy,4);s.oval(16,15,2,2,coin).oval(24,16,2,2,coin)
    s.path(cream,[28,10,32,7+j,36,8+j],2);drawEyes=false;break
  case 'spore':
    spoke(10,19,19,10,15,'b564ba',f*.12,1.5);ball(20,20,14,14,'9557c8')
    for(let i=0;i<9;i++)ball(20+12*Math.cos(i*.698),20+12*Math.sin(i*.698),2.5,2.5,lime)
    break
  // Starfall Station
  case 'star':
    star(20,20,18,10,fire,5,-1.57+j*.12);star(20,19,16,8,coin,5,-1.57+j*.12)
    star(17,13,3,1,snow,4);break
  case 'comet':
    s.poly(fire,[9,21,3,3,14,11,17,4,30,17,33,28])
     .poly(coin,[12,20,8,10,18,18,16,10,27,20]);ball(23,23,12,12,'ff7652')
    X=23;Y=22;break
  case 'globe':
    ball(20,20,15,15,blue)
    s.poly(mint,[9,12,15,6,22,6,19,12,15,14,12,23,8,19])
     .poly(lime,[29,10,34,18,32,23,28,30,25,24,21,22,24,17])
     .line(16,29+j,23,30+j,snow);break
  case 'rock':
    s.poly(steel,[5,18,9,10,16,5,27,7,34,15,34,26,26,33,12,31,5,24])
    ball(13,12,4,3,'6d78a0');ball(28,27,4,3,'6d78a0');ball(22,10,2,2,'8696bd')
    break
  case 'planet':
    ball(20,20,13,13,lilac)
    s.path(coin,[7,19,2,27,4,29,18,27,32,22,37,17,35,15,33,15],1.5)
     .line(14,11,27,9,pink);Y=17;break
  case 'alien':
    feet(purple);arms(mint)
    for(const v of [-1,1])s.line(20+v*6,12,20+v*11+j,4,lime).oval(20+v*11+j,4,2,2,rose)
    ball(20,19,14,12,mint)
    s.oval(14,18,3,4,ink).oval(26,18,3,4,ink).line(13,16,14,16,snow).line(25,16,26,16,snow)
     .oval(20,23,2,1,purple);drawEyes=false;break
  case 'rocket':
    s.poly(red,[4,32,7,22,20,10,33,22,36,32,20,26]).poly(coin,[14,26,20,36+j,26,26])
    ball(20,18,10,14,steel);s.poly(red,[11,12,20,2,29,12])
    ball(20,19,8,7,sky);Y=18;break
  case 'astro':
    arms(steel,24);feet(white,32);block(12,20,27,31,white);ball(20,16,14,13,white)
    ball(20,16,12,9,'649ce1');s.line(16,28,22,28,red)
    Y=15;break
  case 'eclipse':
    spoke(12,19,19,9,16,'7a63d6',f*.23,1)
    ball(20,20,14,14,'ed63d7');s.oval(20,20,12,12,'241442')
    s.oval(20,20,8,4,white).oval(20+j,20,3,4,rose).oval(20+j,20,1,3,ink);drawEyes=false;break
  case 'sun':
    star(20,20,18,12,'fa703c',12,f*.13);ball(20,20,12,12,coin)
    s.line(9,16,30,16,ink,1.5).box(11,17,18,20,ink).box(22,17,29,20,ink)
     .line(12,19,14,17,sky,.5).line(23,19,25,17,sky,.5).line(19,23,23,22,ink);drawEyes=false;break
  case 'moon':
    ball(19,19,15,15,'f6de8e');s.oval(27,13,11,12,0)
    star(28,13+j,5,2,white,4);X=15;Y=23;break
  case 'cosmos':
    star(20,20,18,13,purple,10,f*.15);ball(20,20,13,13,'8353bd')
    s.oval(20,21,10,10,'33165d').oval(20,23,8,5,ink)
    for(let k=0;k<5;k++)s.poly(cream,[14+3*k,20,17+3*k,20,15+3*k,23])
    for(const v of [-1,1])star(20+v*6,15,4,2,sky,4)
    crown(20,10);drawEyes=false;break
  default:throw Error('Missing enemy drawing: '+kind)
  }
  if(drawEyes)expression(s,X,Y,mood,f===2 && id%3===0)
  return s.outline()
}
export function creature(key,f,id){return draw(new Sprite(40,40),key,f,id)}
