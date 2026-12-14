import assert from 'node:assert/strict'
import {start,environment,open,frame,loaded} from './harness.mjs'
const browser=await start()
try {
  const ctx=await environment(browser)
  const {page,errors}=await open(ctx,'play/',true)
  try {
    await loaded(page)
    await frame(page,'web-title')
    await page.mouse.click(245,348)
    await page.waitForTimeout(650)
    await page.keyboard.down('d')
    await page.waitForTimeout(650)
    await page.keyboard.press('Space',{delay:125})
    await page.waitForTimeout(310)
    await page.keyboard.up('d')
    await frame(page,'web-hunt')
    await page.keyboard.press('p',{delay:140})
    await page.waitForTimeout(440)
    await frame(page,'web-pause')
    await page.reload()
    await loaded(page)
    await frame(page,'web-reopen')
    console.log('Game screens captured')
    assert.deepEqual(errors,[])
  } catch (error) {await frame(page,'failure');throw error}
} finally {await browser.close()}
