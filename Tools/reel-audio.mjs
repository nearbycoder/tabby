// Mix the time-stamped Unity events against the original rooftop music.
import {readFileSync, writeFileSync} from 'node:fs'
const hz=32000, frames=Math.round(822*hz/30), assets=new Map()
const mix=new Float32Array(2*frames)
function play(name,at,gain,rate=1){
  if(!assets.has(name))assets.set(name,readFileSync('Game/Assets/Resources/Audio/'+name+'.wav'))
  const src=assets.get(name),channels=src.readUInt16LE(22)
  if(src.readUInt32LE(24)!==hz||src.readUInt16LE(34)!==16)throw Error('Audio format changed')
  for(let i=0;i+at<frames;i++){
    const pos=44+2*channels*Math.floor(i*rate)
    if(pos+2*channels>src.length)break
    for(let c=0;c<2;c++)mix[2*(i+at)+c]+=src.readInt16LE(pos+2*(c%channels))*gain/32768
  }
}
play('themeRoof',0,.87)
const bank={
  Pickup:['gem',.24,3], Shot:['toss',.11,4], Pop:['pop',.15,4], Spark:['pop',.10,3,.82],
  Crit:['pop',.22,4,1.4], Heart:['heal',.4,10], Bell:['bell',.27,7],
  Electric:['zap',.15,5], Dash:['dash',.45,5], Burst:['burst',.2,8], Purr:['fever',.29,30],
  Hurt:['ouch',.43,7], Grow:['level',.44,10], Clear:['clear',.44,12],
  Swipe:['dash',.2,4,1.38], Boss:['alert',.4,8], Evolve:['evolve',.5,12]
}
const next=new Map()
let gems=0
for (const row of readFileSync('Builds/reel-hd/sound.tsv','utf8').trim().split('\n')){
  const [t,cue]=row.trim().split('\t'),frame=+t
  if(!bank[cue])continue
  let [name,gain,space,rate=1]=bank[cue]
  if((next.get(name)||0)>frame)continue
  next.set(name,frame+space)
  if(cue==='Pickup')rate=[.75,.84,1,1.125,1.25][gems++%5]
  play(name,Math.round(frame*hz/30),gain,rate)
}
for(const [frame,name,gain] of [[0,'mew',.32],[174,'tap',.46],[413,'alert',.33],[555,'clear',.4],[609,'enter',.27],[720,'dash',.38]]){
  play(name,Math.round(frame*hz/30),gain)
}
const out=Buffer.alloc(mix.length*2)
for(let i=0;i<mix.length;i++){
  const envelope=Math.min(1,i/hz*7,(mix.length-i)/(hz*1.56))
  out.writeInt16LE(Math.round(Math.tanh(mix[i]*1.34)*envelope*31600),i*2)
}
writeFileSync('Builds/reel-hd/track.pcm',out)
