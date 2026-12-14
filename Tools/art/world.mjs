import {Pixels,Sprite,ink,snow,coin,mix,sky,rng,add} from './pixels.mjs'

// The foreground roof is rendered separately from three distant layers. These
// little repeats also leave the play area quieter than its lantern-lit edges.
function stone(index){
  const p=new Pixels(128,64)
  const rnd=rng(527+index*2245)
  for(let y=0;y<64;y+=32)for(let n=-1;n<2;n++){
    const x=n*64+(y?32:0)
    const c=mix('454371','37416b',rnd(7)/8)
    p.box(x,y,x+63,y+31,'222647').box(x+1,y+1,x+62,y+29,c)
     .line(x+2,y+1,x+61,y+1,mix(c,'888aca',.29))
     .line(x+1,y+3,x+1,y+27,mix(c,'737db2',.25))
     .line(x+3,y+29,x+61,y+29,mix(c,'211f4c',.4))
    for(let j=0;j<9;j++){
      const dx=x+rnd(57)+3,dy=y+3+rnd(24)
      p.line(dx,dy,dx+rnd(6),dy,mix(c,j%2?'8687c1':'191943',.14))
    }
    if(!rnd(3)){
      const d=x+10+rnd(31)
      p.path('2b3057',[d,y+1,d+3,y+5,d+2,y+8,d+8,y+11])
       .line(d+3,y+5,d+7,y+6,'272b53')
    }
  }
  return p
}

function ridge(){
  const p=new Pixels(128,52,'121332')
  for(let x=0;x<128;x+=32){
    p.box(x+1,3,x+30,36,'333361').box(x+2,4,x+27,33,'494688')
    for(let u=0;u<26;u+=4)p.line(x+u,10,x+u-4,34,mix('484783','222449',u/28),3)
    p.line(x+4,13,x+1,32,'65609d',2).line(x+9,13,x+5,33,'393b71')
    p.box(x,0,x+31,11,'191d44').box(x,2,x+29,7,'49487b').box(x,2,x+29,3,'909ae2')
     .line(x,4,x+19,4,'606cbd').line(x+4,7,x+29,7,'303161')
    p.box(x,32,x+31,40,'1a1934').box(x+1,33,x+30,37,'4e4e88').line(x+1,34,x+25,34,'7475b5')
     .box(x+1,42,x+30,47,'39213e').line(x+1,42,x+30,42,'8e4252')
    p.oval(x+6,35,5,5,'1e1d40').oval(x+6,34,4,4,'625b8f')
     .oval(x+6,34,2,2,'36325b').line(x+4,31,x+7,31,'8a92c8')
  }
  return p
}

function houses(layer) {
  const p=new Pixels(1024,320)
  const rnd=rng(9078+345*layer)
  const tones=[['414390','333876','524f99','6f89dc'],['242566','242265','34316b','5767b6'],['13163c','17173a','2e2858','4a4b91']][layer]
  const lights=[['5a7ce0','7575c1','8796f6','ca91ea'],['60cefc','6b76fa','fa8cb6','ffc292'],['ff7587','f58399','ffb263','ffda87']][layer]
  function lit(x,y,w,h){
    const c=lights[rnd(lights.length)]
    p.box(x,y,x+w,y+h,mix(c,tones[0],.4)).box(x+1,y,x+w-1,y+h-1,c)
    if(w>5)p.line(x+3,y,x+3,y+h,tones[0])
  }
  for(let x=0;x<1024;){
    const w=30+rnd(28)+layer*21
    const y=[40,75,116][layer]+rnd(100)
    const mid=x+Math.floor(w/2)
    p.box(x,y,x+w,320,tones[0]).box(x+2,y+4,x+Math.floor(w*.28),320,tones[1])
     .line(x+2,y,x+w,y,tones[3],2)
    const floor=layer*7+11
    for(let fy=y+7;fy<320;fy+=floor){
      p.line(x+1,fy-3,x+w-2,fy-3,tones[2],2)
      for(let wx=x+3;wx<x+w-5;wx+=5+layer*4)
        if(!rnd(layer===2?2:3))lit(wx,fy,2+layer*3,4+layer*4)
    }
    if(!layer||rnd(3)===0){
      p.box(x+7,y-8,x+15,y,tones[2]).line(mid,y-rnd(38),mid,y,tones[1])
      if(rnd(2))p.line(mid+2,y-9,mid+2,y,tones[2])
    } else {
      for(let tier=0;tier<(layer===1?1:1+rnd(3));tier++) {
        const dy=y-tier*32,half=Math.round(w*.5)-tier*7
        if(half<13)break
        p.box(mid-half+7,dy-18,mid+half-7,dy+1,tones[1])
        for(let xx=mid-half+10;xx<=mid+half-14;xx+=10)lit(xx,dy-15,6,11)
        p.poly(tones[0],[mid-half-3,dy-24,mid-half+5,dy-21,mid-8,dy-34,mid+6,dy-34,mid+half-5,dy-21,mid+half+3,dy-24,mid+half,dy-17,mid-half,dy-17])
        p.path(tones[3],[mid-half-3,dy-24,mid-half+6,dy-21,mid-6,dy-34,mid+6,dy-34,mid+half-5,dy-21,mid+half+3,dy-24],2)
        p.line(mid-half,dy-19,mid+half,dy-19,tones[2],2)
      }
    }
    x+=w+1+rnd(10)
  }
  return p
}

