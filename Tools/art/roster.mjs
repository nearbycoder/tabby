import { readFileSync } from 'node:fs'

// The order of each page is persistent. A row is one original enemy, a pose
// recipe, a movement type, and its special ability. Bosses close each page.
export const pages = [
['Lantern Row','ff8355',[
 ['Nori','rice',0,0],['Plum Pip','bat',1,0],['Jiggle','jelly',2,0],['Flicker','lantern',3,1],
 ['Skipper','shrimp',4,0],['Big Bao','dumpling',5,0],['Boba Bob','tea',6,2],['Lolly','ice',7,3],
 ['Rollie','roll',8,4],['Cubey','tofu',9,5],['Tako Pop','takoyaki',10,6],['Lord Ramen','ramen',11,0]
]],
['Sugar Wharf','ff86bb',[
 ['Sprinkles','donut',1,1],['Flan Fran','flan',2,1],['Meringue','cake',3,2],['Waffle','cone',4,1],
 ['Mallow','macaron',0,1],['Knotty','pretzel',5,1],['Cloud Puff','cotton',7,4],['Bisco','cookie',9,6],
 ['Jam Jar','jam',6,3],['Pie Spy','pie',8,5],['Choco Chip','choc',10,7],['Queen Sundae','sundae',11,1]
]],
['Koi Canal','46e8f1',[
 ['Click Clack','crab',7,0],['Medusa','medusa',3,3],['Flash Fin','angler',5,2],['Inky','squid',4,2],
 ['Chomp','shark',8,6],['Velvet Ray','ray',1,2],['Pearl','shell',9,7],['Puff','puffer',0,2],
 ['Ghost Koi','koi',6,4],['Suction Cup','octo',2,2],['Stella','starfish',10,8],['Admiral Blue','whale',11,2]
]],
['Moss Garden','79ef9a',[
 ['Button','mushroom',2,3],['Rutabaga','turnip',0,3],['Bonsai','pot',9,0],['Croak','frog',4,3],
 ['Buzz','bee',1,3],['Moonwing','moth',6,5],['Stag','beetle',8,7],['Root Rocket','carrot',7,1],
 ['Oakling','acorn',10,9],['Slick','snail',5,3],['Snap Trap','snap',3,4],['Bloomzilla','bloom',11,3]
]],
['Coin Arcade','ce99ff',[
 ['Quarter','coin',0,4],['Switch','joystick',9,1],['Pad Pal','pad',7,2],['Lucky Six','dice',2,4],
 ['The Claw','claw',3,5],['Saucer','ufo',6,6],['Bit Bot','bot',5,4],['Static','tv',10,0],
 ['Mixtape','tape',4,4],['Extra Life','heart',1,4],['Turbo','cart',8,8],['High Score','cabinet',11,4]
]],
['Toy Parade','ffdc72',[
 ['Tip Top','top',8,9],['Paper Pilot','plane',4,5],['Patch','bear',5,5],['Locomoco','train',7,5],
 ['Squeak','duck',0,5],['Windup','mouse',10,1],['Skytail','kite',1,5],['Pop Pop','balloon',3,6],
 ['Daruma','doll',9,2],['Spring Jack','jack',2,5],['Drumroll','drum',6,7],['Captain Cork','ship',11,5]
]],
['Moon Temple','ffd682',[
 ['Tengu','tengu',4,6],['Kappa','kappa',2,6],['Wisp','ghostfire',1,6],['Rumble','storm',3,7],
 ['Seal','paper',7,6],['Parasol','umbrella',8,0],['Kitsune','fox',10,2],['Gate Guard','gate',9,3],
 ['Chime','chime',5,6],['Wish Knot','knot',6,8],['Dust Bunny','dust',0,6],['Lantern Oni','oni',11,6]
]],
['Cinder Works','ff705e',[
 ['Kettle','kettle',5,7],['Rivet','bolt',0,7],['Sprocket','gear',8,1],['Polarity','magnet',6,9],
 ['Bright Idea','bulb',3,8],['Zip Cab','car',4,7],['Spark','ember',2,7],['Dry Cell','battery',9,4],
 ['Piston Pete','piston',7,7],['Tin Can','can',10,3],['Fan Club','fan',1,7],['Iron Furnace','forge',11,7]
]],
['Gloam Grove','b58af6',[
 ['Jack O','pumpkin',2,8],['Haystack','straw',9,8],['Wick','candle',3,9],['Mist','spirit',0,8],
 ['Silky','spider',7,8],['Treasure','chest',5,8],['Corbin','crow',4,8],['Fang','fang',10,4],
 ['Hex','witch',6,0],['Mummy','mummy',8,2],['Spore','spore',1,8],['Count Plum','royalbat',11,8]
]],
['Starfall Station','86baff',[
 ['Twinkle','star',1,9],['Comet','comet',4,9],['Terra','globe',5,9],['Crater','rock',2,9],
 ['Halo','planet',6,1],['Visitor','alien',10,5],['Zoom','rocket',8,3],['Orbit','astro',7,9],
 ['Eclipse','eclipse',9,9],['Helios','sun',3,0],['Lumen','moon',0,9],['Star Eater','cosmos',11,9]
]]
]

export const movements=['Chases','Weaves','Leaps','Keeps distance','Charges','Lumbers','Orbits','Flanks','Rushes','Guards','Blinks','Boss']
export const talents=['Contact','Spark','Fan','Frost','Trail','Pulse','Split','Spiral','Orbitals','Comets']
export const bosses=['Broth tide','Sugar rush','Tidal wave','Petal fan','Pixel storm','Toy parade','Fire dance','Overheat','Night flock','Gravity well']
export function rosterText() {
  const pairs=new Set(),names=new Set()
  const notes=readFileSync(new URL('./field-notes.txt',import.meta.url),'utf8').trim().split(/\r?\n/).map(s=>s.split('|'))
  const rows=[]
  for(const [i,[district,tint,page]] of pages.entries()) {
    if(page.length!==12)throw Error(district)
    for(const [n,[name,key,move,ability]] of page.entries()){
      if(names.has(name)||pairs.has(move*10+ability))throw Error('Duplicate '+name)
      names.add(name);pairs.add(move*10+ability)
      const label=move===11 ? bosses[ability] : movements[move]+' / '+talents[ability]
      const [who,line1,line2]=notes[rows.length]
      if(who!==name || !line1 || !line2)throw Error('Missing field note for '+name)
      rows.push([district,tint,name,key,move,ability,label,line1,line2].join('|'))
    }
  }
  if(notes.length!==rows.length)throw Error('Incorrect number of field notes')
  return rows.join('\n')+'\n'
}
