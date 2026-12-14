'use strict'
const id = key => document.getElementById(key)
const icon = key => '<svg aria-hidden="true"><use href="#'+key+'"/></svg>'
function art(node,index) {
  const step=146/(2048-146)*100
  node.style.setProperty('--x',index%14*step+'%')
  node.style.setProperty('--y',Math.floor(index/14)*step+'%')
  node.setAttribute('data-art',index)
  node.setAttribute('aria-hidden','true')
}
document.querySelectorAll('[data-art]').forEach(node=>art(node,Number(node.dataset.art)))
for(const link of document.querySelectorAll('[data-file]')) {
  link.href='https://github.com/nearbycoder/tabby/releases/download/v1.0.1/GizmosNightShift-'+link.dataset.file
  if(link.closest('.platforms'))link.insertAdjacentHTML('beforeend',icon('download'))
}
for(let i=0;i<26;i++){
  const star=document.createElement('i')
  star.className='star'
  const y=(i*7.1+4)%57,x=(i*17.43+1)%100
  if(x<46 && y>10)continue
  star.style.cssText='--s:'+(5+i%9)+'px;--delay:-'+(i*.92)+'s;--time:'+(3+i%5)+'s;left:'+x+'%;top:'+y+'%'
  document.querySelector('.sky-effects').append(star)
}

const toggle=id('navigation')
function menu(open) {
  toggle.setAttribute('aria-expanded',open)
  toggle.setAttribute('aria-label',open?'Close menu':'Open menu')
  toggle.innerHTML=icon(open?'close':'menu')
  id('links').classList.toggle('open',open)
}
toggle.addEventListener('click',()=>menu(toggle.getAttribute('aria-expanded')==='false'))
document.addEventListener('click',e=>{
  if(!toggle.contains(e.target) && toggle.getAttribute('aria-expanded')==='true')menu(false)
})
document.addEventListener('keydown',e=>{
  if(e.key==='Escape' && toggle.getAttribute('aria-expanded')==='true'){menu(false);toggle.focus()}
})
document.querySelectorAll('[data-dialog]').forEach(el=>{
  const dialog=id(el.dataset.dialog)
  el.addEventListener('click',()=>dialog.showModal())
  dialog.querySelector('.close').addEventListener('click',()=>dialog.close())
  dialog.addEventListener('click',evt=>{
    if(evt.target!==dialog)return
    const r=dialog.getBoundingClientRect()
    if(evt.clientX<r.left || evt.clientX>r.right || evt.clientY<r.top || evt.clientY>r.bottom)dialog.close()
  })
})

const music=new Audio(), song=id('sound'), video=id('video')
music.preload='none'
music.src='./media/window-seat.mp3'
music.loop=true
music.volume=.6
function playing() {
  const label=music.paused?'Play theme music':'Pause theme music'
  song.setAttribute('aria-pressed',String(!music.paused))
  song.setAttribute('aria-label',label)
  song.title=label+' · Window Seat'
}
music.addEventListener('play',playing)
music.addEventListener('pause',playing)
song.addEventListener('click',()=>{
  if(music.paused){
    video.pause()
    music.play().catch(playing)
  } else music.pause()
})
id('watch').addEventListener('click',async()=>{
  music.pause()
  video.controls=true
  id('watch').hidden=true
  try {await video.play()} catch { video.focus() }
})
video.addEventListener('play',()=>music.pause())
video.addEventListener('ended',()=>{
  video.controls=false
  id('watch').hidden=false
})
document.addEventListener('visibilitychange',()=>{
  if(document.hidden){music.pause();video.pause()}
})

