// Original music and sound design for Gizmo's Night Shift. No samples or MIDI
// files are required. The score is in sixteenths; pitches are MIDI note numbers.
import {mkdirSync,writeFileSync} from 'node:fs'
import {rng} from './art/pixels.mjs'
const sr=32000,tau=2*Math.PI,dir='Game/Assets/Resources/Audio/'
const random=rng(77),noise=()=>random(65536)/32768-1
const hz=n=>440*2**((n-69)/12)
const wave=(phase,shape)=>{
  let f=phase-Math.floor(phase)
  if(shape==='pulse')return .72*(f<.27?1:-.37)+.28*Math.sin(tau*f)
  if(shape==='triangle')return 1-4*Math.abs(f-.5)
  if(shape==='glass')return .72*Math.sin(tau*f)+.20*Math.sin(tau*f*2)+.08*Math.sin(tau*f*4)
  return Math.sin(tau*f)
}
mkdirSync(dir,{recursive:true})
class Mix {
  constructor(seconds,loop=false){
    this.n=Math.round(seconds*sr);this.l=new Float32Array(this.n);this.r=new Float32Array(this.n);this.loop=loop
  }
  put(at,duration,fn,gain=1,pan=0){
    const length=Math.floor(duration*sr)
    for(let i=0;i<length;i++){
      let p=Math.round(at*sr)+i
      if(p>=this.n&&!this.loop)break
      p%=this.n
      const u=i/length
      const s=fn(i/sr,u)*gain*Math.min(1,(length-i)/135,i/18)
      this.l[p]+=s*(1-pan);this.r[p]+=s*(1+pan)
    }
    return this
  }
  tone(at,sec,f,gain=.2,type='glass',pan=0,slide=0){
    return this.put(at,sec,(t,u)=>wave(f*t*(1+slide*u*.5),type)*Math.exp(-3.8*u),gain,pan)
  }
  note(t,d,n,g,part,pan=0){
    let f=hz(n)
    this.put(t,d,(s,u)=>{
      let x=s*f
      switch(part){
        case 'pluck':return Math.sin(tau*x+1.3*Math.sin(tau*x*2)*Math.exp(-17*s))*(Math.exp(-5*u)+.12*(1-u))+.18*wave(x,'triangle')*Math.exp(-8*u)
        case 'chime':return (.67*Math.sin(tau*x)+.23*Math.sin(2.004*tau*x)+.1*Math.sin(3.99*tau*x))*Math.exp(-5*u)
        case 'pad':return (.53*wave(x,'triangle')+.47*wave(x*1.005,'triangle'))*Math.min(1,u*12)*(1-u)**1.7
        case 'bass':return (.55*Math.sin(tau*x)+.24*wave(x*2,'triangle')+.21*wave(x,'pulse'))*(1-u**2)*Math.exp(-1.6*u)
        case 'lead':return (.48*wave(x,'pulse')+.35*wave(x*1.004,'triangle')+.32*Math.sin(tau*x+.06*Math.sin(32*s)))*Math.min(1,u*18)*(1-u)**.75
      }
    },g,pan)
  }
  drum(t,name,g){
    let last=0
    if(name==='kick')this.put(t,.23,(x,u)=>Math.sin(tau*47*x+5.4*(1-Math.exp(-65*x)))*Math.exp(-6*u)+.12*noise()*Math.exp(-58*u),g)
    else if(name==='snare')this.put(t,.17,(x,u)=>.61*noise()*Math.exp(-5*u)+.44*Math.sin(tau*191*x+1.8*(1-Math.exp(-79*x)))*Math.exp(-7*u),g)
    else this.put(t,name==='hat'?.055:.14,(x,u)=>{let h=noise(),v=(h-last)*.5;last=h;return v*Math.exp(-5*u)},g,.18)
  }
  save(name){
    const stereo=this.loop, channels=stereo?2:1
    let data=Buffer.alloc(44+this.n*channels*2)
    data.write('RIFF');data.writeUInt32LE(data.length-8,4);data.write('WAVEfmt ',8);data.writeUInt32LE(16,16)
    data.writeUInt16LE(1,20);data.writeUInt16LE(channels,22);data.writeUInt32LE(sr,24)
    data.writeUInt32LE(sr*2*channels,28);data.writeUInt16LE(2*channels,32);data.writeUInt16LE(16,34)
    data.write('data',36);data.writeUInt32LE(data.length-44,40)
    let peak=0,energy=0
    for(let i=0;i<this.n;i++){
      const amp=stereo?1.6:2.2
      for(let k=0;k<channels;k++){
        let v=Math.tanh((k?this.r:this.l)[i]*amp)*.87
        peak=Math.max(peak,Math.abs(v));energy+=v*v
        data.writeInt16LE(Math.round(32766*v),44+2*(i*channels+k))
      }
    }
    if(!Number.isFinite(energy)||peak<.015)throw Error(name)
    writeFileSync(dir+name+'.wav',data)
    console.log(name,(this.n/sr).toFixed(2)+'s',(-10*Math.log10(this.n*channels/energy)).toFixed(1)+' dB RMS')
  }
}

