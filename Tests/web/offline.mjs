import assert from 'node:assert/strict'
import {start,environment,open,frame,loaded} from './harness.mjs'
if(!process.env.SITE_URL)throw new Error('Set SITE_URL to the deployed HTTPS site, including its trailing slash')
const browser=await start()
try{
  const ctx=await environment(browser)
  const {page,errors}=await open(ctx,'play/')
  await loaded(page)
  await page.waitForFunction(async()=>{
    const keys=await caches.keys()
    const current=keys.find(x=>x.startsWith('gizmo-nightshift-') && !x.includes('__BUILD_ID__'))
    if (!current) return false
    return (await (await caches.open(current)).keys()).length>=13 && navigator.serviceWorker.controller
  },null,{timeout:120000})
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