function tree(index){
  const p=new Pixels(160,174)
  const n=rng(821+index)
  p.poly('271631',[31,173,46,152,63,105,25,81,65,91,80,62,83,108,68,151,76,173])
   .path('362046',[56,141,82,107,124,83],6).path('552541',[71,91,60,66,39,56],5)
   .path('89405b',[52,159,62,143,75,110,79,72],3).line(47,157,61,123,'d45772')
  const colors=index?['142b51','174965','236477','3daca2','7fe5c1']:['3f235e','983068','d04b82','ff82ab','ffc4cb']
  for(const [x,y,r] of [[36,73,29],[84,73,47],[110,90,30],[120,47,32],[66,39,31],[39,95,26],[49,58,24],[86,75,32],[75,35,31]]) {
    p.oval(x,y,r,Math.round(r*.7),colors[0])
    for(let shade=1;shade<=4;shade++) {
      const count=[0,44,41,32,27][shade]
      for(let i=0;i<count;i++){
        const dx=n(r*2)-r
        const a=Math.round(y+Math.abs(dx)*.25+n(r/2)-r*(.19*shade+.11))
        const scale=shade===4?1:3
        p.oval(x+dx,a,scale+n(scale*2),scale+n(scale),colors[shade])
        if (shade>=3)p.line(x+dx-3,a+3,x+dx,a+2,colors[shade-1])
      }
    }
  }
  return p
}
function lamp(){
  const p=new Pixels(44,76)
  p.line(21,56,19,72,'ba274c',4).line(22,58,22,72,'ff7845')
   .box(12,7,31,57,'271738').box(14,7,29,9,'a47353')
   .oval(22,32,19,22,'912150').oval(21,31,18,21,'ff3c4f')
   .oval(20,31,14,20,'ff7145').oval(20,31,11,18,'ffb84c').oval(20,31,9,16,'ffe37b')
  for(let y=15;y<50;y+=5){
    const r=Math.floor(18*Math.sqrt(1-((y-32)/21)**2))
    p.line(21-r,y,21+r,y,'d34741').line(14,y,27,y,'ffab46')
  }
  p.line(15,54,28,54,coin).box(18,59,25,61,coin)
  return p
}
function shop(){
  const p=new Pixels(192,124,'191431')
  for(let i=0;i<6;i++) {
    const x=i*32
    p.box(x+3,38,x+27,98,'a34449').box(x+4,40,x+26,94,'ff914f').box(x+6,43,x+24,88,'ffd17c')
    for(let y=44;y<98;y+=14)p.line(x+2,y,x+28,y,'813449',2)
    p.box(x+13,38,x+15,98,'813449')
    p.box(x+1,5,x+30,48,'842c4d').box(x+3,5,x+28,44,'dd3c57')
     .box(x+4,13,x+27,41,'ea4f5c').line(x+3,44,x+27,44,'f99061')
    if(i%2===0) {
      p.oval(x+16,30,6,5,'ffcb9d')
      for(let j=0;j<3;j++)p.oval(x+10+6*j,j===1?20:22,2,3,'ffcb9d')
    }
  }
  p.box(0,0,191,9,'2b1939').line(0,8,191,8,'723052').box(0,99,191,107,'52203e').box(0,99,191,101,'c05c49')
  return p
}
export function world(){
  for(let i=0;i<6;i++)add('tile'+i,stone(i))
  add('ridge',ridge());add('sakura',tree(0));add('pine',tree(1))
  for(let i=0;i<3;i++)add('city'+i,houses(i))
  add('lantern',lamp());add('shop',shop())
  const vent=new Pixels(54,34,'1d2041')
  vent.box(2,2,51,29,'55517d').box(4,4,49,28,'32335a')
  for(let i=0;i<7;i++)vent.box(6+i*6,6,9+i*6,26,'151831').line(10+i*6,6,10+i*6,24,'494776')
  add('vent',vent)
  const logo=new Sprite(100,100)
  logo.oval(50,50,48,48,snow).oval(50,50,45,45,0).oval(50,50,41,41,snow).oval(50,50,40,40,0)
  logo.oval(50,61,20,13,snow).oval(50,53,14,14,snow)
  for (const [x,y] of [[26,44],[39,29],[60,29],[73,44]])logo.oval(x,y,6,8,snow)
  add('emblem',logo.art)
  const moon=new Pixels(192,192)
  moon.oval(96,96,94,94,'fac572').oval(94,92,91,89,'ffe5a1').oval(97,93,89,89,'ffefa9')
  const n=rng(74)
  for(let i=0;i<120;i++){
    const x=n(161)-80,y=n(161)-80
    if(x*x+y*y<6200)moon.oval(x+96,y+96,2+n(13),2+n(9),i%2?'ffe095':'fff6c3')
  }
  add('moon',moon)
}
