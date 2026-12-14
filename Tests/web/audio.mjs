import assert from 'node:assert/strict'
import { start,environment,open,loaded } from './harness.mjs'
const browser=await start()
try{
  const ctx=await environment(browser)
  // Meter the game's output bus in this isolated test page. AnalyserNode
  // takes a parallel connection, leaving the normal audio graph unchanged.
  await ctx.addInitScript(()=>{
    const connect=AudioNode.prototype.connect
    const start=AudioBufferSourceNode.prototype.start
    window.audioTest={sources:0,loops:0,meters:[],peak:0}
    const test=window.audioTest
    AudioNode.prototype.connect=function(target,...args){
      if(target===this.context.destination){
        const meter=this.context.createAnalyser()
        meter.fftSize=512
        connect.call(this,meter)
        test.meters.push(meter)
      }
      return connect.call(this,target,...args)
    }
    AudioBufferSourceNode.prototype.start=function(...args){
      test.sources++
      if(this.loop || this.buffer?.duration>10)test.loops++
      return start.apply(this,args)
    }
    const samples=new Float32Array(512)
    setInterval(()=>{
      for(const meter of test.meters){
        meter.getFloatTimeDomainData(samples)
        for(const v of samples)test.peak=Math.max(test.peak,Math.abs(v))
      }
    },60)
  })
  const {page,errors}=await open(ctx,'play/')
  await loaded(page)
  await page.mouse.click(245,348)
  await page.waitForSelector('html[data-page=Hunt]',{state:'attached'})
  await page.waitForTimeout(650)
  await page.keyboard.press('Space',{delay:130})
  await page.waitForTimeout(1150)
  console.log(await page.evaluate(()=>{const {sources,loops,peak,meters}=window.audioTest;return {sources,loops,peak,meters:meters.length,state:meters[0]?.context.state,tracks:document.querySelectorAll('audio').length}}))
  await page.waitForFunction(()=>window.audioTest.peak>.01 && window.audioTest.sources>=4 && window.audioTest.loops>=1,null,{timeout:10000})
  const stats=await page.evaluate(()=>{const {sources,loops,peak}=window.audioTest;return {sources,loops,peak}})
  assert.ok(stats.sources>stats.loops)
  console.log('Audible game mix verified',stats)
  assert.deepEqual(errors,[])
} finally {await browser.close()}
