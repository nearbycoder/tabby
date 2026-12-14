// A tiny integer raster for our hand-authored game sprites. No external dependencies.
import { deflateSync, crc32 } from 'node:zlib'
import { writeFileSync } from 'node:fs'

const u32 = n => { const b = Buffer.alloc(4); b.writeUInt32BE(n >>> 0); return b }
function chunk(name, data) {
  const raw = Buffer.concat([Buffer.from(name), data])
  return Buffer.concat([u32(data.length), raw, u32(crc32(raw))])
}

export const ink = '160e31', snow = 'fff9de', rose = 'ff5b76', sky = '66eaff', coin = 'ffc342'
export function color(c) {
  if (typeof c === 'number') return c
  return c.length === 8 ? parseInt(c,16) : parseInt(c,16)*256 + 255
}
export function mix(a,b,t) {
  a=color(a); b=color(b)
  let out=0
  for (const n of [24,16,8,0]) out=out*256 + Math.round((a>>>n & 255)*(1-t) + (b>>>n & 255)*t)
  return out
}
export function rng(seed) {
  let s=seed
  return n => { s=(Math.imul(s,1664525)+1013904223)>>>0; return Math.floor(s/4294967296*n) }
}

export class Pixels {
  constructor(w,h,c=0) {
    this.w=w; this.h=h; this.p=new Uint32Array(w*h).fill(color(c))
  }
  get(x,y) {
    return x<0 || y<0 || x>=this.w || y>=this.h ? 0 : this.p[x+y*this.w]
  }
  dot(x,y,c) {
    x=Math.round(x);y=Math.round(y)
    if(x>=0 && x<this.w && y>=0 && y<this.h) this.p[x+y*this.w]=color(c)
    return this
  }
  // The bounds of a box are inclusive in both directions.
  box(x0,y0,x1,y1,c) {
    c=color(c)
    for(let y=Math.round(y0);y<=Math.round(y1);y++)
      for(let x=Math.round(x0);x<=Math.round(x1);x++) this.dot(x,y,c)
    return this
  }
  line(x1,y1,x2,y2,c,d=1) {
    let n=Math.max(1,Math.abs(x2-x1),Math.abs(y2-y1))
    for(let i=0;i<=n;i++) {
      const x=Math.round(x1+(x2-x1)*i/n), y=Math.round(y1+(y2-y1)*i/n)
      if (d>1) this.box(x,y,x+d-1,y+d-1,c)
      else this.dot(x,y,c)
    }
    return this
  }
  path(c,points,d=1) {
    for(let i=2;i<points.length;i+=2) this.line(...points.slice(i-2,i+2),c,d)
    return this
  }
  poly(c,p) {
    const ys=p.filter((_,i)=>i%2)
    for(let y=Math.min(...ys);y<=Math.max(...ys);y++) {
      const edges=[]
      for(let i=0,j=p.length-2;i<p.length;j=i,i+=2) {
        if((p[i+1]>y)!=(p[j+1]>y)) edges.push(p[i]+(y-p[i+1])*(p[j]-p[i])/(p[j+1]-p[i+1]))
      }
      edges.sort((a,b)=>a-b)
      for(let i=0;i<edges.length;i+=2) this.line(Math.round(edges[i]),y,Math.round(edges[i+1]),y,c)
    }
    return this.path(c,[...p,p[0],p[1]])
  }
  oval(x,y,rx,ry,c) {
    for(let j=-ry;j<=ry;j++){
      const r=Math.round(rx*Math.sqrt(1-(j/(ry+0.19))**2))
      this.line(x-r,y+j,x+r,y+j,c)
    }
    return this
  }
  paste(other,dx=0,dy=0,flip=false) {
    for(let y=0;y<other.h;y++)for(let x=0;x<other.w;x++) {
      const px=other.get(x,y)
      if(px&255)this.dot(dx+(flip?other.w-1-x:x),dy+y,px)
    }
    return this
  }
  outline(c=ink,diagonal=false) {
    const p=new Pixels(this.w,this.h)
    for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++)if(this.get(x,y)&255) {
      if(diagonal)p.box(x-1,y-1,x+1,y+1,c)
      else p.dot(x-1,y,c).dot(x+1,y,c).dot(x,y-1,c).dot(x,y+1,c)
    }
    this.p=p.paste(this).p
    return this
  }
  scale(n) {
    const o=new Pixels(this.w*n,this.h*n)
    for(let y=0;y<o.h;y++)for(let x=0;x<o.w;x++)o.dot(x,y,this.get(Math.floor(x/n),Math.floor(y/n)))
    return o
  }
  save(path) {
    const rows = Buffer.alloc(this.h*(1+this.w*4))
    for(let y=0;y<this.h;y++)for(let x=0;x<this.w;x++)
      rows.writeUInt32BE(this.get(x,y),y*(1+this.w*4)+1+x*4)
    writeFileSync(path,Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),
      chunk('IHDR',Buffer.concat([u32(this.w),u32(this.h),Buffer.from([8,6,0,0,0])])),
      chunk('IDAT',deflateSync(rows,{level:9})),chunk('IEND',Buffer.alloc(0))]))
  }
}

export const sprites=new Map()
export function add(name,p) {
  if (sprites.has(name)) throw Error('Duplicate '+name)
  sprites.set(name,p)
  return p
}
export function sheet(path,map=path+'Map.txt') {
  const a=new Pixels(4096,2048),table=[]
  let x=2,y=2,row=0
  for(const [name,s] of [...sprites.entries()].sort((a,b)=>b[1].h-a[1].h)) {
    if(x+s.w+2>a.w){x=2;y+=row+4;row=0}
    if(y+s.h+2>a.h) throw Error('Atlas overflow at '+name)
    a.paste(s,x,y)
    table.push([name,x,y,s.w,s.h].join(' '))
    row=Math.max(row,s.h);x+=s.w+4
  }
  a.save(path+'.png')
  writeFileSync(map,table.join('\n')+'\n')
  console.log(table.length+' sprites, '+(y+row)+' / '+a.h+' rows')
}

// Artwork uses half-unit coordinates. Curves and all the diagonals go directly to
// the full-resolution grid, so a half unit can be used for single-pixel glints.
export class Sprite {
  constructor(w,h,c=0){this.art=new Pixels(w*2,h*2,c)}
  dot(x,y,c){this.art.dot(x*2,y*2,c);return this}
  box(x,y,r,b,c){this.art.box(x*2,y*2,r*2+1,b*2+1,c);return this}
  line(x,y,r,b,c,d=1){this.art.line(x*2,y*2,r*2,b*2,c,Math.round(d*2));return this}
  path(c,p,d=1){this.art.path(c,p.map(v=>v*2),Math.round(d*2));return this}
  poly(c,p){this.art.poly(c,p.map(v=>v*2));return this}
  oval(x,y,rx,ry,c){this.art.oval(x*2,y*2,Math.round(rx*2),Math.round(ry*2),c);return this}
  paste(s,x=0,y=0,flip=false){this.art.paste(s.art||s,x*2,y*2,flip);return this}
  outline(c=ink,thin=false){this.art.outline(c);if(!thin)this.art.outline(c);return this}
}
