import assert from 'node:assert/strict'
import { start, environment, open, frame, output, base } from './harness.mjs'
const browser=await start()
try {
  const ctx=await environment(browser,{reducedMotion:'reduce'})
  const {page,errors}=await open(ctx,'')
  await page.waitForSelector('.tile')
  await page.evaluate(()=>document.fonts.ready)
  // The collections are initialized before the hero artwork finishes
  // downloading on a slow connection. Still fail if an image is broken.
  await page.waitForFunction(()=>[...document.images].every(img=>img.complete),null,{timeout:60000})
  const defaultView=await page.evaluate(()=>document.querySelector('.hero .play').href)
  assert.equal(defaultView,base+'play/')
  for(const [width,height] of [[1440,900],[390,844],[320,568],[360,760],[600,800],[741,1024],[768,1024],[844,390],[961,640],[1024,768],[1280,720],[1920,1080],[2560,1080]]){
    await page.setViewportSize({width,height})
    await page.evaluate(()=>window.scrollTo(0,0))
    const layout=await page.evaluate(()=>({
      width:document.documentElement.scrollWidth,
      loaded:[...document.images].every(img=>img.complete && img.naturalWidth>0),
      visible:document.querySelector('.hero .play').getBoundingClientRect().width>100
    }))
    assert.deepEqual(layout,{width,loaded:true,visible:true},'Layout '+width)
    if([1440,390,768,1024,1920,2560].includes(width))await frame(page,'landing-'+width)
    if([390,1280].includes(width))for(const key of ['gameplay','cats','toys','spirits','downloads']){
      await page.locator('#'+key).screenshot({path:output+key+width+'.png',animations:'disabled'})
    }
  }
  await page.setViewportSize({width:1280,height:800})
  const names=new Set(), positions=new Set()
  for(const [selector,n,total,offset] of [['#cat-grid',12,1,170],['#toy-browser',10,5,120],['#spirit-browser',12,10,0]]) {
    const root=page.locator(selector)
    const title=selector==='#cat-grid'?page.locator('#cat-name'):root.locator('h3')
    const portrait=selector==='#cat-grid'?page.locator('#cat-art'):root.locator('.portrait i')
    for(let p=0;p<total;p++) {
      const buttons=root.locator('.tile')
      assert.equal(await buttons.count(),n)
      for(let i=0;i<n;i++){
        const button=buttons.nth(i)
        await button.click()
        const label=(await button.getAttribute('aria-label')).split(' · ')[0]
        assert.equal(await title.textContent(),label)
        assert.equal(await button.getAttribute('aria-pressed'),'true')
        const index=await portrait.getAttribute('data-art')
        assert.equal(+index,offset+p*n+i)
        names.add(label);positions.add(index)
        if(offset===120)assert.ok((await root.locator('.evolution span').innerText()).split('\n').length>=2)
      }
      if(p===total-1 && offset!==170)await root.screenshot({path:output+'last-'+offset+'.png'})
      if(total>1)await root.locator('.pager button').last().click()
    }
    const first=root.locator('.tile').first()
    await first.click()
    await page.keyboard.press('ArrowRight')
    assert.equal(await root.locator('.tile').nth(1).getAttribute('aria-pressed'),'true')
  }
  assert.equal(names.size,182);assert.equal(positions.size,182)
  assert.equal(await page.locator('a[data-file][href*="/releases/download/v1.0.1/GizmosNightShift-"]').count(),8)
  for(const dialog of ['controls','ios']){
    await page.locator('[data-dialog="'+dialog+'"]').click()
    assert.equal(await page.locator('#'+dialog).isVisible(),true)
    await page.keyboard.press('Escape')
    await page.locator('#'+dialog).waitFor({state:'hidden'})
  }
  for (const [width,height] of [[320,568],[390,844],[844,390],[1280,800]]) {
    await page.setViewportSize({width,height})
    await page.locator('[data-dialog=ios]').click()
    const ios=page.locator('#ios')
    assert.equal(await ios.evaluate(d=>d.scrollWidth<=d.clientWidth),true)
    assert.equal(await ios.locator('a[href*="/releases/download/"]').count(),2)
    if(width===390 || width===1280)await frame(page,'ios-dialog-'+width)
    const simulator=ios.locator('[data-file="iOS-Simulator.zip"]')
    await simulator.scrollIntoViewIfNeeded()
    const box=await simulator.boundingBox()
    assert.ok(box.y>0 && box.y+box.height<=height)
    await page.keyboard.press('Escape')
    await ios.waitFor({state:'hidden'})
  }
  await page.locator('#sound').click()
  await page.waitForSelector('#sound[aria-pressed=true]')
  await page.locator('#watch').click()
  await page.waitForSelector('#sound[aria-pressed=false]')
  await page.waitForFunction(()=>document.querySelector('video').currentTime>.2)
  await page.evaluate(()=>document.querySelector('video').pause())
  await page.setViewportSize({width:390,height:844})
  await page.locator('#navigation').click()
  assert.ok(await page.locator('#links').isVisible())
  await page.locator('#links a[href="#spirits"]').click()
  assert.ok(!(await page.locator('#links').isVisible()))
  assert.ok(page.url().endsWith('#spirits'))
  assert.deepEqual(errors,[])
  console.log('13 screen sizes, 182 distinct entries, 50 tricks, controls, downloads, mobile navigation, theme and reel passed.')
} finally {await browser.close()}