// All galleries use the same illustration indexes as the Unity atlas.
function select(grid,index) {
  Array.from(grid.children).forEach((button,i)=>{
    button.setAttribute('aria-pressed',String(i===index))
    button.tabIndex=i===index?0:-1
  })
}
function navigate(grid) {
  grid.addEventListener('keydown',e=>{
    const n=grid.children.length
    const columns=getComputedStyle(grid).gridTemplateColumns.split(' ').length
    const here=Array.from(grid.children).indexOf(e.target)
    const target={ArrowLeft:here-1,ArrowRight:here+1,ArrowUp:here-columns,ArrowDown:here+columns,Home:0,End:n-1}[e.key]
    if(target===undefined || here<0)return
    e.preventDefault()
    const next=grid.children[(target+n)%n]
    next.focus({preventScroll:true})
    next.click()
  })
}
function tile(grid,item,index,action,boss=false) {
  const button=document.createElement('button')
  button.type='button'
  button.className='tile'+(boss?' boss':'')
  const label=item.name+(boss?' · Boss':'')
  button.setAttribute('aria-label',label)
  button.title=label
  const image=document.createElement('i')
  art(image,index)
  button.style.setProperty('--accent','#'+item.color)
  button.append(image)
  if(boss)button.insertAdjacentHTML('beforeend',icon('star'))
  button.addEventListener('click',action)
  grid.append(button)
}
const cats=id('cat-grid')
function changeCat(n) {
  select(cats,n)
  const outfit=catalog.outfits[n]
  art(id('cat-art'),170+n)
  id('cat-name').textContent=outfit.name
  id('cat-perk').textContent=outfit.perk
  id('cat-price').textContent=outfit.cost?outfit.cost+' bells':'Free coat'
  id('cat-art').parentNode.style.setProperty('--accent','#'+outfit.color)
}
catalog.outfits.forEach((outfit,n)=>tile(cats,outfit,170+n,()=>changeCat(n)))
navigate(cats)
changeCat(0)

function gallery(container,items,spirits) {
  const count=spirits?12:10
  const total=items.length/count
  const category=spirits?'district':'toy page'
  container.innerHTML='<div class="selector">'+
    '<div class="pager"><button class="icon-button" aria-label="Previous '+category+'">'+icon('back')+'</button>'+
    '<div aria-live="polite"><b></b><small></small></div>'+
    '<button class="icon-button" aria-label="Next '+category+'">'+icon('arrow')+'</button></div>'+
    '<div class="grid" role="group" aria-label="Select a '+(spirits?'spirit':'toy')+'"></div></div>'+
    '<div class="details" aria-live="polite" aria-atomic="true">'+
    '<div class="portrait"><i></i></div><div class="entry"><span class="serial"></span><h3></h3>'+
    '<p class="type"></p><p class="action"></p>'+(spirits?'':'<div class="evolution"><b>Rank 4</b><span></span></div>')+'</div></div>'
  const find=selector=>container.querySelector(selector)
  const grid=find('.grid')
  const pager=container.querySelectorAll('.pager button')
  let page=0
  function describe(n){
    const item=items[n]
    select(grid,n%count)
    const portrait=find('.portrait')
    art(find('.portrait i'),n+(spirits?0:120))
    find('.details').style.setProperty('--accent','#'+item.color)
    find('h3').textContent=item.name
    find('.serial').textContent=(spirits?(n%12===11?'Boss':'Spirit'):'Toy')+' #'+String(n+1).padStart(spirits?3:2,'0')
    find('.type').textContent=spirits?item.behavior.replace(' / ',' · '):item.style+' · '+item.effect
    find('.action').textContent=spirits?item.note:item.action+'.'
    if(spirits){
      portrait.style.setProperty('--pan-x',(page%2)*100+'%')
      portrait.style.setProperty('--pan-y',Math.floor(page/2)*408/(2048-408)*100+'%')
    }else{
      find('.evolution span').replaceChildren(item.evolution,document.createElement('br'),item.trick)
      find('.serial').textContent+='  ·  Power '+item.power+'  ·  '+item.seconds+'s'
    }
  }
  function show(index){
    page=(index+total)%total
    const start=page*count
    find('.pager b').textContent=spirits?items[start].district:items[start].style+' & '+items[start+5].style
    find('.pager small').textContent=spirits?'District '+(page+1)+' of '+total:'Toys '+(start+1)+'–'+(start+count)+' of '+items.length
    grid.replaceChildren()
    for(let n=start;n<start+count;n++)tile(grid,items[n],n+(spirits?0:120),()=>describe(n),spirits && n%12===11)
    describe(start)
  }
  pager[0].addEventListener('click',()=>show(page-1))
  pager[1].addEventListener('click',()=>show(page+1))
  navigate(grid)
  show(0)
}
gallery(id('toy-browser'),catalog.toys,false)
gallery(id('spirit-browser'),catalog.spirits,true)
