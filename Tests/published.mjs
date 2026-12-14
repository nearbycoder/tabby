// Manual release check. Compare public bytes with the exact local export.
import assert from 'node:assert/strict'
import {createHash} from 'node:crypto'
import {createReadStream} from 'node:fs'
import {readdir,readFile} from 'node:fs/promises'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('../',import.meta.url)))

const site = new URL(process.env.SITE_URL || 'https://nearbycoder.github.io/tabby/')
assert.ok(site.pathname.endsWith('/'), 'SITE_URL must end in a slash')
const root = 'Builds/Pages/'
const files = (await readdir(root, {recursive:true, withFileTypes:true}))
  .filter(entry => entry.isFile() && !entry.name.startsWith('.'))
  .map(entry => entry.parentPath.replace(/\/?$/, '/') + entry.name)
  .map(path => path.slice(root.length)).sort()
assert.ok(files.includes('play/Build/Web.wasm.unityweb'), 'Export the site before testing it')

async function digest(stream) {
  const hash = createHash('sha256')
  for await (const part of stream) hash.update(part)
  return hash.digest('hex')
}
async function check(address, expected) {
  const response = await fetch(address, {signal:AbortSignal.timeout(120000)})
  assert.equal(response.status, 200, address.href)
  assert.equal(await digest(response.body), expected, 'Content mismatch at ' + address.href)
  console.log('Verified', address.pathname)
}
async function distribute(jobs, count, run) {
  const queue = [...jobs]
  await Promise.all(Array.from({length:count}, async () => {
    while (queue.length) await run(queue.shift())
  }))
}
await distribute(files, 4, async path => {
  const expected = await digest(createReadStream(root + path))
  await check(new URL(path,site), expected)
  if (path.endsWith('index.html')) await check(new URL(path.slice(0,-10),site), expected)
})
console.log('Matched all', files.length, 'site files and both directory URLs.')

if (process.argv.includes('--downloads')) {
  const script = await readFile(root + 'main.js', 'utf8')
  const link = script.match(/link\.href\s*=\s*['"](https:\/\/github\.com\/[^'"]+\/releases\/download\/[^'"]+\/)GizmosNightShift-['"]/)
  assert.ok(link, 'Missing public release link')
  const manifest = 'SHA256SUMS.txt'
  const sums = await readFile('Release/' + manifest, 'utf8')
  await check(new URL(manifest, link[1]), createHash('sha256').update(sums).digest('hex'))
  const entries = sums.trim().split(/\r?\n/).map(line => {
    const match = line.match(/^([a-f0-9]{64})  (GizmosNightShift-[\w.-]+)$/)
    assert.ok(match, 'Invalid checksum entry')
    return {expected:match[1], filename:match[2]}
  })
  const html = await readFile(root + 'index.html', 'utf8')
  const links = [...html.matchAll(/data-file="([\w.-]+)"/g)].map(m => 'GizmosNightShift-' + m[1])
  assert.deepEqual(links.sort(),entries.map(e => e.filename).sort(), 'Download links and checksums differ')
  await distribute(entries, 2, ({filename,expected}) => check(new URL(filename,link[1]),expected))
  console.log('Matched all',entries.length,'downloads and the release manifest.')
}
