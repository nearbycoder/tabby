'use strict'
const $ = id => document.getElementById(id)
const canvas = $('canvas')
const nav = document.querySelector('nav')
const boot = $('boot')
const message = $('message')
const screenButton = $('fullscreen')
let ready = false
let lastPage = ''
let worker
const full = () => document.fullscreenElement || document.webkitFullscreenElement
const request = document.documentElement.requestFullscreen || document.documentElement.webkitRequestFullscreen
const quit = document.exitFullscreen || document.webkitExitFullscreen
screenButton.hidden = !request || !quit
if (location.pathname === '/' || location.pathname === '/index.html' || location.protocol === 'file:') {
  $('home').href = 'https://nearbycoder.github.io/tabby/'
}

function showPage(name) {
  lastPage = name
  document.documentElement.dataset.page = name
  nav.hidden = !ready || name !== 'Title'
}
window.addEventListener('nightshift-page', e => showPage(e.detail))
async function fullscreen() {
  if (!request || !quit) return
  try {
    if (full()) await quit.call(document)
    else await request.call(document.documentElement)
  } catch (error) { console.info('Full screen unavailable', error.message) }
  canvas.focus()
}
function fullText() {
  screenButton.setAttribute('aria-label', full() ? 'Exit full screen' : 'Enter full screen')
}
document.addEventListener('fullscreenchange', fullText)
document.addEventListener('webkitfullscreenchange', fullText)
screenButton.addEventListener('click', fullscreen)
canvas.addEventListener('contextmenu', e => e.preventDefault())
window.addEventListener('keydown', e => {
  if (e.ctrlKey || e.altKey || e.metaKey) return
  if (e.code === 'KeyF' && !e.repeat) fullscreen()
  if (['ArrowUp','ArrowDown','ArrowRight','ArrowLeft','Space'].includes(e.code) && e.target === canvas) e.preventDefault()
})
$('retry').addEventListener('click', () => location.reload())
function failed(reason) {
  console.error('Night Shift could not start', reason)
  boot.hidden = false
  boot.style.opacity = '1'
  $('track').hidden = true
  message.textContent = typeof reason === 'string' && reason.length < 173 ? reason :
    'Gizmo couldn’t start this shift. Check the connection and make sure WebGL 2 is enabled.'
  $('retry').hidden = false
}
function progress(p) {
  let percent = Math.min(100, Math.round(100*p))
  $('track').setAttribute('aria-valuenow', percent)
  $('fill').style.width = percent + '%'
  message.textContent = percent < 90 ? 'Packing the toy box… ' + percent + '%' : 'Lighting the rooftops…'
}
async function launch() {
  if (location.protocol === 'file:') return failed('Open the Web build using a local HTTP server. See the included README or play on the game website.')
  if (!window.WebAssembly || !window.WebGL2RenderingContext) return failed('This game needs a browser with WebGL 2 and WebAssembly.')
  if ('serviceWorker' in navigator && window.isSecureContext) {
    worker = navigator.serviceWorker.register('./offline.js', {updateViaCache:'none'})
      .then(() => navigator.serviceWorker.ready)
      .catch(() => null)
  }
  await new Promise((resolve,reject) => {
    const loader = document.createElement('script')
    loader.src = './Build/Web.loader.js'
    loader.onload = resolve
    loader.onerror = () => reject('The game files could not be loaded. Check your connection and try again.')
    document.body.appendChild(loader)
  })
  const maxScale = Math.sqrt(3100000/Math.max(1, innerWidth*innerHeight))
  // Unity reuses the context on its canvas. The Ink shader draws everything
  // in order (ZWrite Off, ZTest Always) and never uses a stencil. Allocating
  // either attachment can break Android WebView's framebuffer on rotation.
  const gl = canvas.getContext('webgl2', {
    alpha:true, antialias:false, depth:false, stencil:false,
    premultipliedAlpha:false, powerPreference:'high-performance'
  })
  if (!gl) return failed('Gizmo needs WebGL 2. Check hardware acceleration or try another browser.')
  await createUnityInstance(canvas, {
    dataUrl:'./Build/Web.data.unityweb',
    frameworkUrl:'./Build/Web.framework.js.unityweb',
    codeUrl:'./Build/Web.wasm.unityweb',
    streamingAssetsUrl:'StreamingAssets',
    companyName:'Nearbycoder',
    productName:"Gizmo's Night Shift",
    productVersion:'1.0.0',
    autoSyncPersistentDataPath:true,
    devicePixelRatio:Math.min(window.devicePixelRatio || 1, 2, Math.max(1, maxScale)),
    showBanner:(text,type) => { if (type === 'error') failed(text); else console.info(text) }
  },progress)
  ready = true
  canvas.focus({preventScroll:true})
  document.documentElement.dataset.ready = 'true'
  if (lastPage) showPage(lastPage)
  boot.style.opacity = 0
  window.setTimeout(() => {boot.hidden = true},310)
  worker?.then(reg => reg?.active?.postMessage('loaded'))
}
launch().catch(failed)
