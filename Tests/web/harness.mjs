import {chromium} from 'playwright-core'
import {existsSync, mkdirSync} from 'node:fs'
import {resolve,extname,sep} from 'node:path'
import {fileURLToPath} from 'node:url'
export const site = fileURLToPath(new URL('../../Site/',import.meta.url))
export const output = fileURLToPath(new URL('../../Builds/web-checks/',import.meta.url))
mkdirSync(output,{recursive:true})
export const base = process.env.SITE_URL || 'https://test.invalid/tabby/'
const types = {'.html':'text/html; charset=utf-8','.js':'text/javascript','.json':'application/json','.css':'text/css','.svg':'image/svg+xml','.webmanifest':'application/manifest+json','.unityweb':'application/octet-stream','.webp':'image/webp','.png':'image/png','.woff2':'font/woff2','.mp4':'video/mp4','.mp3':'audio/mpeg','.vtt':'text/vtt'}
export async function start() {
  const chrome = process.env.CHROME_PATH || [
    '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
    '/usr/bin/google-chrome','/usr/bin/chromium'
  ].find(p=>existsSync(p))
  return chromium.launch({
    executablePath:chrome,
    headless:true,
    args:['--enable-webgl','--enable-unsafe-swiftshader','--ignore-gpu-blocklist','--disable-background-timer-throttling']
  })
}
export async function environment(browser,options={}) {
  const context = await browser.newContext({viewport:{width:1280,height:720},serviceWorkers:process.env.SITE_URL?'allow':'block',...options})
  if (!process.env.SITE_URL) await context.route('https://test.invalid/tabby/**',async route=>{
    const url = new URL(route.request().url())
    let name = decodeURIComponent(url.pathname).slice('/tabby/'.length)
    if (!name || name.endsWith('/'))name+='index.html'
    const path = resolve(site,name)
    if (!path.startsWith(resolve(site)+sep) || !existsSync(path))return route.fulfill({status:404,body:'File missing'})
    await route.fulfill({path,contentType:types[extname(path)]||'application/octet-stream'})
  })
  return context
}
export async function open(context,path,verbose=false) {
  const page=await context.newPage()
  const errors=[]
  page.on('console',msg=>{
    if(msg.type()==='error' || /Exception|Exception:|shader error|not supported|could not save|save unreadable/i.test(msg.text()))errors.push(msg.text().slice(0,210))
    if(verbose || msg.type()==='error')console.log(msg.type(),msg.text().slice(0,160))
  })
  page.on('requestfailed',req=>{if(req.failure()?.errorText!=='net::ERR_ABORTED')errors.push(req.url()+' '+req.failure()?.errorText)})
  page.on('pageerror',e=>errors.push(e.message))
  await page.goto(base+path,{waitUntil:'domcontentloaded'})
  return {page,errors}
}
export async function frame(page,label) {
  const path=output+label+'.png'
  await page.screenshot({path,timeout:15000,animations:'disabled'})
  return path
}
export async function loaded(page) {
  await page.waitForSelector('html[data-ready=true]',{state:'attached',timeout:90000})
  await page.waitForSelector('#boot',{state:'hidden',timeout:10000})
  await page.waitForTimeout(450)
}
