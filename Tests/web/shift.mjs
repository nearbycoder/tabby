// Exercise the real exported player through the same page and button events
// as a person. The standard gamepad below supplies only the circular walk.
import assert from 'node:assert/strict'
import {start,environment,open,loaded,frame} from './harness.mjs'
const browser=await start()
const label=process.env.CAPTURE_PREFIX||'shift'
try {
  const ctx=await environment(browser,{viewport:{width:960,height:540}})
  await ctx.addInitScript(()=>{
    let angle=-1.45,clock=performance.now()
    const pad={
      mapping:'standard',connected:true,index:0,id:'QA standard controller',buttons:Array.from({length:17},()=>({pressed:false,touched:false,value:0})),
      get axes(){
        const now=performance.now()
        if(document.documentElement.dataset.page==='Hunt')angle+=Math.min(.1,(now-clock)/1000)*.86
        clock=now
        return document.documentElement.dataset.page==='Hunt'?[Math.cos(angle),.81*Math.sin(angle),0,0]:[0,0,0,0]
      },get timestamp(){return performance.now()}
    }
    Object.defineProperty(navigator,'getGamepads',{value:()=>[pad]})
  })
  const {page,errors}=await open(ctx,'play/')
  await loaded(page)
  const press=key=>page.keyboard.press(key,{delay:130})
  const state=()=>page.locator('html').getAttribute('data-page')
  // Try the first chain toy. All of the following clicks are visible menu
  // actions. No simulation hooks, stored data or privileged actions are used.
  await page.mouse.click(282,331)
  await page.waitForSelector('html[data-page=Toys]',{state:'attached'})
  await page.waitForTimeout(240)
  await press('e')
  await page.waitForTimeout(280)
  await page.mouse.click(716,456)
  await page.waitForTimeout(250)
  await press('Escape')
  await page.waitForTimeout(260)
  await press('Enter')
  const t=Date.now()
  let count=0,lastDash=0,hunt=0,last=t,boss=false
  while(Date.now()-t<210000){
    let current=await state()
    if(current==='Hunt'){
      hunt+=Math.min(750,Date.now()-last)
      if(hunt>lastDash+3000){await press('Space');lastDash=hunt}
      if(!boss && hunt>69000){await frame(page,label+'-late');boss=true}
    }else if(current==='Choose'){
      await page.waitForTimeout(290)
      count++
      if(count===1 || count===6)await frame(page,label+'-level'+count)
      // The centered NEW TOY and EVOLUTION headlines are wider than the
      // short perk and rank labels. Prefer them, then favor rare card colors.
      const strip=await page.screenshot({clip:{x:0,y:123,width:960,height:37}})
      const choice=await page.evaluate(async data=>{
        const picture=await createImageBitmap(await (await fetch('data:image/png;base64,'+data)).blob())
        const canvas=new OffscreenCanvas(960,37)
        const ctx=canvas.getContext('2d')
        ctx.drawImage(picture,0,0)
        const scores=[189,480,771].map(mid=>{
          const px=ctx.getImageData(mid-88,5,176,24).data
          let size=0,rank=0
          for(let k=0;k<px.length;k+=4){
            const r=px[k],g=px[k+1],b=px[k+2]
            if(Math.max(r,g,b)<190)continue
            size=Math.max(size,Math.abs((k/4)%176-88))
            rank=Math.max(rank,r>220 && g>180 && b<150?20:r>150 && b>196?10:0)
          }
          return size+(size>=50?70:0)+rank
        })
        return {card:scores.indexOf(Math.max(...scores))+1,scores}
      },strip.toString('base64'))
      console.log('Card',choice.card,choice.scores)
      await press(String(choice.card))
      await page.waitForTimeout(220)
      console.log('Level choice',count,'at',Math.round(hunt/1000),'seconds of play')
    }else if(current==='Market'){
      // Let the transition finish. The game deliberately ignores the input
      // that caused a menu to open and its first 150 ms of accidental repeats.
      await page.waitForTimeout(430)
      await frame(page,label+'-market')
      const ticketCounter=()=>page.screenshot({clip:{x:94,y:461,width:48,height:27}})
      const before=await ticketCounter()
      await press('1')
      await page.waitForTimeout(420)
      await frame(page,label+'-bought')
      const after=await ticketCounter()
      assert.ok(!after.equals(before),'No change to market funds after purchase')
      await press('r')
      await page.waitForTimeout(390)
      assert.ok(!(await ticketCounter()).equals(after),'No change to market funds after reroll')
      await frame(page,label+'-rerolled')
      await page.mouse.click(569,475)
      await page.waitForSelector('html[data-page=Hunt]',{state:'attached',timeout:5500})
      await page.waitForTimeout(750)
      await frame(page,label+'-second-district')
      break
    }else if(current==='Results') {
      await frame(page,label+'-results')
      throw Error('The test player lost the run before the first market')
    }
    last=Date.now()
    await page.waitForTimeout(140)
  }
  assert.ok(Date.now()-t<210000 && count>0,'Did not reach market in time')
  assert.deepEqual(errors,[])
  console.log('Cleared the first boss, shopped and started the next district through the browser player.')
}finally{await browser.close()}
