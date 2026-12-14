// The packaging script replaces this value each time the player changes.
const root = new URL('./',self.location.href)
const prefix = 'gizmo-nightshift-'+encodeURIComponent(root.pathname)+'-'
const version = prefix+'ce45152b81aa30223d73'
const files = [
  './','./index.html','./runtime.js','./screen.css','./manifest.webmanifest',
  './assets/app-192.png','./assets/app-512.png','./assets/gizmo.png','./assets/jersey.woff2',
  './Build/Web.loader.js','./Build/Web.framework.js.unityweb','./Build/Web.data.unityweb','./Build/Web.wasm.unityweb'
].map(name => new URL(name,root).href)
self.addEventListener('install',event => {
  event.waitUntil((async () => {
    const cache = await caches.open(version)
    const updating = (await caches.keys()).some(key => key.startsWith(prefix) && key!==version)
    // For an update, let the old player keep working until all of the new
    // files are present. A first visit can reuse the game's HTTP downloads.
    const wanted = updating ? files : files.filter(url => !url.includes('/Build/'))
    await cache.addAll(wanted.map(url=>new Request(url,{cache:'reload'})))
  })())
})
self.addEventListener('activate',event => {
  event.waitUntil((async () => {
    for (let key of await caches.keys()) {
      if (key.startsWith(prefix) && key !== version) await caches.delete(key)
    }
    await self.clients.claim()
  })())
})
self.addEventListener('fetch',event => {
  const req = event.request
  if (req.method !== 'GET' || !files.includes(req.url)) return
  event.respondWith((async () => {
    const cache = await caches.open(version)
    const stored = await cache.match(req)
    if (stored) return stored
    const response = await fetch(req)
    if (response.ok) {
      try { await cache.put(req,response.clone()) } catch {}
    }
    return response
  })())
})
// The first load can finish before this worker controls the page. Fill only the
// gaps, reusing the browser HTTP cache where possible. Storage is optional.
self.addEventListener('message',event => {
  if (event.data !== 'loaded') return
  event.waitUntil((async () => {
    const cache = await caches.open(version)
    for (const url of files) {
      if (await cache.match(url)) continue
      try {
        const response = await fetch(url,{cache:'force-cache'})
        if (response.ok) await cache.put(url,response)
      } catch {}
    }
  })())
})