// Tonic, four chord tones, and a per-bar response. The roof theme alternates
// a high call with plucked replies; the canal uses a descending minor line.
const harmony={
 a:[45,57,60,64,71],f:[41,57,60,64,65],g:[43,55,59,62,69],e:[40,56,59,62,64],
 d:[38,53,57,60,64],c:[36,55,60,64,67],b:[47,57,62,65,71],m:[40,55,59,62,67]
}
const scores=[
 ['themeWindow',94,'afgcadmeafgcfdge',[
  [0,76,3,79,6,81,10,83,12,84],[2,81,5,79,8,76,14,72],[0,74,3,76,6,79,11,83,14,81],[0,79,6,76,10,72],
  [0,69,4,72,7,76,10,81],[0,77,6,76,9,74,12,72],[1,71,4,74,8,76,11,79],[0,76,5,71,9,68,14,71]]],
 ['themeRoof',132,'afgcdfgeafgmfdgecafgdfbeafgcfdge',[
  [0,81,2,84,5,88,8,86,11,84,14,81],[0,79,3,81,6,84,10,81,12,77,14,76],
  [1,79,4,83,6,86,9,83,12,79,15,76],[0,79,4,76,7,72,12,76,14,79],
  [0,81,3,77,5,74,8,76,11,77,14,81],[0,84,2,81,5,79,7,76,11,77,14,79],
  [0,83,3,81,6,79,8,74,10,79,12,83],[0,80,3,83,5,88,8,86,12,83,14,80]]],
 ['themeCanal',124,'dmcaafgedmcafmbeafgmadgecfgefmbe',[
  [0,74,3,77,6,81,10,84,13,86],[0,83,4,79,6,76,8,74,11,76,14,79],
  [0,84,3,83,5,79,10,76,14,72],[1,76,4,81,7,79,10,76,12,72,14,69],
  [0,72,2,76,5,79,7,81,10,84,12,88],[0,89,4,88,6,84,10,81,13,77],
  [0,79,2,83,6,86,9,91,12,86,15,83],[0,80,4,76,7,71,11,68,14,71]]],
 ['themeOni',151,'aafedgbaafgefdbe',[
  [0,69,2,72,4,76,5,81,8,79,11,76,14,72],[0,81,2,79,4,81,7,84,9,81,12,76],
  [0,77,2,81,5,84,8,89,10,88,13,84],[0,83,3,80,6,76,8,74,10,71,12,68,14,71],
  [0,86,4,81,6,77,9,74,11,77,14,81],[0,83,3,79,5,74,8,71,11,74,14,79],
  [0,77,2,81,5,83,8,86,10,83,13,81],[0,80,2,83,5,88,7,86,10,83,12,80,14,76]]],
 ['themeTea',106,'cfmaddge',[
  [0,72,3,76,6,79,10,84],[0,81,6,79,9,77,14,76],[1,71,4,74,7,76,12,79],[0,76,4,72,11,69],
  [0,74,5,77,8,81,11,84],[0,86,5,84,9,81],[0,83,3,81,7,79,10,74],[0,76,4,71,7,68,12,71]]]
]
for(const [name,bpm,chords,melody] of scores){
  const t=15/bpm,track=new Mix(chords.length*16*t,true)
  const calm=bpm<110,boss=bpm>140
  for(let bar=0;bar<chords.length;bar++){
    const chord=harmony[chords[bar]],start=bar*16*t
    const beat=i=>start+i*t+(i%2?calm?.016:.007:0)
    for(let i=1;i<=4;i++)track.note(beat(0),t*19,chord[i],calm?.065:.047,'pad',(i-2.5)*.31)
    const riff=calm?[0,6,10,14]:boss?[0,2,3,6,8,10,11,14]:[0,3,6,8,11,14]
    for(const i of riff)track.note(beat(i),t*(i===0?4:2.3),chord[0]+(i===6?12:i===14?7:0),calm?.16:.215,'bass')
    for(let i=0;i<8;i++){
      const p=[1,2,3,4,2,3,4,3][i]
      track.note(beat(2*i+(bar%8>3?1:0)),3*t,chord[p]+(bar%8>3?12:0),calm?.08:.064,'pluck',i%2?.36:-.36)
    }
    if(!calm||bar>=2) {
      for(const i of (calm?[0,10]:boss?[0,3,6,8,10,14]:[0,6,8,11]))track.drum(beat(i),'kick',calm?.17:.29)
      for(const i of [4,12])track.drum(beat(i),'snare',calm?.115:.21)
      for(let i=0;i<16;i+=(boss&&bar%4===3?1:2))track.drum(beat(i),i===14?'open':'hat',i%4===0?.062:.1)
      if(bar%4===3)for(const i of [13,14,15])track.drum(beat(i),'snare',calm?.045:.11)
    }
    const line=melody[bar%melody.length]
    const reply=Math.floor(bar/8)%2===1
    for(let i=0;i<line.length;i+=2){
      const n=line[i+1]-(reply?12:0),len=Math.min(6,(line[i+2]??16)-line[i])
      track.note(beat(line[i]),t*(calm?6:len*1.08),n,calm?.17:.151,calm?'chime':reply?'pluck':'lead',-.07)
      track.note(beat(line[i])+t*3,t*5,n,.048,'chime',.48)
      if(reply)track.note(beat(line[i]),t*4,n+12,.062,'chime',-.29)
    }
  }
  track.save(name)
}

