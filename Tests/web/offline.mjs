import assert from 'node:assert/strict'
import {start,environment,open,frame,loaded} from './harness.mjs'
if(!process.env.SITE_URL)throw new Error('Set SITE_URL to the deployed HTTPS site, including its trailing slash')
const browser=await start()
try{
  const ctx=await environment(browser)
  const {page,errors}=await open(ctx,'play/')
  await loaded(page)
  const deadline=Date.now()+120000
  while (!await page.evaluate(async()=>{
    const keys=await caches.keys()
    const current=keys.find(x=>x.startsWith('gizmo-nightshift-') && !x.includes('__BUILD_ID__'))
    if (!current || !navigator.serviceWorker.controller) return false
    const requests=await (await caches.open(current)).keys()
    return requests.length===13 && requests.some(req=>req.url.endsWith('/Web.wasm.unityweb'))
  })) {
    assert.ok(Date.now()<deadline,'Web player did not finish caching its 13 resources')
    await page.waitForTimeout(200)
  }
  await page.keyboard.press('Enter',{delay:160})
  await page.waitForSelector('html[data-page=Hunt]',{state:'attached'})
  await page.waitForTimeout(540)
  await page.keyboard.press('p',{delay:180})
  await page.waitForSelector('html[data-page=Pause]',{state:'attached'})
  await page.waitForTimeout(650)
  await ctx.setOffline(true)
  await page.reload({waitUntil:'domcontentloaded'})
  await loaded(page)
  await frame(page,'offline-continue')
  await page.keyboard.press('Enter',{delay:160})
  await page.waitForSelector('html[data-page=Hunt]',{state:'attached'})
  await frame(page,'offline-game')
  await ctx.setOffline(false)
  assert.deepEqual(errors,[])
  console.log('Full offline restart and play passed',await page.evaluate(()=>caches.keys()))
}finally{await browser.close()}
