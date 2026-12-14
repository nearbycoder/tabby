import assert from 'node:assert/strict'
import {start,environment,open,frame,loaded} from './harness.mjs'
const browser=await start()
const pause=ms=>new Promise(resolve=>setTimeout(resolve,ms))
const key=(page,name)=>page.keyboard.press(name,{delay:135})
async function screen(page,name,timeout=5000) {
  try {
    await page.waitForSelector('html[data-page="'+name+'"]',{timeout,state:'attached'})
  } catch {
    const actual=await page.locator('html').getAttribute('data-page')
    throw new Error('Expected '+name+', got '+actual)
  }
  await pause(215)
}
async function test(name,options,fn,init) {
  if (process.argv[2] && name!==process.argv[2])return
  const ctx=await environment(browser,options)
  if(init)await ctx.addInitScript(init)
  const {page,errors}=await open(ctx,'play/')
  try {
    await loaded(page)
    await screen(page,'Title')
    await fn(page)
    assert.deepEqual(errors,[])
    console.log('Passed',name)
  } catch(err) {
    console.error(name,err.message)
    await frame(page,'failed-'+name)
    process.exitCode=1
  } finally {await ctx.close()}
}
try{
  await test('desktop',{},async page=>{
    // Full-screen option, menu navigation, coat, toy and district selection.
    await page.locator('#fullscreen').click()
    await page.waitForFunction(()=>!!document.fullscreenElement)
    await key(page,'f')
    await page.waitForFunction(()=>!document.fullscreenElement)
    await page.mouse.click(145,441)
    await screen(page,'Wardrobe')
    await page.mouse.click(361,268)
    await pause(200)
    await page.mouse.click(955,609)
    await pause(300)
    await frame(page,'smoke-coat')
    await key(page,'Escape')
    await screen(page,'Title')
    await page.mouse.click(379,442)
    await screen(page,'Toys')
    await key(page,'e')
    await pause(200)
    await page.mouse.click(958,610)
    await pause(250)
    await frame(page,'bell-starter')
    await key(page,'Escape')
    await screen(page,'Title')
    await page.mouse.click(144,526)
    await screen(page,'Guide')
    await key(page,'e')
    await pause(220)
    await page.mouse.click(958,610)
    await pause(210)
    await frame(page,'choose-district')
    await key(page,'Escape')
    await screen(page,'Title')
    await key(page,'Enter')
    await screen(page,'Hunt')
    await page.keyboard.down('d')
    await pause(400)
    await key(page,'Space')
    await pause(290)
    await page.keyboard.up('d')
    await frame(page,'pounce')
    await page.mouse.move(204,267)
    await page.mouse.down()
    await pause(350)
    await page.mouse.up()
    await key(page,'p')
    await screen(page,'Pause')
    await frame(page,'pause-key')
    await page.mouse.click(502,522)
    await screen(page,'Settings')
    await page.mouse.click(647,204)
    await key(page,'Escape')
    await screen(page,'Pause')
    await page.mouse.click(503,594)
    await screen(page,'Title')
    await page.reload()
    await loaded(page)
    await screen(page,'Title')
    await frame(page,'resume-title')
    await key(page,'Enter')
    await screen(page,'Hunt')
    await page.mouse.click(789,361,{button:'right'})
    await pause(380)
    await page.mouse.click(1232,40)
    await screen(page,'Pause')
    await frame(page,'restored-shift')
    await page.mouse.click(783,595)
    await screen(page,'Confirm')
    await page.mouse.click(789,437)
    await screen(page,'Results')
    await key(page,'Enter')
    await screen(page,'Hunt')
  })
  await test('touch',{hasTouch:true,isMobile:true,viewport:{width:390,height:844},deviceScaleFactor:2},async page=>{
    await frame(page,'touch-title')
    await page.touchscreen.tap(194,579)
    await screen(page,'Hunt')
    const cdp=await page.context().newCDPSession(page)
    const finger=(x,y,id=0)=>({x,y,id,radiusX:6,radiusY:6,force:.7})
    const touch=(type,...touchPoints)=>cdp.send('Input.dispatchTouchEvent',{type,touchPoints})
    await touch('touchStart',finger(67,646))
    await pause(140)
    await touch('touchMove',finger(137,631))
    await pause(320)
    await touch('touchStart',finger(137,631),finger(341,790,1))
    await pause(230)
    await frame(page,'touch-drag')
    await touch('touchEnd')
    await page.touchscreen.tap(365,22)
    await screen(page,'Pause')
    // Verify the backing buffer as well as CSS dimensions. On some drivers
    // the canvas can stretch the last portrait frame over the new layout.
    for (const [width,height] of [[844,390],[390,844],[915,345],[412,848],[844,390]]) {
      await page.setViewportSize({width,height})
      await page.waitForFunction(([w,h])=>{
        const c=document.querySelector('#canvas'), gl=c.getContext('webgl2')
        const attrs=gl.getContextAttributes()
        return c.width===2*w && c.height===2*h && !attrs.depth && !attrs.stencil &&
          gl.drawingBufferWidth===c.width && gl.drawingBufferHeight===c.height
      },[width,height],{timeout:5000})
      await screen(page,'Pause')
    }
    await frame(page,'touch-landscape')
    await page.touchscreen.tap(421,242)
    await screen(page,'Hunt')
    await page.touchscreen.tap(818,20)
    await screen(page,'Pause')
  })
  await test('gamepad',{},async page=>{
    const button=async i=>{
      await page.evaluate(i=>{window.simPad.buttons[i]={pressed:true,touched:true,value:1}},i)
      await pause(185)
      await page.evaluate(i=>{window.simPad.buttons[i]={pressed:false,touched:false,value:0}},i)
      await pause(206)
    }
    const axis=async (x,y,time)=>{
      await page.evaluate(([x,y])=>{window.simPad.axes=[x,y,0,0]},[x,y])
      await pause(time)
      await page.evaluate(()=>{window.simPad.axes=[0,0,0,0]})
      await pause(210)
    }
    await axis(0,1,160)
    await button(0)
    await screen(page,'Wardrobe')
    await button(1)
    await screen(page,'Title')
    await page.mouse.click(378,601)
    await screen(page,'Settings')
    await page.mouse.click(870,568)
    await screen(page,'Controller')
    await button(0)
    await button(3)
    await frame(page,'mapped-pad')
    await button(1)
    await screen(page,'Settings')
    await button(1)
    await screen(page,'Title')
    await page.reload()
    await loaded(page)
    await screen(page,'Title')
    await button(3)
    await screen(page,'Hunt')
    await axis(1,0,375)
    await button(3)
    await frame(page,'gamepad-pounce')
    await button(9)
    await screen(page,'Pause')
    await button(3)
    if (await page.locator('html').getAttribute('data-page')==='Choose') {
      await button(2)
      await screen(page,'Choose')
      await button(3)
    }
    await screen(page,'Hunt')
  },()=>{
    const simPad=window.simPad={
      mapping:'standard',connected:true,index:0,id:'Gizmo QA Gamepad (STANDARD GAMEPAD Vendor: 045e Product: 028e)',
      axes:[0,0,0,0],buttons:Array.from({length:17},()=>({pressed:false,touched:false,value:0})),
      vibrationActuator:null,get timestamp(){return performance.now()}
    }
    Object.defineProperty(navigator,'getGamepads',{value:()=>[simPad,null,null,null]})
  })
} finally { await browser.close() }