new Mix(.125).tone(0,.1,860,.12,'triangle',0,-.77).tone(.012,.07,510,.1,'sine',0,-.6).save('toss')
new Mix(.1).put(0,.085,(t,u)=>noise()*.32*Math.exp(-9*u)+Math.sin(tau*(183*t-754*t*t))*Math.exp(-7*u),.16).save('pop')
new Mix(.26).tone(0,.19,116,.32,'pulse',0,-.72).put(0,.21,(t,u)=>noise()*Math.exp(-8*u),.21).save('ouch')
new Mix(.35).put(0,.32,(t,u)=>noise()*Math.sin(Math.PI*u)**2,.065).tone(0,.25,240,.14,'sine',0,2.2).save('dash')
new Mix(.25).tone(0,.08,1600,.07,'triangle',0,-.71).put(0,.18,(t,u)=>noise()*(1-u)**5,.095).save('zap')
new Mix(.38).tone(0,.36,156,.20,'triangle',0,-.72).put(0,.25,(t,u)=>noise()*Math.exp(-7*u),.11).save('burst')
new Mix(.41).put(0,.38,(t,u)=>Math.sin(tau*(538*t+485*t*t-1293*t*t*t))*(.6+.25*Math.sin(tau*23*t))*Math.sin(Math.PI*u),.21).save('mew')
function motif(key,notes,t=.072,d=.22,g=.18,type='chime'){
  const s=new Mix(notes.length*t+d)
  notes.forEach((pitch,i)=>s.note(i*t,d,pitch,g,type))
  s.save(key)
}
motif('tap',[77,84],.044,.12,.13)
motif('gem',[91,95],.031,.125,.082)
motif('bell',[86,93],.078,.5,.16)
motif('heal',[72,76,81],.065,.25,.15)
motif('level',[69,76,81,84,88],.068,.36,.17)
motif('evolve',[72,76,79,84,91,96],.092,.53,.17)
motif('enter',[57,64,69,76],.08,.28,.17,'pluck')
motif('clear',[72,76,79,81,84,88,91],.066,.42,.13)
motif('alert',[52,55,52,51],.14,.24,.175,'lead')
motif('lose',[76,72,69,67,64,60,57],.14,.49,.19,'pluck')
motif('no',[49,46],.08,.16,.2,'lead')
motif('roll',[71,72,76],.044,.13,.16,'pluck')
motif('fever',[76,81,84,88,93,88,93],.06,.24,.16)
